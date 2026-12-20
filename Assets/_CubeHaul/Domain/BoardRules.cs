using System;
using System.Collections.Generic;

namespace CubeHaul.Domain
{
    /// <summary>
    /// When a mystery cube shows its color (Task 42, docs/MECHANICS.md). Its real color is fixed in the level; only the
    /// player does not see it yet. Until then it is a full cell like any cube (it blocks the way) but no truck can be sent
    /// for it.
    /// </summary>
    public enum MysteryReveal : byte
    {
        /// <summary>Not a mystery cube, or one already revealed.</summary>
        None = 0,
        /// <summary>The first time a truck could reach it: it touches an open board edge or cleared, open space.</summary>
        Exposed = 1,
        /// <summary>When a cube right next to it (left, right, above or below; not diagonal) is collected.</summary>
        NeighborCollected = 2,
        /// <summary>
        /// Only on a copy of the board as the player sees it (<see cref="Board.CopyAsSeen"/>): its color is unknown, so
        /// the copy never shows it. Never in a level.
        /// </summary>
        Never = 3,
    }

    /// <summary>One mystery cube of a board: its cell and when it is revealed.</summary>
    public readonly struct MysteryCube : IEquatable<MysteryCube>
    {
        public int Cell { get; }
        public MysteryReveal Reveal { get; }

        public MysteryCube(int cell, MysteryReveal reveal)
        {
            Cell = cell;
            Reveal = reveal;
        }

        public bool Equals(MysteryCube other) => Cell == other.Cell && Reveal == other.Reveal;
        public override bool Equals(object obj) => obj is MysteryCube o && Equals(o);
        public override int GetHashCode() => Cell * 4 + (int)Reveal;
        public override string ToString() => $"mystery cube {Cell} ({Reveal})";
    }

    /// <summary>
    /// One iced cube of a board (Task 43, docs/MECHANICS.md): its cell and how many layers of ice it starts with (1 to
    /// <see cref="MaxLayers"/>). Until the last layer is gone it is a full cell like any cube (it blocks the way) but no
    /// truck can be sent for it; each collection of a cube right next to it (not diagonal; a claim is not enough) takes one
    /// layer off. Melting never adds or removes a cube: once free, it is collected by an ordinary truck of its color.
    /// </summary>
    public readonly struct IceCube : IEquatable<IceCube>
    {
        public const int MinLayers = 1;
        public const int MaxLayers = 3;

        public int Cell { get; }
        public int Layers { get; }

        public IceCube(int cell, int layers)
        {
            Cell = cell;
            Layers = layers;
        }

        public bool Equals(IceCube other) => Cell == other.Cell && Layers == other.Layers;
        public override bool Equals(object obj) => obj is IceCube o && Equals(o);
        public override int GetHashCode() => Cell * 4 + Layers;
        public override string ToString() => $"iced cube {Cell} ({Layers} layers)";
    }

    /// <summary>
    /// A key cube of a board (Task 44, docs/MECHANICS.md): an ordinary cube of its color in <see cref="Cell"/> that holds
    /// key <see cref="Key"/> (0, 1, …; the level names them). Collecting it (<see cref="Board.Eat"/>; a claim is not
    /// enough) earns the key, once, and opens every lock of that key.
    /// </summary>
    public readonly struct KeyCube : IEquatable<KeyCube>
    {
        public int Cell { get; }
        public int Key { get; }

        public KeyCube(int cell, int key)
        {
            Cell = cell;
            Key = key;
        }

        public bool Equals(KeyCube other) => Cell == other.Cell && Key == other.Key;
        public override bool Equals(object obj) => obj is KeyCube o && Equals(o);
        public override int GetHashCode() => Cell * 31 + Key;
        public override string ToString() => $"key {Key} in cube {Cell}";
    }

    /// <summary>
    /// A lock of a board (Task 44, docs/MECHANICS.md), opened by key <see cref="Key"/>. On a cube it is a locked cube: a
    /// full cell that blocks the way and that no truck can be sent for, its color counted (its truck waits in the tray).
    /// On an empty cell it is a gate: a wall of its own, no cube and no color, that trucks and open space cannot pass.
    /// </summary>
    public readonly struct KeyLock : IEquatable<KeyLock>
    {
        public int Cell { get; }
        public int Key { get; }

        public KeyLock(int cell, int key)
        {
            Cell = cell;
            Key = key;
        }

        public bool Equals(KeyLock other) => Cell == other.Cell && Key == other.Key;
        public override bool Equals(object obj) => obj is KeyLock o && Equals(o);
        public override int GetHashCode() => Cell * 31 + Key;
        public override string ToString() => $"lock {Key} on cell {Cell}";
    }

    /// <summary>
    /// A cube with another one under it (Task 46, docs/MECHANICS.md): the picture's cube in <see cref="Cell"/> stands on top
    /// (layer 1), and under it, on the ground (layer 0), is a cube of <see cref="Color"/>. Only the top one can be taken;
    /// collecting it uncovers the one under it, in the same cell, which stays full (it blocks the way) until both are
    /// gone. Each cube is one of its color: the tray carries a truck for each.
    /// </summary>
    public readonly struct StackedCube : IEquatable<StackedCube>
    {
        /// <summary>The ground layer: a cell's only cube, or the one under another.</summary>
        public const int Ground = 0;
        /// <summary>The top layer: a cube standing on another.</summary>
        public const int Top = 1;

        public int Cell { get; }
        /// <summary>The palette color of the cube under the picture's cube.</summary>
        public int Color { get; }

        public StackedCube(int cell, int color)
        {
            Cell = cell;
            Color = color;
        }

        public bool Equals(StackedCube other) => Cell == other.Cell && Color == other.Color;
        public override bool Equals(object obj) => obj is StackedCube o && Equals(o);
        public override int GetHashCode() => Cell * 31 + Color;
        public override string ToString() => $"cube of color {Color} under cell {Cell}";
    }

    /// <summary>
    /// A new way in from the road (Task 47, docs/ROADS.md): the side <see cref="Side"/> of the boundary cell
    /// <see cref="Cell"/>, walled at the start, opens for good when its condition is met, exactly one of: the cube in
    /// <see cref="CollectCell"/> is collected (<see cref="Board.Eat"/>; a claim is not enough), or key
    /// <see cref="Key"/> is earned (Task 44). Openings only open, never close.
    /// </summary>
    public readonly struct RoadOpening : IEquatable<RoadOpening>
    {
        public int Cell { get; }
        public Side Side { get; }
        /// <summary>The cell whose cube's collection opens it, or -1 when a key does.</summary>
        public int CollectCell { get; }
        /// <summary>The key (its number on the board) whose earning opens it, or -1 when a collection does.</summary>
        public int Key { get; }

        public RoadOpening(int cell, Side side, int collectCell, int key = -1)
        {
            Cell = cell;
            Side = side;
            CollectCell = collectCell;
            Key = key;
        }

        /// <summary>Opened by collecting the cube in <paramref name="collectCell"/>.</summary>
        public static RoadOpening OnCollect(int cell, Side side, int collectCell) => new RoadOpening(cell, side, collectCell, -1);

        /// <summary>Opened by earning <paramref name="key"/>.</summary>
        public static RoadOpening OnKey(int cell, Side side, int key) => new RoadOpening(cell, side, -1, key);

        public bool Equals(RoadOpening other) => Cell == other.Cell && Side == other.Side && CollectCell == other.CollectCell && Key == other.Key;
        public override bool Equals(object obj) => obj is RoadOpening o && Equals(o);
        public override int GetHashCode() => ((Cell * 4 + (int)Side) * 31 + CollectCell) * 31 + Key;
        public override string ToString() => CollectCell >= 0
            ? $"road into cell {Cell} from the {Side}, opened by collecting cell {CollectCell}"
            : $"road into cell {Cell} from the {Side}, opened by key {Key}";
    }

    /// <summary>
    /// The rules a board plays by beyond cube-hunt's (Task 42, docs/MECHANICS.md): a level turns each on explicitly, and a
    /// board without any (<see cref="Classic"/>) plays exactly as cube-hunt. Immutable.
    /// </summary>
    public sealed class BoardRules
    {
        /// <summary>No extra rule: cube-hunt's board.</summary>
        public static readonly BoardRules Classic = new BoardRules(null);

        readonly MysteryCube[] mystery;
        readonly IceCube[] ice;
        readonly KeyCube[] keys;
        readonly KeyLock[] locks;
        readonly StackedCube[] stacked;
        readonly RoadOpening[] roads;

        /// <param name="mystery">The mystery cubes (copied); null or empty for none.</param>
        /// <param name="ice">The iced cubes (Task 43, copied); null or empty for none.</param>
        /// <param name="keys">The key cubes (Task 44, copied); null or empty for none.</param>
        /// <param name="locks">The locks and gates (Task 44, copied); null or empty for none.</param>
        /// <param name="stacked">The cubes under other cubes (Task 46, copied); null or empty for none.</param>
        /// <param name="roads">The ways in that open during play (Task 47, copied); null or empty for none.</param>
        public BoardRules(IReadOnlyList<MysteryCube> mystery, IReadOnlyList<IceCube> ice = null,
            IReadOnlyList<KeyCube> keys = null, IReadOnlyList<KeyLock> locks = null, IReadOnlyList<StackedCube> stacked = null,
            IReadOnlyList<RoadOpening> roads = null)
        {
            this.mystery = Copy(mystery);
            this.ice = Copy(ice);
            this.keys = Copy(keys);
            this.locks = Copy(locks);
            this.stacked = Copy(stacked);
            this.roads = Copy(roads);
        }

        static T[] Copy<T>(IReadOnlyList<T> list)
        {
            if (list == null || list.Count == 0) return Array.Empty<T>();
            var copy = new T[list.Count];
            for (int k = 0; k < list.Count; k++) copy[k] = list[k];
            return copy;
        }

        /// <summary>The mystery cubes, in the level's order.</summary>
        public IReadOnlyList<MysteryCube> Mystery => mystery;

        /// <summary>The iced cubes (Task 43), in the level's order.</summary>
        public IReadOnlyList<IceCube> Ice => ice;

        /// <summary>The key cubes (Task 44), in the level's order.</summary>
        public IReadOnlyList<KeyCube> Keys => keys;

        /// <summary>The locks and gates (Task 44), in the level's order: a key opens its own in this order.</summary>
        public IReadOnlyList<KeyLock> Locks => locks;

        /// <summary>The cubes under other cubes (Task 46), in the level's order.</summary>
        public IReadOnlyList<StackedCube> Stacked => stacked;

        /// <summary>The ways in that open during play (Task 47), in the level's order: one condition opens its own in this order.</summary>
        public IReadOnlyList<RoadOpening> Roads => roads;

        /// <summary>No extra rule is on.</summary>
        public bool IsClassic => mystery.Length == 0 && ice.Length == 0 && keys.Length == 0 && locks.Length == 0 && stacked.Length == 0 && roads.Length == 0;
    }
}
