using System;
using System.Collections.Generic;

namespace CubeHaul.Domain
{
    /// <summary>
    /// The picture being cleared: a port of cube-hunt src/core/board.ts @ 559dfd9, rule for rule.
    ///
    /// Trucks drive in from the open board edges and only through cleared space, so a cell is reachable when it
    /// touches an open edge or an open empty cell: one connected to an open edge through other empty cells. Sealed
    /// transparent cells do not count until a truck can get to them. Cubes are taken row by row from the ramp side,
    /// each row from the middle out: the reachable cube in the lowest row, then the shortest drive from the ramp, then
    /// the lowest index (<see cref="PickTarget"/>).
    ///
    /// Differences from the TypeScript, none of which changes a result (docs/PORTING_PLAN.md §3.2, I-06, I-07):
    /// - The per-color reachable sets are arrays with a position index (add, remove and lookup in constant time,
    ///   iteration without allocating) instead of JavaScript Sets. Nothing depends on their order: PickTarget takes the
    ///   smallest (row, drive, index), and <see cref="ReachableCells"/> returns the cells in ascending order.
    /// - Flood fill, the distance update and <see cref="OpensUp"/> reuse buffers allocated once, and OpensUp starts from
    ///   a list of the claimed cells instead of scanning the whole board. After construction the hot paths
    ///   (PickTarget, Claim, Eat, OpensUp, ReachableCount) allocate nothing.
    /// Road distances are stored as float, like the TypeScript Float32Array, and compared as double.
    ///
    /// Mystery cubes (Task 42, docs/MECHANICS.md) come only with <see cref="BoardRules"/>: a hidden cube is a full cell
    /// like any other, so it blocks the way, but it is in no reachable set, so no truck is sent for it. It is revealed
    /// once, by its rule: when it is first exposed, or when a cube next to it is collected. Its real color is the cell's
    /// value from the start, so every count by color (remaining, trucks) stays as it is; <see cref="IsHidden"/> says
    /// whether a view may show it. Without rules (a classic board) none of this exists and nothing changes.
    ///
    /// Iced cubes (Task 43) likewise block the way and are in no reachable set while any ice is left. Each collection
    /// (<see cref="Eat"/>) of a cube right next to one (left, right, above, below; not diagonal, and not a mere
    /// <see cref="Claim"/>) takes one layer off it, at most one per collection. Once the last layer is gone it is an
    /// ordinary cube, next to the cell just cleared, so it is reachable at once. Melting adds and removes nothing: the cube
    /// and its color were counted from the start. Every layer lost is logged in order (<see cref="CrackCount"/>).
    ///
    /// Keys and locks (Task 44): a key cube is an ordinary cube that holds a key. Collecting it (<see cref="Eat"/>; a claim
    /// is not enough) earns the key, once, and opens every lock of that key, in the level's order. A lock on a cube makes
    /// it a locked cube: it blocks the way and is in no reachable set, but its color is counted from the start (its truck
    /// waits in the tray). A lock on an empty cell is a gate: a wall that open space, flood fill and trucks do not pass,
    /// with no color. Once open, a locked cube is an ordinary cube (reachable if exposed) and a gate an ordinary empty
    /// cell (open at once if it touches an open edge or open space). Opening only ever adds open space, so a route already
    /// driven stays valid. Earned keys and opened locks are logged in order (<see cref="EarnedCount"/>,
    /// <see cref="OpenedCount"/>).
    ///
    /// Stacked cubes (Task 46): a cell may hold two cubes, one on top of the other. <see cref="Cell"/> is always the color
    /// of the cube a truck can take there (the top one while there are two); <see cref="UnderOf"/> the one under it.
    /// Collecting the top cube (<see cref="Eat"/>) uncovers the one under it: the cell stays full, so it still blocks the
    /// way and opens nothing, and that cube is reachable at once (the cell was reachable a moment ago, and open space
    /// never closes). Both cubes count from the start (remaining, by color), so the tray carries a truck for each.
    /// Uncovered cubes are logged in order (<see cref="UncoveredCount"/>). A cell has at most two cubes; stacks are not
    /// combined with the other rules yet.
    ///
    /// Road openings (Task 47, docs/ROADS.md): a boundary cell's side that the level's edges leave walled can open during
    /// play, for good, when its condition is met: a set cube is collected (<see cref="Eat"/>; a claim is not enough) or a
    /// set key is earned. Opening is atomic and deterministic: in one call, in the level's order, the side joins
    /// <see cref="OpenSides"/>, the cell (empty: with whatever space it seals off; a cube: exposed) opens up and the drives
    /// are updated, and <see cref="RoadVersion"/> goes up by one. Like a gate, it only adds ways in, so a route already
    /// planned stays valid. Openings opened are logged in order (<see cref="RoadOpenedCount"/>). They combine with keys
    /// only.
    ///
    /// Not thread-safe (shared scratch buffers); use one Board per thread.
    /// </summary>
    public sealed class Board
    {
        const int Unreached = 1 << 30;

        readonly int width;
        readonly int height;
        readonly int colorCount;
        readonly OpenEdges edges;
        readonly int[] cells;
        /// <summary>1 for empty cells connected to an open edge (only ever goes 0 -> 1).</summary>
        readonly byte[] open;
        /// <summary>1 for cubes a truck has been sent for but has not picked up yet.</summary>
        readonly byte[] claimed;
        /// <summary>For open cells, along their best way in from the ramp: cells driven inside the field (0 = on the edge)…</summary>
        readonly int[] depth;
        /// <summary>…and the road distance (in cells) before that.</summary>
        readonly float[] road;

        // Reachable cubes per color: reachItems[c][0..reachCount[c]); reachPos[cell] = its index in its color's list, or -1.
        readonly int[][] reachItems;
        readonly int[] reachCount;
        readonly int[] reachPos;
        readonly int[] remainingByColor;

        // Claimed cells, for OpensUp: claimedItems[0..pending); claimedPos[cell] = index or -1.
        readonly int[] claimedItems;
        readonly int[] claimedPos;

        int remaining;
        int pending;

        // Mystery cubes (Task 42): null on a board without them. hidden[cell] = the MysteryReveal rule of a cube still
        // hidden, 0 (None) otherwise; revealed[0..revealedCount) = the cells revealed so far, in order.
        readonly byte[] hidden;
        readonly int[] revealed;
        int revealedCount;
        int hiddenCount;

        // Iced cubes (Task 43): null on a board without them. ice[cell] = layers left (0 = no ice); the layers lost so far,
        // in order: crackCell[k] lost one and had crackLeft[k] left.
        readonly byte[] ice;
        readonly int[] crackCell;
        readonly byte[] crackLeft;
        int crackCount;
        int icedCount;

        // Keys and locks (Task 44): null on a board without them. keyOf[cell] = the key its cube holds, -1 for none, and
        // keyLocks[key] = that key's lock cells in the level's order (both fixed, shared by copies); lockOf[cell] = the key
        // of a lock still closed on it, -1 for none (on a cube: locked; on an empty cell: a gate). Earned keys
        // (earnedKey/earnedCell) and opened locks (openedCell/openedKey) are logged in order.
        readonly int[] keyOf;
        readonly int[][] keyLocks;
        readonly int[] lockOf;
        readonly bool[] earned;
        readonly int[] earnedKey;
        readonly int[] earnedCell;
        readonly int[] openedCell;
        readonly int[] openedKey;
        readonly int[] keyStamp;
        int earnedCount;
        int openedCount;
        int lockedCount;
        int keyMark;

        // Stacked cubes (Task 46): null on a board without them. under[cell] = the color of the cube under the cell's cube,
        // Cells.Empty for none (a single cube, or already uncovered); uncovered[0..uncoveredCount) = the cells whose top
        // cube was collected, in order, and uncoveredColor the color then on top.
        readonly int[] under;
        readonly int[] uncovered;
        readonly int[] uncoveredColor;
        int uncoveredCount;
        int stackedCount;

        // Road openings (Task 47): null on a board without them. roadCell/roadSide/roadCollect/roadKey[k] = opening k in the
        // level's order and collectTrigger[cell] = some opening waits for that cube's collection (all fixed, shared by
        // copies); extraSides[cell] = the sides opened on it so far (a SideMask), roadOpen[k] = opening k is open, and
        // roadLog[0..roadOpenedCount) = the openings opened, in order.
        readonly int[] roadCell;
        readonly Side[] roadSide;
        readonly int[] roadCollect;
        readonly int[] roadKey;
        readonly bool[] collectTrigger;
        readonly byte[] extraSides;
        readonly bool[] roadOpen;
        readonly int[] roadLog;
        int roadOpenedCount;

        // Scratch, reused by Flood / UpdateDepths / OpensUp.
        readonly int[] stack;
        readonly int[] opened;
        readonly List<int> queue;
        readonly int[] seen;
        int seenStamp;
        int stackSize;
        int openedSize;

        /// <param name="width">Board width in cells.</param>
        /// <param name="height">Board height in cells.</param>
        /// <param name="cells">Row-major, width * height values: <see cref="Cells.Empty"/> or a color 0..colorCount-1. Copied.</param>
        /// <param name="colorCount">Palette size.</param>
        /// <param name="edges">Which edges trucks drive in from.</param>
        public Board(int width, int height, int[] cells, int colorCount, OpenEdges edges = OpenEdges.All)
            : this(width, height, cells, colorCount, edges, null)
        {
        }

        /// <param name="width">Board width in cells.</param>
        /// <param name="height">Board height in cells.</param>
        /// <param name="cells">Row-major, width * height values: <see cref="Cells.Empty"/> or a color 0..colorCount-1. Copied.</param>
        /// <param name="colorCount">Palette size.</param>
        /// <param name="edges">Which edges trucks drive in from.</param>
        /// <param name="rules">The level's extra rules (Task 42), or null / <see cref="BoardRules.Classic"/> for none.</param>
        public Board(int width, int height, int[] cells, int colorCount, OpenEdges edges, BoardRules rules)
        {
            if (width < 1 || height < 1) throw new ArgumentOutOfRangeException(nameof(width), "the board needs at least one cell");
            if (cells == null) throw new ArgumentNullException(nameof(cells));
            if (cells.Length != width * height) throw new ArgumentException($"{cells.Length} cells for a {width}x{height} board", nameof(cells));
            if (colorCount < 0) throw new ArgumentOutOfRangeException(nameof(colorCount));
            if (!Enum.IsDefined(typeof(OpenEdges), edges)) throw new ArgumentOutOfRangeException(nameof(edges));

            int n = cells.Length;
            this.width = width;
            this.height = height;
            this.colorCount = colorCount;
            this.edges = edges;
            this.cells = (int[])cells.Clone();
            open = new byte[n];
            claimed = new byte[n];
            depth = new int[n];
            road = new float[n];
            for (int i = 0; i < n; i++)
            {
                depth[i] = Unreached;
                road[i] = float.PositiveInfinity;
            }

            remainingByColor = new int[colorCount];
            for (int i = 0; i < n; i++)
            {
                int c = this.cells[i];
                if (c == Cells.Empty) continue;
                if (c < 0 || c >= colorCount) throw new ArgumentException($"cell {i} has color {c}, outside 0..{colorCount - 1}", nameof(cells));
                remainingByColor[c]++;
            }
            if (rules != null && rules.Stacked.Count > 0)
            {
                // Not combined yet (docs/MECHANICS.md): a level has stacks or another rule.
                if (rules.Mystery.Count > 0 || rules.Ice.Count > 0 || rules.Keys.Count > 0 || rules.Locks.Count > 0)
                    throw new ArgumentException("stacked cubes cannot be combined with mystery, ice or keys yet", nameof(rules));
                under = new int[n];
                for (int i = 0; i < n; i++) under[i] = Cells.Empty;
                uncovered = new int[rules.Stacked.Count];
                uncoveredColor = new int[rules.Stacked.Count];
                foreach (StackedCube s in rules.Stacked)
                {
                    if (s.Cell < 0 || s.Cell >= n) throw new ArgumentException($"stacked cube under cell {s.Cell}, outside 0..{n - 1}", nameof(rules));
                    if (this.cells[s.Cell] == Cells.Empty) throw new ArgumentException($"stacked cube under cell {s.Cell}, which has no cube on top", nameof(rules));
                    if (s.Color < 0 || s.Color >= colorCount) throw new ArgumentException($"the cube under cell {s.Cell} has color {s.Color}, outside 0..{colorCount - 1}", nameof(rules));
                    if (under[s.Cell] != Cells.Empty) throw new ArgumentException($"cell {s.Cell} has two cubes under it", nameof(rules));
                    under[s.Cell] = s.Color;
                    remainingByColor[s.Color]++;
                    stackedCount++;
                }
            }
            reachItems = new int[colorCount][];
            for (int c = 0; c < colorCount; c++) reachItems[c] = new int[remainingByColor[c]];
            reachCount = new int[colorCount];
            reachPos = new int[n];
            claimedItems = new int[n];
            claimedPos = new int[n];
            for (int i = 0; i < n; i++)
            {
                reachPos[i] = -1;
                claimedPos[i] = -1;
            }

            stack = new int[n];
            opened = new int[n];
            queue = new List<int>(4 * n);
            seen = new int[n];

            if (rules != null && rules.Mystery.Count > 0)
            {
                hidden = new byte[n];
                revealed = new int[rules.Mystery.Count];
                foreach (MysteryCube m in rules.Mystery)
                {
                    if (m.Cell < 0 || m.Cell >= n) throw new ArgumentException($"mystery cube at cell {m.Cell}, outside 0..{n - 1}", nameof(rules));
                    if (this.cells[m.Cell] == Cells.Empty) throw new ArgumentException($"mystery cube at cell {m.Cell}, which is empty", nameof(rules));
                    if (m.Reveal != MysteryReveal.Exposed && m.Reveal != MysteryReveal.NeighborCollected)
                        throw new ArgumentException($"mystery cube at cell {m.Cell} has no reveal rule ({m.Reveal})", nameof(rules));
                    if (hidden[m.Cell] != 0) throw new ArgumentException($"cell {m.Cell} is a mystery cube twice", nameof(rules));
                    hidden[m.Cell] = (byte)m.Reveal;
                    hiddenCount++;
                }
            }
            if (rules != null && rules.Ice.Count > 0)
            {
                ice = new byte[n];
                int layers = 0;
                foreach (IceCube c in rules.Ice)
                {
                    if (c.Cell < 0 || c.Cell >= n) throw new ArgumentException($"iced cube at cell {c.Cell}, outside 0..{n - 1}", nameof(rules));
                    if (this.cells[c.Cell] == Cells.Empty) throw new ArgumentException($"iced cube at cell {c.Cell}, which is empty", nameof(rules));
                    if (c.Layers < IceCube.MinLayers || c.Layers > IceCube.MaxLayers)
                        throw new ArgumentException($"iced cube at cell {c.Cell} has {c.Layers} layers, outside {IceCube.MinLayers}..{IceCube.MaxLayers}", nameof(rules));
                    if (ice[c.Cell] != 0) throw new ArgumentException($"cell {c.Cell} is iced twice", nameof(rules));
                    // Not combined yet (docs/MECHANICS.md): a cube is either a mystery or iced.
                    if (hidden != null && hidden[c.Cell] != 0) throw new ArgumentException($"cell {c.Cell} is both a mystery cube and iced", nameof(rules));
                    ice[c.Cell] = (byte)c.Layers;
                    icedCount++;
                    layers += c.Layers;
                }
                crackCell = new int[layers];
                crackLeft = new byte[layers];
            }
            if (rules != null && (rules.Keys.Count > 0 || rules.Locks.Count > 0))
            {
                keyOf = new int[n];
                lockOf = new int[n];
                for (int i = 0; i < n; i++) keyOf[i] = lockOf[i] = -1;
                int keyCount = 0;
                foreach (KeyCube k in rules.Keys)
                {
                    if (k.Cell < 0 || k.Cell >= n) throw new ArgumentException($"key cube at cell {k.Cell}, outside 0..{n - 1}", nameof(rules));
                    if (this.cells[k.Cell] == Cells.Empty) throw new ArgumentException($"key cube at cell {k.Cell}, which is empty", nameof(rules));
                    if (k.Key < 0) throw new ArgumentException($"key cube at cell {k.Cell} holds key {k.Key}", nameof(rules));
                    if (keyOf[k.Cell] >= 0) throw new ArgumentException($"cell {k.Cell} holds two keys", nameof(rules));
                    keyOf[k.Cell] = k.Key;
                    keyCount = Math.Max(keyCount, k.Key + 1);
                }
                var cubeOfKey = new int[keyCount];
                for (int k = 0; k < keyCount; k++) cubeOfKey[k] = -1;
                foreach (KeyCube k in rules.Keys)
                {
                    if (cubeOfKey[k.Key] >= 0) throw new ArgumentException($"key {k.Key} is held by two cubes ({cubeOfKey[k.Key]}, {k.Cell})", nameof(rules));
                    cubeOfKey[k.Key] = k.Cell;
                }
                var lockCount = new int[keyCount];
                foreach (KeyLock l in rules.Locks)
                {
                    if (l.Cell < 0 || l.Cell >= n) throw new ArgumentException($"lock on cell {l.Cell}, outside 0..{n - 1}", nameof(rules));
                    if (l.Key < 0 || l.Key >= keyCount || cubeOfKey[l.Key] < 0) throw new ArgumentException($"the lock on cell {l.Cell} needs key {l.Key}, which no cube holds", nameof(rules));
                    if (lockOf[l.Cell] >= 0) throw new ArgumentException($"cell {l.Cell} is locked twice", nameof(rules));
                    lockOf[l.Cell] = l.Key;
                    lockCount[l.Key]++;
                    lockedCount++;
                }
                keyLocks = new int[keyCount][];
                for (int k = 0; k < keyCount; k++) keyLocks[k] = new int[lockCount[k]];
                Array.Clear(lockCount, 0, keyCount);
                foreach (KeyLock l in rules.Locks) keyLocks[l.Key][lockCount[l.Key]++] = l.Cell;
                // Not combined yet (docs/MECHANICS.md): no key or lock on a mystery or iced cube.
                for (int i = 0; i < n; i++)
                    if ((keyOf[i] >= 0 || lockOf[i] >= 0) && ((hidden != null && hidden[i] != 0) || (ice != null && ice[i] != 0)))
                        throw new ArgumentException($"cell {i} has a key or a lock and is also a mystery or iced cube", nameof(rules));
                earned = new bool[keyCount];
                earnedKey = new int[rules.Keys.Count];
                earnedCell = new int[rules.Keys.Count];
                openedCell = new int[rules.Locks.Count];
                openedKey = new int[rules.Locks.Count];
                keyStamp = new int[keyCount];
            }
            if (rules != null && rules.Roads.Count > 0)
            {
                // Combined with keys only (docs/MECHANICS.md).
                if (rules.Mystery.Count > 0 || rules.Ice.Count > 0 || rules.Stacked.Count > 0)
                    throw new ArgumentException("road openings cannot be combined with mystery, ice or stacked cubes yet", nameof(rules));
                int count = rules.Roads.Count;
                roadCell = new int[count];
                roadSide = new Side[count];
                roadCollect = new int[count];
                roadKey = new int[count];
                collectTrigger = new bool[n];
                extraSides = new byte[n];
                roadOpen = new bool[count];
                roadLog = new int[count];
                for (int k = 0; k < count; k++)
                {
                    RoadOpening o = rules.Roads[k];
                    if (o.Cell < 0 || o.Cell >= n) throw new ArgumentException($"road opening into cell {o.Cell}, outside 0..{n - 1}", nameof(rules));
                    if (!Enum.IsDefined(typeof(Side), o.Side)) throw new ArgumentException($"road opening into cell {o.Cell} has no side ({o.Side})", nameof(rules));
                    if (!OnBoundary(o.Cell, o.Side)) throw new ArgumentException($"cell {o.Cell} is not on the board's {o.Side} edge", nameof(rules));
                    SideMask mask = MaskOf(o.Side);
                    if ((EdgeSides(o.Cell) & mask) != 0) throw new ArgumentException($"the {o.Side} side of cell {o.Cell} is open from the start", nameof(rules));
                    for (int j = 0; j < k; j++)
                        if (roadCell[j] == o.Cell && roadSide[j] == o.Side) throw new ArgumentException($"the {o.Side} side of cell {o.Cell} opens twice", nameof(rules));
                    if ((o.CollectCell >= 0) == (o.Key >= 0))
                        throw new ArgumentException($"road opening into cell {o.Cell} needs exactly one condition (a cube to collect or a key)", nameof(rules));
                    if (o.CollectCell >= 0)
                    {
                        if (o.CollectCell >= n) throw new ArgumentException($"road opening into cell {o.Cell} waits for cell {o.CollectCell}, outside 0..{n - 1}", nameof(rules));
                        if (this.cells[o.CollectCell] == Cells.Empty) throw new ArgumentException($"road opening into cell {o.Cell} waits for cell {o.CollectCell}, which is empty", nameof(rules));
                        collectTrigger[o.CollectCell] = true;
                    }
                    else if (!HoldsKey(o.Key))
                    {
                        throw new ArgumentException($"road opening into cell {o.Cell} waits for key {o.Key}, which no cube holds", nameof(rules));
                    }
                    roadCell[k] = o.Cell;
                    roadSide[k] = o.Side;
                    roadCollect[k] = o.CollectCell;
                    roadKey[k] = o.Key;
                }
            }

            for (int i = 0; i < n; i++)
            {
                if (this.cells[i] == Cells.Empty && open[i] == 0 && !IsGate(i) && OpenSides(i) != SideMask.None) Flood(i);
            }
            for (int i = 0; i < n; i++)
            {
                int c = this.cells[i];
                if (c == Cells.Empty) continue;
                remaining++;
                if (IsExposed(i)) Expose(i);
            }
            remaining += stackedCount;
        }

        /// <summary>A copy of another board as it is now (<see cref="Copy"/>): every cell, claim and reachable set.</summary>
        Board(Board from)
        {
            width = from.width;
            height = from.height;
            colorCount = from.colorCount;
            edges = from.edges;
            cells = (int[])from.cells.Clone();
            open = (byte[])from.open.Clone();
            claimed = (byte[])from.claimed.Clone();
            depth = (int[])from.depth.Clone();
            road = (float[])from.road.Clone();
            reachItems = new int[colorCount][];
            for (int c = 0; c < colorCount; c++) reachItems[c] = (int[])from.reachItems[c].Clone();
            reachCount = (int[])from.reachCount.Clone();
            reachPos = (int[])from.reachPos.Clone();
            remainingByColor = (int[])from.remainingByColor.Clone();
            claimedItems = (int[])from.claimedItems.Clone();
            claimedPos = (int[])from.claimedPos.Clone();
            remaining = from.remaining;
            pending = from.pending;
            hidden = (byte[])from.hidden?.Clone();
            revealed = (int[])from.revealed?.Clone();
            revealedCount = from.revealedCount;
            hiddenCount = from.hiddenCount;
            ice = (byte[])from.ice?.Clone();
            crackCell = (int[])from.crackCell?.Clone();
            crackLeft = (byte[])from.crackLeft?.Clone();
            crackCount = from.crackCount;
            icedCount = from.icedCount;
            keyOf = from.keyOf;
            keyLocks = from.keyLocks;
            lockOf = (int[])from.lockOf?.Clone();
            earned = (bool[])from.earned?.Clone();
            earnedKey = (int[])from.earnedKey?.Clone();
            earnedCell = (int[])from.earnedCell?.Clone();
            openedCell = (int[])from.openedCell?.Clone();
            openedKey = (int[])from.openedKey?.Clone();
            keyStamp = from.keyStamp == null ? null : new int[from.keyStamp.Length];
            earnedCount = from.earnedCount;
            openedCount = from.openedCount;
            lockedCount = from.lockedCount;
            under = (int[])from.under?.Clone();
            uncovered = (int[])from.uncovered?.Clone();
            uncoveredColor = (int[])from.uncoveredColor?.Clone();
            uncoveredCount = from.uncoveredCount;
            stackedCount = from.stackedCount;
            roadCell = from.roadCell;
            roadSide = from.roadSide;
            roadCollect = from.roadCollect;
            roadKey = from.roadKey;
            collectTrigger = from.collectTrigger;
            extraSides = (byte[])from.extraSides?.Clone();
            roadOpen = (bool[])from.roadOpen?.Clone();
            roadLog = (int[])from.roadLog?.Clone();
            roadOpenedCount = from.roadOpenedCount;
            int n = cells.Length;
            stack = new int[n];
            opened = new int[n];
            queue = new List<int>(4 * n);
            seen = new int[n];
        }

        /// <summary>
        /// An independent copy of the board as it is now, claims included (hints, Task 32, look ahead on it). Changing
        /// either one never changes the other. Not part of cube-hunt; it changes no rule.
        /// </summary>
        public Board Copy() => new Board(this);

        /// <summary>
        /// A copy of the board as the player sees it (Task 42): like <see cref="Copy"/>, but the mystery cubes still hidden
        /// stay hidden for good (<see cref="MysteryReveal.Never"/>), because their colors are not known yet. Hints and
        /// the Shuffle look ahead on it, so what they suggest never depends on a color the player has not seen. On a board
        /// with no hidden cube it is the same as <see cref="Copy"/>.
        /// </summary>
        public Board CopyAsSeen()
        {
            var copy = new Board(this);
            if (copy.hidden != null)
                for (int i = 0; i < copy.hidden.Length; i++)
                    if (copy.hidden[i] != 0) copy.hidden[i] = (byte)MysteryReveal.Never;
            return copy;
        }

        public int Width => width;
        public int Height => height;
        public int CellCount => cells.Length;
        public int ColorCount => colorCount;
        public OpenEdges Edges => edges;
        /// <summary>Cubes still on the board, including claimed ones not yet picked up.</summary>
        public int Remaining => remaining;
        /// <summary>How many cubes are claimed but not yet picked up (trucks on their way).</summary>
        public int Pending => pending;

        /// <summary>The cell's color, or <see cref="Cells.Empty"/>.</summary>
        public int Cell(int i) => cells[i];

        /// <summary>Copies the cells into <paramref name="destination"/> (length >= CellCount).</summary>
        public void CopyCells(int[] destination) => Array.Copy(cells, destination, cells.Length);

        /// <summary>
        /// The open board edges this cell lies on (None for interior cells): the level's open edges, and the road openings
        /// opened on it so far (Task 47).
        /// </summary>
        public SideMask OpenSides(int i) => extraSides == null ? EdgeSides(i) : EdgeSides(i) | (SideMask)extraSides[i];

        /// <summary>The level's open edges this cell lies on (cube-hunt's openSides).</summary>
        SideMask EdgeSides(int i)
        {
            int x = i % width;
            int y = i / width;
            SideMask sides = SideMask.None;
            if (y == height - 1) sides |= SideMask.Bottom;
            if (edges != OpenEdges.Bottom)
            {
                if (x == 0) sides |= SideMask.Left;
                if (x == width - 1) sides |= SideMask.Right;
            }
            if (edges == OpenEdges.All && y == 0) sides |= SideMask.Top;
            return sides;
        }

        /// <summary>
        /// Writes the orthogonal neighbors inside the board into <paramref name="output"/> (length >= 4) in cube-hunt's
        /// order: left, right, up, down. Returns how many.
        /// </summary>
        public int Neighbors(int i, int[] output)
        {
            int x = i % width;
            int y = i / width;
            int k = 0;
            if (x > 0) output[k++] = i - 1;
            if (x < width - 1) output[k++] = i + 1;
            if (y > 0) output[k++] = i - width;
            if (y < height - 1) output[k++] = i + width;
            return k;
        }

        /// <summary>Is this an empty cell that trucks can drive through?</summary>
        public bool IsOpen(int i) => open[i] == 1;

        public bool IsClaimed(int i) => claimed[i] == 1;

        /// <summary>Is this cube reachable now (and not claimed)?</summary>
        public bool IsReachable(int i) => reachPos[i] >= 0;

        public int ReachableCount(int color) => color >= 0 && color < colorCount ? reachCount[color] : 0;

        public int RemainingOf(int color) => color >= 0 && color < colorCount ? remainingByColor[color] : 0;

        /// <summary>The board has mystery cubes (Task 42), hidden or revealed.</summary>
        public bool HasMystery => hidden != null;

        /// <summary>
        /// Is this a mystery cube whose color is not shown yet (Task 42)? <see cref="Cell"/> is its real color all the same:
        /// the rules count by it, but a view must not show it.
        /// </summary>
        public bool IsHidden(int i) => hidden != null && hidden[i] != 0;

        /// <summary>The rule that will reveal this hidden cube, or <see cref="MysteryReveal.None"/> if it is not hidden.</summary>
        public MysteryReveal RevealRuleOf(int i) => hidden == null ? MysteryReveal.None : (MysteryReveal)hidden[i];

        /// <summary>Mystery cubes still hidden.</summary>
        public int HiddenCount => hiddenCount;

        /// <summary>The board has iced cubes (Task 43), iced or melted.</summary>
        public bool HasIce => ice != null;

        /// <summary>Layers of ice left on this cell's cube (0 = none: never iced, or melted).</summary>
        public int IceLayers(int i) => ice == null ? 0 : ice[i];

        /// <summary>Is this cube still iced (it blocks, and no truck can be sent for it)?</summary>
        public bool IsIced(int i) => ice != null && ice[i] != 0;

        /// <summary>Cubes still iced.</summary>
        public int IcedCount => icedCount;

        /// <summary>Layers of ice lost so far, from the start of the level; <see cref="CrackAt"/> lists them in order.</summary>
        public int CrackCount => crackCount;

        /// <summary>The <paramref name="k"/>-th layer lost (0 = first): its cell and the layers it had left after.</summary>
        public (int cell, int layersLeft) CrackAt(int k)
        {
            if (k < 0 || k >= crackCount) throw new ArgumentOutOfRangeException(nameof(k));
            return (crackCell[k], crackLeft[k]);
        }

        /// <summary>The board has keys and locks (Task 44), earned and opened or not.</summary>
        public bool HasKeys => keyOf != null;

        /// <summary>How many keys there are (numbered 0..KeyCount-1, each held by one cube).</summary>
        public int KeyCount => earned == null ? 0 : earned.Length;

        /// <summary>The key held by the cube in this cell, or -1: no key, or the cube is collected (its key earned).</summary>
        public int KeyOf(int i) => keyOf == null || cells[i] == Cells.Empty ? -1 : keyOf[i];

        /// <summary>The key of the lock still closed on this cell, or -1 (no lock, or opened).</summary>
        public int LockOf(int i) => lockOf == null ? -1 : lockOf[i];

        /// <summary>Is this a cube still locked (it blocks, and no truck can be sent for it)?</summary>
        public bool IsLocked(int i) => lockOf != null && lockOf[i] >= 0 && cells[i] != Cells.Empty;

        /// <summary>Is this an empty cell with a gate still closed (a wall for open space and trucks)?</summary>
        public bool IsGate(int i) => lockOf != null && lockOf[i] >= 0 && cells[i] == Cells.Empty;

        /// <summary>Has this key been earned (its cube collected)?</summary>
        public bool IsEarned(int key) => earned != null && key >= 0 && key < earned.Length && earned[key];

        /// <summary>Locks (locked cubes and gates) still closed.</summary>
        public int LockedCount => lockedCount;

        /// <summary>Keys earned so far, from the start of the level; <see cref="EarnedAt"/> lists them in order.</summary>
        public int EarnedCount => earnedCount;

        /// <summary>The <paramref name="k"/>-th key earned (0 = first) and the cell of the cube that held it.</summary>
        public (int key, int cell) EarnedAt(int k)
        {
            if (k < 0 || k >= earnedCount) throw new ArgumentOutOfRangeException(nameof(k));
            return (earnedKey[k], earnedCell[k]);
        }

        /// <summary>Locks opened so far, from the start of the level; <see cref="OpenedAt"/> lists them in order.</summary>
        public int OpenedCount => openedCount;

        /// <summary>The <paramref name="k"/>-th lock opened (0 = first): its cell and its key.</summary>
        public (int cell, int key) OpenedAt(int k)
        {
            if (k < 0 || k >= openedCount) throw new ArgumentOutOfRangeException(nameof(k));
            return (openedCell[k], openedKey[k]);
        }

        /// <summary>The cells this key opens, in the level's order (a new array; not for hot paths).</summary>
        public int[] LocksOf(int key)
        {
            if (keyLocks == null || key < 0 || key >= keyLocks.Length) return new int[0];
            return (int[])keyLocks[key].Clone();
        }

        /// <summary>The board has stacked cubes (Task 46), still stacked or uncovered.</summary>
        public bool HasStacked => under != null;

        /// <summary>
        /// The color of the cube under this cell's cube (Task 46), or <see cref="Cells.Empty"/>: a single cube, an empty
        /// cell, or one whose top cube is collected already.
        /// </summary>
        public int UnderOf(int i) => under == null ? Cells.Empty : under[i];

        /// <summary>Are there two cubes in this cell now (Task 46)? Only the top one (<see cref="Cell"/>) can be taken.</summary>
        public bool IsStacked(int i) => under != null && under[i] != Cells.Empty;

        /// <summary>
        /// The layer of the cube a truck can take in this cell (Task 46): <see cref="StackedCube.Top"/> while another is under
        /// it, <see cref="StackedCube.Ground"/> for a single cube, -1 for an empty cell. A cube's identity is (x, y, layer).
        /// </summary>
        public int LayerOf(int i) => cells[i] == Cells.Empty ? -1 : IsStacked(i) ? StackedCube.Top : StackedCube.Ground;

        /// <summary>Cells with two cubes still.</summary>
        public int StackedCount => stackedCount;

        /// <summary>Cubes uncovered so far (their top cube collected), from the start; <see cref="UncoveredAt"/> lists them.</summary>
        public int UncoveredCount => uncoveredCount;

        /// <summary>The <paramref name="k"/>-th cell uncovered (0 = first) and the color of the ground cube it showed.</summary>
        public (int cell, int color) UncoveredAt(int k)
        {
            if (k < 0 || k >= uncoveredCount) throw new ArgumentOutOfRangeException(nameof(k));
            return (uncovered[k], uncoveredColor[k]);
        }

        /// <summary>The board has road openings (Task 47), opened or not.</summary>
        public bool HasRoads => roadCell != null;

        /// <summary>How many road openings the level has (opened or not).</summary>
        public int RoadOpeningCount => roadCell == null ? 0 : roadCell.Length;

        /// <summary>Road opening <paramref name="k"/> in the level's order.</summary>
        public RoadOpening RoadOpeningAt(int k)
        {
            if (k < 0 || k >= RoadOpeningCount) throw new ArgumentOutOfRangeException(nameof(k));
            return new RoadOpening(roadCell[k], roadSide[k], roadCollect[k], roadKey[k]);
        }

        /// <summary>Is road opening <paramref name="k"/> open?</summary>
        public bool IsRoadOpen(int k) => roadOpen != null && k >= 0 && k < roadOpen.Length && roadOpen[k];

        /// <summary>Road openings opened so far, from the start; <see cref="RoadOpenedAt"/> lists them in order.</summary>
        public int RoadOpenedCount => roadOpenedCount;

        /// <summary>The <paramref name="j"/>-th road opening opened (0 = first): its index in the level's order.</summary>
        public int RoadOpenedAt(int j)
        {
            if (j < 0 || j >= roadOpenedCount) throw new ArgumentOutOfRangeException(nameof(j));
            return roadLog[j];
        }

        /// <summary>
        /// The version of the road network (Task 47): 0 at the start, one more for each opening opened. Ways in only ever
        /// get added, so a route planned on an older version is still drivable; anything kept about the network (a
        /// view's road, a debug drawing, a cached plan) is stale once this changes.
        /// </summary>
        public int RoadVersion => roadOpenedCount;

        /// <summary>
        /// Mystery cubes revealed so far, from the start of the level (those exposed from the start included). Each is
        /// revealed once; <see cref="RevealedAt"/> lists them in order, so a listener keeps how many it has seen.
        /// </summary>
        public int RevealedCount => revealedCount;

        /// <summary>The <paramref name="k"/>-th cell revealed (0 = first).</summary>
        public int RevealedAt(int k)
        {
            if (k < 0 || k >= revealedCount) throw new ArgumentOutOfRangeException(nameof(k));
            return revealed[k];
        }

        /// <summary>The reachable cells of one color, in ascending order (a new array; not for hot paths).</summary>
        public int[] ReachableCells(int color)
        {
            if (color < 0 || color >= colorCount) return new int[0];
            var copy = new int[reachCount[color]];
            Array.Copy(reachItems[color], copy, copy.Length);
            Array.Sort(copy);
            return copy;
        }

        /// <summary>
        /// Will a cube of <paramref name="color"/> become reachable once the trucks already sent pick up their cubes?
        /// Each claimed cube, once collected, opens its own cell and any sealed empty space behind it, exposing the
        /// cubes around them.
        /// </summary>
        public bool OpensUp(int color)
        {
            if (pending == 0) return false;
            NextStamp();
            stackSize = 0;
            for (int k = 0; k < pending; k++)
            {
                int c = claimedItems[k];
                seen[c] = seenStamp;
                if (under != null && under[c] != Cells.Empty)
                {
                    // A top cube (Task 46) uncovers the one under it, reachable at once, and opens nothing around it.
                    if (under[c] == color) return true;
                    continue;
                }
                stack[stackSize++] = c;
            }
            if (keyOf != null && OpensUpWithKeys(color)) return true;
            if (roadCell != null && OpensUpWithRoads(color)) return true;
            while (stackSize > 0)
            {
                int j = stack[--stackSize];
                int x = j % width;
                int y = j / width;
                if ((x > 0 && OpensUpVisit(j - 1, color)) || (x < width - 1 && OpensUpVisit(j + 1, color)) ||
                    (y > 0 && OpensUpVisit(j - width, color)) || (y < height - 1 && OpensUpVisit(j + width, color)))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// For <see cref="OpensUp"/> (Task 44): marks the keys the claimed cubes hold (they will be earned when collected),
        /// adds their gates that will open onto open space to the flood, and says whether one of their locked cubes of
        /// <paramref name="color"/> is exposed already (it opens as soon as the key is earned).
        /// </summary>
        bool OpensUpWithKeys(int color)
        {
            keyMark++;
            if (keyMark == int.MaxValue)
            {
                Array.Clear(keyStamp, 0, keyStamp.Length);
                keyMark = 1;
            }
            bool any = false;
            for (int k = 0; k < pending; k++)
            {
                int key = keyOf[claimedItems[k]];
                if (key < 0) continue;
                keyStamp[key] = keyMark;
                any = true;
            }
            if (!any) return false;
            for (int k = 0; k < pending; k++)
            {
                int key = keyOf[claimedItems[k]];
                if (key < 0) continue;
                foreach (int l in keyLocks[key])
                {
                    if (lockOf[l] != key || seen[l] == seenStamp) continue;
                    if (cells[l] == Cells.Empty)
                    {
                        if (OpenSides(l) == SideMask.None && !TouchesOpen(l)) continue;
                        seen[l] = seenStamp;
                        stack[stackSize++] = l;
                    }
                    else if (cells[l] == color && IsExposed(l)) return true;
                }
            }
            return false;
        }

        /// <summary>
        /// For <see cref="OpensUp"/> (Task 47): the road openings the claimed cubes will open once collected (their own
        /// cube, or the key one holds). An empty entry cell still sealed off joins the flood; a cube of
        /// <paramref name="color"/> in one is reachable as soon as it opens.
        /// </summary>
        bool OpensUpWithRoads(int color)
        {
            for (int k = 0; k < roadCell.Length; k++)
            {
                if (roadOpen[k]) continue;
                bool fires = roadCollect[k] >= 0
                    ? claimed[roadCollect[k]] == 1
                    : keyStamp != null && keyStamp[roadKey[k]] == keyMark;
                if (!fires) continue;
                int c = roadCell[k];
                if (seen[c] == seenStamp) continue;
                if (cells[c] == Cells.Empty)
                {
                    if (open[c] == 1) continue;
                    if (lockOf != null && lockOf[c] >= 0 && keyStamp[lockOf[c]] != keyMark) continue;
                    seen[c] = seenStamp;
                    stack[stackSize++] = c;
                }
                else if (cells[c] == color && claimed[c] == 0 && (lockOf == null || lockOf[c] < 0 || keyStamp[lockOf[c]] == keyMark))
                {
                    return true;
                }
            }
            return false;
        }

        bool OpensUpVisit(int n, int color)
        {
            if (seen[n] == seenStamp) return false;
            int c = cells[n];
            if (c == Cells.Empty)
            {
                // A closed gate (Task 44) stays a wall, unless a truck on its way is fetching its key.
                if (lockOf != null && lockOf[n] >= 0 && keyStamp[lockOf[n]] != keyMark) return false;
                // Already-open space exposes nothing new; a sealed gap opens up too.
                if (open[n] == 0)
                {
                    seen[n] = seenStamp;
                    stack[stackSize++] = n;
                }
                return false;
            }
            // A hidden cube does not count: its color is not known yet (Task 42), so nothing may be told about it.
            if (c != color || claimed[n] != 0 || (hidden != null && hidden[n] != 0)) return false;
            // A locked one (Task 44) only if a truck on its way is fetching its key.
            if (lockOf != null && lockOf[n] >= 0 && keyStamp[lockOf[n]] != keyMark) return false;
            // An iced one (Task 43) opens up only if the claimed cubes next to it are enough to melt it.
            return ice == null || ice[n] == 0 || ice[n] <= ClaimedNeighbors(n);
        }

        /// <summary>
        /// The next cube of <paramref name="color"/> for a truck, or -1 if none can go now: the one in the lowest row
        /// (nearest the ramp side), then the shortest drive from the ramp (so a row goes from the middle out to the
        /// sides), then the lowest index.
        /// </summary>
        public int PickTarget(int color)
        {
            if (color < 0 || color >= colorCount) throw new ArgumentOutOfRangeException(nameof(color));
            int best = -1;
            double bestRow = double.PositiveInfinity;
            double bestDrive = double.PositiveInfinity;
            int[] items = reachItems[color];
            int count = reachCount[color];
            for (int k = 0; k < count; k++)
            {
                int i = items[k];
                int row = height - 1 - i / width; // 0 = bottom row
                if (row > bestRow) continue;
                WayIn(i, out double d, out double r);
                double drive = d + r;
                if (row < bestRow || drive < bestDrive || (drive == bestDrive && i < best))
                {
                    bestRow = row;
                    bestDrive = drive;
                    best = i;
                }
            }
            return best;
        }

        /// <summary>
        /// A truck has been sent for this cube: no other truck may take it, but it stays on the board, still blocking
        /// the cubes behind it, until <see cref="Eat"/> collects it.
        /// </summary>
        public void Claim(int i)
        {
            int c = cells[i];
            if (c == Cells.Empty || reachPos[i] < 0) throw new InvalidOperationException($"cell {i} is not reachable");
            RemoveReachable(c, i);
            claimed[i] = 1;
            claimedPos[i] = pending;
            claimedItems[pending] = i;
            pending++;
        }

        /// <summary>Removes a cube (claimed, or reachable and taken directly), opening the space behind it.</summary>
        public void Eat(int i)
        {
            int c = cells[i];
            if (c == Cells.Empty) throw new InvalidOperationException($"cell {i} is already empty");
            if (claimed[i] == 1)
            {
                claimed[i] = 0;
                int p = claimedPos[i];
                int last = claimedItems[--pending];
                claimedItems[p] = last;
                claimedPos[last] = p;
                claimedPos[i] = -1;
            }
            else if (reachPos[i] < 0)
            {
                throw new InvalidOperationException($"cell {i} is not reachable");
            }
            cells[i] = Cells.Empty;
            RemoveReachable(c, i);
            remaining--;
            remainingByColor[c]--;
            if (under != null && under[i] != Cells.Empty)
            {
                Uncover(i);
                return;
            }
            // It was reachable, so it connects to an open edge; so does any sealed gap it touches.
            Flood(i);
            if (hiddenCount > 0) RevealAround(i);
            if (icedCount > 0) CrackAround(i);
            if (keyOf != null && keyOf[i] >= 0) EarnKey(keyOf[i], i);
            if (collectTrigger != null && collectTrigger[i]) OpenRoads(i, -1);
        }

        /// <summary>
        /// The top cube in <paramref name="i"/> was just collected (Task 46): the one under it is the cell's cube now. The
        /// cell stays full (nothing opens), and that cube is reachable at once: the cell was reachable when its top cube was
        /// claimed or taken, and open space never closes.
        /// </summary>
        void Uncover(int i)
        {
            int c = under[i];
            cells[i] = c;
            under[i] = Cells.Empty;
            stackedCount--;
            uncovered[uncoveredCount] = i;
            uncoveredColor[uncoveredCount++] = c;
            if (IsExposed(i)) AddReachable(c, i);
        }

        // ---- internals, for the tests (I-09) ----

        internal int DepthAt(int i) => depth[i];
        internal float RoadAt(int i) => road[i];

        // ---- reachability bookkeeping ----

        /// <summary>
        /// A cube a truck could now get to: reachable, unless it is a hidden mystery cube. One revealed when exposed is
        /// revealed now and becomes reachable; any other hidden one waits for its rule.
        /// </summary>
        void Expose(int i)
        {
            if (ice != null && ice[i] != 0) return; // it waits for its neighbors (CrackAround)
            if (lockOf != null && lockOf[i] >= 0) return; // it waits for its key (EarnKey)
            if (hidden != null && hidden[i] != 0)
            {
                if (hidden[i] != (byte)MysteryReveal.Exposed) return;
                Reveal(i);
            }
            AddReachable(cells[i], i);
        }

        /// <summary>
        /// The cube in <paramref name="i"/> was just collected: hidden neighbors revealed by a neighbor's collection show
        /// their colors, in cube-hunt's neighbor order (left, right, up, down). Each touches <paramref name="i"/>, which
        /// is open now, so it is reachable at once.
        /// </summary>
        void RevealAround(int i)
        {
            int x = i % width;
            int y = i / width;
            if (x > 0) RevealByNeighbor(i - 1);
            if (x < width - 1) RevealByNeighbor(i + 1);
            if (y > 0) RevealByNeighbor(i - width);
            if (y < height - 1) RevealByNeighbor(i + width);
        }

        void RevealByNeighbor(int n)
        {
            if (hidden[n] != (byte)MysteryReveal.NeighborCollected) return;
            Reveal(n);
            AddReachable(cells[n], n);
        }

        /// <summary>
        /// The cube in <paramref name="i"/> was just collected: each iced neighbor (left, right, up, down) loses one layer,
        /// once. One whose last layer goes touches <paramref name="i"/>, open now, so it is reachable at once.
        /// </summary>
        void CrackAround(int i)
        {
            int x = i % width;
            int y = i / width;
            if (x > 0) Crack(i - 1);
            if (x < width - 1) Crack(i + 1);
            if (y > 0) Crack(i - width);
            if (y < height - 1) Crack(i + width);
        }

        void Crack(int n)
        {
            if (ice[n] == 0) return;
            ice[n]--;
            crackCell[crackCount] = n;
            crackLeft[crackCount++] = ice[n];
            if (ice[n] != 0) return;
            icedCount--;
            AddReachable(cells[n], n);
        }

        /// <summary>Claimed cubes right next to <paramref name="i"/> (each will take a layer off it when collected).</summary>
        int ClaimedNeighbors(int i)
        {
            int x = i % width;
            int y = i / width;
            int k = 0;
            if (x > 0 && claimed[i - 1] == 1) k++;
            if (x < width - 1 && claimed[i + 1] == 1) k++;
            if (y > 0 && claimed[i - width] == 1) k++;
            if (y < height - 1 && claimed[i + width] == 1) k++;
            return k;
        }

        /// <summary>
        /// The cube in <paramref name="cell"/>, holding <paramref name="key"/>, was just collected: the key is earned (once:
        /// a cube is collected once) and opens its locks in the level's order.
        /// </summary>
        void EarnKey(int key, int cell)
        {
            if (earned[key]) return;
            earned[key] = true;
            earnedKey[earnedCount] = key;
            earnedCell[earnedCount++] = cell;
            foreach (int l in keyLocks[key])
                if (lockOf[l] == key) Unlock(l);
            if (roadCell != null) OpenRoads(-1, key);
        }

        /// <summary>
        /// Opens, in the level's order, every road opening still closed that waits for the collection of
        /// <paramref name="collectCell"/> or for <paramref name="key"/> (Task 47).
        /// </summary>
        void OpenRoads(int collectCell, int key)
        {
            for (int k = 0; k < roadCell.Length; k++)
            {
                if (roadOpen[k]) continue;
                if (collectCell >= 0 ? roadCollect[k] == collectCell : roadKey[k] == key) OpenRoad(k);
            }
        }

        /// <summary>
        /// Opens road opening <paramref name="k"/>, all at once: its side joins the cell's open sides and the network's
        /// version goes up; an empty cell opens (with whatever space it seals off) unless a gate still closes it, or, open
        /// already, gets the shorter drives the new way in gives it and its neighbors; a cube is exposed.
        /// </summary>
        void OpenRoad(int k)
        {
            roadOpen[k] = true;
            roadLog[roadOpenedCount++] = k;
            int c = roadCell[k];
            extraSides[c] |= (byte)MaskOf(roadSide[k]);
            if (cells[c] == Cells.Empty)
            {
                if (lockOf != null && lockOf[c] >= 0) return; // a gate: it opens with its key (Unlock)
                if (open[c] == 0)
                {
                    Flood(c);
                }
                else
                {
                    stackSize = 0;
                    openedSize = 0;
                    opened[openedSize++] = c;
                    UpdateDepths();
                }
            }
            else if (claimed[c] == 0)
            {
                Expose(c);
            }
        }

        /// <summary>Is <paramref name="key"/> held by a cube of this board?</summary>
        bool HoldsKey(int key)
        {
            if (keyOf == null || key < 0) return false;
            foreach (int k in keyOf)
                if (k == key) return true;
            return false;
        }

        /// <summary>Does cell <paramref name="i"/> lie on the board's <paramref name="side"/> edge?</summary>
        bool OnBoundary(int i, Side side)
        {
            int x = i % width;
            int y = i / width;
            switch (side)
            {
                case Side.Top: return y == 0;
                case Side.Bottom: return y == height - 1;
                case Side.Left: return x == 0;
                default: return x == width - 1;
            }
        }

        static SideMask MaskOf(Side side)
        {
            switch (side)
            {
                case Side.Bottom: return SideMask.Bottom;
                case Side.Left: return SideMask.Left;
                case Side.Right: return SideMask.Right;
                default: return SideMask.Top;
            }
        }

        /// <summary>
        /// Opens the lock on <paramref name="l"/>. A gate becomes empty space, open at once (with whatever it seals off) if
        /// it touches an open edge or open space; a locked cube becomes an ordinary cube, reachable at once if exposed.
        /// </summary>
        void Unlock(int l)
        {
            openedCell[openedCount] = l;
            openedKey[openedCount++] = lockOf[l];
            lockOf[l] = -1;
            lockedCount--;
            if (cells[l] == Cells.Empty)
            {
                if (open[l] == 0 && (OpenSides(l) != SideMask.None || TouchesOpen(l))) Flood(l);
            }
            else if (claimed[l] == 0 && IsExposed(l))
            {
                Expose(l);
            }
        }

        /// <summary>Does this cell touch an open (empty, connected) cell?</summary>
        bool TouchesOpen(int i)
        {
            int x = i % width;
            int y = i / width;
            return (x > 0 && open[i - 1] == 1) || (x < width - 1 && open[i + 1] == 1) ||
                   (y > 0 && open[i - width] == 1) || (y < height - 1 && open[i + width] == 1);
        }

        void Reveal(int i)
        {
            hidden[i] = 0;
            hiddenCount--;
            revealed[revealedCount++] = i;
        }

        bool IsExposed(int i)
        {
            if (OpenSides(i) != SideMask.None) return true;
            int x = i % width;
            int y = i / width;
            return (x > 0 && open[i - 1] == 1) || (x < width - 1 && open[i + 1] == 1) ||
                   (y > 0 && open[i - width] == 1) || (y < height - 1 && open[i + width] == 1);
        }

        void AddReachable(int color, int i)
        {
            if (reachPos[i] >= 0) return;
            reachPos[i] = reachCount[color];
            reachItems[color][reachCount[color]++] = i;
        }

        void RemoveReachable(int color, int i)
        {
            int p = reachPos[i];
            if (p < 0) return;
            int last = reachItems[color][--reachCount[color]];
            reachItems[color][p] = last;
            reachPos[last] = p;
            reachPos[i] = -1;
        }

        /// <summary>Marks empty cell <paramref name="start"/> and every empty cell connected to it as open, exposing their neighbors.</summary>
        void Flood(int start)
        {
            stackSize = 0;
            openedSize = 0;
            stack[stackSize++] = start;
            opened[openedSize++] = start;
            open[start] = 1;
            while (stackSize > 0)
            {
                int j = stack[--stackSize];
                int x = j % width;
                int y = j / width;
                if (x > 0) FloodVisit(j - 1);
                if (x < width - 1) FloodVisit(j + 1);
                if (y > 0) FloodVisit(j - width);
                if (y < height - 1) FloodVisit(j + width);
            }
            UpdateDepths();
        }

        void FloodVisit(int n)
        {
            int c = cells[n];
            if (c != Cells.Empty)
            {
                // A claimed cube already has a truck coming for it; do not offer it again.
                if (claimed[n] == 0) Expose(n);
            }
            else if (open[n] == 0 && (lockOf == null || lockOf[n] < 0))
            {
                // A closed gate (Task 44) is a wall: the flood stops at it.
                open[n] = 1;
                stack[stackSize++] = n;
                opened[openedSize++] = n;
            }
        }

        /// <summary>Road distance (in cells) from the ramp, below the middle of the bottom edge, to a cell's side.</summary>
        double RoadTo(int i, Side side)
        {
            double x = i % width + 0.5;
            double y = i / width + 0.5;
            double mid = width / 2.0;
            switch (side)
            {
                case Side.Bottom: return Math.Abs(x - mid);
                case Side.Left:
                case Side.Right: return mid + (height - y);
                default: return mid + height + Math.Min(x, width - x);
            }
        }

        /// <summary>Is a way in of d1 cells inside after r1 of road better than (d2, r2)? Fewer cells in wins; on a tie, the shorter road.</summary>
        static bool Better(double d1, double r1, double d2, double r2) => d1 < d2 || (d1 == d2 && r1 < r2);

        /// <summary>
        /// Updates the shortest drive to the cells just opened, and to any open cells that now have a shorter one through
        /// them. Opening cells only ever shortens drives, so this only touches the area around the change.
        /// </summary>
        void UpdateDepths()
        {
            queue.Clear();
            for (int k = 0; k < openedSize; k++)
            {
                int i = opened[k];
                SideMask sides = OpenSides(i);
                if ((sides & SideMask.Bottom) != 0) TrySide(i, Side.Bottom);
                if ((sides & SideMask.Left) != 0) TrySide(i, Side.Left);
                if ((sides & SideMask.Right) != 0) TrySide(i, Side.Right);
                if ((sides & SideMask.Top) != 0) TrySide(i, Side.Top);
                int x = i % width;
                int y = i / width;
                if (x > 0) TryNeighbor(i, i - 1);
                if (x < width - 1) TryNeighbor(i, i + 1);
                if (y > 0) TryNeighbor(i, i - width);
                if (y < height - 1) TryNeighbor(i, i + width);
                queue.Add(i);
            }
            for (int q = 0; q < queue.Count; q++)
            {
                int u = queue[q];
                int x = u % width;
                int y = u / width;
                if (x > 0) Relax(u, u - 1);
                if (x < width - 1) Relax(u, u + 1);
                if (y > 0) Relax(u, u - width);
                if (y < height - 1) Relax(u, u + width);
            }
        }

        void TrySide(int i, Side side)
        {
            double r = RoadTo(i, side);
            if (Better(0, r, depth[i], road[i]))
            {
                depth[i] = 0;
                road[i] = (float)r;
            }
        }

        void TryNeighbor(int i, int n)
        {
            if (open[n] == 1 && Better(depth[n] + 1, road[n], depth[i], road[i]))
            {
                depth[i] = depth[n] + 1;
                road[i] = road[n];
            }
        }

        void Relax(int u, int n)
        {
            if (open[n] != 1) return;
            if (Better(depth[u] + 1, road[u], depth[n], road[n]))
            {
                depth[n] = depth[u] + 1;
                road[n] = road[u];
                queue.Add(n);
            }
        }

        /// <summary>
        /// How a truck gets to cube i: cells in from the road (d) and road distance from the ramp (r), either straight in
        /// from an open edge or through its best cleared neighbor; chosen by fewest cells in, then the shorter road (I-08).
        /// </summary>
        void WayIn(int i, out double d, out double r)
        {
            int w = width;
            int h = height;
            double mid = w / 2.0;
            int x = i % w;
            int y = i / w;
            d = double.PositiveInfinity;
            r = double.PositiveInfinity;
            if (y == h - 1)
            {
                d = 0;
                r = Math.Abs(x + 0.5 - mid);
            }
            if (edges != OpenEdges.Bottom && (x == 0 || x == w - 1))
            {
                double rs = mid + (h - y - 0.5);
                if (Better(0, rs, d, r))
                {
                    d = 0;
                    r = rs;
                }
            }
            if (edges == OpenEdges.All && y == 0)
            {
                double rs = mid + h + Math.Min(x + 0.5, w - x - 0.5);
                if (Better(0, rs, d, r))
                {
                    d = 0;
                    r = rs;
                }
            }
            if (extraSides != null && extraSides[i] != 0)
            {
                // Road openings opened on this cell (Task 47), in openSides' order.
                SideMask extra = (SideMask)extraSides[i];
                if ((extra & SideMask.Left) != 0) WayInFrom(i, Side.Left, ref d, ref r);
                if ((extra & SideMask.Right) != 0) WayInFrom(i, Side.Right, ref d, ref r);
                if ((extra & SideMask.Top) != 0) WayInFrom(i, Side.Top, ref d, ref r);
            }
            if (x > 0 && open[i - 1] == 1 && Better(depth[i - 1] + 1, road[i - 1], d, r))
            {
                d = depth[i - 1] + 1;
                r = road[i - 1];
            }
            if (x < w - 1 && open[i + 1] == 1 && Better(depth[i + 1] + 1, road[i + 1], d, r))
            {
                d = depth[i + 1] + 1;
                r = road[i + 1];
            }
            if (y > 0 && open[i - w] == 1 && Better(depth[i - w] + 1, road[i - w], d, r))
            {
                d = depth[i - w] + 1;
                r = road[i - w];
            }
            if (y < h - 1 && open[i + w] == 1 && Better(depth[i + w] + 1, road[i + w], d, r))
            {
                d = depth[i + w] + 1;
                r = road[i + w];
            }
        }

        void WayInFrom(int i, Side side, ref double d, ref double r)
        {
            double rs = RoadTo(i, side);
            if (Better(0, rs, d, r))
            {
                d = 0;
                r = rs;
            }
        }

        void NextStamp()
        {
            if (seenStamp == int.MaxValue)
            {
                Array.Clear(seen, 0, seen.Length);
                seenStamp = 0;
            }
            seenStamp++;
        }
    }
}
