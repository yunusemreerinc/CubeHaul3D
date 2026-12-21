using CubeHaul.Domain;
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
        // A multi-color crate's compartments (Task 45): one per color, made when first needed.
        Image[] cells = new Image[0];
        Text[] cellLabels = new Text[0];
        CountLabelEffect[] cellEffects = new CountLabelEffect[0];
        UiSymbol[] cellSymbols = new UiSymbol[0];
        int[] cellCounts = new int[0];
        Font labelFont;
        // A big truck game's "×N" badge (Task 48): made when first needed.
        Text badge;
        CountLabelEffect badgeEffect;
        int shownCapacity = int.MinValue;

        public bool Visible => Root.gameObject.activeSelf;

        /// <summary>The face's gradient (tests).</summary>
        public VerticalGradient FaceGradient => faceGradient.Gradient;
        public VerticalGradient GlossGradient => glossGradient.Gradient;
        public CountLabelEffect LabelEffect => labelEffect;
        public RectTransform ShadowRect => shadowRect;
        /// <summary>The color symbol (Task 23), or null before one was first shown.</summary>
        public UiSymbol Symbol => symbol;
        public bool SymbolShown => Visible && symbol != null && symbol.gameObject.activeSelf;

        /// <summary>Compartments shown now: a multi-color crate's colors (Task 45), 0 for a classic crate.</summary>
        public int CompartmentsShown { get; private set; }
        /// <summary>A compartment's image and number (tests), or null.</summary>
        public Image CompartmentAt(int k) => k >= 0 && k < cells.Length ? cells[k] : null;
        public Text CompartmentLabel(int k) => k >= 0 && k < cellLabels.Length ? cellLabels[k] : null;
        public UiSymbol CompartmentSymbol(int k) => k >= 0 && k < cellSymbols.Length ? cellSymbols[k] : null;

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
            w.labelFont = font;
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

        /// <summary>The "×N" badge now shown (Task 48), or null when none is.</summary>
        public Text Badge => badge != null && badge.gameObject.activeSelf ? badge : null;

        /// <summary>
        /// A big truck game's badge (Task 48, docs/MECHANICS.md §8): "×N" in the face's top right corner, N the cubes each
        /// of the crate's trucks carries, so the number on the crate (its trucks still to go) times N is what it still
        /// takes. None for trucks of one cube (a classic game), as before. Call after Place.
        /// </summary>
        public void CapacityBadge(int capacity, PaletteColor color, float alpha)
        {
            bool shown = capacity > 1;
            if (!shown)
            {
                if (badge != null && badge.gameObject.activeSelf) badge.gameObject.SetActive(false);
                return;
            }
            if (badge == null)
            {
                RectTransform br = Rect("Capacity", Root);
                badge = br.gameObject.AddComponent<Text>();
                badge.font = labelFont;
                badge.fontStyle = labelFont == UiFonts.Label ? UiFonts.LabelStyle : FontStyle.Bold;
                badge.alignment = TextAnchor.MiddleRight;
                badge.horizontalOverflow = HorizontalWrapMode.Overflow;
                badge.verticalOverflow = VerticalWrapMode.Overflow;
                badge.raycastTarget = false;
                badgeEffect = br.gameObject.AddComponent<CountLabelEffect>();
            }
            if (!badge.gameObject.activeSelf) badge.gameObject.SetActive(true);
            if (shownCapacity != capacity)
            {
                shownCapacity = capacity;
                badge.text = "\u00d7" + capacity.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            // As big as the color symbol in the other corner, clear of the rounded corner.
            float size = Mathf.Max(4, Mathf.Min(placedFaceH * 0.36f, placedWidth * 0.26f));
            float inset = Mathf.Max(3, size * 0.3f);
            badge.fontSize = Mathf.Max(1, Mathf.RoundToInt(size));
            badge.color = new Color(1, 1, 1, alpha);
            badgeEffect.Style(color, size, true);
            RectTransform rt = badge.rectTransform;
            UiSet.Anchor(rt, Vector2.zero);
            UiSet.Pivot(rt, new Vector2(1, 0.5f));
            UiSet.Box(rt, new Vector2(placedWidth - inset, placedDepth + placedFaceH - inset - size * 0.5f), new Vector2(placedWidth, size * 1.4f));
        }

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

        /// <summary>
        /// A multi-color crate's compartments (Task 45, <see cref="MultiColorLook"/>): one per color on the face, in the
        /// crate's order, each in its color with the trucks it has left; a spent color faded in place. The crate's own count
        /// is hidden meanwhile. For a classic crate (or null) they go and the count is back. With <paramref name="symbols"/>
        /// each compartment also carries its color's symbol (Task 23). Call after Place.
        /// </summary>
        public void Compartments(Crate crate, PaletteColor[] palette, float crateLabel, float alpha, bool flat, bool symbols)
        {
            int n = crate != null && crate.IsMultiColor && palette != null && palette.Length > 0 ? crate.ColorCount : 0;
            if (n > cells.Length) Grow(n);
            for (int k = 0; k < cells.Length; k++)
            {
                bool on = k < n;
                if (cells[k].gameObject.activeSelf != on) cells[k].gameObject.SetActive(on);
                if (cellLabels[k].gameObject.activeSelf != on) cellLabels[k].gameObject.SetActive(on);
                if (!on && cellSymbols[k] != null && cellSymbols[k].gameObject.activeSelf) cellSymbols[k].gameObject.SetActive(false);
            }
            CompartmentsShown = n;
            if (Label.enabled != (n == 0)) Label.enabled = n == 0;
            if (n == 0) return;
            float size = MultiColorLook.LabelSize(n, placedWidth, placedFaceH, crateLabel);
            for (int k = 0; k < n; k++)
            {
                (float x, float y, float cw, float ch) = MultiColorLook.Compartment(k, n);
                float left = x * placedWidth, bottom = placedDepth + y * placedFaceH, width = cw * placedWidth, height = ch * placedFaceH;
                RectTransform cell = cells[k].rectTransform;
                Set(cell, left, bottom, width, height);
                UiSet.Multiplier(cells[k], UiShapes.RadiusMultiplier(Mathf.Max(1, Mathf.Min(width, height) * 0.3f)));
                PaletteColor c = palette[Mathf.Clamp(crate.ColorAt(k), 0, palette.Length - 1)];
                float a = MultiColorLook.AlphaOf(crate, k);
                Color fill = ToColor(c, a * alpha); // a row further back fades as a whole
                if (cells[k].color != fill) cells[k].color = fill;

                float labelSize = size, labelMiddle = bottom + height * 0.5f;
                UiSymbol sym = cellSymbols[k];
                if (symbols)
                {
                    if (sym == null)
                    {
                        RectTransform sr = Rect("Symbol", cell);
                        sym = cellSymbols[k] = sr.gameObject.AddComponent<UiSymbol>();
                        sym.raycastTarget = false;
                    }
                    if (!sym.gameObject.activeSelf) sym.gameObject.SetActive(true);
                    sym.ColorIndex = crate.ColorAt(k);
                    float side = Mathf.Max(3, Mathf.Min(width * 0.6f, height * 0.38f));
                    Set(sym.rectTransform, (width - side) / 2, height - side - height * 0.06f, side, side);
                    Color ink = ToColor(Gameplay.Visual.ColorSymbols.InkFor(c), 0.9f * a);
                    if (sym.color != ink) sym.color = ink;
                    labelSize = Mathf.Max(1, Mathf.Min(size, height * 0.5f));
                    labelMiddle = bottom + height * 0.3f;
                }
                else if (sym != null && sym.gameObject.activeSelf) sym.gameObject.SetActive(false);

                Text label = cellLabels[k];
                int count = crate.CountAt(k);
                if (cellCounts[k] != count)
                {
                    cellCounts[k] = count;
                    label.text = count.ToString(System.Globalization.CultureInfo.InvariantCulture);
                }
                label.fontSize = Mathf.Max(1, Mathf.RoundToInt(labelSize));
                label.color = new Color(1, 1, 1, alpha * a);
                cellEffects[k].Style(c, labelSize, flat || n > 2);
                RectTransform lr = label.rectTransform;
                UiSet.Anchor(lr, Vector2.zero);
                UiSet.Pivot(lr, new Vector2(0.5f, 0.5f));
                UiSet.Box(lr, new Vector2(left + width / 2, labelMiddle), new Vector2(width + labelSize, labelSize * 1.4f));
            }
        }

        void Grow(int n)
        {
            int from = cells.Length;
            System.Array.Resize(ref cells, n);
            System.Array.Resize(ref cellLabels, n);
            System.Array.Resize(ref cellEffects, n);
            System.Array.Resize(ref cellSymbols, n);
            System.Array.Resize(ref cellCounts, n);
            for (int k = from; k < n; k++)
            {
                // Over the face, under the gloss, so they look set into the crate.
                cells[k] = ImageOf(Body, "Compartment " + k, UiShapes.Rounded, out RectTransform rt);
                rt.SetSiblingIndex(glossRect.GetSiblingIndex());
                RectTransform lr = Rect("Compartment Count " + k, Root);
                Text t = lr.gameObject.AddComponent<Text>();
                t.font = labelFont;
                t.fontStyle = labelFont == UiFonts.Label ? UiFonts.LabelStyle : FontStyle.Bold;
                t.alignment = TextAnchor.MiddleCenter;
                t.horizontalOverflow = HorizontalWrapMode.Overflow;
                t.verticalOverflow = VerticalWrapMode.Overflow;
                t.raycastTarget = false;
                cellLabels[k] = t;
                cellEffects[k] = lr.gameObject.AddComponent<CountLabelEffect>();
                cellCounts[k] = int.MinValue;
            }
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
