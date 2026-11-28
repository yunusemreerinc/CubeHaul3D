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
        public RoadPiece(RoadPieceKind kind, RectD rect)
        {
            Kind = kind;
            Rect = rect;
        }

        public RoadPieceKind Kind { get; }
        /// <summary>Its footprint on the board, design units (y down).</summary>
        public RectD Rect { get; }
    }

    /// <summary>
    /// The road scenery of a level, as cube-hunt draws it (main.ts drawBoard, drawWalls, drawTunnel; Task 18,
    /// docs/VISUALS.md): the ring of asphalt ROAD_W wide centered on the ring, between curbs 2 wider each side, white
    /// edge lines 2.5 inside the curbs, a dashed yellow center line (6 on, 7 off, round the ring); the driveway down to
    /// the ramp with its curbs, edge lines and dashed lane lines; brick walls WALL_T thick between the road and the
    /// field on every closed side. Rectangles only (the corners of the ring are square), engine-free; the view gives
    /// them height. Nothing here is used by the rules or the trucks: the routes come from RoadPathPlanner.
    /// </summary>
    public static class RoadGeometry
    {
        public const double RoadWidth = RoadLayout.RoadWidth;
        public const double CurbWidth = 2;
        public const double EdgeInset = 2.5, LineWidth = 1;
        public const double CenterDash = 6, CenterGap = 7, CenterLineWidth = 1.4;
        public const double LaneDash = 5, LaneGap = 6, LaneLineWidth = 1.3;
        /// <summary>Brick wall thickness, and how far outside the cubes it stands (main.ts WALL_T, out).</summary>
        public const double WallThickness = 9.5, WallOut = 1;
        /// <summary>A brick's length, and the mortar between bricks (draw.ts brickWall: 11 long, 0.5 in from each side).</summary>
        public const double BrickLength = 11, Mortar = 1;

        /// <summary>Half the driveway's width: the outer ramp lane plus 14 (main.ts apron).</summary>
        public static double Apron => SimConstants.RampLanes[SimConstants.RampLanes.Count - 1] + 14;

        /// <summary>Every piece of a level's road scenery.</summary>
        public static List<RoadPiece> Build(int pictureWidth, int pictureHeight, OpenEdges edges)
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
                pieces.Add(new RoadPiece(RoadPieceKind.Wall, new RectD(field.X - o - t, field.Y - o - t, field.Width + 2 * (o + t), t)));
                if (edges == OpenEdges.Bottom)
                {
                    pieces.Add(new RoadPiece(RoadPieceKind.Wall, new RectD(field.X - o - t, field.Y - o, t, field.Height + o)));
                    pieces.Add(new RoadPiece(RoadPieceKind.Wall, new RectD(field.XMax + o, field.Y - o, t, field.Height + o)));
                }
            }
            return pieces;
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

        /// <summary>A loop of the ring, <paramref name="offset"/> outside its center line, <paramref name="width"/> wide (main.ts loop(out) stroked).</summary>
        static void Loop(List<RoadPiece> pieces, RoadPieceKind kind, RoadRing r, double offset, double width)
        {
            double x0 = r.X0 - offset, y0 = r.Y0 - offset, x1 = r.X1 + offset, y1 = r.Y1 + offset, h = width / 2;
            pieces.Add(new RoadPiece(kind, RectD.FromMinMax(x0 - h, y0 - h, x1 + h, y0 + h))); // top
            pieces.Add(new RoadPiece(kind, RectD.FromMinMax(x0 - h, y1 - h, x1 + h, y1 + h))); // bottom
            pieces.Add(new RoadPiece(kind, RectD.FromMinMax(x0 - h, y0 + h, x0 + h, y1 - h))); // left
            pieces.Add(new RoadPiece(kind, RectD.FromMinMax(x1 - h, y0 + h, x1 + h, y1 - h))); // right
        }

        /// <summary>The center line's dashes, clockwise from the top-left corner, cut at the corners.</summary>
        static void Dashes(List<RoadPiece> pieces, RoadRing r)
        {
            double h = CenterLineWidth / 2;
            double period = CenterDash + CenterGap;
            void Side(double length, Func<double, double, RectD> rect)
            {
                for (double s = CenterGap / 2; s < length; s += period)
                    pieces.Add(new RoadPiece(RoadPieceKind.CenterDash, rect(s, Math.Min(length, s + CenterDash))));
            }
            double w = r.X1 - r.X0, hgt = r.Y1 - r.Y0;
            Side(w, (a, b) => RectD.FromMinMax(r.X0 + a, r.Y0 - h, r.X0 + b, r.Y0 + h));
            Side(hgt, (a, b) => RectD.FromMinMax(r.X1 - h, r.Y0 + a, r.X1 + h, r.Y0 + b));
            Side(w, (a, b) => RectD.FromMinMax(r.X1 - b, r.Y1 - h, r.X1 - a, r.Y1 + h));
            Side(hgt, (a, b) => RectD.FromMinMax(r.X0 - h, r.Y1 - b, r.X0 + h, r.Y1 - a));
        }
    }
}
