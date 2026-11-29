using UnityEngine;
using UnityEngine.UI;

namespace CubeHaul.UI.Hud
{
    /// <summary>
    /// Setters that touch a uGUI object only when the value changes. The tray and the slots are laid out every frame;
    /// assigning the same value again is not free: <c>Image.pixelsPerUnitMultiplier</c> marks the image's mesh dirty on
    /// every assignment, and a rebuilt mesh runs its effects (gradients, label outlines) and re-batches the canvas.
    /// With these, a still tray rebuilds nothing.
    /// </summary>
    public static class UiSet
    {
        /// <summary>Image.pixelsPerUnitMultiplier (which Unity clamps to at least 0.01).</summary>
        public static void Multiplier(Image image, float value)
        {
            float v = Mathf.Max(0.01f, value);
            if (image.pixelsPerUnitMultiplier != v) image.pixelsPerUnitMultiplier = v;
        }

        public static void Position(RectTransform rt, Vector2 position)
        {
            if (rt.anchoredPosition != position) rt.anchoredPosition = position;
        }

        public static void Size(RectTransform rt, Vector2 size)
        {
            if (rt.sizeDelta != size) rt.sizeDelta = size;
        }

        public static void Box(RectTransform rt, Vector2 position, Vector2 size)
        {
            Position(rt, position);
            Size(rt, size);
        }

        public static void Anchor(RectTransform rt, Vector2 anchor)
        {
            if (rt.anchorMin != anchor) rt.anchorMin = anchor;
            if (rt.anchorMax != anchor) rt.anchorMax = anchor;
        }

        public static void Pivot(RectTransform rt, Vector2 pivot)
        {
            if (rt.pivot != pivot) rt.pivot = pivot;
        }

        public static void Scale(Transform t, Vector3 scale)
        {
            if (t.localScale != scale) t.localScale = scale;
        }

        public static void Rotation(Transform t, Quaternion rotation)
        {
            if (t.localRotation != rotation) t.localRotation = rotation;
        }
    }
}
