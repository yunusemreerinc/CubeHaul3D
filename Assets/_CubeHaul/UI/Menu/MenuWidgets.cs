using CubeHaul.UI.Hud;
using UnityEngine;
using UnityEngine.UI;

namespace CubeHaul.UI.Menu
{
    /// <summary>The pieces Home and the leave dialog are built of (Task 30), in the menus' look.</summary>
    static class MenuWidgets
    {
        public static RectTransform Child(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform)) { layer = 5, hideFlags = HideFlags.DontSave };
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        public static void Place(RectTransform rt, Vector2 anchor, Vector2 center, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = center;
            rt.sizeDelta = size;
        }

        public static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        public static Image Rounded(RectTransform parent, string name, Color color, float radius)
        {
            Image image = CrateWidget.ImageOf(parent, name, UiShapes.Rounded, out RectTransform rt);
            image.color = color;
            image.pixelsPerUnitMultiplier = UiShapes.RadiusMultiplier(radius);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            return image;
        }

        public static Text Label(RectTransform parent, string name, string text, int size, Color color, Vector2 anchor, Vector2 center, Vector2 box)
        {
            RectTransform rt = Child(name, parent);
            Place(rt, anchor, center, box);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = UiFonts.Label;
            t.fontStyle = UiFonts.LabelStyle;
            t.fontSize = size;
            t.color = color;
            t.text = text;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        /// <summary>A rounded button with a white label (its child "Label").</summary>
        public static Button Pill(RectTransform parent, string name, string text, Vector2 anchor, Vector2 center, Vector2 size, Color color, int fontSize)
        {
            RectTransform rt = Child(name, parent);
            Place(rt, anchor, center, size);
            Image image = Rounded(rt, "Body", color, Mathf.Min(size.y / 2, 26));
            Stretch(image.rectTransform);
            image.raycastTarget = true;
            var button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            Label(rt, "Label", text, fontSize, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0, 1), size);
            return button;
        }

        public static Text LabelOf(Button button) => button.transform.Find("Label").GetComponent<Text>();
    }
}
