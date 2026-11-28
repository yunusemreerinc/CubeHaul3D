using System;
using System.Collections.Generic;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay;
using CubeHaul.Gameplay.Layout;
using CubeHaul.Gameplay.Roads;
using CubeHaul.Gameplay.Visual;
using CubeHaul.Levels;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 18 (docs/VISUALS.md), the engine-free parts of the 3D look: the road scenery lies under every truck route
    /// and never on the field, the walls stand on exactly the closed sides; the bevelled cube is a closed, outward-facing
    /// unit cube; and each quality level keeps the effects that make the game readable.
    /// </summary>
    public class VisualTests
    {
        static LevelRepository repo;
        static LevelRepository Repo => repo ?? (repo = LevelRepository.LoadDirectory(ProjectPaths.Of("Assets/_CubeHaul/Levels/Content")).ThrowIfErrors());

        static IEnumerable<string> LevelIds() => Repo.LevelIds;

        static bool Inside(RectD r, double x, double y, double tol = 1e-6) =>
            x >= r.XMin - tol && x <= r.XMax + tol && y >= r.YMin - tol && y <= r.YMax + tol;

        [TestCaseSource(nameof(LevelIds))]
        public void TheRoadLiesUnderEveryTruckRouteAndNeverOnTheField(string id)
        {
            LevelDefinition level = Repo.Get(id);
            PictureDefinition p = level.Picture;
            List<RoadPiece> pieces = RoadGeometry.Build(p.Width, p.Height, level.Edges);
            RectD field = DesignLayout.Field(p.Width, p.Height);
            RectD[] asphalt = pieces.Where(x => x.Kind == RoadPieceKind.Asphalt).Select(x => x.Rect).ToArray();
            double tunnelTop = SimConstants.TunnelY - SimConstants.TunnelHeight / 2;

            // Every point a truck drives through outside the field and above the tunnel is on asphalt, or crossing the
            // narrow margin between the road and the field to reach a cube on an open side (cube-hunt draws no road
            // there either); and no truck ever drives through a wall.
            double margin = RoadLayout.RoadGap - RoadLayout.RoadWidth / 2;
            RectD approach = RectD.FromMinMax(field.XMin - margin, field.YMin - margin, field.XMax + margin, field.YMax + margin);
            RectD[] walls = pieces.Where(x => x.Kind == RoadPieceKind.Wall).Select(x => x.Rect).ToArray();
            Board board = level.CreateBoard();
            var roads = RoadPathPlanner.ForBoard(board);
            int checkedPoints = 0;
            for (int round = 0; round < 40; round++)
            {
                for (int c = 0; c < board.ColorCount; c++)
                {
                    int cell = board.PickTarget(c);
                    if (cell < 0) continue;
                    TruckRoute route = roads.PlanTruck(cell);
                    var points = route.Out.ToList();
                    for (int k = 1; k < points.Count; k++)
                        for (int s = 0; s <= 8; s++)
                        {
                            double x = points[k - 1].X + (points[k].X - points[k - 1].X) * s / 8;
                            double y = points[k - 1].Y + (points[k].Y - points[k - 1].Y) * s / 8;
                            Assert.That(walls.Any(r => Inside(r, x, y, -1e-6)), Is.False, $"{id}: ({x}, {y}) on cell {cell}'s route goes through a wall");
                            if (Inside(field, x, y) || y > tunnelTop) continue;
                            Assert.That(asphalt.Any(r => Inside(r, x, y)) || Inside(approach, x, y), Is.True, $"{id}: ({x}, {y}) on cell {cell}'s route is off the road");
                            checkedPoints++;
                        }
                    board.Eat(cell);
                }
            }
            Assert.That(checkedPoints, Is.GreaterThan(100));

            foreach (RoadPiece piece in pieces)
            {
                Assert.That(piece.Rect.Width > 0 && piece.Rect.Height > 0, Is.True, $"{id}: {piece.Kind} {piece.Rect} is empty");
                Assert.That(piece.Rect.Overlaps(field, 1e-6), Is.False, $"{id}: {piece.Kind} {piece.Rect} covers the cubes ({field})");
            }
            // Lines and dashes lie on the asphalt.
            foreach (RoadPiece line in pieces.Where(x => x.Kind == RoadPieceKind.CenterDash || x.Kind == RoadPieceKind.LaneDash))
                foreach (var (x, y) in new[] { (line.Rect.XMin, line.Rect.YMin), (line.Rect.XMax, line.Rect.YMin), (line.Rect.XMin, line.Rect.YMax), (line.Rect.XMax, line.Rect.YMax) })
                    Assert.That(asphalt.Any(r => Inside(r, x, y)), Is.True, $"{id}: {line.Kind} {line.Rect} off the asphalt"); // near a corner, across two strips
            // Walls stand between the road and the field: never on the asphalt.
            foreach (RoadPiece wall in pieces.Where(x => x.Kind == RoadPieceKind.Wall))
                Assert.That(asphalt.Any(r => r.Overlaps(wall.Rect, 1e-6)), Is.False, $"{id}: wall {wall.Rect} on the road");
        }

        [TestCase(OpenEdges.All, 0)]
        [TestCase(OpenEdges.Sides, 1)]
        [TestCase(OpenEdges.Bottom, 3)]
        public void WallsStandOnExactlyTheClosedSides(OpenEdges edges, int walls)
        {
            List<RoadPiece> pieces = RoadGeometry.Build(20, 20, edges);
            RectD field = DesignLayout.Field(20, 20);
            RectD[] w = pieces.Where(x => x.Kind == RoadPieceKind.Wall).Select(x => x.Rect).ToArray();
            Assert.That(w.Length, Is.EqualTo(walls));
            if (walls >= 1) Assert.That(w.Any(r => r.YMax <= field.YMin && r.Width > field.Width), Is.True, "the top wall");
            if (walls == 3)
            {
                Assert.That(w.Any(r => r.XMax <= field.XMin && r.YMax >= field.YMax - 1e-9), Is.True, "the left wall, down to the open bottom");
                Assert.That(w.Any(r => r.XMin >= field.XMax && r.YMax >= field.YMax - 1e-9), Is.True, "the right wall");
            }
            Assert.That(w.All(r => r.YMax <= field.YMax + 1e-9), Is.True, "never across the open bottom");
        }

        [TestCase(0, 0, 300, 9.5)]
        [TestCase(0, 0, 9.5, 250)]
        [TestCase(10, 20, 17, 9.5)]
        public void BricksLieInTwoStaggeredCoursesInsideTheirWall(double x, double y, double w, double h)
        {
            var wall = new RectD(x, y, w, h);
            List<RectD> bricks = RoadGeometry.Bricks(wall);
            double len = Math.Max(w, h), thick = Math.Min(w, h);
            Assert.That(bricks, Is.Not.Empty);
            foreach (RectD b in bricks) Assert.That(wall.Contains(b, 1e-9), Is.True, $"{b} outside {wall}");
            for (int i = 0; i < bricks.Count; i++)
                for (int j = i + 1; j < bricks.Count; j++)
                    Assert.That(bricks[i].Overlaps(bricks[j], 1e-9), Is.False, $"{bricks[i]} and {bricks[j]} overlap");
            double covered = bricks.Sum(b => b.Width * b.Height);
            // draw.ts: each brick 10 × 3.75 in an 11 × 4.75 cell, about 72%; cut end bricks a little less.
            Assert.That(covered / (w * h), Is.GreaterThan(0.65).And.LessThan(0.8), "mostly brick, with mortar showing between");
            // Two courses, each a brick ahead of the other by half a brick (draw.ts: the second starts at -brick/2).
            bool along = w >= h;
            var starts = bricks.Select(b => along ? b.XMin : b.YMin).Distinct().OrderBy(v => v).ToArray();
            var courses = bricks.Select(b => along ? b.YMin : b.XMin).Distinct().Count();
            Assert.That(courses, Is.EqualTo(2));
            if (len > 2 * RoadGeometry.BrickLength)
                Assert.That(starts.Any(s => Math.Abs(s - ((along ? x : y) + RoadGeometry.BrickLength / 2 + RoadGeometry.Mortar / 2)) < 1e-9), Is.True, "the second course is staggered");
            Assert.That(bricks.All(b => Math.Min(b.Width, b.Height) <= thick / 2), Is.True);
        }

        [Test]
        public void TheCenterLineIsDashedAllRound()
        {
            List<RoadPiece> pieces = RoadGeometry.Build(29, 29, OpenEdges.Bottom);
            RectD[] dashes = pieces.Where(x => x.Kind == RoadPieceKind.CenterDash).Select(x => x.Rect).ToArray();
            var (_, _, _, ring) = RoadLayout.Geometry(29, 29);
            double perimeter = 2 * (ring.X1 - ring.X0 + ring.Y1 - ring.Y0);
            Assert.That(dashes.Length, Is.EqualTo((int)(perimeter / (RoadGeometry.CenterDash + RoadGeometry.CenterGap))).Within(4));
            Assert.That(dashes.All(d => Math.Max(d.Width, d.Height) <= RoadGeometry.CenterDash + 1e-9), Is.True);
            Assert.That(pieces.Count(x => x.Kind == RoadPieceKind.LaneDash), Is.GreaterThan(0), "lane lines on the driveway");
        }

        [Test]
        public void TheBevelledCubeIsAClosedOutwardFacingUnitCube()
        {
            BevelCube cube = BevelCube.Create(0.1f);
            Assert.That((cube.VertexCount, cube.TriangleCount), Is.EqualTo((96, 44)));
            float[] p = cube.Positions, n = cube.Normals;
            for (int k = 0; k < p.Length; k++) Assert.That(Math.Abs(p[k]), Is.LessThanOrEqualTo(0.5f + 1e-6f));
            Assert.That(p.Max(), Is.EqualTo(0.5f).Within(1e-6));
            for (int v = 0; v < cube.VertexCount; v++)
                Assert.That(Math.Sqrt(n[3 * v] * n[3 * v] + n[3 * v + 1] * n[3 * v + 1] + n[3 * v + 2] * n[3 * v + 2]), Is.EqualTo(1).Within(1e-5));

            // Every edge (by position) is shared by exactly two triangles, in opposite directions: closed and consistent.
            var edges = new Dictionary<(string, string), int>();
            string Key(int v) => $"{Math.Round(p[3 * v], 4)},{Math.Round(p[3 * v + 1], 4)},{Math.Round(p[3 * v + 2], 4)}";
            double area = 0;
            for (int t = 0; t < cube.TriangleCount; t++)
            {
                int a = cube.Triangles[3 * t], b = cube.Triangles[3 * t + 1], c = cube.Triangles[3 * t + 2];
                foreach (var (u, w) in new[] { (a, b), (b, c), (c, a) })
                {
                    var key = (Key(u), Key(w));
                    edges[key] = edges.TryGetValue(key, out int count) ? count + 1 : 1;
                }
                // Faces outward: the triangle's cross product points along its normal and away from the middle.
                double[] e1 = { p[3 * b] - p[3 * a], p[3 * b + 1] - p[3 * a + 1], p[3 * b + 2] - p[3 * a + 2] };
                double[] e2 = { p[3 * c] - p[3 * a], p[3 * c + 1] - p[3 * a + 1], p[3 * c + 2] - p[3 * a + 2] };
                double[] cr = { e1[1] * e2[2] - e1[2] * e2[1], e1[2] * e2[0] - e1[0] * e2[2], e1[0] * e2[1] - e1[1] * e2[0] };
                double along = cr[0] * n[3 * a] + cr[1] * n[3 * a + 1] + cr[2] * n[3 * a + 2];
                Assert.That(along, Is.GreaterThan(0), $"triangle {t} is wound against its normal");
                double centroidDotNormal = (p[3 * a] + p[3 * b] + p[3 * c]) * n[3 * a] + (p[3 * a + 1] + p[3 * b + 1] + p[3 * c + 1]) * n[3 * a + 1] + (p[3 * a + 2] + p[3 * b + 2] + p[3 * c + 2]) * n[3 * a + 2];
                Assert.That(centroidDotNormal, Is.GreaterThan(0), $"triangle {t} faces inward");
                area += Math.Sqrt(cr[0] * cr[0] + cr[1] * cr[1] + cr[2] * cr[2]) / 2;
            }
            foreach (var kv in edges)
                Assert.That(edges.TryGetValue((kv.Key.Item2, kv.Key.Item1), out int back) && back == 1 && kv.Value == 1, Is.True, $"edge {kv.Key} is not shared once each way");
            // Faces 6 · 0.8², edge strips 12 · 0.8 · 0.1√2, corners 8 · (√3/4)(0.1√2)²: 5.267.
            Assert.That(area, Is.EqualTo(6 * 0.64 + 12 * 0.8 * 0.1 * Math.Sqrt(2) + 8 * Math.Sqrt(3) / 4 * 0.02).Within(1e-4));
            Assert.Throws<ArgumentOutOfRangeException>(() => BevelCube.Create(0.5f));
        }

        [Test]
        public void EachQualityLevelKeepsTheEffectsThatMakeTheGameReadable()
        {
            VisualProfile low = VisualProfile.Low, medium = VisualProfile.Medium, high = VisualProfile.High;
            Assert.That((low.RealtimeShadows, low.BlobShadows), Is.EqualTo((false, true)), "Low: no shadow maps, soft patches under the trucks instead");
            Assert.That((medium.RealtimeShadows, medium.SoftShadows, medium.BlobShadows), Is.EqualTo((true, false, false)));
            Assert.That((high.RealtimeShadows, high.SoftShadows, high.BlobShadows), Is.EqualTo((true, true, false)));
            foreach (VisualProfile p in new[] { low, medium, high })
            {
                Assert.That(p.Particles(3), Is.GreaterThanOrEqualTo(1), $"{p.Tier}: the dust is kept");
                Assert.That(p.Particles(1), Is.EqualTo(1), $"{p.Tier}: every effect emits at least one");
                Assert.That(p.Confetti, Is.GreaterThan(0), $"{p.Tier}: the win confetti is kept");
            }
            Assert.That(low.Particles(40), Is.LessThan(medium.Particles(40)).And.LessThan(high.Particles(40)));
            Assert.That(low.Confetti, Is.LessThan(medium.Confetti));
            Assert.That(medium.Confetti, Is.LessThan(high.Confetti));
            Assert.That((VisualProfile.ForLevel("Low").Tier, VisualProfile.ForLevel("high").Tier, VisualProfile.ForLevel("Medium").Tier, VisualProfile.ForLevel("Ultra").Tier),
                Is.EqualTo((QualityTier.Low, QualityTier.High, QualityTier.Medium, QualityTier.Medium)));
        }
    }
}
