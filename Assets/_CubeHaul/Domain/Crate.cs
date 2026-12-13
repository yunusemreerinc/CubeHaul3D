namespace CubeHaul.Domain
{
    /// <summary>What a tray crate starts as: an id, a color and how many trucks it holds (cube-hunt Block, as data).</summary>
    public readonly struct CrateSpec
    {
        public int Id { get; }
        public int Color { get; }
        public int Count { get; }

        public CrateSpec(int id, int color, int count)
        {
            Id = id;
            Color = color;
            Count = count;
        }
    }

    /// <summary>
    /// A crate in play (cube-hunt Block): <see cref="Count"/> trucks of one color, each hauling away one cube.
    /// Only the engine spends trucks; outside code can read but not change it.
    /// </summary>
    public sealed class Crate
    {
        public int Id { get; }
        public int Color { get; }
        public int Count { get; internal set; }

        internal Crate(CrateSpec spec)
        {
            Id = spec.Id;
            Color = spec.Color;
            Count = spec.Count;
        }

        internal Crate(Crate from)
        {
            Id = from.Id;
            Color = from.Color;
            Count = from.Count;
        }

        public override string ToString() => $"crate {Id}: color {Color} x {Count}";
    }

    /// <summary>One truck sent from a slot to haul away a cell (cube-hunt Dispatch).</summary>
    public readonly struct Dispatch
    {
        public int Slot { get; }
        public int Cell { get; }
        public int Color { get; }

        public Dispatch(int slot, int cell, int color)
        {
            Slot = slot;
            Cell = cell;
            Color = color;
        }

        public override string ToString() => $"slot {Slot} -> cell {Cell} (color {Color})";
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
        public int Color { get; }
        /// <summary>Trucks left in the crate after this one.</summary>
        public int CountLeft { get; }
        public bool Emptied => CountLeft == 0;

        internal WildSource(bool inSlot, int slot, int column, int row, Crate crate)
        {
            InSlot = inSlot;
            Slot = slot;
            Column = column;
            Row = row;
            CrateId = crate.Id;
            Color = crate.Color;
            CountLeft = crate.Count;
        }

        public override string ToString() => InSlot
            ? $"slot {Slot} crate {CrateId} (color {Color}, {CountLeft} left)"
            : $"tray {Column}:{Row} crate {CrateId} (color {Color}, {CountLeft} left)";
    }
}
