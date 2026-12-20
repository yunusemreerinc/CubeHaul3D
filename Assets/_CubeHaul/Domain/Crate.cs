using System;
using System.Collections.Generic;

namespace CubeHaul.Domain
{
    /// <summary>One color of a multi-color crate (Task 45, docs/MECHANICS.md): how many of its trucks haul that color.</summary>
    public readonly struct ColorQuota
    {
        public int Color { get; }
        public int Count { get; }

        public ColorQuota(int color, int count)
        {
            Color = color;
            Count = count;
        }

        public override string ToString() => $"{Count} x color {Color}";
    }

    /// <summary>
    /// What a tray crate starts as: an id, a color and how many trucks it holds (cube-hunt Block, as data). A multi-color
    /// crate (Task 45) has a quota per color instead (<see cref="Quota"/>): then <see cref="Color"/> is its first color and
    /// <see cref="Count"/> all its trucks.
    /// </summary>
    public readonly struct CrateSpec
    {
        public int Id { get; }
        public int Color { get; }
        public int Count { get; }
        /// <summary>The colors of a multi-color crate and their trucks, in order; null for a classic crate.</summary>
        public IReadOnlyList<ColorQuota> Quota { get; }

        public CrateSpec(int id, int color, int count)
        {
            Id = id;
            Color = color;
            Count = count;
            Quota = null;
        }

        /// <summary>A multi-color crate (Task 45): at least two colors, each once, each with one truck or more.</summary>
        public CrateSpec(int id, IReadOnlyList<ColorQuota> quota)
        {
            if (quota == null) throw new ArgumentNullException(nameof(quota));
            if (quota.Count < 2) throw new ArgumentException("a multi-color crate has two colors or more", nameof(quota));
            int total = 0;
            for (int k = 0; k < quota.Count; k++)
            {
                if (quota[k].Count < 1) throw new ArgumentException("every color of a crate has a truck or more", nameof(quota));
                for (int j = 0; j < k; j++)
                    if (quota[j].Color == quota[k].Color) throw new ArgumentException("a color is listed twice", nameof(quota));
                total += quota[k].Count;
            }
            Id = id;
            Color = quota[0].Color;
            Count = total;
            Quota = quota;
        }

        public bool IsMultiColor => Quota != null;
    }

    /// <summary>
    /// A crate in play (cube-hunt Block): <see cref="Count"/> trucks of one color, each hauling away one cube.
    /// Only the engine spends trucks; outside code can read but not change it.
    ///
    /// A multi-color crate (Task 45, docs/MECHANICS.md) holds a quota per color instead (3 red + 2 blue): each truck it
    /// sends hauls a cube of one of its colors that still has trucks, and only that color's quota goes down
    /// (<see cref="CountOf"/>). <see cref="Count"/> is then all its trucks left, and <see cref="Color"/> its lead color: the
    /// first in its order with trucks left. Every crate answers the same questions (<see cref="ColorCount"/>,
    /// <see cref="ColorAt"/>, <see cref="CountAt"/>, <see cref="Carries"/>), a classic one as a crate of one color.
    /// </summary>
    public sealed class Crate
    {
        readonly int color;
        readonly int[] colors, counts;

        public int Id { get; }

        /// <summary>The crate's color; for a multi-color crate the first of its colors with trucks left (else its first).</summary>
        public int Color
        {
            get
            {
                if (colors == null) return color;
                for (int k = 0; k < colors.Length; k++)
                    if (counts[k] > 0) return colors[k];
                return colors[0];
            }
        }

        /// <summary>Trucks left, of every color.</summary>
        public int Count { get; internal set; }

        /// <summary>
        /// Of <see cref="Count"/>, the units a big truck already out has kept for its next cubes (Task 48,
        /// docs/MECHANICS.md): still to be claimed, one by one, by that truck, so the slot sends no truck for them. Given
        /// back when the truck finds no further cube. Always 0 with trucks of one cube (a classic game).
        /// </summary>
        public int Reserved { get; internal set; }

        /// <summary>Units the slot may still send a truck for: <see cref="Count"/> less <see cref="Reserved"/>.</summary>
        public int Free => Count - Reserved;

        internal Crate(CrateSpec spec)
        {
            Id = spec.Id;
            color = spec.Color;
            Count = spec.Count;
            if (spec.Quota == null) return;
            colors = new int[spec.Quota.Count];
            counts = new int[colors.Length];
            for (int k = 0; k < colors.Length; k++)
            {
                colors[k] = spec.Quota[k].Color;
                counts[k] = spec.Quota[k].Count;
            }
        }

        internal Crate(Crate from)
        {
            Id = from.Id;
            color = from.color;
            Count = from.Count;
            Reserved = from.Reserved;
            if (from.colors == null) return;
            colors = (int[])from.colors.Clone();
            counts = (int[])from.counts.Clone();
        }

        /// <summary>A multi-color crate (Task 45)?</summary>
        public bool IsMultiColor => colors != null;

        /// <summary>Its colors: 1 for a classic crate.</summary>
        public int ColorCount => colors?.Length ?? 1;

        /// <summary>Its <paramref name="k"/>-th color, in order (k = 0 for a classic crate).</summary>
        public int ColorAt(int k) => colors != null ? colors[k] : k == 0 ? color : throw new ArgumentOutOfRangeException(nameof(k));

        /// <summary>Trucks left of its <paramref name="k"/>-th color.</summary>
        public int CountAt(int k) => colors != null ? counts[k] : k == 0 ? Count : throw new ArgumentOutOfRangeException(nameof(k));

        /// <summary>Trucks left of this color (0 for a color it does not carry).</summary>
        public int CountOf(int c)
        {
            if (colors == null) return c == color ? Count : 0;
            for (int k = 0; k < colors.Length; k++)
                if (colors[k] == c) return counts[k];
            return 0;
        }

        /// <summary>Has it a truck left for a cube of this color?</summary>
        public bool Carries(int c) => CountOf(c) > 0;

        /// <summary>One truck of this color goes (the engine only; the color must be carried).</summary>
        internal void Spend(int c)
        {
            if (colors != null)
                for (int k = 0; k < colors.Length; k++)
                    if (colors[k] == c)
                    {
                        counts[k]--;
                        break;
                    }
            Count--;
        }

        public override string ToString()
        {
            if (colors == null) return $"crate {Id}: color {color} x {Count}";
            var parts = new string[colors.Length];
            for (int k = 0; k < colors.Length; k++) parts[k] = $"color {colors[k]} x {counts[k]}";
            return $"crate {Id}: " + string.Join(" + ", parts);
        }
    }

    /// <summary>One truck sent from a slot to haul away a cell (cube-hunt Dispatch).</summary>
    public readonly struct Dispatch
    {
        public int Slot { get; }
        public int Cell { get; }
        public int Color { get; }
        /// <summary>
        /// The big truck's haul (Task 48, <see cref="GameEngine.CollectHaul"/>): it may take more cubes after this one.
        /// -1 for a truck of one cube (every truck of a classic game, every Wild Truck).
        /// </summary>
        public int Haul { get; }

        public Dispatch(int slot, int cell, int color, int haul = -1)
        {
            Slot = slot;
            Cell = cell;
            Color = color;
            Haul = haul;
        }

        public override string ToString() => Haul < 0
            ? $"slot {Slot} -> cell {Cell} (color {Color})"
            : $"slot {Slot} -> cell {Cell} (color {Color}, haul {Haul})";
    }

    /// <summary>
    /// Where a Wild Truck's haul was taken from (Task 34, docs/WILD_TRUCK.md): one truck of a crate of the cube's color,
    /// in a slot or still in the tray. <see cref="Emptied"/>: that was the crate's last truck, so it left (a slot is free
    /// again, or the crates behind it in its column moved up a row).
    /// </summary>
    public readonly struct WildSource
    {
        public bool InSlot { get; }
        /// <summary>The slot of the crate, or -1 for a tray crate.</summary>
        public int Slot { get; }
        /// <summary>The tray column and depth (0 = front) of the crate, or -1 for a slot crate.</summary>
        public int Column { get; }
        public int Row { get; }
        public int CrateId { get; }
        /// <summary>The color hauled: the cube's (for a multi-color crate, the quota it came out of).</summary>
        public int Color { get; }
        /// <summary>Trucks left in the crate after this one, of every color.</summary>
        public int CountLeft { get; }
        public bool Emptied => CountLeft == 0;

        internal WildSource(bool inSlot, int slot, int column, int row, Crate crate, int color)
        {
            InSlot = inSlot;
            Slot = slot;
            Column = column;
            Row = row;
            CrateId = crate.Id;
            Color = color;
            CountLeft = crate.Count;
        }

        public override string ToString() => InSlot
            ? $"slot {Slot} crate {CrateId} (color {Color}, {CountLeft} left)"
            : $"tray {Column}:{Row} crate {CrateId} (color {Color}, {CountLeft} left)";
    }
}
