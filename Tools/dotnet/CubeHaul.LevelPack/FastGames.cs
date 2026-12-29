using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using CubeHaul.Domain;
using CubeHaul.Levels;
using CubeHaul.Levels.Generation;

namespace CubeHaul.LevelPack
{
    /// <summary>
    /// The random and the greedy player's games on one classic picture and its open edges, many times over: the same games,
    /// tick for tick, as <see cref="RandomPlayer"/> and <see cref="GreedySolver"/> play with the game's own engine, but
    /// several times faster. Only for looking for trays (Program.Tiers plays tens of thousands of games a level): the tray
    /// chosen is built, measured and written by the game's own code, which must agree (at the end of Program.FindTray).
    ///
    /// The faster parts, none of which changes a result: a cube's drive is one integer (cells in, then the road in halves),
    /// the board has a border whose open sides are ready-made ways in, and each colour's reachable cubes are a bit per
    /// cell, so the lowest row's are looked at and no others. A starting board is made once and copied for each game.
    /// Not thread safe: one for each thread. No mechanics (Tasks 42–48).
    /// </summary>
    sealed unsafe class FastGames
    {
        const int StepBits = 10;
        const int Step = 1 << StepBits; // one cell further in outweighs any road (at most w + 2h + w halves)
        const int Closed = int.MaxValue / 2;
        const sbyte Wall = -2;              // a border cell; Cells.Empty is -1
        const int ClaimedBit = 64;          // colour | ClaimedBit: a truck is on its way

        readonly int w, h, stride, colors;
        // Pinned arrays, read through pointers (the bounds checks were a third of the time); the "0" ones are the start.
        readonly int* key, key0;            // the drive to an open cell (Closed: not open)
        readonly sbyte* cell, cell0;        // colour, claimed colour, empty or wall
        readonly ulong* rows, rows0;        // [colour * h + y]: its reachable cubes in the row
        readonly int* reach, reach0, low, low0, left, left0;
        readonly int* stack, queue, rowOf, columnOf;
        readonly List<Array> pinned = new List<Array>();
        readonly int cells, queueLength;
        readonly int[] claimedCells = new int[16];
        int remaining, remaining0;

        // The tray (one array for all columns) and the slots.
        int columns;
        int[] trayColor = new int[0], trayCount = new int[0], columnStart = new int[0], columnEnd = new int[0], front = new int[0];
        readonly int[] slotColor = new int[16], slotCount = new int[16];
        int slots, slotsFree;

        public static bool Supports(PictureDefinition p, int slotCount) => p.Width <= 64 && p.Palette.Length < ClaimedBit && slotCount <= 16;

        public FastGames(PictureDefinition picture, OpenEdges edges)
        {
            w = picture.Width;
            h = picture.Height;
            stride = w + 2;
            colors = picture.Palette.Length;
            int n = cells = stride * (h + 2);
            key = Pin<int>(n);
            key0 = Pin<int>(n);
            cell = Pin<sbyte>(n);
            cell0 = Pin<sbyte>(n);
            rows = Pin<ulong>(colors * h);
            rows0 = Pin<ulong>(colors * h);
            reach = Pin<int>(colors);
            reach0 = Pin<int>(colors);
            low = Pin<int>(colors);
            low0 = Pin<int>(colors);
            left = Pin<int>(colors);
            left0 = Pin<int>(colors);
            stack = Pin<int>(n);
            rowOf = Pin<int>(n);
            columnOf = Pin<int>(n);
            queueLength = 64 * n;
            queue = Pin<int>(queueLength + 4);
            for (int i = 0; i < n; i++)
            {
                key[i] = Closed;
                cell[i] = Wall;
                rowOf[i] = i / stride - 1;
                columnOf[i] = i % stride - 1;
            }
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int c = picture.Cells[y * w + x];
                    cell[At(x, y)] = (sbyte)c;
                    if (c == Cells.Empty) continue;
                    left[c]++;
                    remaining++;
                }
            // The border's open sides: a cell next to one is 0 cells in, after that side's road.
            for (int x = 0; x < w; x++)
            {
                key[At(x, h)] = Math.Abs(2 * x + 1 - w) - Step;
                if (edges == OpenEdges.All) key[At(x, -1)] = w + 2 * h + Math.Min(2 * x + 1, 2 * w - 2 * x - 1) - Step;
            }
            if (edges != OpenEdges.Bottom)
                for (int y = 0; y < h; y++)
                    key[At(-1, y)] = key[At(w, y)] = w + 2 * (h - y) - 1 - Step;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int i = At(x, y);
                    if (cell[i] == Cells.Empty && key[i] == Closed && Exposed(i)) Open(i);
                }
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int i = At(x, y);
                    if (cell[i] >= 0 && Exposed(i)) AddReachable(i, cell[i]);
                }
            Copy(key, key0, cells);
            Copy(cell, cell0, cells);
            Copy(rows, rows0, colors * h);
            Copy(reach, reach0, colors);
            Copy(low, low0, colors);
            Copy(left, left0, colors);
            remaining0 = remaining;
        }

        T* Pin<T>(int length) where T : unmanaged
        {
            T[] array = GC.AllocateArray<T>(length, pinned: true);
            pinned.Add(array);
            return (T*)Unsafe.AsPointer(ref System.Runtime.InteropServices.MemoryMarshal.GetArrayDataReference(array));
        }

        static void Copy<T>(T* from, T* to, int count) where T : unmanaged => new ReadOnlySpan<T>(from, count).CopyTo(new Span<T>(to, count));

        int At(int x, int y) => (y + 1) * stride + x + 1;

        bool Exposed(int i) => key[i - 1] < Closed || key[i + 1] < Closed || key[i - stride] < Closed || key[i + stride] < Closed;

        /// <summary>The tray the next games are played with.</summary>
        public void SetTray(TrayDefinition tray, int slotCount)
        {
            slots = slotCount;
            columns = tray.Columns.Length;
            int n = 0;
            foreach (BlockDefinition[] c in tray.Columns) n += c.Length;
            if (trayColor.Length < n)
            {
                trayColor = new int[n * 2];
                trayCount = new int[n * 2];
            }
            if (columnStart.Length < columns)
            {
                columnStart = new int[columns];
                columnEnd = new int[columns];
                front = new int[columns];
            }
            int at = 0;
            for (int c = 0; c < columns; c++)
            {
                columnStart[c] = at;
                foreach (BlockDefinition b in tray.Columns[c])
                {
                    trayColor[at] = b.Color;
                    trayCount[at++] = b.Count;
                }
                columnEnd[c] = at;
            }
        }

        void Reset()
        {
            Copy(key0, key, cells);
            Copy(cell0, cell, cells);
            Copy(rows0, rows, colors * h);
            for (int c = 0; c < colors; c++)
            {
                reach[c] = reach0[c];
                low[c] = low0[c];
                left[c] = left0[c];
            }
            remaining = remaining0;
            for (int c = 0; c < columns; c++) front[c] = columnStart[c];
            for (int s = 0; s < slots; s++) slotColor[s] = -1;
            slotsFree = slots;
        }

        /// <summary>One careless game (<see cref="RandomPlayer.Play"/>): true if won.</summary>
        public bool PlayRandom(long seed)
        {
            Reset();
            uint a = unchecked((uint)seed);
            Span<int> open = stackalloc int[columns];
            while (true)
            {
                int taps = 0;
                while (slotsFree > 0)
                {
                    int n = 0;
                    for (int c = 0; c < columns; c++)
                        if (front[c] < columnEnd[c]) open[n++] = c;
                    if (n == 0) break;
                    unchecked
                    {
                        a += 0x6d2b79f5;
                        uint t = a;
                        t = (t ^ (t >> 15)) * (t | 1);
                        t ^= t + (t ^ (t >> 7)) * (t | 61);
                        t ^= t >> 14;
                        Tap(open[(int)(((ulong)t * (uint)n) >> 32)]);
                    }
                    taps++;
                    if (slotsFree == 0 && Stuck()) return false;
                }
                int sent = StepOnce();
                if (remaining == 0) return true;
                if (slotsFree == 0 && Stuck()) return false;
                if (sent == 0 && taps == 0) return false;
            }
        }

        /// <summary>The greedy player's game (<see cref="GreedySolver.Solve(GameEngine, int, List{SolutionTap}, System.Threading.CancellationToken)"/>): true if won.</summary>
        public bool PlayGreedy()
        {
            Reset();
            for (int ticks = 0; ticks < GreedySolver.DefaultMaxTicks; ticks++)
            {
                while (slotsFree > 0)
                {
                    int c = ChooseTap(false);
                    if (c < 0) break;
                    Tap(c);
                    if (slotsFree == 0 && Stuck()) return false;
                }
                int sent = StepOnce();
                if (remaining == 0) return true;
                if (slotsFree == 0 && Stuck()) return false;
                if (sent > 0) continue;
                int forced = slotsFree > 0 ? ChooseTap(true) : -1;
                if (forced < 0) return false;
                Tap(forced);
                if (slotsFree == 0 && Stuck()) return false;
            }
            return false;
        }

        int ChooseTap(bool force)
        {
            int best = -1;
            double bestScore = double.NegativeInfinity;
            for (int c = 0; c < columns; c++)
            {
                if (front[c] == columnEnd[c]) continue;
                int color = trayColor[front[c]];
                if (!force && reach[color] == 0) continue;
                int same = 0;
                for (int s = 0; s < slots; s++)
                    if (slotColor[s] == color) same++;
                double score = reach[color] / (1.0 + same) + (force ? left[color] * 1e-3 : 0);
                if (score > bestScore)
                {
                    bestScore = score;
                    best = c;
                }
            }
            return best;
        }

        void Tap(int column)
        {
            int s = 0;
            while (slotColor[s] >= 0) s++;
            int at = front[column]++;
            slotColor[s] = trayColor[at];
            slotCount[s] = trayCount[at];
            slotsFree--;
        }

        /// <summary>Every slot is taken (the caller has looked) and none can send a truck; none is out between steps.</summary>
        bool Stuck()
        {
            for (int s = 0; s < slots; s++)
                if (reach[slotColor[s]] > 0) return false;
            return true;
        }

        /// <summary>A step (<see cref="GameEngine.StepQuietly"/>): each slot sends a truck, then each truck collects its cube.</summary>
        int StepOnce()
        {
            int sent = 0;
            for (int s = 0; s < slots; s++)
            {
                int color = slotColor[s];
                if (color < 0 || reach[color] == 0) continue;
                int i = PickTarget(color, out int row, out int x);
                rows[row] &= ~(1UL << x);
                reach[color]--;
                cell[i] = (sbyte)(color | ClaimedBit);
                claimedCells[sent++] = i;
                left[color]--;
                if (--slotCount[s] == 0)
                {
                    slotColor[s] = -1;
                    slotsFree++;
                }
            }
            for (int k = 0; k < sent; k++) Open(claimedCells[k]);
            remaining -= sent;
            return sent;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        int WayIn(int i) => Math.Min(Math.Min(key[i - 1], key[i + 1]), Math.Min(key[i - stride], key[i + stride])) + Step;

        /// <summary>The reachable cube of the colour in the lowest row, then the shortest drive, then the leftmost.</summary>
        int PickTarget(int color, out int row, out int x)
        {
            int top = color * h, y = low[color];
            while (rows[top + y] == 0) y--;
            low[color] = y;
            row = top + y;
            ulong bits = rows[row];
            x = BitOperations.TrailingZeroCount(bits);
            int first = At(0, y);
            bits &= bits - 1;
            if (bits == 0) return first + x;
            int best = Drive(WayIn(first + x));
            while (bits != 0)
            {
                int c = BitOperations.TrailingZeroCount(bits);
                bits &= bits - 1;
                int d = Drive(WayIn(first + c));
                if (d >= best) continue;
                best = d;
                x = c;
            }
            return first + x;
        }

        /// <summary>Cells in plus road, in halves.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        static int Drive(int wayIn) => 2 * (wayIn >> StepBits) + (wayIn & (Step - 1));

        void AddReachable(int i, int color)
        {
            int y = rowOf[i], row = color * h + y;
            ulong bit = 1UL << columnOf[i];
            if ((rows[row] & bit) != 0) return;
            rows[row] |= bit;
            reach[color]++;
            if (y > low[color]) low[color] = y;
        }

        /// <summary>The cell is empty now, and open with every empty cell it touches: their cubes come within reach, drives get shorter.</summary>
        void Open(int start)
        {
            cell[start] = (sbyte)Cells.Empty;
            // The first cell's way in is known; the others' come from it (or from an open side of their own).
            int size = 1, queued = 0;
            stack[0] = start;
            key[start] = WayIn(start);
            queue[queued++] = start;
            while (size > 0)
            {
                int i = stack[--size];
                Visit(i - 1, ref size, ref queued);
                Visit(i + 1, ref size, ref queued);
                Visit(i - stride, ref size, ref queued);
                Visit(i + stride, ref size, ref queued);
            }
            for (int q = 0; q < queued; q++)
            {
                if (queued > queueLength) throw new InvalidOperationException("the drives do not settle");
                int u = queue[q], k = key[u] + Step;
                if (Shorter(u - 1, k)) queue[queued++] = u - 1;
                if (Shorter(u + 1, k)) queue[queued++] = u + 1;
                if (Shorter(u - stride, k)) queue[queued++] = u - stride;
                if (Shorter(u + stride, k)) queue[queued++] = u + stride;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        void Visit(int n, ref int size, ref int queued)
        {
            int c = cell[n];
            if (c >= 0)
            {
                if ((c & ClaimedBit) == 0) AddReachable(n, c);
            }
            else if (c == Cells.Empty && key[n] == Closed)
            {
                key[n] = Math.Min(WayIn(n), Closed - 1);
                stack[size++] = n;
                queue[queued++] = n;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        bool Shorter(int n, int k)
        {
            if (cell[n] != Cells.Empty || key[n] == Closed || k >= key[n]) return false;
            key[n] = k;
            return true;
        }
    }
}
