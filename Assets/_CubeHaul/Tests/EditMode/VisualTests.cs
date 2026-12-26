using System;
using System.Collections.Generic;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Layout;
using CubeHaul.Gameplay.Roads;
using CubeHaul.Gameplay.Visual;
using CubeHaul.Levels;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 18 (docs/VISUALS.md), the engine-free parts of the 3D look: the road scenery lies under every truck route
    /// and never on the field, the walls stand on exactly the closed sides; the rounded cube is a closed, outward-facing
    /// unit cube; and each quality level keeps the effects that make the game readable.
    /// </summary>
    public class VisualTests
    {
        static LevelRepository Repo => TestLevels.Content;

        static IEnumerable<TestCaseData> LevelIds() => TestLevels.Cases(Repo.LevelIds);

        static bool Inside(RectD r, double x, double y, double tol = 1e-6) =>
            x >= r.XMin - tol && x <= r.XMax + tol && y >= r.YMin - tol && y <= r.YMax + tol;

        [TestCaseSource(nameof(LevelIds))]
        public void TheRoadLiesUnderEveryTruckRouteAndNeverOnTheField(string id)
        {
            LevelDefinition level = Repo.Get(id);
            PictureDefinition p = level.Picture;
            Board board = level.CreateBoard();
            RoadOpening[] openings = Enumerable.Range(0, board.RoadOpeningCount).Select(board.RoadOpeningAt).ToArray();
            List<RoadPiece> pieces = RoadGeometry.Build(p.Width, p.Height, level.Edges, openings);
            RectD field = DesignLayout.Field(p.Width, p.Height);
            RoadPiece[] asphalt = pieces.Where(x => x.Kind == RoadPieceKind.Asphalt).ToArray();
            double tunnelTop = SimConstants.TunnelY - SimConstants.TunnelHeight / 2;

            // Every point a truck drives through outside the field and above the tunnel is on asphalt, or crossing the
            // narrow margin between the road and the field to reach a cube on an open side (cube-hunt draws no road
            // there either); and no truck ever drives through a wall.
            double margin = RoadLayout.RoadGap - RoadLayout.RoadWidth / 2;
            RectD approach = RectD.FromMinMax(field.XMin - margin, field.YMin - margin, field.XMax + margin, field.YMax + margin);
            var roads = RoadPathPlanner.ForBoard(board);
            int checkedPoints = 0;
            for (int round = 0; round < 40; round++)
            {
                for (int c = 0; c < board.ColorCount; c++)
                {
                    int cell = board.PickTarget(c);
                    if (cell < 0) continue;
                    // The walls as they stand: a way in that opened (Task 47) has sunk its own.
                    RectD[] walls = pieces.Where(x => x.Kind == RoadPieceKind.Wall && (x.Opening < 0 || !board.IsRoadOpen(x.Opening))).Select(x => x.Rect).ToArray();
                    TruckRoute route = roads.PlanTruck(cell);
                    var points = route.Out.ToList();
                    for (int k = 1; k < points.Count; k++)
                        for (int s = 0; s <= 8; s++)
                        {
                            double x = points[k - 1].X + (points[k].X - points[k - 1].X) * s / 8;
                            double y = points[k - 1].Y + (points[k].Y - points[k - 1].Y) * s / 8;
                            Assert.That(walls.Any(r => Inside(r, x, y, -1e-6)), Is.False, $"{id}: ({x}, {y}) on cell {cell}'s route goes through a wall");
                            if (Inside(field, x, y) || y > tunnelTop) continue;
                            Assert.That(asphalt.Any(r => r.Contains(x, y)) || Inside(approach, x, y), Is.True, $"{id}: ({x}, {y}) on cell {cell}'s route is off the road");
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
            // Lines and dashes lie on the asphalt (a dash near a corner may span a straight and a corner slice).
            foreach (RoadPiece line in pieces.Where(x => x.Kind == RoadPieceKind.CenterDash || x.Kind == RoadPieceKind.LaneDash || x.Kind == RoadPieceKind.EdgeLine))
                foreach (Gameplay.Roads.PointD c in line.Outline)
                    Assert.That(asphalt.Any(r => r.Contains(c.X, c.Y, 1e-6)), Is.True, $"{id}: {line.Kind} {line.Rect} off the asphalt");
            // Walls stand between the road and the field: never on the asphalt.
            foreach (RoadPiece wall in pieces.Where(x => x.Kind == RoadPieceKind.Wall))
                foreach (RoadPiece road in asphalt)
                    foreach (Gameplay.Roads.PointD c in road.Outline)
                        Assert.That(Inside(wall.Rect, c.X, c.Y, -1e-6), Is.False, $"{id}: wall {wall.Rect} on the road");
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
        public void TheRingHasRoundCornersLikeCubeHunts()
        {
            List<RoadPiece> pieces = RoadGeometry.Build(29, 29, OpenEdges.All);
            var (_, _, _, ring) = RoadLayout.Geometry(29, 29);
            RoadPiece[] asphalt = pieces.Where(x => x.Kind == RoadPieceKind.Asphalt).ToArray();
            RoadPiece[] curb = pieces.Where(x => x.Kind == RoadPieceKind.Curb).ToArray();
            double half = RoadGeometry.RoadWidth / 2;
            // The sharp outer corner of a square ring is cut off; the ring's own corner point (where routes turn) is on it.
            Assert.That(asphalt.Any(p => p.Contains(ring.X0 - half + 0.5, ring.Y0 - half + 0.5)), Is.False, "the outer corner is rounded off");
            Assert.That(asphalt.Any(p => p.Contains(ring.X0, ring.Y0)), Is.True, "the ring's corner is on the road");
            Assert.That(curb.Any(p => p.Contains(ring.X1 + half + 1, ring.Y1 + half + 1)), Is.False);
            // Round: points at the outer radius round each corner are on the asphalt's edge.
            double R = RoadGeometry.Radius(0), outer = R + half;
            for (int k = 0; k <= 8; k++)
            {
                double a = Math.PI + Math.PI / 2 * k / 8; // top-left quarter
                double x = ring.X0 + R + (outer - 0.3) * Math.Cos(a), y = ring.Y0 + R + (outer - 0.3) * Math.Sin(a);
                Assert.That(asphalt.Any(p => p.Contains(x, y)), Is.True, $"just inside the rounded edge at {k}/8");
            }
            Assert.That(pieces.Count(p => p.Corners != null && p.Kind == RoadPieceKind.Asphalt), Is.EqualTo(4 * RoadGeometry.CornerSlices));
        }

        [Test]
        public void TheCenterLineIsDashedAllRound()
        {
            List<RoadPiece> pieces = RoadGeometry.Build(29, 29, OpenEdges.Bottom);
            RoadPiece[] dashes = pieces.Where(x => x.Kind == RoadPieceKind.CenterDash).ToArray();
            var (_, _, _, ring) = RoadLayout.Geometry(29, 29);
            double R = RoadGeometry.Radius(0);
            double perimeter = 2 * (ring.X1 - ring.X0 + ring.Y1 - ring.Y0) - 8 * R + 2 * Math.PI * R;
            int expected = (int)(perimeter / (RoadGeometry.CenterDash + RoadGeometry.CenterGap));
            // A dash running from a straight into a corner is cut in two: at most one extra piece per straight/corner meeting.
            Assert.That(dashes.Length, Is.InRange(expected - 1, expected + 9));
            Assert.That(dashes.All(d => Math.Max(d.Rect.Width, d.Rect.Height) <= RoadGeometry.CenterDash + 1e-9), Is.True);
            // The corners are round: dashes on them follow the arc, at radius 8 from the corner's center.
            RoadPiece[] onCorners = dashes.Where(d => d.Corners != null).ToArray();
            Assert.That(onCorners.Length, Is.GreaterThanOrEqualTo(4), "dashes round every corner");
            foreach (RoadPiece d in onCorners)
                foreach (Gameplay.Roads.PointD c in d.Corners)
                {
                    double cx = c.X < (ring.X0 + ring.X1) / 2 ? ring.X0 + R : ring.X1 - R, cy = c.Y < (ring.Y0 + ring.Y1) / 2 ? ring.Y0 + R : ring.Y1 - R;
                    double dist = Math.Sqrt((c.X - cx) * (c.X - cx) + (c.Y - cy) * (c.Y - cy));
                    Assert.That(dist, Is.EqualTo(R).Within(RoadGeometry.CenterLineWidth / 2 + 1e-9));
                }
            Assert.That(pieces.Count(x => x.Kind == RoadPieceKind.LaneDash), Is.GreaterThan(0), "lane lines on the driveway");
        }

        [Test]
        public void TheRoundedCubeIsAClosedOutwardFacingUnitCubeWithRoundEdges()
        {
            RoundedCube cube = RoundedCube.Create(0.16f);
            Assert.That((cube.VertexCount, cube.TriangleCount), Is.EqualTo((216, 300)));
            float[] p = cube.Positions, n = cube.Normals;
            for (int k = 0; k < p.Length; k++) Assert.That(Math.Abs(p[k]), Is.LessThanOrEqualTo(0.5f + 1e-6f));
            Assert.That(p.Max(), Is.EqualTo(0.5f).Within(1e-6));
            double flat = 0.5 - 0.16;
            for (int v = 0; v < cube.VertexCount; v++)
            {
                double x = p[3 * v], y = p[3 * v + 1], z = p[3 * v + 2];
                Assert.That(Math.Sqrt(n[3 * v] * n[3 * v] + n[3 * v + 1] * n[3 * v + 1] + n[3 * v + 2] * n[3 * v + 2]), Is.EqualTo(1).Within(1e-5));
                // Every vertex is on the rounded box: the radius away from the inner box, along its normal.
                double ix = Math.Max(-flat, Math.Min(flat, x)), iy = Math.Max(-flat, Math.Min(flat, y)), iz = Math.Max(-flat, Math.Min(flat, z));
                double d = Math.Sqrt((x - ix) * (x - ix) + (y - iy) * (y - iy) + (z - iz) * (z - iz));
                Assert.That(d, Is.EqualTo(0.16).Within(1e-5), $"vertex {v} on the rounded surface");
            }
            // No sharp corner: the farthest point is the rounded corner, not (0.5, 0.5, 0.5).
            double farthest = Enumerable.Range(0, cube.VertexCount).Max(v => Math.Sqrt(p[3 * v] * p[3 * v] + p[3 * v + 1] * p[3 * v + 1] + p[3 * v + 2] * p[3 * v + 2]));
            Assert.That(farthest, Is.EqualTo(flat * Math.Sqrt(3) + 0.16).Within(1e-5));
            Assert.That(farthest, Is.LessThan(0.5 * Math.Sqrt(3) - 0.05));

            // Every edge (by position) is shared by two triangles, in opposite directions: closed and consistent.
            var edges = new Dictionary<(string, string), int>();
            string Key(int v) => $"{Math.Round(p[3 * v], 4)},{Math.Round(p[3 * v + 1], 4)},{Math.Round(p[3 * v + 2], 4)}";
            for (int t = 0; t < cube.TriangleCount; t++)
            {
                int a = cube.Triangles[3 * t], b = cube.Triangles[3 * t + 1], c = cube.Triangles[3 * t + 2];
                foreach (var (u, w) in new[] { (a, b), (b, c), (c, a) })
                {
                    var key = (Key(u), Key(w));
                    edges[key] = edges.TryGetValue(key, out int count) ? count + 1 : 1;
                }
                double[] e1 = { p[3 * b] - p[3 * a], p[3 * b + 1] - p[3 * a + 1], p[3 * b + 2] - p[3 * a + 2] };
                double[] e2 = { p[3 * c] - p[3 * a], p[3 * c + 1] - p[3 * a + 1], p[3 * c + 2] - p[3 * a + 2] };
                double[] cr = { e1[1] * e2[2] - e1[2] * e2[1], e1[2] * e2[0] - e1[0] * e2[2], e1[0] * e2[1] - e1[1] * e2[0] };
                double centroidDotCross = (p[3 * a] + p[3 * b] + p[3 * c]) * cr[0] + (p[3 * a + 1] + p[3 * b + 1] + p[3 * c + 1]) * cr[1] + (p[3 * a + 2] + p[3 * b + 2] + p[3 * c + 2]) * cr[2];
                Assert.That(centroidDotCross, Is.GreaterThanOrEqualTo(0), $"triangle {t} faces inward");
            }
            foreach (var kv in edges)
                Assert.That(edges.TryGetValue((kv.Key.Item2, kv.Key.Item1), out int back) && back == kv.Value, Is.True, $"edge {kv.Key} is not shared both ways");
            Assert.Throws<ArgumentOutOfRangeException>(() => RoundedCube.Create(0.5f));
        }

        [Test]
        public void EachCubeLiesOnADarkerBedThatFillsItsCell()
        {
            foreach (string id in Repo.LevelIds)
            {
                var f = new CubeField(Repo.Get(id).Picture);
                for (int i = 0; i < f.CellCount; i++)
                {
                    RectD r = f.CellRect(i);
                    (double x, double y) = f.DesignCenter(i);
                    Assert.That(r.CenterX, Is.EqualTo(x).Within(1e-9), $"{id} cell {i}: the bed is centered on the cube");
                    Assert.That(r.CenterY, Is.EqualTo(y).Within(1e-9), $"{id} cell {i}: the bed is centered on the cube");
                    Assert.That(r.Width, Is.EqualTo(f.CellSize).Within(1e-9), $"{id} cell {i}: the whole cell");
                    Assert.That(r.Height, Is.EqualTo(f.CellSize).Within(1e-9), $"{id} cell {i}: the whole cell");
                    Assert.That(f.CellAt(x, y), Is.EqualTo(i));
                    // Neighbouring beds meet: no board shows between them, whatever the gap between the cubes.
                    if (f.Column(i) + 1 < f.Width) Assert.That(f.CellRect(i + 1).XMin, Is.EqualTo(r.XMax).Within(1e-9), $"{id} cell {i}: right");
                    if (f.Row(i) + 1 < f.Height) Assert.That(f.CellRect(i + f.Width).YMin, Is.EqualTo(r.YMax).Within(1e-9), $"{id} cell {i}: front");
                }
                RectD first = f.CellRect(0), last = f.CellRect(f.CellCount - 1);
                double off = Math.Abs(first.XMin - f.Field.XMin) + Math.Abs(first.YMin - f.Field.YMin) + Math.Abs(last.XMax - f.Field.XMax) + Math.Abs(last.YMax - f.Field.YMax);
                Assert.That(off, Is.LessThan(1e-9), $"{id}: the beds cover the field exactly");

                // Each bed is its cube's color, darker (draw.ts shade, 40% black): a seam, not a different color.
                for (int c = 0; c < f.Palette.Length; c++)
                {
                    PaletteColor color = f.Palette[c], bed = f.BedColor(c);
                    Assert.That(bed, Is.EqualTo(color.Shade(CubeField.BedShade)));
                    Assert.That(bed.R, Is.EqualTo(color.R * 0.6).Within(0.5), $"{id} {color}");
                    Assert.That(bed.G, Is.EqualTo(color.G * 0.6).Within(0.5), $"{id} {color}");
                    Assert.That(bed.B, Is.EqualTo(color.B * 0.6).Within(0.5), $"{id} {color}");
                    if (color.Luminance > 0.05) Assert.That(bed.Luminance, Is.LessThan(color.Luminance * 0.65), $"{id} {color}: clearly darker");
                }
            }
        }

        [Test]
        public void TheTableIsPlankedWoodThatTiles()
        {
            const int size = 256;
            byte[] px = WoodPattern.Pixels(size);
            Assert.That(px.Length, Is.EqualTo(size * size * 4));
            (int r, int g, int b) At(int x, int y) { int i = (y * size + x) * 4; return (px[i], px[i + 1], px[i + 2]); }
            double Lum((int r, int g, int b) c) => 0.299 * c.r + 0.587 * c.g + 0.114 * c.b;
            int plank = size / WoodPattern.Planks;
            // Warm tan wood: red over green over blue everywhere.
            for (int y = 0; y < size; y += 7)
                for (int x = 0; x < size; x += 5)
                {
                    var c = At(x, y);
                    Assert.That(c.r > c.g && c.g > c.b, Is.True, $"({x}, {y}) {c} is not a warm tan");
                }
            for (int p = 0; p < WoodPattern.Planks; p++)
            {
                // A darker groove at each plank's left edge, all the way up.
                for (int y = 0; y < size; y += 16)
                    Assert.That(Lum(At(p * plank, y)), Is.LessThan(Lum(At(p * plank + plank / 2, y)) - 20), $"plank {p}: a groove at its edge");
                // Grain: the plank is not one flat colour.
                var across = Enumerable.Range(4, plank - 8).Select(x => Lum(At(p * plank + x, 40))).ToArray();
                Assert.That(across.Max() - across.Min(), Is.GreaterThan(2).And.LessThan(25), $"plank {p}: faint grain");
            }
            // Neighbouring planks differ a little in tone.
            Assert.That(Lum(At(plank / 2, 10)), Is.Not.EqualTo(Lum(At(plank + plank / 2, 10))));
            // It tiles: the top and bottom rows meet without a seam.
            for (int x = 0; x < size; x += 3)
                Assert.That(Math.Abs(Lum(At(x, 0)) - Lum(At(x, size - 1))), Is.LessThan(4), $"column {x} tiles up the screen");
            Assert.Throws<ArgumentOutOfRangeException>(() => WoodPattern.Pixels(30));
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
