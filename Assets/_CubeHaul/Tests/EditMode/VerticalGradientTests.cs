using System;
using System.Collections.Generic;
using System.Linq;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Hud;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// The tray's and the slots' gradients (docs/TRAY_UI.md, cube-hunt view/draw.ts pod, dock, well, countLabel): the
    /// gradient's colors between its stops, and the cutting of a graphic's triangles at the stops, which must cover
    /// every triangle exactly once and leave no piece across a stop.
    /// </summary>
    public class VerticalGradientTests
    {
        struct V
        {
            public double X, Y, U;
        }

        struct Ops : IBandVertex<V>
        {
            public double Y(in V v) => v.Y;
            public V Lerp(in V a, in V b, double f) => new V { X = a.X + (b.X - a.X) * f, Y = a.Y + (b.Y - a.Y) * f, U = a.U + (b.U - a.U) * f };
        }

        static double Area(List<V> tris)
        {
            double sum = 0;
            for (int i = 0; i < tris.Count; i += 3)
                sum += ((tris[i + 1].X - tris[i].X) * (tris[i + 2].Y - tris[i].Y) - (tris[i + 2].X - tris[i].X) * (tris[i + 1].Y - tris[i].Y)) / 2;
            return sum;
        }

        static List<V> Quad(double x, double y, double w, double h)
        {
            // Two triangles, as a uGUI quad: bottom left, top left, top right / top right, bottom right, bottom left.
            V a = new V { X = x, Y = y, U = 0 }, b = new V { X = x, Y = y + h, U = 1 }, c = new V { X = x + w, Y = y + h, U = 2 }, d = new V { X = x + w, Y = y, U = 3 };
            return new List<V> { a, b, c, c, d, a };
        }

        [Test]
        public void TheColorIsLinearBetweenStopsAndHoldsOutside()
        {
            var g = new VerticalGradient();
            g.Add(0.2, 1, 0, 0, 1).Add(0.6, 0, 0, 1, 0.5);
            Assert.That(g.Evaluate(0), Is.EqualTo(new Rgba(1, 0, 0, 1)));
            Assert.That(g.Evaluate(0.2), Is.EqualTo(new Rgba(1, 0, 0, 1)));
            Rgba mid = g.Evaluate(0.4);
            Assert.That(mid.R, Is.EqualTo(0.5).Within(1e-12));
            Assert.That(mid.B, Is.EqualTo(0.5).Within(1e-12));
            Assert.That(mid.A, Is.EqualTo(0.75).Within(1e-12));
            Assert.That(g.Evaluate(1), Is.EqualTo(new Rgba(0, 0, 1, 0.5)));
            Assert.That(new VerticalGradient().Evaluate(0.5), Is.EqualTo(new Rgba(1, 1, 1, 1)), "no stops: white");
        }

        [Test]
        public void SettingTheSameStopsKeepsTheVersion()
        {
            var g = new VerticalGradient();
            var top = new Rgba(1, 1, 1, 0.4);
            var bottom = new Rgba(1, 1, 1, 0);
            g.Set(0, top, 1, bottom);
            int v = g.Version;
            g.Set(0, top, 1, bottom);
            Assert.That(g.Version, Is.EqualTo(v));
            g.Set(0, top, 0.9, bottom);
            Assert.That(g.Version, Is.GreaterThan(v));
        }

        [Test]
        public void CutsAreTheInnerStopsTopFirst()
        {
            var g = new VerticalGradient();
            var c = new Rgba(1, 1, 1, 1);
            g.Set(0, c, 0.6, c, 1, c);
            var cuts = new double[4];
            Assert.That(g.Cuts(10, -10, cuts), Is.EqualTo(1));
            Assert.That(cuts[0], Is.EqualTo(10 - 20 * 0.6).Within(1e-12));
        }

        [Test]
        public void SplittingCoversEachTriangleOnceAndNoPieceCrossesACut()
        {
            List<V> quad = Quad(2, -3, 10, 7);
            var cuts = new[] { 0.5, -1.25, 3.0, 9.0 }; // one above the quad
            var output = new List<V>();
            BandSplitter.Split(quad, cuts, cuts.Length, output, new Ops());
            Assert.That(output.Count % 3, Is.EqualTo(0));
            Assert.That(Area(output), Is.EqualTo(Area(quad)).Within(1e-9), "same area, same winding");
            for (int i = 0; i < output.Count; i += 3)
            {
                double lo = Math.Min(output[i].Y, Math.Min(output[i + 1].Y, output[i + 2].Y));
                double hi = Math.Max(output[i].Y, Math.Max(output[i + 1].Y, output[i + 2].Y));
                foreach (double cut in cuts) Assert.That(cut <= lo + 1e-12 || cut >= hi - 1e-12, Is.True, $"piece {i / 3} [{lo}, {hi}] crosses {cut}");
                Assert.That(Area(output.GetRange(i, 3)) * Math.Sign(Area(quad)), Is.GreaterThan(-1e-12), "no piece turned over");
            }
            // Blended attributes stay on the edges they were cut from: U is linear in x and y over each triangle.
            foreach (V v in output) Assert.That(v.X, Is.InRange(2 - 1e-9, 12 + 1e-9));
            Assert.That(output.Select(v => v.Y).Distinct().Count(), Is.GreaterThanOrEqualTo(5), "cut at the three inner heights");
        }

        [Test]
        public void ATriangleClearOfEveryCutIsKeptAsItIs()
        {
            List<V> quad = Quad(0, 0, 4, 4);
            var output = new List<V>();
            BandSplitter.Split(quad, new[] { -1.0, 4.0, 9.0 }, 3, output, new Ops());
            Assert.That(output.Count, Is.EqualTo(6));
            for (int i = 0; i < 6; i++) Assert.That(output[i].U, Is.EqualTo(quad[i].U));
        }

        [Test]
        public void TheCrateFaceFollowsDrawTsPod()
        {
            // pod: shade(color, 0.22) at the top, the color at 0.6, shade(color, -0.05) at the bottom.
            PaletteColor red = PaletteColor.Parse("#e84a5f");
            var g = new VerticalGradient();
            g.Set(0, Rgba.Of(red.Shade(0.22)), 0.6, Rgba.Of(red), 1, Rgba.Of(red.Shade(-0.05)));
            Assert.That(g.Evaluate(0), Is.EqualTo(Rgba.Of(red.Shade(0.22))));
            Assert.That(g.Evaluate(0.6), Is.EqualTo(Rgba.Of(red)));
            Assert.That(g.Evaluate(1), Is.EqualTo(Rgba.Of(red.Shade(-0.05))));
            Assert.That(g.Evaluate(0.3).R, Is.GreaterThan(Rgba.Of(red).R), "lighter towards the top");
        }
    }
}
