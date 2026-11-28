using System.Collections.Generic;
using CubeHaul.Gameplay.Hud;
using UnityEngine;
using UnityEngine.UI;

namespace CubeHaul.UI.Hud
{
    /// <summary>
    /// A vertical gradient over a uGUI graphic (docs/TRAY_UI.md): its vertices are cut at the gradient's stops
    /// (<see cref="BandSplitter"/>) and each vertex color is multiplied by the gradient's color at its height, from the
    /// top of the graphic's rect (0) to its bottom (1). Unlike a gradient texture this keeps the graphic's sprite, so a
    /// nine-sliced rounded box keeps its soft corners at any size. Set the graphic's color to white for the gradient's
    /// own colors.
    /// </summary>
    [RequireComponent(typeof(Graphic))]
    public sealed class UiGradient : BaseMeshEffect
    {
        readonly VerticalGradient gradient = new VerticalGradient();
        readonly List<UIVertex> stream = new List<UIVertex>(64), split = new List<UIVertex>(128);
        readonly double[] cuts = new double[VerticalGradient.MaxStops];
        int drawnVersion = -1;

        public VerticalGradient Gradient => gradient;

        /// <summary>Two stops; redraws only when they changed.</summary>
        public void Set(double t0, Rgba c0, double t1, Rgba c1)
        {
            gradient.Set(t0, c0, t1, c1);
            Refresh();
        }

        /// <summary>Three stops; redraws only when they changed.</summary>
        public void Set(double t0, Rgba c0, double t1, Rgba c1, double t2, Rgba c2)
        {
            gradient.Set(t0, c0, t1, c1, t2, c2);
            Refresh();
        }

        void Refresh()
        {
            if (gradient.Version == drawnVersion || graphic == null) return;
            graphic.SetVerticesDirty();
        }

        public override void ModifyMesh(VertexHelper vh)
        {
            drawnVersion = gradient.Version;
            if (!IsActive() || gradient.Count == 0) return;
            Rect rect = graphic.rectTransform.rect;
            stream.Clear();
            vh.GetUIVertexStream(stream);
            split.Clear();
            int n = gradient.Cuts(rect.yMax, rect.yMin, cuts);
            BandSplitter.Split(stream, cuts, n, split, new UiVertexOps());
            Tint(split, gradient, rect.yMax, rect.yMin);
            vh.Clear();
            vh.AddUIVertexTriangleStream(split);
        }

        /// <summary>Multiplies each vertex's color by the gradient's color at its height.</summary>
        internal static void Tint(List<UIVertex> vertices, VerticalGradient gradient, float top, float bottom)
        {
            float height = Mathf.Max(1e-5f, top - bottom);
            for (int i = 0; i < vertices.Count; i++)
            {
                UIVertex v = vertices[i];
                Rgba c = gradient.Evaluate((top - v.position.y) / height);
                Color32 o = v.color;
                v.color = new Color32((byte)Mathf.RoundToInt(o.r * (float)c.R), (byte)Mathf.RoundToInt(o.g * (float)c.G),
                    (byte)Mathf.RoundToInt(o.b * (float)c.B), (byte)Mathf.RoundToInt(o.a * (float)c.A));
                vertices[i] = v;
            }
        }
    }

    /// <summary>How <see cref="BandSplitter"/> reads and blends a uGUI vertex.</summary>
    internal struct UiVertexOps : IBandVertex<UIVertex>
    {
        public double Y(in UIVertex v) => v.position.y;

        public UIVertex Lerp(in UIVertex a, in UIVertex b, double f)
        {
            float t = (float)f;
            return new UIVertex
            {
                position = Vector3.LerpUnclamped(a.position, b.position, t),
                normal = Vector3.LerpUnclamped(a.normal, b.normal, t),
                tangent = Vector4.LerpUnclamped(a.tangent, b.tangent, t),
                color = Color32.LerpUnclamped(a.color, b.color, t),
                uv0 = Vector4.LerpUnclamped(a.uv0, b.uv0, t),
                uv1 = Vector4.LerpUnclamped(a.uv1, b.uv1, t),
                uv2 = Vector4.LerpUnclamped(a.uv2, b.uv2, t),
                uv3 = Vector4.LerpUnclamped(a.uv3, b.uv3, t),
            };
        }
    }
}
