using System;
using System.Collections.Generic;

namespace CubeHaul.Gameplay.Hud
{
    /// <summary>
    /// A vertical color gradient like a canvas <c>createLinearGradient(0, top, 0, bottom)</c> (view/draw.ts): up to
    /// <see cref="MaxStops"/> stops, each at a share <c>t</c> of the height from the top (0) to the bottom (1), colors
    /// as RGBA 0..1. Between stops the color is linear; before the first and after the last it holds. Engine-free; the
    /// UI applies it to a graphic's vertices after cutting them at the stops (<see cref="BandSplitter"/>), so the
    /// gradient is exact however few vertices the graphic has.
    /// </summary>
    public sealed class VerticalGradient
    {
        public const int MaxStops = 4;

        readonly double[] t = new double[MaxStops];
        readonly double[] r = new double[MaxStops], g = new double[MaxStops], b = new double[MaxStops], a = new double[MaxStops];

        public int Count { get; private set; }

        /// <summary>Bumped on every change, so a view redraws only when the gradient changed.</summary>
        public int Version { get; private set; }

        public double StopAt(int k) => t[k];

        public void Clear()
        {
            if (Count == 0) return;
            Count = 0;
            Version++;
        }

        /// <summary>Adds a stop below the previous ones (t is clamped to 0..1 and never above the previous stop).</summary>
        public VerticalGradient Add(double at, double red, double green, double blue, double alpha)
        {
            if (Count == MaxStops) throw new InvalidOperationException($"at most {MaxStops} stops");
            at = Math.Max(0, Math.Min(1, at));
            if (Count > 0) at = Math.Max(at, t[Count - 1]);
            t[Count] = at;
            r[Count] = red;
            g[Count] = green;
            b[Count] = blue;
            a[Count] = alpha;
            Count++;
            Version++;
            return this;
        }

        /// <summary>Sets the stops at once; bumps <see cref="Version"/> only when something changed.</summary>
        public void Set(double t0, Rgba c0, double t1, Rgba c1) => Set(2, t0, c0, t1, c1, 0, default, 0, default);

        public void Set(double t0, Rgba c0, double t1, Rgba c1, double t2, Rgba c2) => Set(3, t0, c0, t1, c1, t2, c2, 0, default);

        void Set(int n, double t0, Rgba c0, double t1, Rgba c1, double t2, Rgba c2, double t3, Rgba c3)
        {
            if (Count == n && Same(0, t0, c0) && Same(1, t1, c1) && (n < 3 || Same(2, t2, c2)) && (n < 4 || Same(3, t3, c3))) return;
            Count = 0;
            Add(t0, c0.R, c0.G, c0.B, c0.A);
            Add(t1, c1.R, c1.G, c1.B, c1.A);
            if (n >= 3) Add(t2, c2.R, c2.G, c2.B, c2.A);
            if (n >= 4) Add(t3, c3.R, c3.G, c3.B, c3.A);
        }

        bool Same(int k, double at, Rgba c) => t[k] == Math.Max(0, Math.Min(1, at)) && r[k] == c.R && g[k] == c.G && b[k] == c.B && a[k] == c.A;

        /// <summary>The color at <paramref name="at"/> (0 top .. 1 bottom). No stops: opaque white.</summary>
        public Rgba Evaluate(double at)
        {
            if (Count == 0) return new Rgba(1, 1, 1, 1);
            if (at <= t[0]) return Stop(0);
            for (int k = 1; k < Count; k++)
            {
                if (at > t[k]) continue;
                double span = t[k] - t[k - 1];
                double f = span <= 0 ? 1 : (at - t[k - 1]) / span;
                return new Rgba(r[k - 1] + (r[k] - r[k - 1]) * f, g[k - 1] + (g[k] - g[k - 1]) * f, b[k - 1] + (b[k] - b[k - 1]) * f, a[k - 1] + (a[k] - a[k - 1]) * f);
            }
            return Stop(Count - 1);
        }

        Rgba Stop(int k) => new Rgba(r[k], g[k], b[k], a[k]);

        /// <summary>
        /// The heights (y up, local units) where the color bends, for a box from <paramref name="top"/> down to
        /// <paramref name="bottom"/>: the stops strictly inside it, top first. Written into <paramref name="cuts"/>;
        /// returns how many.
        /// </summary>
        public int Cuts(double top, double bottom, double[] cuts)
        {
            int n = 0;
            for (int k = 0; k < Count; k++)
            {
                if (t[k] <= 0 || t[k] >= 1) continue;
                double y = top - (top - bottom) * t[k];
                if (n > 0 && y >= cuts[n - 1]) continue; // two stops at one height: one cut
                cuts[n++] = y;
            }
            return n;
        }
    }

    /// <summary>A color, channels 0..1.</summary>
    public readonly struct Rgba : IEquatable<Rgba>
    {
        public Rgba(double r, double g, double b, double a)
        {
            R = r;
            G = g;
            B = b;
            A = a;
        }

        public double R { get; }
        public double G { get; }
        public double B { get; }
        public double A { get; }

        public static Rgba Of(Grid.PaletteColor c, double alpha = 1) => new Rgba(c.R / 255.0, c.G / 255.0, c.B / 255.0, alpha);

        public bool Equals(Rgba o) => R == o.R && G == o.G && B == o.B && A == o.A;
        public override bool Equals(object obj) => obj is Rgba o && Equals(o);
        public override int GetHashCode() => (R, G, B, A).GetHashCode();
        public override string ToString() => $"rgba({R:0.###}, {G:0.###}, {B:0.###}, {A:0.###})";
    }

    /// <summary>How <see cref="BandSplitter"/> reads and blends a vertex type (a struct, so no allocation).</summary>
    public interface IBandVertex<T>
    {
        double Y(in T v);
        /// <summary>The vertex <paramref name="f"/> of the way from <paramref name="a"/> to <paramref name="b"/>: every attribute blended.</summary>
        T Lerp(in T a, in T b, double f);
    }

    /// <summary>
    /// Cuts a triangle list along horizontal lines, so a per-vertex color can follow a gradient exactly: every piece lies
    /// between two neighbouring lines, and the pieces cover each triangle exactly once (same area, same winding).
    /// Attributes of new vertices are blended along the cut edges. Allocation-free once its buffers have grown.
    /// </summary>
    public static class BandSplitter
    {
        /// <summary>
        /// Appends the pieces of <paramref name="triangles"/> (three vertices each) cut at <paramref name="cuts"/>
        /// (<paramref name="cutCount"/> heights, any order) to <paramref name="output"/>.
        /// </summary>
        public static void Split<T, TOps>(List<T> triangles, double[] cuts, int cutCount, List<T> output, TOps ops) where TOps : struct, IBandVertex<T>
        {
            if (cutCount > 1) Array.Sort(cuts, 0, cutCount);
            var poly = Buffers<T>.Poly;
            var next = Buffers<T>.Next;
            for (int i = 0; i + 2 < triangles.Count; i += 3)
            {
                T v0 = triangles[i], v1 = triangles[i + 1], v2 = triangles[i + 2];
                double lo = Math.Min(ops.Y(v0), Math.Min(ops.Y(v1), ops.Y(v2)));
                double hi = Math.Max(ops.Y(v0), Math.Max(ops.Y(v1), ops.Y(v2)));
                int first = 0;
                while (first < cutCount && cuts[first] <= lo) first++;
                if (first == cutCount || cuts[first] >= hi)
                {
                    output.Add(v0);
                    output.Add(v1);
                    output.Add(v2);
                    continue;
                }
                // Bands from below the first cut inside the triangle to above the last one.
                double bottom = double.NegativeInfinity;
                for (int k = first; k <= cutCount; k++)
                {
                    double top = k < cutCount ? cuts[k] : double.PositiveInfinity;
                    if (bottom >= hi) break;
                    if (top > lo)
                    {
                        poly[0] = v0;
                        poly[1] = v1;
                        poly[2] = v2;
                        int n = Clip(poly, 3, next, bottom, true, ops);
                        n = Clip(next, n, poly, top, false, ops);
                        for (int j = 1; j + 1 < n; j++)
                        {
                            output.Add(poly[0]);
                            output.Add(poly[j]);
                            output.Add(poly[j + 1]);
                        }
                    }
                    bottom = top;
                }
            }
        }

        /// <summary>Keeps the part of a convex polygon above (<paramref name="above"/>) or below a line (Sutherland–Hodgman).</summary>
        static int Clip<T, TOps>(T[] input, int n, T[] output, double line, bool above, TOps ops) where TOps : struct, IBandVertex<T>
        {
            if (double.IsInfinity(line))
            {
                Array.Copy(input, output, n);
                return n;
            }
            int m = 0;
            for (int k = 0; k < n; k++)
            {
                T a = input[k], b = input[(k + 1) % n];
                double ya = ops.Y(a), yb = ops.Y(b);
                bool inA = above ? ya >= line : ya <= line, inB = above ? yb >= line : yb <= line;
                if (inA) output[m++] = a;
                if (inA != inB) output[m++] = ops.Lerp(a, b, (line - ya) / (yb - ya));
            }
            return m;
        }

        static class Buffers<T>
        {
            // A triangle clipped by two lines has at most five corners.
            public static readonly T[] Poly = new T[8], Next = new T[8];
        }
    }
}
