using System;
using System.Collections.Generic;

namespace CubeHaul.Gameplay.Visual
{
    /// <summary>
    /// A unit cube (side 1, centered on the origin) with rounded edges and corners and smooth normals (Task 18,
    /// docs/VISUALS.md): cube-hunt's cubes are rounded, glossy blocks (view/draw.ts cubeSprite), and with smooth normals
    /// the light rolls over every edge, so each cube reads on its own next to a cube of the same color. Each face is a
    /// grid whose middle is flat and whose border band is bent round a radius: two segments per rounded edge. Engine-free
    /// arrays: 3 floats per vertex position and normal, 3 indices per triangle, Unity's winding (cross(b − a, c − a)
    /// points out). 216 vertices, 300 triangles.
    /// </summary>
    public sealed class RoundedCube
    {
        public float[] Positions { get; }
        public float[] Normals { get; }
        public int[] Triangles { get; }
        public float Radius { get; }

        public int VertexCount => Positions.Length / 3;
        public int TriangleCount => Triangles.Length / 3;

        RoundedCube(float[] p, float[] n, int[] t, float radius)
        {
            Positions = p;
            Normals = n;
            Triangles = t;
            Radius = radius;
        }

        /// <param name="radius">Edge radius as a share of the side (0 &lt; radius &lt; 0.5).</param>
        public static RoundedCube Create(float radius = 0.16f)
        {
            if (!(radius > 0 && radius < 0.5f)) throw new ArgumentOutOfRangeException(nameof(radius));
            float r = radius, flat = 0.5f - r;
            // Samples along each face axis: the edge, partway round, the start of the flat middle, and mirrored.
            float[] samples = { -0.5f, -0.5f + 0.38f * r, -flat, flat, 0.5f - 0.38f * r, 0.5f };
            int m = samples.Length;
            var pos = new List<float>(6 * m * m * 3);
            var nor = new List<float>(6 * m * m * 3);
            var tri = new List<int>(6 * (m - 1) * (m - 1) * 6);
            for (int axis = 0; axis < 3; axis++)
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    int u = (axis + 1) % 3, v = (axis + 2) % 3;
                    int start = pos.Count / 3;
                    for (int j = 0; j < m; j++)
                        for (int i = 0; i < m; i++)
                        {
                            var p = new float[3];
                            p[axis] = sign * 0.5f;
                            p[u] = samples[i];
                            p[v] = samples[j];
                            // Bend onto the rounded box: the nearest point of the inner box, pushed out by the radius.
                            var inner = new float[3];
                            var d = new float[3];
                            for (int k = 0; k < 3; k++)
                            {
                                inner[k] = Math.Max(-flat, Math.Min(flat, p[k]));
                                d[k] = p[k] - inner[k];
                            }
                            float len = (float)Math.Sqrt(d[0] * d[0] + d[1] * d[1] + d[2] * d[2]);
                            for (int k = 0; k < 3; k++)
                            {
                                float nk = d[k] / len;
                                pos.Add(inner[k] + nk * r);
                                nor.Add(nk);
                            }
                        }
                    for (int j = 0; j + 1 < m; j++)
                        for (int i = 0; i + 1 < m; i++)
                        {
                            int a = start + j * m + i, b = a + 1, c = a + m + 1, e = a + m;
                            Quad(pos, nor, tri, a, b, c, e);
                        }
                }
            return new RoundedCube(pos.ToArray(), nor.ToArray(), tri.ToArray(), radius);
        }

        /// <summary>Two triangles a-b-c, a-c-d, wound to face along the vertex normals.</summary>
        static void Quad(List<float> p, List<float> n, List<int> tri, int a, int b, int c, int d)
        {
            float[] A = Get(p, a), B = Get(p, b), C = Get(p, c);
            float[] cr = Cross(Sub(B, A), Sub(C, A));
            float[] na = Get(n, a), nc = Get(n, c);
            bool forward = cr[0] * (na[0] + nc[0]) + cr[1] * (na[1] + nc[1]) + cr[2] * (na[2] + nc[2]) > 0;
            if (forward)
            {
                tri.Add(a); tri.Add(b); tri.Add(c);
                tri.Add(a); tri.Add(c); tri.Add(d);
            }
            else
            {
                tri.Add(a); tri.Add(c); tri.Add(b);
                tri.Add(a); tri.Add(d); tri.Add(c);
            }
        }

        static float[] Get(List<float> list, int i) => new[] { list[3 * i], list[3 * i + 1], list[3 * i + 2] };

        static float[] Sub(float[] a, float[] b) => new[] { a[0] - b[0], a[1] - b[1], a[2] - b[2] };

        static float[] Cross(float[] a, float[] b) =>
            new[] { a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0] };
    }
}
