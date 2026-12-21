using CubeHaul.Presentation.Session;
using UnityEngine;
using UnityEngine.UI;

namespace CubeHaul.UI
{
    /// <summary>
    /// The bottom bar's booster buttons between Themes and Settings (Tasks 32–35): +1 Slot, Hint and Undo always; Wild
    /// (Task 34) and Shuffle (Task 35) only when the driver's mode for them is on (both off by default, so classic play
    /// has exactly the three buttons where they always were). When a mode changes the buttons shown close up or spread
    /// out again, 4 apart, never under Themes or Settings (which end 116 from the middle).
    /// </summary>
    public sealed class BoosterBar : MonoBehaviour
    {
        /// <summary>Center x, width and font size of each button shown, in this order: +1 Slot, Hint, Undo, Wild, Shuffle.</summary>
        public static readonly (float x, float width, int font)[] Classic = { (-68, 84, 18), (10, 64, 17), (78, 64, 17) };
        public static readonly (float x, float width, int font)[] WithWild = { (-81, 62, 15), (-22, 48, 15), (31, 50, 15), (86, 52, 15) };
        public static readonly (float x, float width, int font)[] WithShuffle = { (-84, 56, 14), (-30, 44, 14), (19, 46, 14), (79, 66, 14) };
        public static readonly (float x, float width, int font)[] WithBoth = { (-89, 46, 12), (-44, 36, 12), (-3, 38, 12), (40, 40, 12), (88, 48, 12) };

        /// <summary>The bar's half width that the buttons may use: Themes and Settings end 116 from the middle, 4 more kept free.</summary>
        public const float HalfSpan = 112;

        [SerializeField] GameSessionDriver driver;
        [SerializeField] RectTransform slot, hint, undo, wild, shuffle;

        bool laidOut, laidWild, laidShuffle;

        /// <summary>The spots for the buttons shown, in bar order (+1 Slot, Hint, Undo, then Wild and Shuffle when on).</summary>
        public static (float x, float width, int font)[] Spots(bool withWild, bool withShuffle) =>
            withWild && withShuffle ? WithBoth : withWild ? WithWild : withShuffle ? WithShuffle : Classic;

        public RectTransform WildButton => wild;
        public RectTransform ShuffleButton => shuffle;

        public void Configure(GameSessionDriver gameDriver, RectTransform slotButton, RectTransform hintButton, RectTransform undoButton,
            RectTransform wildButton, RectTransform shuffleButton)
        {
            driver = gameDriver;
            slot = slotButton;
            hint = hintButton;
            undo = undoButton;
            wild = wildButton;
            shuffle = shuffleButton;
            laidOut = false;
            Refresh();
        }

        void Update() => Refresh();

        /// <summary>Lays the bar out now if a mode changed since the last time.</summary>
        public void Refresh()
        {
            bool w = driver != null && driver.WildTruckAvailable;
            bool s = driver != null && driver.ShuffleAvailable;
            if (laidOut && laidWild == w && laidShuffle == s) return;
            laidOut = true;
            laidWild = w;
            laidShuffle = s;
            if (wild != null && wild.gameObject.activeSelf != w) wild.gameObject.SetActive(w);
            if (shuffle != null && shuffle.gameObject.activeSelf != s) shuffle.gameObject.SetActive(s);
            (float x, float width, int font)[] spots = Spots(w, s);
            int k = 0;
            Spot(slot, spots[k++]);
            Spot(hint, spots[k++]);
            Spot(undo, spots[k++]);
            if (w) Spot(wild, spots[k++]);
            if (s) Spot(shuffle, spots[k]);
        }

        static void Spot(RectTransform rt, (float x, float width, int font) spot)
        {
            if (rt == null) return;
            rt.anchoredPosition = new Vector2(spot.x, rt.anchoredPosition.y);
            rt.sizeDelta = new Vector2(spot.width, rt.sizeDelta.y);
            Transform label = rt.Find("Label");
            Text caption = label != null ? label.GetComponent<Text>() : null;
            if (caption != null) caption.fontSize = spot.font;
        }
    }
}
