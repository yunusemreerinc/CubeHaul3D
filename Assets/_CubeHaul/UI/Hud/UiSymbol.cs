using CubeHaul.Gameplay.Visual;
using UnityEngine;
using UnityEngine.UI;

namespace CubeHaul.UI.Hud
{
    /// <summary>
    /// A color symbol (Task 23, <see cref="ColorSymbols"/>) as a UI graphic: the shape of palette color
    /// <see cref="ColorIndex"/>, filling the rect, in the graphic's color. Mesh only, no texture.
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class UiSymbol : MaskableGraphic
    {
        int colorIndex = -1;
        float[] triangles = new float[0];

        public int ColorIndex
        {
            get => colorIndex;
            set
            {
                if (colorIndex == value) return;
                colorIndex = value;
                triangles = value >= 0 ? ColorSymbols.Triangles(value) : new float[0];
                SetVerticesDirty();
            }
        }

        public SymbolShape Shape => ColorSymbols.ShapeOf(colorIndex);
        public int TriangleCount => triangles.Length / 6;

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = GetPixelAdjustedRect();
            Color32 c = color;
            for (int i = 0; i + 5 < triangles.Length; i += 6)
            {
                int n = vh.currentVertCount;
                for (int k = 0; k < 3; k++)
                {
                    float x = r.center.x + triangles[i + 2 * k] * r.width;
                    float y = r.center.y + triangles[i + 2 * k + 1] * r.height;
                    vh.AddVert(new Vector3(x, y), c, Vector2.zero);
                }
                vh.AddTriangle(n, n + 1, n + 2);
            }
        }
    }
}
