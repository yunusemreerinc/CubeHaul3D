using System;
using System.Collections.Generic;
using System.Globalization;
using CubeHaul.Domain;

namespace CubeHaul.Levels.Images
{
    /// <summary>
    /// A level's preview picture without an engine (Task 22): the name and difficulty, the board with its cubes and its
    /// open edges, the slots, and the whole baked tray with every crate's color and count, laid out as the game lays
    /// them out (board on top, slots, tray below). Made the same way on every machine, so it can be checked against
    /// the committed one.
    /// </summary>
    public static class LevelPreview
    {
        public const string DefaultBoardColor = "#e9dcc6";

        const int Margin = 16;
        const int CrateWidth = 40, CrateHeight = 24, CrateGap = 4;
        const int SlotWidth = 40, SlotHeight = 26;
        const int EdgeStrip = 4;

        static readonly byte[] Background = { 0x24, 0x30, 0x3f };
        static readonly byte[] Title = { 0xff, 0xff, 0xff };
        static readonly byte[] Subtitle = { 0xb8, 0xc4, 0xd4 };
        static readonly byte[] Edge = { 0xff, 0xd1, 0x66 };
        /// <summary>A road opening (Task 47): a dashed strip in brick, a wall that opens during play.</summary>
        static readonly byte[] Opening = { 0xd9, 0x5f, 0x3b };
        /// <summary>The outline of a mechanic's letter, so it reads on every color.</summary>
        static readonly byte[] MarkLine = { 0x1c, 0x22, 0x2c };
        static readonly byte[] SlotLine = { 0x8a, 0xa0, 0xb8 };

        /// <summary>The cell size: big pictures get smaller cells, so the board is about 300 to 460 pixels wide.</summary>
        public static int CellSize(int width, int height) => Math.Max(6, Math.Min(18, 460 / Math.Max(width, height)));

        public static RgbaImage Render(LevelDefinition level, string boardColor = null)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            PictureDefinition p = level.Picture;
            int cs = CellSize(p.Width, p.Height);
            int boardW = p.Width * cs, boardH = p.Height * cs;
            BlockDefinition[][] columns = level.Tray?.Columns ?? new BlockDefinition[0][];
            int rows = 0;
            foreach (BlockDefinition[] column in columns) rows = Math.Max(rows, column.Length);
            int trayW = columns.Length * (CrateWidth + CrateGap) - CrateGap;
            int slotsW = level.SlotCount * (SlotWidth + CrateGap) - CrateGap;

            string title = (level.Name ?? level.LevelId).ToUpperInvariant();
            string subtitle = Describe(level);
            int titleW = PixelFont.Width(title) * 3, subtitleW = PixelFont.Width(subtitle) * 2;
            int contentW = Math.Max(Math.Max(boardW + 2 * (EdgeStrip + 3), trayW), Math.Max(slotsW, Math.Max(titleW, subtitleW)));
            int width = contentW + 2 * Margin;

            int y = Margin;
            int titleY = y;
            y += PixelFont.GlyphHeight * 3 + 8;
            int subtitleY = y;
            y += PixelFont.GlyphHeight * 2 + 14;
            int boardY = y + EdgeStrip + 3;
            y = boardY + boardH + EdgeStrip + 3 + 14;
            int slotsY = y;
            y += SlotHeight + 14;
            int trayY = y;
            y += rows * (CrateHeight + CrateGap) - (rows > 0 ? CrateGap : 0);
            int height = y + Margin;

            var c = new Canvas(width, height);
            c.Fill(0, 0, width, height, Background);
            c.Text(title, (width - titleW) / 2, titleY, 3, Title, null);
            c.Text(subtitle, (width - subtitleW) / 2, subtitleY, 2, Subtitle, null);

            // The board, its empty cells checkered, the open edges marked outside it.
            int boardX = (width - boardW) / 2;
            byte[] board = Rgb(boardColor ?? DefaultBoardColor);
            byte[] boardDark = Shade(board, -14);
            // Stacked cubes (Task 46): the cube under shows as a frame round the top one, as the 3D view shows its rim.
            int[] under = level.Rules?.UnderColors(p.Cells.Length);
            int inset = Math.Max(1, cs / 5);
            for (int cy = 0; cy < p.Height; cy++)
                for (int cx = 0; cx < p.Width; cx++)
                {
                    int x0 = boardX + cx * cs, y0 = boardY + cy * cs;
                    int cell = p.Cells[cy * p.Width + cx];
                    if (cell == Cells.Empty)
                    {
                        c.Fill(x0, y0, cs, cs, (cx + cy) % 2 == 0 ? board : boardDark);
                        continue;
                    }
                    int below = under == null ? Cells.Empty : under[cy * p.Width + cx];
                    if (below == Cells.Empty || below >= p.Palette.Length)
                    {
                        Cube(c, x0, y0, cs, Rgb(p.Palette[cell]));
                        continue;
                    }
                    Cube(c, x0, y0, cs, Shade(Rgb(p.Palette[below]), -25));
                    Cube(c, x0 + inset, y0 + inset, cs - 2 * inset, Rgb(p.Palette[cell]));
                }
            Marks(c, level, boardX, boardY, cs);
            int gap = 3;
            // The bottom is open in every layout.
            c.Fill(boardX, boardY + boardH + gap, boardW, EdgeStrip, Edge);
            if (level.Edges == OpenEdges.All || level.Edges == OpenEdges.Sides)
            {
                c.Fill(boardX - gap - EdgeStrip, boardY, EdgeStrip, boardH, Edge);
                c.Fill(boardX + boardW + gap, boardY, EdgeStrip, boardH, Edge);
            }
            if (level.Edges == OpenEdges.All) c.Fill(boardX, boardY - gap - EdgeStrip, boardW, EdgeStrip, Edge);
            // Road openings (Task 47): a dashed brick strip on the side of the cell that opens during play.
            RoadOpeningDefinition[] openings = level.Rules != null && level.Rules.Has(Mechanics.RoadsName) ? level.Rules.Roads?.Openings : null;
            if (openings != null)
                foreach (RoadOpeningDefinition o in openings)
                {
                    if (o == null || o.Cell < 0 || o.Cell >= p.Cells.Length) continue;
                    int ox = boardX + o.Cell % p.Width * cs, oy = boardY + o.Cell / p.Width * cs;
                    bool across = o.Side == Side.Top || o.Side == Side.Bottom;
                    int sx = o.Side == Side.Left ? boardX - gap - EdgeStrip : o.Side == Side.Right ? boardX + boardW + gap : ox;
                    int sy = o.Side == Side.Top ? boardY - gap - EdgeStrip : o.Side == Side.Bottom ? boardY + boardH + gap : oy;
                    int dash = Math.Max(2, cs / 4);
                    for (int d = 0; d < cs; d += 2 * dash)
                    {
                        int len = Math.Min(dash, cs - d);
                        if (across) c.Fill(sx + d, sy, len, EdgeStrip, Opening);
                        else c.Fill(sx, sy + d, EdgeStrip, len, Opening);
                    }
                }

            // The slots, empty.
            int slotsX = (width - slotsW) / 2;
            for (int s = 0; s < level.SlotCount; s++)
                c.Frame(slotsX + s * (SlotWidth + CrateGap), slotsY, SlotWidth, SlotHeight, 2, SlotLine);

            // The tray: every crate, front row on top.
            int trayX = (width - trayW) / 2;
            for (int col = 0; col < columns.Length; col++)
                for (int row = 0; row < columns[col].Length; row++)
                {
                    BlockDefinition b = columns[col][row];
                    int x0 = trayX + col * (CrateWidth + CrateGap), y0 = trayY + row * (CrateHeight + CrateGap);
                    byte[] color = Rgb(p.Palette[b.Color]);
                    c.Fill(x0, y0, CrateWidth, CrateHeight, Shade(color, -60));
                    c.Fill(x0 + 2, y0 + 2, CrateWidth - 4, CrateHeight - 4, color);
                    if (b.Quota != null)
                    {
                        // A multi-color crate (Task 45): one band per color, in its order.
                        int inner = CrateWidth - 4, n = b.Quota.Length;
                        for (int j = 0; j < n; j++)
                        {
                            int bx = x0 + 2 + inner * j / n, bw = inner * (j + 1) / n - inner * j / n;
                            c.Fill(bx, y0 + 2, bw, CrateHeight - 4, Rgb(p.Palette[b.Quota[j].Color]));
                        }
                    }
                    c.Fill(x0 + 2, y0 + 2, CrateWidth - 4, 2, Shade(color, 45));
                    string count = b.Count.ToString(CultureInfo.InvariantCulture);
                    int tw = PixelFont.Width(count) * 2;
                    c.Text(count, x0 + (CrateWidth - tw) / 2, y0 + (CrateHeight - PixelFont.GlyphHeight * 2) / 2, 2, Title, new byte[] { 0x1c, 0x22, 0x2c });
                }
            return new RgbaImage(width, height, c.Pixels);
        }

        /// <summary>
        /// A level's difficulties side by side (docs/levels): each drawn by <see cref="Render"/> with the difficulty's
        /// name after the level's, top-aligned, in the order given (Easy first).
        /// </summary>
        public static RgbaImage Sheet(IReadOnlyList<LevelDefinition> levels, IReadOnlyList<string> names, string boardColor = null)
        {
            if (levels == null || levels.Count == 0) throw new ArgumentException("at least one level", nameof(levels));
            var panels = new List<RgbaImage>();
            for (int i = 0; i < levels.Count; i++)
            {
                LevelDefinition named = levels[i].DeepCopy();
                string name = names != null && i < names.Count ? names[i] : null;
                if (!string.IsNullOrEmpty(name)) named.Name = (named.Name ?? named.LevelId) + " - " + name;
                panels.Add(Render(named, boardColor));
            }
            int width = Margin, height = 0;
            foreach (RgbaImage p in panels)
            {
                width += p.Width + Margin;
                height = Math.Max(height, p.Height);
            }
            var c = new Canvas(width, height);
            c.Fill(0, 0, width, height, Background);
            int x = Margin;
            foreach (RgbaImage p in panels)
            {
                // A thin line between the panels.
                if (x > Margin) c.Fill(x - Margin / 2 - 1, Margin, 2, height - 2 * Margin, SlotLine);
                for (int y = 0; y < p.Height; y++)
                    Buffer.BlockCopy(p.Rgba, y * p.Width * 4, c.Pixels, (y * width + x) * 4, p.Width * 4);
                x += p.Width + Margin;
            }
            return new RgbaImage(width, height, c.Pixels);
        }

        /// <summary>The line under the name: difficulty, size, cubes, colors, slots, open edges.</summary>
        public static string Describe(LevelDefinition level)
        {
            int cubes = level.CubeCount;
            int stacked = cubes - level.Picture.CubeCount;
            string edges = OpenEdgesJson.ToJson(level.Edges);
            string head = level.DifficultyMetadata != null
                ? string.Format(CultureInfo.InvariantCulture, "{0} · WIN {1}% · ", level.DifficultyMetadata.Label.ToString().ToUpperInvariant(),
                    Math.Round(level.DifficultyMetadata.WinRate * 100))
                : "";
            return head + string.Format(CultureInfo.InvariantCulture, "{0}x{1} · {2} CUBES · {3} COLORS · {4} SLOTS · EDGES {5}",
                level.Picture.Width, level.Picture.Height, cubes, level.Picture.Palette.Length, level.SlotCount, edges.ToUpperInvariant())
                + (stacked > 0 ? string.Format(CultureInfo.InvariantCulture, " · {0} STACKED", stacked) : "")
                + (RoadCount(level) > 0 ? string.Format(CultureInfo.InvariantCulture, " · {0} ROADS", RoadCount(level)) : "")
                + (level.CargoCapacity() > 1 ? string.Format(CultureInfo.InvariantCulture, " · CARGO x{0}", level.CargoCapacity()) : "")
                + (level.Challenge() != null ? string.Format(CultureInfo.InvariantCulture, " · BUDGET {0}", level.Challenge().Budget) : "");
        }

        /// <summary>The level's road openings (Task 47), when it turns them on.</summary>
        static int RoadCount(LevelDefinition level)
        {
            if (level.Rules == null || !level.Rules.Has(Mechanics.RoadsName) || level.Rules.Roads?.Openings == null) return 0;
            return level.Rules.Roads.Openings.Length;
        }

        /// <summary>
        /// The mechanics' cells (Task 59): '?' on a mystery cube, its layers on an iced one, 'K' on a key cube, 'L' on a locked
        /// cube, a frame with 'L' on a gate. Cells too small for a letter get a dot. Nothing on a classic level.
        /// </summary>
        static void Marks(Canvas c, LevelDefinition level, int boardX, int boardY, int cs)
        {
            LevelRules rules = level.Rules;
            if (rules == null) return;
            int width = level.Picture.Width, cells = level.Picture.Cells.Length;
            void Mark(int cell, string letter)
            {
                if (cell < 0 || cell >= cells) return;
                int x = boardX + cell % width * cs, y = boardY + cell / width * cs;
                int scale = cs / (PixelFont.GlyphHeight + 2);
                if (scale < 1)
                {
                    int d = Math.Max(2, cs / 3);
                    c.Fill(x + (cs - d) / 2 - 1, y + (cs - d) / 2 - 1, d + 2, d + 2, MarkLine);
                    c.Fill(x + (cs - d) / 2, y + (cs - d) / 2, d, d, Title);
                    return;
                }
                c.Text(letter, x + (cs - PixelFont.GlyphWidth * scale) / 2, y + (cs - PixelFont.GlyphHeight * scale) / 2, scale, Title, MarkLine);
            }
            if (rules.Has(Mechanics.MysteryName) && rules.Mystery?.Cubes != null)
                foreach (MysteryCubeDefinition m in rules.Mystery.Cubes) if (m != null) Mark(m.Cell, "?");
            if (rules.Has(Mechanics.IceName) && rules.Ice?.Cubes != null)
                foreach (IceCubeDefinition m in rules.Ice.Cubes) if (m != null) Mark(m.Cell, m.Layers.ToString(CultureInfo.InvariantCulture));
            if (!rules.Has(Mechanics.KeysName) || rules.Keys == null) return;
            foreach (LockDefinition m in rules.Keys.Locks ?? new LockDefinition[0])
            {
                if (m == null || m.Cell < 0 || m.Cell >= cells) continue;
                if (level.Picture.Cells[m.Cell] == Cells.Empty)
                    c.Frame(boardX + m.Cell % width * cs, boardY + m.Cell / width * cs, cs, cs, Math.Max(1, cs / 8), MarkLine);
                if (rules.Keys.KeyAt(m.Cell) == null) Mark(m.Cell, "L");
            }
            foreach (KeyCubeDefinition m in rules.Keys.Cubes ?? new KeyCubeDefinition[0]) if (m != null) Mark(m.Cell, "K");
        }

        static void Cube(Canvas c, int x, int y, int cs, byte[] color)
        {
            c.Fill(x, y, cs, cs, color);
            if (cs < 8) return;
            c.Fill(x, y, cs, 1, Shade(color, 50));
            c.Fill(x, y, 1, cs, Shade(color, 30));
            c.Fill(x, y + cs - 1, cs, 1, Shade(color, -55));
            c.Fill(x + cs - 1, y, 1, cs, Shade(color, -40));
        }

        static byte[] Rgb(string hex)
        {
            if (hex == null || hex.Length != 7 || hex[0] != '#') return new byte[] { 0xff, 0x00, 0xff };
            int v = int.Parse(hex.Substring(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            return new[] { (byte)(v >> 16), (byte)(v >> 8), (byte)v };
        }

        static byte[] Shade(byte[] c, int by) => new[] { Clamp(c[0] + by), Clamp(c[1] + by), Clamp(c[2] + by) };
        static byte Clamp(int v) => (byte)Math.Max(0, Math.Min(255, v));

        sealed class Canvas
        {
            readonly int width, height;
            public readonly byte[] Pixels;

            public Canvas(int width, int height)
            {
                this.width = width;
                this.height = height;
                Pixels = new byte[width * height * 4];
            }

            public void Fill(int x, int y, int w, int h, byte[] rgb)
            {
                int x0 = Math.Max(0, x), y0 = Math.Max(0, y), x1 = Math.Min(width, x + w), y1 = Math.Min(height, y + h);
                for (int yy = y0; yy < y1; yy++)
                    for (int xx = x0; xx < x1; xx++)
                    {
                        int o = (yy * width + xx) * 4;
                        Pixels[o] = rgb[0];
                        Pixels[o + 1] = rgb[1];
                        Pixels[o + 2] = rgb[2];
                        Pixels[o + 3] = 255;
                    }
            }

            public void Frame(int x, int y, int w, int h, int t, byte[] rgb)
            {
                Fill(x, y, w, t, rgb);
                Fill(x, y + h - t, w, t, rgb);
                Fill(x, y, t, h, rgb);
                Fill(x + w - t, y, t, h, rgb);
            }

            /// <summary>Text at a scale, with a one-pixel outline when <paramref name="outline"/> is given.</summary>
            public void Text(string text, int x, int y, int scale, byte[] rgb, byte[] outline)
            {
                for (int pass = outline == null ? 1 : 0; pass < 2; pass++)
                    for (int i = 0; i < text.Length; i++)
                    {
                        int gx = x + i * (PixelFont.GlyphWidth + PixelFont.Spacing) * scale;
                        for (int py = 0; py < PixelFont.GlyphHeight; py++)
                            for (int px = 0; px < PixelFont.GlyphWidth; px++)
                            {
                                if (!PixelFont.Pixel(text[i], px, py)) continue;
                                if (pass == 0) Fill(gx + px * scale - 1, y + py * scale - 1, scale + 2, scale + 2, outline);
                                else Fill(gx + px * scale, y + py * scale, scale, scale, rgb);
                            }
                    }
            }
        }
    }
}
