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
    /// The rules a board plays by beyond cube-hunt's (Task 42, docs/MECHANICS.md): a level turns each on explicitly, and a
    /// board without any (<see cref="Classic"/>) plays exactly as cube-hunt. Immutable.
    /// </summary>
    public sealed class BoardRules
    {
        /// <summary>No extra rule: cube-hunt's board.</summary>
        public static readonly BoardRules Classic = new BoardRules(null);

        readonly MysteryCube[] mystery;
        readonly IceCube[] ice;

        /// <param name="mystery">The mystery cubes (copied); null or empty for none.</param>
        /// <param name="ice">The iced cubes (Task 43, copied); null or empty for none.</param>
        public BoardRules(IReadOnlyList<MysteryCube> mystery, IReadOnlyList<IceCube> ice = null)
        {
            this.mystery = Copy(mystery);
            this.ice = Copy(ice);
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

        /// <summary>No extra rule is on.</summary>
        public bool IsClassic => mystery.Length == 0 && ice.Length == 0;
    }
}
