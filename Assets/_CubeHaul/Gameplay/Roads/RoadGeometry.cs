using System;
using System.Collections.Generic;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Layout;

namespace CubeHaul.Gameplay.Roads
{
    /// <summary>What a piece of the road scenery is (it decides its look and height).</summary>
    public enum RoadPieceKind
    {
        /// <summary>Cream curbs either side of the asphalt.</summary>
        Curb,
        Asphalt,
        /// <summary>Fine white lines a little inside each curb.</summary>
        EdgeLine,
        /// <summary>The dashed yellow line down the middle of the ring.</summary>
        CenterDash,
        /// <summary>Dashed white lines between the ramp lanes on the driveway.</summary>
        LaneDash,
        /// <summary>Brick walls between the road and the field on its closed sides.</summary>
        Wall,
    }

    public readonly struct RoadPiece
    {
        public RoadPiece(RoadPieceKind kind, RectD rect) : this(kind, rect, -1)
        {
        }

        /// <summary>A rectangle; for a wall, the stretch that road opening <paramref name="opening"/> takes away (Task 47).</summary>
        public RoadPiece(RoadPieceKind kind, RectD rect, int opening)
        {
            Kind = kind;
            Rect = rect;
            Corners = null;
            Opening = opening;
        }

        /// <summary>A convex quadrilateral piece (a slice of a rounded corner), corners in order round it.</summary>
        public RoadPiece(RoadPieceKind kind, PointD[] corners)
        {
            Kind = kind;
            Corners = corners;
            Opening = -1;
            double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
            foreach (PointD c in corners)
            {
                x0 = Math.Min(x0, c.X);
                y0 = Math.Min(y0, c.Y);
                x1 = Math.Max(x1, c.X);
                y1 = Math.Max(y1, c.Y);
            }
            Rect = RectD.FromMinMax(x0, y0, x1, y1);
        }

        public RoadPieceKind Kind { get; }
        /// <summary>Its footprint on the board, design units (y down); for a quadrilateral, the box around it.</summary>
        public RectD Rect { get; }
        /// <summary>The quadrilateral's corners, or null for a rectangle (<see cref="Rect"/>).</summary>
        public PointD[] Corners { get; }
        /// <summary>
        /// For a wall: the road opening (Task 47; its index in the level's order) whose stretch of wall this is, gone once
        /// it opens; -1 for any other piece.
        /// </summary>
        public int Opening { get; }

        /// <summary>The footprint's corners in order: the rectangle's, or the quadrilateral's.</summary>
        public PointD[] Outline => Corners ?? new[]
        {
            new PointD(Rect.XMin, Rect.YMin), new PointD(Rect.XMax, Rect.YMin), new PointD(Rect.XMax, Rect.YMax), new PointD(Rect.XMin, Rect.YMax),
        };

        /// <summary>Is the point on this piece (within <paramref name="tolerance"/>)?</summary>
        public bool Contains(double x, double y, double tolerance = 1e-6)
        {
            if (x < Rect.XMin - tolerance || x > Rect.XMax + tolerance || y < Rect.YMin - tolerance || y > Rect.YMax + tolerance) return false;
            if (Corners == null) return true;
            // Convex: the point is on the same side of every edge (zero-length edges of a pie slice are skipped).
            int sign = 0;
            for (int k = 0; k < Corners.Length; k++)
            {
                PointD a = Corners[k], b = Corners[(k + 1) % Corners.Length];
                double ex = b.X - a.X, ey = b.Y - a.Y;
                double len = Math.Sqrt(ex * ex + ey * ey);
                if (len < 1e-12) continue;
                double cross = (ex * (y - a.Y) - ey * (x - a.X)) / len;
                if (Math.Abs(cross) <= tolerance) continue;
                int s = cross > 0 ? 1 : -1;
                if (sign == 0) sign = s;
                else if (s != sign) return false;
            }
            return true;
        }
    }

    /// <summary>
    /// The road scenery of a level, as cube-hunt draws it (main.ts drawBoard, drawWalls, drawTunnel; Task 18,
    /// docs/VISUALS.md): the ring of asphalt ROAD_W wide centered on the ring, between curbs 2 wider each side, white
    /// edge lines 2.5 inside the curbs, a dashed yellow center line (6 on, 7 off, round the ring), all with rounded
    /// corners (main.ts loop(out): radius max(1, 8 + out)); the driveway down to
    /// the ramp with its curbs, edge lines and dashed lane lines; brick walls WALL_T thick between the road and the
    /// field on every closed side. Rectangles, and the ring's corners as thin slices (convex quadrilaterals), engine-free;
    /// the view gives them height. Nothing here is used by the rules or the trucks: the routes come from RoadPathPlanner.
    /// A wall with road openings (Task 47) is cut where each one is: that cell's stretch is a piece of its own
    /// (<see cref="RoadPiece.Opening"/>), which the view takes away when the opening opens.
    /// </summary>
    public static class RoadGeometry
    {
        public const double RoadWidth = RoadLayout.RoadWidth;
        public const double CurbWidth = 2;
        public const double EdgeInset = 2.5, LineWidth = 1;
        public const double CenterDash = 6, CenterGap = 7, CenterLineWidth = 1.4;
        public const double LaneDash = 5, LaneGap = 6, LaneLineWidth = 1.3;
        /// <summary>The ring's corner radius at its center line (main.ts roundRect radius 8 + out), and slices per quarter.</summary>
        public const double CornerRadius = 8;
        public const int CornerSlices = 8;
        /// <summary>Brick wall thickness, and how far outside the cubes it stands (main.ts WALL_T, out).</summary>
        public const double WallThickness = 9.5, WallOut = 1;
        /// <summary>A brick's length, and the mortar between bricks (draw.ts brickWall: 11 long, 0.5 in from each side).</summary>
        public const double BrickLength = 11, Mortar = 1;

        /// <summary>Half the driveway's width: the outer ramp lane plus 14 (main.ts apron).</summary>
        public static double Apron => SimConstants.RampLanes[SimConstants.RampLanes.Count - 1] + 14;

        /// <summary>Every piece of a level's road scenery.</summary>
        /// <param name="openings">The level's road openings (Task 47), or null: their stretches of wall come as pieces of
        /// their own. One on a side that has no wall (open from the start) is ignored.</param>
        public static List<RoadPiece> Build(int pictureWidth, int pictureHeight, OpenEdges edges, IReadOnlyList<RoadOpening> openings = null)
        {
            var (cs, fx, fy, ring) = RoadLayout.Geometry(pictureWidth, pictureHeight);
            var field = new RectD(fx, fy, cs * pictureWidth, cs * pictureHeight);
            var pieces = new List<RoadPiece>(256);

            // The ring: curbs, asphalt, two loops of edge lines, the dashed center line.
            Loop(pieces, RoadPieceKind.Curb, ring, 0, RoadWidth + 2 * CurbWidth);
            Loop(pieces, RoadPieceKind.Asphalt, ring, 0, RoadWidth);
            Loop(pieces, RoadPieceKind.EdgeLine, ring, RoadWidth / 2 - EdgeInset, LineWidth);
            Loop(pieces, RoadPieceKind.EdgeLine, ring, -(RoadWidth / 2 - EdgeInset), LineWidth);
            Dashes(pieces, ring);

            // The driveway from the road down to the ramp.
            double apron = Apron;
            double tunnelTop = SimConstants.TunnelY - SimConstants.TunnelHeight / 2;
            double x = SimConstants.TunnelX;
            double roadEdge = ring.Y1 + RoadWidth / 2;
            pieces.Add(new RoadPiece(RoadPieceKind.Curb, RectD.FromMinMax(x - apron - CurbWidth, roadEdge, x + apron + CurbWidth, tunnelTop + 2)));
            pieces.Add(new RoadPiece(RoadPieceKind.Asphalt, RectD.FromMinMax(x - apron, ring.Y1 + 1, x + apron, tunnelTop + 2)));
            foreach (double ex in new[] { x - apron + EdgeInset, x + apron - EdgeInset })
                pieces.Add(new RoadPiece(RoadPieceKind.EdgeLine, RectD.FromMinMax(ex - LineWidth / 2, roadEdge - EdgeInset, ex + LineWidth / 2, tunnelTop - 4)));
            for (int k = 1; k < SimConstants.RampLanes.Count; k++)
            {
                double lx = x + (SimConstants.RampLanes[k - 1] + SimConstants.RampLanes[k]) / 2;
                for (double y = roadEdge + 2; y < tunnelTop - 8; y += LaneDash + LaneGap)
                    pieces.Add(new RoadPiece(RoadPieceKind.LaneDash,
                        RectD.FromMinMax(lx - LaneLineWidth / 2, y, lx + LaneLineWidth / 2, Math.Min(y + LaneDash, tunnelTop - 8))));
            }

            // Walls on the closed sides (main.ts drawWalls): bottom edge open → top and both sides; sides open → top only.
            if (edges != OpenEdges.All)
            {
                double t = WallThickness, o = WallOut;
                Wall(pieces, new RectD(field.X - o - t, field.Y - o - t, field.Width + 2 * (o + t), t), true, Doors(openings, Side.Top, pictureWidth, fx, fy, cs));
                if (edges == OpenEdges.Bottom)
                {
                    Wall(pieces, new RectD(field.X - o - t, field.Y - o, t, field.Height + o), false, Doors(openings, Side.Left, pictureWidth, fx, fy, cs));
                    Wall(pieces, new RectD(field.XMax + o, field.Y - o, t, field.Height + o), false, Doors(openings, Side.Right, pictureWidth, fx, fy, cs));
                }
            }
            return pieces;
        }

        /// <summary>The stretches (along the wall: x for the top one, y for a side one) of the openings on this side, in order.</summary>
        static List<(double from, double to, int opening)> Doors(IReadOnlyList<RoadOpening> openings, Side side, int width, double fx, double fy, double cs)
        {
            if (openings == null) return null;
            List<(double, double, int)> doors = null;
            for (int k = 0; k < openings.Count; k++)
            {
                if (openings[k].Side != side) continue;
                int cell = openings[k].Cell, x = cell % width, y = cell / width;
                double from = side == Side.Top ? fx + x * cs : fy + y * cs;
                (doors = doors ?? new List<(double, double, int)>()).Add((from, from + cs, k));
            }
            doors?.Sort((a, b) => a.Item1.CompareTo(b.Item1));
            return doors;
        }

        /// <summary>A wall as one piece, or, with openings on it, cut into the stretches between them and one per opening.</summary>
        static void Wall(List<RoadPiece> pieces, RectD wall, bool along, List<(double from, double to, int opening)> doors)
        {
            if (doors == null)
            {
                pieces.Add(new RoadPiece(RoadPieceKind.Wall, wall));
                return;
            }
            double start = along ? wall.XMin : wall.YMin, end = along ? wall.XMax : wall.YMax;
            RectD Span(double a, double b) => along ? RectD.FromMinMax(a, wall.YMin, b, wall.YMax) : RectD.FromMinMax(wall.XMin, a, wall.XMax, b);
            double at = start;
            foreach (var (from, to, opening) in doors)
            {
                double a = Math.Max(at, from), b = Math.Min(end, to);
                if (b <= a) continue;
                if (a > at) pieces.Add(new RoadPiece(RoadPieceKind.Wall, Span(at, a)));
                pieces.Add(new RoadPiece(RoadPieceKind.Wall, Span(a, b), opening));
                at = b;
            }
            if (end > at) pieces.Add(new RoadPiece(RoadPieceKind.Wall, Span(at, end)));
        }

        /// <summary>
        /// The bricks of a wall seen from above (draw.ts brickWall): two courses along the wall's long side, the second
        /// shifted by half a brick, each brick inset by half the mortar on every side so the mortar shows between them.
        /// Bricks cut by the wall's ends are cut, not dropped.
        /// </summary>
        public static List<RectD> Bricks(RectD wall)
        {
            var bricks = new List<RectD>();
            bool along = wall.Width >= wall.Height;
            double len = along ? wall.Width : wall.Height, thick = along ? wall.Height : wall.Width;
            double course = thick / 2, m = Mortar / 2;
            for (int row = 0; row < 2; row++)
            {
                double top = row * course;
                for (double b = row == 0 ? 0 : -BrickLength / 2; b < len; b += BrickLength)
                {
                    double left = Math.Max(0, b) + m, right = Math.Min(len, b + BrickLength) - m;
                    if (right - left < 0.5) continue;
                    double a0 = top + m, a1 = top + course - m;
                    bricks.Add(along
                        ? RectD.FromMinMax(wall.XMin + left, wall.YMin + a0, wall.XMin + right, wall.YMin + a1)
                        : RectD.FromMinMax(wall.XMin + a0, wall.YMin + left, wall.XMin + a1, wall.YMin + right));
                }
            }
            return bricks;
        }

        /// <summary>
        /// A loop of the ring, <paramref name="offset"/> outside its center line, <paramref name="width"/> wide, with
        /// rounded corners (main.ts loop(out) stroked: a rounded rectangle of radius max(1, 8 + out)).
        /// </summary>
        static void Loop(List<RoadPiece> pieces, RoadPieceKind kind, RoadRing r, double offset, double width)
        {
            double x0 = r.X0 - offset, y0 = r.Y0 - offset, x1 = r.X1 + offset, y1 = r.Y1 + offset, h = width / 2;
            double R = Radius(offset);
            pieces.Add(new RoadPiece(kind, RectD.FromMinMax(x0 + R, y0 - h, x1 - R, y0 + h))); // top
            pieces.Add(new RoadPiece(kind, RectD.FromMinMax(x0 + R, y1 - h, x1 - R, y1 + h))); // bottom
            pieces.Add(new RoadPiece(kind, RectD.FromMinMax(x0 - h, y0 + R, x0 + h, y1 - R))); // left
            pieces.Add(new RoadPiece(kind, RectD.FromMinMax(x1 - h, y0 + R, x1 + h, y1 - R))); // right
            double inner = Math.Max(0, R - h), outer = R + h;
            foreach (var (cx, cy, a0) in Corners(x0, y0, x1, y1, R))
                for (int k = 0; k < CornerSlices; k++)
                    pieces.Add(Slice(kind, cx, cy, inner, outer, a0 + Math.PI / 2 * k / CornerSlices, a0 + Math.PI / 2 * (k + 1) / CornerSlices));
        }

        /// <summary>main.ts: max(1, 8 + out).</summary>
        public static double Radius(double offset) => Math.Max(1, CornerRadius + offset);

        /// <summary>The four corner centers of a rounded rectangle and where each quarter starts (angles in y-down screen space).</summary>
        static IEnumerable<(double cx, double cy, double a0)> Corners(double x0, double y0, double x1, double y1, double R)
        {
            yield return (x1 - R, y0 + R, -Math.PI / 2); // top right: from straight up round to the right
            yield return (x1 - R, y1 - R, 0);            // bottom right
            yield return (x0 + R, y1 - R, Math.PI / 2);  // bottom left
            yield return (x0 + R, y0 + R, Math.PI);      // top left
        }

        static PointD At(double cx, double cy, double radius, double a) => new PointD(cx + radius * Math.Cos(a), cy + radius * Math.Sin(a));

        static RoadPiece Slice(RoadPieceKind kind, double cx, double cy, double inner, double outer, double a0, double a1) =>
            new RoadPiece(kind, new[] { At(cx, cy, inner, a0), At(cx, cy, outer, a0), At(cx, cy, outer, a1), At(cx, cy, inner, a1) });

        /// <summary>The center line's dashes, clockwise round the rounded ring from the top-left, across straights and corners.</summary>
        static void Dashes(List<RoadPiece> pieces, RoadRing r)
        {
            double R = Radius(0), h = CenterLineWidth / 2;
            double w = r.X1 - r.X0 - 2 * R, hgt = r.Y1 - r.Y0 - 2 * R, arc = Math.PI / 2 * R;
            // The path: top straight, top-right arc, right straight, bottom-right arc, bottom, bottom-left, left, top-left.
            var corners = new List<(double cx, double cy, double a0)>(Corners(r.X0, r.Y0, r.X1, r.Y1, R));
            var legs = new List<(double length, Func<double, double, RoadPiece> piece)>
            {
                (w, (a, b) => new RoadPiece(RoadPieceKind.CenterDash, RectD.FromMinMax(r.X0 + R + a, r.Y0 - h, r.X0 + R + b, r.Y0 + h))),
                (arc, (a, b) => Slice(RoadPieceKind.CenterDash, corners[0].cx, corners[0].cy, R - h, R + h, corners[0].a0 + a / R, corners[0].a0 + b / R)),
                (hgt, (a, b) => new RoadPiece(RoadPieceKind.CenterDash, RectD.FromMinMax(r.X1 - h, r.Y0 + R + a, r.X1 + h, r.Y0 + R + b))),
                (arc, (a, b) => Slice(RoadPieceKind.CenterDash, corners[1].cx, corners[1].cy, R - h, R + h, corners[1].a0 + a / R, corners[1].a0 + b / R)),
                (w, (a, b) => new RoadPiece(RoadPieceKind.CenterDash, RectD.FromMinMax(r.X1 - R - b, r.Y1 - h, r.X1 - R - a, r.Y1 + h))),
                (arc, (a, b) => Slice(RoadPieceKind.CenterDash, corners[2].cx, corners[2].cy, R - h, R + h, corners[2].a0 + a / R, corners[2].a0 + b / R)),
                (hgt, (a, b) => new RoadPiece(RoadPieceKind.CenterDash, RectD.FromMinMax(r.X0 - h, r.Y1 - R - b, r.X0 + h, r.Y1 - R - a))),
                (arc, (a, b) => Slice(RoadPieceKind.CenterDash, corners[3].cx, corners[3].cy, R - h, R + h, corners[3].a0 + a / R, corners[3].a0 + b / R)),
            };
            double total = 0;
            foreach (var leg in legs) total += leg.length;
            double period = CenterDash + CenterGap;
            for (double s0 = CenterGap / 2; s0 + 0.5 < total; s0 += period)
            {
                double s1 = Math.Min(total, s0 + CenterDash), start = 0;
                // A dash crossing from a straight into a corner is cut where they meet.
                foreach (var (length, piece) in legs)
                {
                    double a = Math.Max(s0, start) - start, b = Math.Min(s1, start + length) - start;
                    if (b - a > 1e-9) pieces.Add(piece(a, b));
                    start += length;
                }
            }
        }
    }
}
