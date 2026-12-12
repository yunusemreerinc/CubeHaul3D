using UnityEngine;

namespace CubeHaul.UI.Hud
{
    /// <summary>
    /// The few shapes the tray and the slots are drawn with, made in code at run time (no image assets): a rounded
    /// rectangle and its outline, nine-sliced so any size keeps round corners, and diagonal "on hold" stripes that tile.
    /// White, so an Image's color tints them. Nothing here is saved (HideFlags.DontSave).
    /// </summary>
    public static class UiShapes
    {
        /// <summary>Corner radius baked into the rounded sprites, pixels (also the nine-slice border).</summary>
        public const int Radius = 32;
        const int Size = Radius * 2 + 4;

        /// <summary>
        /// How far the soft shadow's blur reaches past its shape, in the sprite's pixels (as many inside): a canvas
        /// shadowBlur of about 10 on a box of corner radius 14, like draw.ts's crates.
        /// </summary>
        public const int SoftBlur = 24;
        const int SoftSize = (Radius + SoftBlur) * 2 + 4;

        static Sprite rounded, outline, thickOutline, stripes, soft;

        /// <summary>A filled rounded rectangle (Image.Type.Sliced).</summary>
        public static Sprite Rounded => rounded != null ? rounded : (rounded = MakeRounded(fill: true));

        /// <summary>A rounded rectangle's 3-pixel outline (Image.Type.Sliced).</summary>
        public static Sprite Outline => outline != null ? outline : (outline = MakeRounded(fill: false));

        /// <summary>A rounded rectangle's 10-pixel outline (Image.Type.Sliced): a mark that has to stand out.</summary>
        public static Sprite ThickOutline => thickOutline != null ? thickOutline : (thickOutline = MakeRounded(fill: false, stroke: 10));

        /// <summary>
        /// A rounded rectangle blurred like a canvas soft shadow (Image.Type.Sliced). Its shape lies
        /// <see cref="SoftBlur"/> + 2 pixels inside the sprite's edge: draw it over the box grown by
        /// <see cref="SoftMargin"/> on every side.
        /// </summary>
        public static Sprite Soft => soft != null ? soft : (soft = MakeSoft());

        /// <summary>How far a soft shadow's image reaches past its box, canvas units, for a corner radius of <paramref name="radius"/>.</summary>
        public static float SoftMargin(float radius) => (SoftBlur + 2) / RadiusMultiplier(radius);

        /// <summary>Diagonal stripes, 45°, half covered (Image.Type.Tiled).</summary>
        public static Sprite Stripes => stripes != null ? stripes : (stripes = MakeStripes());

        /// <summary>
        /// Image.pixelsPerUnitMultiplier for a corner radius of <paramref name="radius"/> canvas units (the canvas has
        /// the default 100 reference pixels per unit, the sprites 100 pixels per unit).
        /// </summary>
        public static float RadiusMultiplier(float radius) => Radius / Mathf.Max(0.5f, radius);

        static Sprite MakeRounded(bool fill, float stroke = 3)
        {
            string name = fill ? "Rounded" : stroke > 3 ? "Rounded Thick Outline" : "Rounded Outline";
            var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { name = name, hideFlags = HideFlags.DontSave };
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            var pixels = new Color32[Size * Size];
            float half = Size / 2f;
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    // Signed distance to a rounded square of side Size - 2 with corner radius Radius.
                    float px = Mathf.Abs(x + 0.5f - half), py = Mathf.Abs(y + 0.5f - half);
                    float inner = half - 1 - Radius;
                    float qx = Mathf.Max(px - inner, 0), qy = Mathf.Max(py - inner, 0);
                    float d = Mathf.Sqrt(qx * qx + qy * qy) - Radius;
                    float a = Mathf.Clamp01(0.5f - d);
                    if (!fill) a *= Mathf.Clamp01(d + stroke + 0.5f);
                    pixels[y * Size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255));
                }
            tex.SetPixels32(pixels);
            tex.Apply(false, true);
            int b = Radius + 1;
            Sprite s = Sprite.Create(tex, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect, new Vector4(b, b, b, b));
            s.name = tex.name;
            s.hideFlags = HideFlags.DontSave;
            return s;
        }

        static Sprite MakeSoft()
        {
            var tex = new Texture2D(SoftSize, SoftSize, TextureFormat.RGBA32, false) { name = "Soft Shadow", hideFlags = HideFlags.DontSave };
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            var pixels = new Color32[SoftSize * SoftSize];
            float half = SoftSize / 2f, inner = half - 2 - SoftBlur - Radius;
            // A Gaussian edge: the blur reaches SoftBlur pixels out at about 2.5 sigma.
            float sigma = SoftBlur / 2.5f;
            for (int y = 0; y < SoftSize; y++)
                for (int x = 0; x < SoftSize; x++)
                {
                    float px = Mathf.Abs(x + 0.5f - half), py = Mathf.Abs(y + 0.5f - half);
                    float qx = Mathf.Max(px - inner, 0), qy = Mathf.Max(py - inner, 0);
                    float d = Mathf.Sqrt(qx * qx + qy * qy) - Radius;
                    float a = 0.5f * Erfc(d / (sigma * 1.41421356f));
                    pixels[y * SoftSize + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(Mathf.Clamp01(a) * 255));
                }
            tex.SetPixels32(pixels);
            tex.Apply(false, true);
            int b = Radius + SoftBlur + 1;
            Sprite s = Sprite.Create(tex, new Rect(0, 0, SoftSize, SoftSize), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect, new Vector4(b, b, b, b));
            s.name = tex.name;
            s.hideFlags = HideFlags.DontSave;
            return s;
        }

        /// <summary>The complementary error function (Abramowitz and Stegun 7.1.26, error below 1.5e-7).</summary>
        static float Erfc(float x)
        {
            float z = Mathf.Abs(x);
            float t = 1 / (1 + 0.3275911f * z);
            float y = t * (0.254829592f + t * (-0.284496736f + t * (1.421413741f + t * (-1.453152027f + t * 1.061405429f)))) * Mathf.Exp(-z * z);
            return x >= 0 ? y : 2 - y;
        }

        static Sprite MakeStripes()
        {
            const int n = 32;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = "Stripes", hideFlags = HideFlags.DontSave };
            tex.wrapMode = TextureWrapMode.Repeat;
            var pixels = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    // Bands along x + y: 16 of 32 pixels covered, soft edges.
                    float u = ((x + y) % n + 0.5f) / n * 2 * Mathf.PI;
                    float a = Mathf.Clamp01(Mathf.Sin(u) * 3);
                    pixels[y * n + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255));
                }
            tex.SetPixels32(pixels);
            tex.Apply(false, true);
            Sprite s = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect);
            s.name = tex.name;
            s.hideFlags = HideFlags.DontSave;
            return s;
        }
    }
}
