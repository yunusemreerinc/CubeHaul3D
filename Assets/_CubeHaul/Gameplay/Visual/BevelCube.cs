using System;
using System.Collections.Generic;

namespace CubeHaul.Gameplay.Visual
{
    /// <summary>
    /// A unit cube (side 1, centered on the origin) with chamfered edges and corners, flat shaded (Task 18,
    /// docs/VISUALS.md): six faces inset by the bevel, twelve slanted edge strips between them, eight corner
    /// triangles. The slanted strips catch the light differently from the faces, so every cube's outline reads on its
    /// own, even next to a cube of the same color and without shadows (cube-hunt's cube sprite has the same bevel).
    /// Engine-free arrays: 3 floats per vertex position and normal, 3 indices per triangle, Unity's winding
    /// (cross(b − a, c − a) points out). 96 vertices, 44 triangles.
    /// </summary>
    public sealed class BevelCube
    {
        public float[] Positions { get; }
        public float[] Normals { get; }
        public int[] Triangles { get; }
        public float Bevel { get; }

        public int VertexCount => Positions.Length / 3;
        public int TriangleCount => Triangles.Length / 3;

        BevelCube(float[] p, float[] n, int[] t, float bevel)
        {
            Positions = p;
            Normals = n;
            Triangles = t;
            Bevel = bevel;
        }

        /// <param name="bevel">How far each edge is cut back, as a share of the side (0 &lt; bevel &lt; 0.5).</param>
        public static BevelCube Create(float bevel = 0.1f)
        {
            if (!(bevel > 0 && bevel < 0.5f)) throw new ArgumentOutOfRangeException(nameof(bevel));
            var pos = new List<float>(96 * 3);
            var nor = new List<float>(96 * 3);
            var tri = new List<int>(44 * 3);
            float h = 0.5f, i = 0.5f - bevel;

            // Faces: for each axis and sign, the inset square at distance 0.5.
            for (int axis = 0; axis < 3; axis++)
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    var n = Axis(axis, sign);
                    int u = (axis + 1) % 3, v = (axis + 2) % 3;
                    var quad = new float[4][];
                    int k = 0;
                    foreach (var (su, sv) in new[] { (-1, -1), (1, -1), (1, 1), (-1, 1) })
                    {
                        var p = new float[3];
                        p[axis] = sign * h;
                        p[u] = su * i;
                        p[v] = sv * i;
                        quad[k++] = p;
                    }
                    Polygon(pos, nor, tri, quad, n);
                }

            // Edges: between the faces of two axes (signs sa, sb), along the third axis.
            for (int a = 0; a < 3; a++)
                for (int b = a + 1; b < 3; b++)
                {
                    int c = 3 - a - b;
                    for (int sa = -1; sa <= 1; sa += 2)
                        for (int sb = -1; sb <= 1; sb += 2)
                        {
                            var quad = new float[4][];
                            int k = 0;
                            // On face a: its inset edge next to face b; on face b: its inset edge next to face a.
                            foreach (var (onA, sc) in new[] { (true, -1), (true, 1), (false, 1), (false, -1) })
                            {
                                var p = new float[3];
                                p[a] = sa * (onA ? h : i);
                                p[b] = sb * (onA ? i : h);
                                p[c] = sc * i;
                                quad[k++] = p;
                            }
                            var n = Normalize(new[] { a == 0 ? sa : b == 0 ? sb : 0f, a == 1 ? sa : b == 1 ? sb : 0f, a == 2 ? sa : b == 2 ? sb : 0f });
                            Polygon(pos, nor, tri, quad, n);
                        }
                }

            // Corners: the three faces' inset corners.
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sy = -1; sy <= 1; sy += 2)
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        var t = new[]
                        {
                            new[] { sx * h, sy * i, sz * i },
                            new[] { sx * i, sy * h, sz * i },
                            new[] { sx * i, sy * i, sz * h },
                        };
                        Polygon(pos, nor, tri, t, Normalize(new float[] { sx, sy, sz }));
                    }
            return new BevelCube(pos.ToArray(), nor.ToArray(), tri.ToArray(), bevel);
        }

        static float[] Axis(int axis, int sign)
        {
            var n = new float[3];
            n[axis] = sign;
            return n;
        }

        static float[] Normalize(float[] v)
        {
            float l = (float)Math.Sqrt(v[0] * v[0] + v[1] * v[1] + v[2] * v[2]);
            return new[] { v[0] / l, v[1] / l, v[2] / l };
        }

        /// <summary>A flat convex polygon (corners in order round it), fanned into triangles facing along <paramref name="n"/>.</summary>
        static void Polygon(List<float> pos, List<float> nor, List<int> tri, float[][] corners, float[] n)
        {
            int start = pos.Count / 3;
            foreach (float[] p in corners)
            {
                pos.AddRange(p);
                nor.AddRange(n);
            }
            // Wind so cross(b − a, c − a) points along n (Unity's front faces); the corners go round one way or the other.
            float[] a = corners[0], b = corners[1], c = corners[2];
            float[] cr = Cross(Sub(b, a), Sub(c, a));
            bool forward = cr[0] * n[0] + cr[1] * n[1] + cr[2] * n[2] > 0;
            for (int k = 1; k + 1 < corners.Length; k++)
            {
                tri.Add(start);
                tri.Add(start + (forward ? k : k + 1));
                tri.Add(start + (forward ? k + 1 : k));
            }
        }

        static float[] Sub(float[] a, float[] b) => new[] { a[0] - b[0], a[1] - b[1], a[2] - b[2] };

        static float[] Cross(float[] a, float[] b) =>
            new[] { a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0] };
    }
}
