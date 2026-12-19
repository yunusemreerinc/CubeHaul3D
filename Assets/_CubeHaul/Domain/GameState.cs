using System;
using System.Collections.Generic;

namespace CubeHaul.Domain
{
    /// <summary>
    /// The state of a game and every question the rules ask about it (cube-hunt src/core/game.ts, the read-only half).
    /// Changed only by its <see cref="GameEngine"/>; everything here is a query.
    /// </summary>
    public sealed class GameState
    {
        internal readonly List<List<Crate>> columns;
        internal readonly List<Crate> slots;

        internal GameState(Board board, List<List<Crate>> columns, int slotCount)
        {
            Board = board;
            this.columns = columns;
            slots = new List<Crate>(Math.Max(slotCount, 6));
            for (int s = 0; s < slotCount; s++) slots.Add(null);
        }

        public Board Board { get; }
        public GameStatus Status { get; internal set; } = GameStatus.Playing;

        /// <summary>Tray columns.</summary>
        public int ColumnCount => columns.Count;

        /// <summary>Crates left in this column (0 for a column that does not exist).</summary>
        public int ColumnLength(int col) => col >= 0 && col < columns.Count ? columns[col].Count : 0;

        /// <summary>The crate at this depth of a column: row 0 is the front. Null if there is none.</summary>
        public Crate CrateAt(int col, int row) => col >= 0 && col < columns.Count && row >= 0 && row < columns[col].Count ? columns[col][row] : null;

        /// <summary>The front (tappable) crate of a column, or null (cube-hunt front()).</summary>
        public Crate Front(int col) => CrateAt(col, 0);

        public int SlotCount => slots.Count;

        /// <summary>The crate in this slot, or null for a free slot or a slot that does not exist.</summary>
        public Crate SlotAt(int slot) => slot >= 0 && slot < slots.Count ? slots[slot] : null;

        public bool HasFreeSlot() => slots.Contains(null);

        /// <summary>Lowest free slot index, or -1.</summary>
        public int FirstFreeSlot() => slots.IndexOf(null);

        public bool CanTap(int col) => Status == GameStatus.Playing && Front(col) != null && HasFreeSlot();

        /// <summary>Can the crate in this slot eat anything right now?</summary>
        public bool SlotCanEat(int slot)
        {
            Crate c = SlotAt(slot);
            return c != null && CanEat(c);
        }

        /// <summary>
        /// Is this slot's crate really blocked: nothing of its color reachable now, and nothing that the trucks already
        /// out will open up when they collect their cubes?
        /// </summary>
        public bool SlotBlocked(int slot)
        {
            Crate c = SlotAt(slot);
            return c != null && !CanEat(c) && !OpensUpFor(c);
        }

        /// <summary>Is a cube of a color this crate still has trucks of reachable now? (Task 45: any of its colors.)</summary>
        public bool CanEat(Crate c)
        {
            if (!c.IsMultiColor) return Board.ReachableCount(c.Color) > 0;
            for (int k = 0; k < c.ColorCount; k++)
                if (c.CountAt(k) > 0 && Board.ReachableCount(c.ColorAt(k)) > 0) return true;
            return false;
        }

        /// <summary>Will the trucks out open up a cube of one of this crate's colors with trucks left?</summary>
        public bool OpensUpFor(Crate c)
        {
            if (!c.IsMultiColor) return Board.OpensUp(c.Color);
            for (int k = 0; k < c.ColorCount; k++)
                if (c.CountAt(k) > 0 && Board.OpensUp(c.ColorAt(k))) return true;
            return false;
        }

        /// <summary>Cubes reachable now of the colors this crate still has trucks of.</summary>
        public int ReachFor(Crate c)
        {
            if (!c.IsMultiColor) return Board.ReachableCount(c.Color);
            int n = 0;
            for (int k = 0; k < c.ColorCount; k++)
                if (c.CountAt(k) > 0) n += Board.ReachableCount(c.ColorAt(k));
            return n;
        }

        /// <summary>Trucks of this color the docked crates still have to send.</summary>
        public int StillToSend(int color)
        {
            int n = 0;
            foreach (Crate slot in slots)
                if (slot != null) n += slot.CountOf(color);
            return n;
        }

        /// <summary>Docked crates sharing a color with this one (a classic crate: of its color).</summary>
        public int DockedLike(Crate c)
        {
            int n = 0;
            foreach (Crate slot in slots)
            {
                if (slot == null) continue;
                for (int k = 0; k < c.ColorCount; k++)
                    if (c.CountAt(k) > 0 && slot.Carries(c.ColorAt(k)))
                    {
                        n++;
                        break;
                    }
            }
            return n;
        }

        /// <summary>
        /// How good a tap of this crate looks, as the hint ranks it (Task 32): 3 when every truck can go with the cubes
        /// reachable now, after what the docked crates of its color still have to send; 2 when some cube of its color is
        /// reachable; 1 when the trucks out will open one up; 0 otherwise. A multi-color crate (Task 45) is 3 only when
        /// each of its colors is, and 2 or 1 when any of them is.
        /// </summary>
        public int TapTier(Crate c)
        {
            if (!c.IsMultiColor)
            {
                int reach = Board.ReachableCount(c.Color);
                return reach - StillToSend(c.Color) >= c.Count ? 3 : reach > 0 ? 2 : Board.OpensUp(c.Color) ? 1 : 0;
            }
            bool all = true;
            for (int k = 0; k < c.ColorCount; k++)
                if (c.CountAt(k) > 0 && Board.ReachableCount(c.ColorAt(k)) - StillToSend(c.ColorAt(k)) < c.CountAt(k)) all = false;
            return all ? 3 : CanEat(c) ? 2 : OpensUpFor(c) ? 1 : 0;
        }

        /// <summary>Stuck = every slot is taken, none of them can eat, and no truck is still on its way.</summary>
        public bool IsStuck()
        {
            if (HasFreeSlot() || Board.Pending > 0) return false;
            for (int s = 0; s < slots.Count; s++)
                if (SlotCanEat(s)) return false;
            return true;
        }

        /// <summary>Crates still in the tray.</summary>
        public int TrayCount()
        {
            int n = 0;
            foreach (List<Crate> col in columns) n += col.Count;
            return n;
        }
    }
}
