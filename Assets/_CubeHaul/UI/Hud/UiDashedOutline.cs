using UnityEngine;
using UnityEngine.UI;

namespace CubeHaul.UI.Hud
{
    /// <summary>
    /// A dashed rounded-rectangle outline filling its rect (draw.ts well: <c>setLineDash([4, 4])</c>, a one-unit line):
    /// dashes of <see cref="Dash"/> canvas units with <see cref="Gap"/> between them, <see cref="Thickness"/> wide,
    /// running clockwise from the top left corner's end like a canvas roundRect path, bent round the corners.
    /// An Image without a sprite underneath (white texture, the same mesh path as the bays' other parts); only its
    /// mesh is its own.
    /// </summary>
    public sealed class UiDashedOutline : Image
    {
        float radius = 10, dash = 4, gap = 4, thickness = 1;

        public float Radius => radius;
        public float Dash => dash;
        public float Gap => gap;
        public float Thickness => thickness;

        /// <summary>Sets the outline's look in canvas units; redraws only on a change.</summary>
        public void Configure(float cornerRadius, float dashLength, float gapLength, float lineWidth)
        {
            if (cornerRadius == radius && dashLength == dash && gapLength == gap && lineWidth == thickness) return;
            radius = cornerRadius;
            dash = dashLength;
            gap = gapLength;
            thickness = lineWidth;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh) => Populate(vh);

        /// <summary>Builds the dashes into <paramref name="vh"/> (tests read the mesh through it).</summary>
        public void Populate(VertexHelper vh)
        {
            vh.Clear();
            Rect rect = GetPixelAdjustedRect();
            float r = Mathf.Clamp(radius, 0, Mathf.Min(rect.width, rect.height) / 2);
            float straightX = rect.width - 2 * r, straightY = rect.height - 2 * r, arc = Mathf.PI * r / 2;
            float perimeter = 2 * straightX + 2 * straightY + 4 * arc;
            if (perimeter <= 0 || dash <= 0) return;
            float step = dash + Mathf.Max(0, gap);
            Color32 c = color;
            for (float s = 0; s < perimeter; s += step)
            {
                float end = Mathf.Min(perimeter, s + dash);
                // A dash on a corner bends: drawn as a few short pieces.
                int pieces = Mathf.Max(1, Mathf.CeilToInt((end - s) / Mathf.Max(0.5f, r * 0.35f)));
                Vector2 a = PointAt(rect, r, straightX, straightY, arc, s);
                for (int k = 1; k <= pieces; k++)
                {
                    Vector2 b = PointAt(rect, r, straightX, straightY, arc, Mathf.Lerp(s, end, k / (float)pieces));
                    Segment(vh, a, b, thickness, c);
                    a = b;
                }
            }
        }

        static void Segment(VertexHelper vh, Vector2 a, Vector2 b, float width, Color32 c)
        {
            Vector2 d = b - a;
            if (d.sqrMagnitude < 1e-8f) return;
            Vector2 n = new Vector2(-d.y, d.x).normalized * (width / 2);
            int i = vh.currentVertCount;
            vh.AddVert(a - n, c, Vector4.zero);
            vh.AddVert(a + n, c, Vector4.zero);
            vh.AddVert(b + n, c, Vector4.zero);
            vh.AddVert(b - n, c, Vector4.zero);
            vh.AddTriangle(i, i + 1, i + 2);
            vh.AddTriangle(i + 2, i + 3, i);
        }

        /// <summary>The point <paramref name="s"/> along the outline, clockwise from the top edge's left end.</summary>
        static Vector2 PointAt(Rect rect, float r, float sx, float sy, float arc, float s)
        {
            float left = rect.xMin, right = rect.xMax, top = rect.yMax, bottom = rect.yMin;
            if (s <= sx) return new Vector2(left + r + s, top);
            s -= sx;
            if (s <= arc) return Corner(right - r, top - r, r, 90 - s / arc * 90);
            s -= arc;
            if (s <= sy) return new Vector2(right, top - r - s);
            s -= sy;
            if (s <= arc) return Corner(right - r, bottom + r, r, 0 - s / arc * 90);
            s -= arc;
            if (s <= sx) return new Vector2(right - r - s, bottom);
            s -= sx;
            if (s <= arc) return Corner(left + r, bottom + r, r, -90 - s / arc * 90);
            s -= arc;
            if (s <= sy) return new Vector2(left, bottom + r + s);
            s -= sy;
            return Corner(left + r, top - r, r, 180 - Mathf.Min(1, s / Mathf.Max(1e-5f, arc)) * 90);
        }

        static Vector2 Corner(float cx, float cy, float r, float degrees)
        {
            float a = degrees * Mathf.Deg2Rad;
            return new Vector2(cx + r * Mathf.Cos(a), cy + r * Mathf.Sin(a));
        }
    }
}
