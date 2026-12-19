using System;
using System.Collections.Generic;

namespace CubeHaul.Domain
{
    /// <summary>
    /// Game rules, independent of rendering and timing: a port of cube-hunt src/core/game.ts @ 559dfd9.
    ///
    /// The view calls <see cref="Tap"/> on player input and <see cref="Tick"/> on a timer. Each tick every slot sends at
    /// most one truck, which <b>claims</b> one reachable cube of its color. The cube stays on the board, still blocking
    /// the cubes behind it, until the view calls <see cref="Collect"/> when the truck actually picks it up.
    /// <see cref="Step"/> does both at once (solver, tests). Status is updated after every change: Won when the last cube
    /// is collected, Stuck when nothing can move; Stuck becomes Playing again only through <see cref="AddSlot"/>.
    ///
    /// Kept exactly as in TypeScript (docs/TS_BASELINE.md §4): a level with no cubes starts as Playing until the first
    /// change (F-2); Collect accepts a reachable cube no truck was sent for (F-3); AddSlot has no limit (the once per
    /// level, at most 6 rule belongs to the session, B-30).
    /// </summary>
    public sealed class GameEngine
    {
        static readonly Func<int, bool> AllReady = _ => true;

        readonly List<Dispatch> stepBuffer = new List<Dispatch>();

        /// <param name="board">A fresh board for the level; the engine owns it from now on.</param>
        /// <param name="columns">The tray, front crate first in each column; copied.</param>
        /// <param name="slotCount">Free slots at the start.</param>
        public GameEngine(Board board, IReadOnlyList<IReadOnlyList<CrateSpec>> columns, int slotCount)
        {
            if (board == null) throw new ArgumentNullException(nameof(board));
            if (columns == null) throw new ArgumentNullException(nameof(columns));
            if (slotCount < 0) throw new ArgumentOutOfRangeException(nameof(slotCount));
            if (board.Pending != 0) throw new ArgumentException("the board already has trucks out; pass a fresh board", nameof(board));
            var cols = new List<List<Crate>>(columns.Count);
            foreach (IReadOnlyList<CrateSpec> column in columns)
            {
                if (column == null) throw new ArgumentException("a tray column is null", nameof(columns));
                var col = new List<Crate>(column.Count);
                foreach (CrateSpec spec in column) col.Add(new Crate(spec));
                cols.Add(col);
            }
            State = new GameState(board, cols, slotCount);
        }

        /// <summary>A copy of another game as it is now (<see cref="Copy"/>, <see cref="CopyAsSeen"/>).</summary>
        GameEngine(GameEngine from, bool asSeen)
        {
            GameState s = from.State;
            var cols = new List<List<Crate>>(s.columns.Count);
            foreach (List<Crate> column in s.columns)
            {
                var col = new List<Crate>(column.Count);
                foreach (Crate crate in column) col.Add(new Crate(crate));
                cols.Add(col);
            }
            State = new GameState(asSeen ? s.Board.CopyAsSeen() : s.Board.Copy(), cols, 0);
            foreach (Crate crate in s.slots) State.slots.Add(crate != null ? new Crate(crate) : null);
            State.Status = s.Status;
        }

        /// <summary>
        /// An independent copy of the game as it is now: the board (claims included), the tray, the slots with the trucks
        /// left in each crate, the status. For looking ahead (hints, Task 32): playing the copy never changes this game,
        /// and the other way round. Not part of cube-hunt; it changes no rule.
        /// </summary>
        public GameEngine Copy() => new GameEngine(this, false);

        /// <summary>
        /// A copy of the game as the player sees it (Task 42): like <see cref="Copy"/>, but the mystery cubes still hidden
        /// never show their colors on it (<see cref="Board.CopyAsSeen"/>). What a player is told (a hint, the Shuffle's
        /// look-ahead) is worked out on this copy, never on <see cref="Copy"/>, so it cannot give a hidden color away. A
        /// level checked in the editor (does it solve?) is played on the real game instead.
        /// </summary>
        public GameEngine CopyAsSeen() => new GameEngine(this, true);

        public GameState State { get; }
        public Board Board => State.Board;
        public GameStatus Status => State.Status;

        /// <summary>Moves the front crate of a column into the first free slot. Returns the slot index, or -1.</summary>
        public int Tap(int col)
        {
            if (!State.CanTap(col)) return -1;
            int slot = State.FirstFreeSlot();
            List<Crate> column = State.columns[col];
            State.slots[slot] = column[0];
            column.RemoveAt(0);
            UpdateStatus();
            return slot;
        }

        /// <summary>One more slot. Un-sticks the game if it was stuck.</summary>
        public void AddSlot()
        {
            State.slots.Add(null);
            if (State.Status == GameStatus.Stuck) State.Status = GameStatus.Playing;
        }

        /// <summary>
        /// Every slot whose crate can go (and for which <paramref name="ready"/> says yes; it is asked only for filled
        /// slots, in slot order) sends one truck: the cube it will haul is claimed, not removed. Writes the trucks sent
        /// to <paramref name="output"/> (cleared first) and returns how many. Nothing is sent unless the game is Playing.
        /// Pass a cached delegate (or null for "every slot") to keep it allocation-free.
        /// </summary>
        public int Tick(Func<int, bool> ready, List<Dispatch> output)
        {
            if (output == null) throw new ArgumentNullException(nameof(output));
            output.Clear();
            if (State.Status != GameStatus.Playing) return 0;
            ready = ready ?? AllReady;
            List<Crate> slots = State.slots;
            for (int s = 0; s < slots.Count; s++)
            {
                Crate crate = slots[s];
                if (crate == null || !ready(s)) continue;
                int color = crate.Color, cell = crate.IsMultiColor ? PickMulti(crate, out color) : Board.PickTarget(color);
                if (cell < 0) continue;
                Board.Claim(cell);
                crate.Spend(color);
                output.Add(new Dispatch(s, cell, color));
                if (crate.Count == 0) slots[s] = null;
            }
            UpdateStatus();
            return output.Count;
        }

        /// <summary>
        /// The cube a multi-color crate's next truck hauls (Task 45, docs/MECHANICS.md): its colors in order, the first with
        /// trucks left and a reachable cube not yet claimed wins, and within it the board's usual target
        /// (<see cref="Board.PickTarget"/>). So a crate hauls its first color while it can, and turns to the next when that
        /// one runs out or has nothing reachable for now. -1 (and its lead color) when none of its colors can go.
        /// </summary>
        int PickMulti(Crate crate, out int color)
        {
            for (int k = 0; k < crate.ColorCount; k++)
            {
                if (crate.CountAt(k) <= 0) continue;
                int cell = Board.PickTarget(crate.ColorAt(k));
                if (cell < 0) continue;
                color = crate.ColorAt(k);
                return cell;
            }
            color = crate.Color;
            return -1;
        }

        /// <summary>Tick with every slot ready; returns a new list.</summary>
        public List<Dispatch> Tick() => Tick((Func<int, bool>)null);

        /// <summary>Tick; returns a new list.</summary>
        public List<Dispatch> Tick(Func<int, bool> ready)
        {
            var output = new List<Dispatch>();
            Tick(ready, output);
            return output;
        }

        /// <summary>
        /// The crate a Wild Truck for a cube of <paramref name="color"/> would take its truck from, by the fixed rule
        /// (Task 34, docs/WILD_TRUCK.md): first a docked crate of that color, lowest slot first (<paramref name="docked"/>
        /// says which slots have landed; null = all); then the tray, front row first, each row left to right; last a crate
        /// still flying to its slot. False when no crate of that color has a truck left. A query: nothing changes. A
        /// multi-color crate (Task 45) counts as a crate of each color it still has trucks of, and the Wild Truck takes one
        /// truck out of that color's quota only, so no color is ever hauled by another's truck.
        /// </summary>
        public bool FindWildSource(int color, Func<int, bool> docked, out bool inSlot, out int slot, out int column, out int row)
        {
            inSlot = false;
            slot = column = row = -1;
            List<Crate> slots = State.slots;
            for (int pass = 0; pass < 2; pass++)
            {
                if (pass == 1)
                {
                    int depth = 0;
                    foreach (List<Crate> col in State.columns) depth = Math.Max(depth, col.Count);
                    for (int r = 0; r < depth; r++)
                        for (int c = 0; c < State.columns.Count; c++)
                        {
                            Crate crate = State.CrateAt(c, r);
                            if (crate == null || !crate.Carries(color)) continue;
                            column = c;
                            row = r;
                            return true;
                        }
                }
                for (int s = 0; s < slots.Count; s++)
                {
                    Crate crate = slots[s];
                    if (crate == null || !crate.Carries(color)) continue;
                    bool landed = docked == null || docked(s);
                    if (landed != (pass == 0)) continue;
                    inSlot = true;
                    slot = s;
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// A Wild Truck (Task 34, docs/WILD_TRUCK.md), as one step: the cube in <paramref name="cell"/> (any color,
        /// reachable and not yet claimed) is claimed, and one truck of a crate of its color, chosen by
        /// <see cref="FindWildSource"/>, stands in for it: that crate's count goes down by one, and a crate left with none
        /// leaves (its slot is free, or the crates behind it move up). So the trucks still to come of each color always
        /// equal its cubes not yet claimed. The cube is then collected like any other (<see cref="Collect"/>).
        /// Refused (false, nothing changed) unless the game is Playing, the cell holds a reachable unclaimed cube and some
        /// crate of its color has a truck left. Not part of cube-hunt: a classic game never calls it.
        /// </summary>
        public bool WildDispatch(int cell, Func<int, bool> docked, out Dispatch dispatch, out WildSource source)
        {
            dispatch = default;
            source = default;
            if (State.Status != GameStatus.Playing || cell < 0 || cell >= Board.CellCount) return false;
            int color = Board.Cell(cell);
            if (color == Cells.Empty || !Board.IsReachable(cell)) return false;
            if (!FindWildSource(color, docked, out bool inSlot, out int slot, out int column, out int row)) return false;

            Crate crate = inSlot ? State.slots[slot] : State.columns[column][row];
            crate.Spend(color);
            if (crate.Count == 0)
            {
                if (inSlot) State.slots[slot] = null;
                else State.columns[column].RemoveAt(row);
            }
            Board.Claim(cell);
            source = new WildSource(inSlot, slot, column, row, crate, color);
            dispatch = new Dispatch(-1, cell, color);
            UpdateStatus();
            return true;
        }

        /// <summary>
        /// The tray crates in a new order (Shuffle, Task 35, docs/SHUFFLE.md). The tray's places are numbered column by
        /// column, each front first: place k of the new tray takes the crate now in place <paramref name="order"/>[k]. Every
        /// column keeps its length, so the crates (id, color, trucks left), their number and the columns stay the same;
        /// only who stands where changes. The board, the claims and the slots are not touched. Refused (false, nothing
        /// changed) unless the game is Playing and <paramref name="order"/> lists each place exactly once. Not part of
        /// cube-hunt: a classic game never calls it.
        /// </summary>
        public bool RearrangeTray(IReadOnlyList<int> order)
        {
            if (order == null) throw new ArgumentNullException(nameof(order));
            if (State.Status != GameStatus.Playing) return false;
            int n = State.TrayCount();
            if (order.Count != n) return false;
            var seen = new bool[n];
            for (int k = 0; k < n; k++)
            {
                int from = order[k];
                if (from < 0 || from >= n || seen[from]) return false;
                seen[from] = true;
            }
            var flat = new List<Crate>(n);
            foreach (List<Crate> col in State.columns) flat.AddRange(col);
            int at = 0;
            foreach (List<Crate> col in State.columns)
                for (int r = 0; r < col.Count; r++)
                    col[r] = flat[order[at++]];
            UpdateStatus();
            return true;
        }

        /// <summary>
        /// A truck has picked up its claimed cube: it leaves the board and opens the space behind it. Mystery cubes it
        /// exposes or neighbors may be revealed (Task 42): <see cref="Board.RevealedCount"/> goes up.
        /// </summary>
        public void Collect(int cell)
        {
            Board.Eat(cell);
            UpdateStatus();
        }

        /// <summary>One tick with every truck picking up its cube at once. Used by the solver and tests.</summary>
        public int Step(List<Dispatch> output)
        {
            Tick(null, output);
            for (int k = 0; k < output.Count; k++) Board.Eat(output[k].Cell);
            UpdateStatus();
            return output.Count;
        }

        /// <summary>Step; returns a new list.</summary>
        public List<Dispatch> Step()
        {
            var output = new List<Dispatch>();
            Step(output);
            return output;
        }

        /// <summary>Step without keeping the trucks sent; allocation-free.</summary>
        public int StepQuietly() => Step(stepBuffer);

        void UpdateStatus()
        {
            if (Board.Remaining == 0) State.Status = GameStatus.Won;
            else if (State.IsStuck()) State.Status = GameStatus.Stuck;
        }
    }
}
