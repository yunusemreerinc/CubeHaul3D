using System.Collections.Generic;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Hud;
using UnityEngine;
using UnityEngine.UI;

namespace CubeHaul.UI.Hud
{
    /// <summary>
    /// cube-hunt's countLabel (view/draw.ts) on a uGUI Text: a crisp round outline in a deep shade of the crate's color
    /// (white on light crates), a solid drop under it in a deeper shade, and a face that is white at the top fading into
    /// a hint of the crate's color (dark lettering on light crates). The outline is the glyphs repeated round a circle
    /// (<see cref="Ring"/> copies), so it stays even all round; the face gets its gradient by cutting the glyphs at the
    /// stop (<see cref="BandSplitter"/>). Replaces uGUI's Outline and Shadow, whose four diagonal copies looked doubled.
    /// The Text's own color only sets the alpha.
    /// </summary>
    [RequireComponent(typeof(Text))]
    public sealed class CountLabelEffect : BaseMeshEffect
    {
        /// <summary>Copies of the glyphs round the outline's circle.</summary>
        public const int Ring = 12;

        readonly VerticalGradient face = new VerticalGradient();
        readonly List<UIVertex> glyphs = new List<UIVertex>(64), cut = new List<UIVertex>(128), output = new List<UIVertex>(1024);
        readonly double[] cuts = new double[VerticalGradient.MaxStops];
        Color32 edge, drop;
        float outline, dropOffset, size;
        bool flat;

        /// <summary>
        /// Styles the label for a crate of <paramref name="color"/> at <paramref name="labelSize"/> canvas units.
        /// <paramref name="isFlat"/>: no drop and a thinner outline (small or faded crates). Redraws only on a change.
        /// </summary>
        public void Style(PaletteColor color, float labelSize, bool isFlat)
        {
            bool light = color.IsLight;
            Color32 e = light ? new Color32(255, 255, 255, 255) : ToColor32(color.Shade(-0.62));
            Color32 d = ToColor32(light ? color.Shade(-0.2) : color.Shade(-0.75));
            // draw.ts strokes the text with a line size · 0.16 wide (0.1 flat): half of it lies outside the letters.
            float o = labelSize * (isFlat ? 0.1f : 0.16f) * 0.5f;
            float dr = Mathf.Max(1.5f, labelSize * 0.08f);
            int version = face.Version;
            if (light) face.Set(0, Rgba.Of(color.Shade(-0.5)), 1, Rgba.Of(color.Shade(-0.72)));
            else face.Set(0, new Rgba(1, 1, 1, 1), 0.55, new Rgba(1, 1, 1, 1), 1, Rgba.Of(color.Shade(0.7)));
            if (version == face.Version && Same(e, edge) && Same(d, drop) && o == outline && dr == dropOffset && labelSize == size && isFlat == flat) return;
            edge = e;
            drop = d;
            outline = o;
            dropOffset = dr;
            size = labelSize;
            flat = isFlat;
            if (graphic != null) graphic.SetVerticesDirty();
        }

        public Color32 Edge => edge;
        public Color32 Drop => drop;
        public float OutlineWidth => outline;
        public bool Flat => flat;

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive()) return;
            glyphs.Clear();
            vh.GetUIVertexStream(glyphs);
            if (glyphs.Count == 0) return;
            output.Clear();
            if (!flat)
            {
                // The drop: an outlined copy a little lower.
                for (int k = 0; k < Ring; k++) Copy(Direction(k) * outline + new Vector2(0, -dropOffset), drop);
                Copy(new Vector2(0, -dropOffset), drop);
            }
            for (int k = 0; k < Ring; k++) Copy(Direction(k) * outline, edge);

            // The face, its gradient across the line: from size · 0.42 above the middle to as far below it.
            Rect rect = graphic.rectTransform.rect;
            float mid = rect.center.y, top = mid + size * 0.42f, bottom = mid - size * 0.42f;
            cut.Clear();
            int n = face.Cuts(top, bottom, cuts);
            BandSplitter.Split(glyphs, cuts, n, cut, new UiVertexOps());
            UiGradient.Tint(cut, face, top, bottom);
            output.AddRange(cut);
            vh.Clear();
            vh.AddUIVertexTriangleStream(output);
        }

        void Copy(Vector2 offset, Color32 color)
        {
            for (int i = 0; i < glyphs.Count; i++)
            {
                UIVertex v = glyphs[i];
                v.position += (Vector3)offset;
                byte a = (byte)(v.color.a * color.a / 255);
                v.color = new Color32(color.r, color.g, color.b, a);
                output.Add(v);
            }
        }

        static Vector2 Direction(int k)
        {
            float angle = k * 2 * Mathf.PI / Ring;
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        }

        static bool Same(Color32 a, Color32 b) => a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a;

        static Color32 ToColor32(PaletteColor c) => new Color32(c.R, c.G, c.B, 255);
    }
}
