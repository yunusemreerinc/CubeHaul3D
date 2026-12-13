using UnityEngine;
using UnityEngine.UI;

namespace CubeHaul.UI.Hud
{
    /// <summary>
    /// Three stars in a row (Task 36, docs/STARS.md): the earned ones gold, the others dim. Used by the won panel (the
    /// stars of the play and the best) and the level menu (the best of each level). The star shape is made at run time
    /// (<see cref="UiShapes.Star"/>, never saved), so it is put on the images when the row wakes or is shown.
    /// </summary>
    public sealed class StarRow : MonoBehaviour
    {
        public const int Count = 3;
        public static readonly Color Earned = new Color(1f, 0.76f, 0.13f, 1f);
        public static readonly Color Missing = new Color(0.55f, 0.5f, 0.45f, 0.45f);

        [SerializeField] Image[] stars = new Image[0];
        [SerializeField] int shown;

        /// <summary>The stars shown filled (0 to 3).</summary>
        public int Shown => shown;
        public Image this[int i] => stars[i];

        /// <summary>
        /// A row of three stars of <paramref name="size"/>, <paramref name="gap"/> apart, centered at <paramref name="center"/>
        /// from <paramref name="anchor"/> of <paramref name="parent"/>. Taps go through it.
        /// </summary>
        public static StarRow Build(RectTransform parent, string name, Vector2 anchor, Vector2 center, float size, float gap)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5; // UI
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = center;
            rt.sizeDelta = new Vector2(Count * size + (Count - 1) * gap, size);
            var row = go.AddComponent<StarRow>();
            row.stars = new Image[Count];
            for (int i = 0; i < Count; i++)
            {
                var star = new GameObject("Star " + (i + 1), typeof(RectTransform));
                star.layer = 5;
                var s = (RectTransform)star.transform;
                s.SetParent(rt, false);
                s.anchorMin = s.anchorMax = new Vector2(0.5f, 0.5f);
                s.pivot = new Vector2(0.5f, 0.5f);
                s.anchoredPosition = new Vector2((i - (Count - 1) / 2f) * (size + gap), 0);
                s.sizeDelta = new Vector2(size, size);
                Image image = star.AddComponent<Image>();
                image.raycastTarget = false;
                // A soft dark edge so the stars read on light cards and on pictures.
                Shadow edge = star.AddComponent<Shadow>();
                edge.effectColor = new Color(0.2f, 0.12f, 0.05f, 0.35f);
                edge.effectDistance = new Vector2(1, -1.5f);
                row.stars[i] = image;
            }
            row.Show(0);
            return row;
        }

        void Awake()
        {
            if (Application.isPlaying) ApplySprite();
        }

        /// <summary>Shows <paramref name="earned"/> stars filled (clamped to 0 to 3), the rest dim.</summary>
        public void Show(int earned)
        {
            shown = Mathf.Clamp(earned, 0, Count);
            // Only in play: the scene built in the editor keeps no reference to a shape made at run time.
            if (Application.isPlaying) ApplySprite();
            for (int i = 0; i < stars.Length; i++)
                if (stars[i] != null) stars[i].color = i < shown ? Earned : Missing;
        }

        void ApplySprite()
        {
            Sprite sprite = UiShapes.Star;
            foreach (Image image in stars)
                if (image != null && image.sprite != sprite) image.sprite = sprite;
        }
    }
}
