using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Hud;
using UnityEngine;
using UnityEngine.UI;

namespace CubeHaul.UI.Hud
{
    /// <summary>
    /// One crate as uGUI images (Task 16): cube-hunt's "pod" (view/draw.ts) — a soft shadow, a darker base under the face
    /// for depth, the face fading from a light tint to the crate's color (<see cref="UiGradient"/>), a gloss band fading
    /// out downwards, a thin edge — and its count ("countLabel", <see cref="CountLabelEffect"/>: Nunito Black, white
    /// lettering with a round outline in a deep shade of the color and a drop under it; dark lettering on light colors). Slot crates also have
    /// the progress bar and the "on hold" stripes. Placed by its bottom middle in canvas units, so it can stretch, dip
    /// and wobble from its base like main.ts's crates. Nothing in it takes touches.
    /// </summary>
    public sealed class CrateWidget
    {
        public RectTransform Root { get; private set; }
        public RectTransform Body { get; private set; }
        public Text Label { get; private set; }

        CanvasGroup bodyGroup;
        Image shadow, baseImage, face, gloss, edge, flash;
        RectTransform shadowRect, faceRect, baseRect, glossRect, edgeRect, flashRect, labelRect;
        UiGradient faceGradient, glossGradient;
        CountLabelEffect labelEffect;
        RectTransform stripesClip;
        Image stripesMask;
        Image stripes, barTrack, barFill;
        UiSymbol symbol;
        RectTransform symbolRect;
        float placedWidth, placedFaceH, placedDepth;
        // The count moves a little right while a symbol sits in the corner (Task 23).
        float labelShift, labelFromBottom;
        Vector2 labelBox;
        int shownCount = int.MinValue;
        string shownText;

        public bool Visible => Root.gameObject.activeSelf;

        /// <summary>The face's gradient (tests).</summary>
        public VerticalGradient FaceGradient => faceGradient.Gradient;
        public VerticalGradient GlossGradient => glossGradient.Gradient;
        public CountLabelEffect LabelEffect => labelEffect;
        public RectTransform ShadowRect => shadowRect;
        /// <summary>The color symbol (Task 23), or null before one was first shown.</summary>
        public UiSymbol Symbol => symbol;
        public bool SymbolShown => Visible && symbol != null && symbol.gameObject.activeSelf;

        /// <summary>draw.ts pod's shadow: rgba(80,45,15,0.28), blur 10, 4 down.</summary>
        public static readonly Color ShadowColor = new Color(80 / 255f, 45 / 255f, 15 / 255f, 0.28f);

        public static CrateWidget Create(Transform parent, string name, bool slotParts, Font font)
        {
            var w = new CrateWidget();
            w.Root = Rect(name, parent);
            w.Root.pivot = new Vector2(0.5f, 0);
            w.Body = Rect("Body", w.Root);
            Stretch(w.Body);
            w.bodyGroup = w.Body.gameObject.AddComponent<CanvasGroup>();
            w.bodyGroup.blocksRaycasts = false;
            w.bodyGroup.interactable = false;
            w.shadow = ImageOf(w.Body, "Shadow", UiShapes.Soft, out w.shadowRect);
            w.shadow.color = ShadowColor;
            w.baseImage = ImageOf(w.Body, "Base", UiShapes.Rounded, out w.baseRect);
            w.face = ImageOf(w.Body, "Face", UiShapes.Rounded, out w.faceRect);
            w.face.color = Color.white;
            w.faceGradient = w.face.gameObject.AddComponent<UiGradient>();
            w.gloss = ImageOf(w.Body, "Gloss", UiShapes.Rounded, out w.glossRect);
            w.gloss.color = Color.white;
            w.glossGradient = w.gloss.gameObject.AddComponent<UiGradient>();
            // draw.ts: white at 0.4 at the top of the band, gone at its bottom.
            w.glossGradient.Set(0, new Rgba(1, 1, 1, 0.4), 1, new Rgba(1, 1, 1, 0));
            w.edge = ImageOf(w.Body, "Edge", UiShapes.Outline, out w.edgeRect);
            if (slotParts)
            {
                w.stripesClip = Rect("Stripes", w.Body);
                Image clip = w.stripesClip.gameObject.AddComponent<Image>();
                w.stripesMask = clip;
                clip.sprite = UiShapes.Rounded;
                clip.type = Image.Type.Sliced;
                clip.raycastTarget = false;
                w.stripesClip.gameObject.AddComponent<Mask>().showMaskGraphic = false;
                w.stripes = ImageOf(w.stripesClip, "Lines", UiShapes.Stripes, out RectTransform lines);
                w.stripes.type = Image.Type.Tiled;
                Stretch(lines);
                w.barTrack = ImageOf(w.Root, "Bar", UiShapes.Rounded, out _);
                w.barFill = ImageOf(w.barTrack.rectTransform, "Fill", UiShapes.Rounded, out _);
            }
            w.flash = ImageOf(w.Body, "Flash", UiShapes.Rounded, out w.flashRect);
            w.labelRect = Rect("Count", w.Root);
            w.Label = w.labelRect.gameObject.AddComponent<Text>();
            w.Label.font = font;
            w.Label.fontStyle = font == UiFonts.Label ? UiFonts.LabelStyle : FontStyle.Bold;
            w.Label.alignment = TextAnchor.MiddleCenter;
            w.Label.horizontalOverflow = HorizontalWrapMode.Overflow;
            w.Label.verticalOverflow = VerticalWrapMode.Overflow;
            w.Label.raycastTarget = false;
            w.labelEffect = w.labelRect.gameObject.AddComponent<CountLabelEffect>();
            return w;
        }

        public void Show(bool visible)
        {
            if (Root.gameObject.activeSelf != visible) Root.gameObject.SetActive(visible);
        }

        /// <summary>
        /// Puts the crate with its bottom middle at <paramref name="bottomCenter"/> (canvas units), <paramref name="width"/>
        /// by <paramref name="height"/>; <paramref name="depth"/> of it is the darker base (main.ts: max(3, h · 0.1)).
        /// </summary>
        public void Place(Vector2 bottomCenter, float width, float height, float depth, float radius, float pivotY = 0)
        {
            // Scaled and turned around (0.5, pivotY) of the box: its base, or its middle for a crate spinning away.
            UiSet.Pivot(Root, new Vector2(0.5f, pivotY));
            UiSet.Box(Root, bottomCenter + new Vector2(0, pivotY * height), new Vector2(width, height));
            float faceH = Mathf.Max(1, height - depth);
            placedWidth = width;
            placedFaceH = faceH;
            placedDepth = depth;
            float mult = UiShapes.RadiusMultiplier(radius);
            // The soft shadow under the base, 4 of 14 corner radii lower, its blur reaching past it.
            float margin = UiShapes.SoftMargin(radius), drop = radius * 4f / 14f;
            Set(shadowRect, -margin, -drop - margin, width + 2 * margin, faceH + 2 * margin);
            UiSet.Multiplier(shadow, mult);
            Set(baseRect, 0, 0, width, faceH);
            Set(faceRect, 0, depth, width, faceH);
            Set(edgeRect, 0, depth, width, faceH);
            Set(flashRect, 0, depth, width, faceH);
            // The gloss band: 84% wide, the top 46% of the face, a little below its edge.
            Set(glossRect, width * 0.08f, depth + faceH * 0.54f - faceH * 0.03f, width * 0.84f, faceH * 0.46f);
            UiSet.Multiplier(baseImage, mult);
            UiSet.Multiplier(face, mult);
            UiSet.Multiplier(edge, mult);
            UiSet.Multiplier(flash, mult);
            UiSet.Multiplier(gloss, mult / 0.75f);
            if (stripesClip != null)
            {
                Set(stripesClip, 0, depth, width, faceH);
                UiSet.Multiplier(stripesMask, mult);
            }
        }

        /// <summary>Colors the crate; <paramref name="alpha"/> fades its body.</summary>
        public void Paint(PaletteColor color, float alpha)
        {
            baseImage.color = ToColor(color.Shade(-0.32));
            // draw.ts pod: shade(color, 0.22) at the top of the face, the color at 0.6, shade(color, -0.05) at the bottom.
            faceGradient.Set(0, Rgba.Of(color.Shade(0.22)), 0.6, Rgba.Of(color), 1, Rgba.Of(color.Shade(-0.05)));
            edge.color = ToColor(color.Shade(-0.45), 0.35f);
            if (bodyGroup.alpha != alpha) bodyGroup.alpha = alpha;
        }

        /// <summary>The press flash over the face (main.ts pressGlow: white at 0.22 · dip).</summary>
        /// <summary>
        /// The color symbol of palette color <paramref name="colorIndex"/> in the face's top left corner (Task 23), in
        /// ink that stands out on <paramref name="color"/>; or none (<paramref name="shown"/> false). Call after Place.
        /// </summary>
        public void ShowSymbol(bool shown, int colorIndex, PaletteColor color, float alpha)
        {
            if (!shown)
            {
                if (symbol != null && symbol.gameObject.activeSelf) symbol.gameObject.SetActive(false);
                ShiftLabel(0);
                return;
            }
            if (symbol == null)
            {
                symbolRect = Rect("Symbol", Body);
                symbol = symbolRect.gameObject.AddComponent<UiSymbol>();
                symbol.raycastTarget = false;
            }
            if (!symbol.gameObject.activeSelf) symbol.gameObject.SetActive(true);
            symbol.ColorIndex = colorIndex;
            // Clear of the rounded corner: inset by a third of its size from the face's left and top edges.
            float size = Mathf.Max(4, Mathf.Min(placedFaceH * 0.42f, placedWidth * 0.3f));
            float inset = Mathf.Max(3, size * 0.36f);
            Set(symbolRect, inset, placedDepth + placedFaceH - size - inset, size, size);
            ShiftLabel(size * 0.5f);
            Color ink = ToColor(Gameplay.Visual.ColorSymbols.InkFor(color), 0.9f * alpha);
            if (symbol.color != ink) symbol.color = ink;
        }

        void ShiftLabel(float shift)
        {
            if (labelShift == shift) return;
            labelShift = shift;
            UiSet.Box(labelRect, new Vector2(labelShift, labelFromBottom), labelBox);
        }

        /// <summary>How far the count sits right of the middle (a symbol in the corner).</summary>
        public float LabelShift => labelShift;
        public RectTransform SymbolRect => symbolRect;

        public void Flash(float amount) => flash.color = new Color(1, 1, 1, 0.22f * Mathf.Clamp01(amount));

        /// <summary>
        /// The count, centered <paramref name="fromBottom"/> canvas units above the crate's bottom, <paramref name="size"/>
        /// canvas units high. <paramref name="flat"/>: no drop and a thinner outline (small or faded crates).
        /// </summary>
        public void Count(int count, PaletteColor color, float size, float fromBottom, float alpha, bool flat, float pop = 1)
        {
            if (count != shownCount)
            {
                shownCount = count;
                Label.text = count.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            StyleLabel(color, size, fromBottom, alpha, flat, pop);
        }

        /// <summary>A text label instead of a count (the "0" of a leaving crate, or a pill's word).</summary>
        public void Text(string text, PaletteColor color, float size, float fromBottom, float alpha, bool flat)
        {
            if (!ReferenceEquals(text, shownText))
            {
                shownText = text;
                shownCount = int.MinValue;
                Label.text = text;
            }
            StyleLabel(color, size, fromBottom, alpha, flat, 1);
        }

        void StyleLabel(PaletteColor color, float size, float fromBottom, float alpha, bool flat, float pop)
        {
            Label.fontSize = Mathf.Max(1, Mathf.RoundToInt(size));
            // The effect paints the colors; the Text's own color only carries the alpha.
            Label.color = new Color(1, 1, 1, alpha);
            labelEffect.Style(color, size, flat);
            UiSet.Anchor(labelRect, new Vector2(0.5f, 0));
            UiSet.Pivot(labelRect, new Vector2(0.5f, 0.5f));
            labelFromBottom = fromBottom;
            labelBox = new Vector2(Root.sizeDelta.x * 1.5f + size, size * 1.4f);
            UiSet.Box(labelRect, new Vector2(labelShift, labelFromBottom), labelBox);
            UiSet.Scale(labelRect, new Vector3(pop, pop, 1));
        }

        /// <summary>The slot's progress bar: <paramref name="progress"/> of the trucks still to go (draw: a recessed track, a bright fill).</summary>
        public void Bar(bool shown, PaletteColor color, float progress, float x, float bottom, float width, float height, float alpha)
        {
            if (barTrack == null) return;
            if (barTrack.gameObject.activeSelf != shown) barTrack.gameObject.SetActive(shown);
            if (!shown) return;
            var track = barTrack.rectTransform;
            UiSet.Anchor(track, Vector2.zero);
            UiSet.Pivot(track, Vector2.zero);
            UiSet.Box(track, new Vector2(x, bottom), new Vector2(width, height));
            float mult = UiShapes.RadiusMultiplier(height / 2);
            UiSet.Multiplier(barTrack, mult);
            UiSet.Multiplier(barFill, mult);
            barTrack.color = new Color(0, 0, 0, 0.22f * alpha);
            var fill = barFill.rectTransform;
            UiSet.Anchor(fill, Vector2.zero);
            UiSet.Pivot(fill, Vector2.zero);
            UiSet.Box(fill, Vector2.zero, new Vector2(Mathf.Max(height, width * Mathf.Clamp01(progress)), height));
            barFill.color = color.IsLight ? ToColor(color.Shade(-0.55), alpha) : new Color(1, 1, 1, 0.9f * alpha);
        }

        /// <summary>The "on hold" stripes over the face of a blocked crate (draw.ts holdStripes).</summary>
        public void Stripes(bool shown, PaletteColor color, float period)
        {
            if (stripesClip == null) return;
            if (stripesClip.gameObject.activeSelf != shown) stripesClip.gameObject.SetActive(shown);
            if (!shown) return;
            stripes.color = color.Luminance < 0.35 ? new Color(1, 1, 1, 0.16f) : new Color(40 / 255f, 20 / 255f, 5 / 255f, 0.16f);
            UiSet.Multiplier(stripes, 32f / Mathf.Max(1, period));
        }

        /// <summary>Stretch, wobble and spin around the base.</summary>
        public void Transform(float scaleX, float scaleY, float turnDegrees)
        {
            UiSet.Scale(Root, new Vector3(scaleX, scaleY, 1));
            UiSet.Rotation(Root, Quaternion.Euler(0, 0, turnDegrees));
        }

        public static Color ToColor(PaletteColor c, float alpha = 1) => new Color(c.R / 255f, c.G / 255f, c.B / 255f, alpha);

        static void Set(RectTransform rt, float x, float y, float w, float h)
        {
            UiSet.Box(rt, new Vector2(x, y), new Vector2(w, h));
        }

        internal static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform)) { layer = 5, hideFlags = HideFlags.DontSave };
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = rt.anchorMax = Vector2.zero;
            rt.pivot = Vector2.zero;
            return rt;
        }

        static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        internal static Image ImageOf(Transform parent, string name, Sprite sprite, out RectTransform rt)
        {
            rt = Rect(name, parent);
            Image img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
            img.raycastTarget = false;
            return img;
        }
    }
}
