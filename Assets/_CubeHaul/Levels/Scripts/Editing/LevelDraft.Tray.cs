using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CubeHaul.Domain;
using CubeHaul.Levels.Generation;

namespace CubeHaul.Levels.Editing
{
    /// <summary>One color's cubes against its trucks in the tray (Task 59).</summary>
    public readonly struct ColorBalance
    {
        public ColorBalance(int color, int cubes, int trucks)
        {
            Color = color;
            Cubes = cubes;
            Trucks = trucks;
        }

        public int Color { get; }
        /// <summary>Cubes of the color: the picture's and the ones under others.</summary>
        public int Cubes { get; }
        /// <summary>What the tray's crates carry of it, multi-color quotas included.</summary>
        public int Trucks { get; }
        /// <summary>Trucks missing (positive) or too many (negative).</summary>
        public int Missing => Cubes - Trucks;
        public bool Even => Cubes == Trucks;

        public override string ToString() => Even ? $"color {Color}: {Cubes}" : $"color {Color}: {Cubes} cubes, {Trucks} trucks ({(Missing > 0 ? Missing + " missing" : -Missing + " too many")})";
    }

    /// <summary>
    /// The tray by hand (Task 59, docs/LEVEL_EDITOR.md): crates added, moved, resized and split into colors. The generator
    /// makes classic crates for the classic picture, so a multi-color tray (Task 45) and one that carries stacked cubes
    /// (Task 46) are made here. A tray touched by hand is the author's (<see cref="TrayIsHandMade"/>): painting the picture
    /// no longer drops it, and <see cref="TrayBalance"/> says, color by color, what it is short of.
    /// </summary>
    public sealed partial class LevelDraft
    {
        /// <summary>Was the tray made or changed by hand (or read from a file with no generation settings)?</summary>
        public bool TrayIsHandMade { get; private set; }

        /// <summary>The biggest crate <see cref="BalanceTray"/> adds.</summary>
        public const int AddedCrateSize = 9;

        /// <summary>Every palette color's cubes against its trucks, in palette order. All even: the tray adds up.</summary>
        public IReadOnlyList<ColorBalance> TrayBalance()
        {
            var list = new List<ColorBalance>();
            if (picture == null) return list;
            for (int c = 0; c < picture.Palette.Length; c++) list.Add(new ColorBalance(c, CubesOf(c), Tray?.TrucksOf(c) ?? 0));
            return list;
        }

        int CubesOf(int color) => picture.CountOf(color) + stacked.Count(s => s.Color == color);

        /// <summary>The crate at this place (a copy), or null.</summary>
        public BlockDefinition CrateAt(int column, int row) => Holds(column, row) ? Tray.Columns[column][row].DeepCopy() : null;

        /// <summary>An empty tray with this level's column count, to fill by hand. Replaces the tray there is.</summary>
        public void NewTray()
        {
            if (picture == null) throw new InvalidOperationException("no picture yet: import an image or a level");
            int n = Columns;
            var columns = new BlockDefinition[n][];
            for (int c = 0; c < n; c++) columns[c] = new BlockDefinition[0];
            Tray = new TrayDefinition(columns);
            HandChanged();
        }

        /// <summary>Drops the tray, however it was made; the generator can then make one.</summary>
        public void DiscardTray() => DropTray();

        /// <summary>
        /// A hand-made tray to start from: the generator's for the picture as a classic level, then crates for what it does
        /// not count (<see cref="BalanceTray"/>). It adds up, but whether it can be won is the solver's question.
        /// </summary>
        public void StartTray(CancellationToken cancel = default) => TakeStart(LevelBaker.Bake(ForStart(), cancel));

        /// <summary>The classic level <see cref="StartTray"/> has the generator make a tray for (for another thread).</summary>
        public LevelDefinition ForStart()
        {
            LevelDefinition classic = ForGenerator();
            classic.SchemaVersion = LevelDefinition.CurrentSchemaVersion;
            classic.Rules = null;
            return classic;
        }

        /// <summary>Takes the tray baked from <see cref="ForStart"/> as a hand-made one, balanced.</summary>
        public void TakeStart(BakeResult baked)
        {
            if (baked == null) throw new ArgumentNullException(nameof(baked));
            Tray = baked.Level.Tray.DeepCopy();
            HandChanged();
            BalanceTray();
        }

        /// <summary>Adds a crate at the back of a column; its row, or -1 (no such column or color, or a bad count).</summary>
        public int AddCrate(int column, int color, int count)
        {
            if (Tray == null || column < 0 || column >= Tray.Columns.Length || !IsCrate(color, count)) return -1;
            Tray.Columns[column] = Tray.Columns[column].Concat(new[] { new BlockDefinition(NextCrateId(), color, count) }).ToArray();
            HandChanged();
            return Tray.Columns[column].Length - 1;
        }

        /// <summary>Makes a crate a classic one of this color and count (a multi-color one too). False for no change.</summary>
        public bool SetCrate(int column, int row, int color, int count)
        {
            if (!Holds(column, row) || !IsCrate(color, count)) return false;
            BlockDefinition now = Tray.Columns[column][row];
            if (now.Quota == null && now.Color == color && now.Count == count) return false;
            Tray.Columns[column][row] = new BlockDefinition(now.Id, color, count);
            HandChanged();
            return true;
        }

        /// <summary>
        /// Gives a crate a quota per color (Task 45): 2 to 4 different palette colors, 1 to 9999 trucks in all. Not in a level
        /// with a mechanic multi-color crates do not combine with (<see cref="BlockedBy"/>): false then, or for no change.
        /// </summary>
        public bool SetCrateQuota(int column, int row, IReadOnlyList<ColorQuota> quota)
        {
            if (!Holds(column, row) || quota == null || quota.Count < LevelValidator.MinCrateColors || quota.Count > LevelValidator.MaxCrateColors) return false;
            if (!CanAdd(Mechanics.MultiColorName)) return false;
            long total = 0;
            for (int k = 0; k < quota.Count; k++)
            {
                if (!IsCrate(quota[k].Color, quota[k].Count)) return false;
                for (int j = 0; j < k; j++)
                    if (quota[j].Color == quota[k].Color) return false;
                total += quota[k].Count;
            }
            if (total > LevelValidator.MaxCrateCount) return false;
            BlockDefinition now = Tray.Columns[column][row];
            if (now.Quota != null && now.Quota.Length == quota.Count && now.Quota.Zip(quota, (a, b) => a.Color == b.Color && a.Count == b.Count).All(x => x)) return false;
            Tray.Columns[column][row] = new BlockDefinition(now.Id, quota.ToArray());
            HandChanged();
            return true;
        }

        public bool RemoveCrate(int column, int row)
        {
            if (!Holds(column, row)) return false;
            Tray.Columns[column] = Tray.Columns[column].Where((_, k) => k != row).ToArray();
            HandChanged();
            return true;
        }

        /// <summary>
        /// Moves a crate to row <paramref name="toRow"/> of a column (its row once it is there; past the end: the back).
        /// False if it is there already, or there is no such crate or column.
        /// </summary>
        public bool MoveCrate(int column, int row, int toColumn, int toRow)
        {
            if (!Holds(column, row) || toColumn < 0 || toColumn >= Tray.Columns.Length || toRow < 0) return false;
            BlockDefinition crate = Tray.Columns[column][row];
            var from = Tray.Columns[column].ToList();
            from.RemoveAt(row);
            var to = toColumn == column ? from : Tray.Columns[toColumn].ToList();
            toRow = Math.Min(toRow, to.Count);
            if (toColumn == column && toRow == row) return false;
            to.Insert(toRow, crate);
            Tray.Columns[column] = from.ToArray();
            Tray.Columns[toColumn] = to.ToArray();
            HandChanged();
            return true;
        }

        /// <summary>Adds an empty column at the end. False without a tray, or when it has the most a tray may have.</summary>
        public bool AddColumn()
        {
            if (Tray == null || Tray.Columns.Length >= LevelValidator.MaxColumns) return false;
            Tray.Columns = Tray.Columns.Concat(new[] { new BlockDefinition[0] }).ToArray();
            HandChanged();
            return true;
        }

        /// <summary>Removes an empty column. False for one that holds crates, or the last one.</summary>
        public bool RemoveColumn(int column)
        {
            if (Tray == null || column < 0 || column >= Tray.Columns.Length || Tray.Columns[column].Length > 0 || Tray.Columns.Length <= LevelValidator.MinColumns) return false;
            Tray.Columns = Tray.Columns.Where((_, k) => k != column).ToArray();
            HandChanged();
            return true;
        }

        /// <summary>
        /// Makes the tray add up, changing as little as it can: trucks too many are taken off the crates at the back,
        /// missing ones come as new crates at the back of the shortest columns. False if it added up already.
        /// </summary>
        public bool BalanceTray()
        {
            if (Tray == null) return false;
            bool changed = false;
            foreach (ColorBalance b in TrayBalance())
            {
                if (b.Even) continue;
                changed = true;
                if (b.Missing < 0) TakeOff(b.Color, -b.Missing);
                for (int left = b.Missing; left > 0; left -= AddedCrateSize)
                {
                    int shortest = 0;
                    for (int c = 1; c < Tray.Columns.Length; c++)
                        if (Tray.Columns[c].Length < Tray.Columns[shortest].Length) shortest = c;
                    Tray.Columns[shortest] = Tray.Columns[shortest].Concat(new[] { new BlockDefinition(NextCrateId(), b.Color, Math.Min(left, AddedCrateSize)) }).ToArray();
                }
            }
            if (changed) HandChanged();
            return changed;
        }

        /// <summary>
        /// Makes multi-color crates (Task 45) of the tray's classic ones: up to this many pairs of different colors, the front
        /// ones first, each swapping half of the smaller one's trucks. The tray's totals stay the same. How many pairs it
        /// mixed; whether the tray can still be won is the solver's question.
        /// </summary>
        public int MixCrates(int pairs)
        {
            if (Tray == null) return 0;
            int mixed = 0;
            for (; mixed < pairs; mixed++)
                if (!MixOnePair()) break;
            return mixed;
        }

        bool MixOnePair()
        {
            var crates = new List<(int column, int row, BlockDefinition crate)>();
            for (int c = 0; c < Tray.Columns.Length; c++)
                for (int r = 0; r < Tray.Columns[c].Length; r++)
                    if (Tray.Columns[c][r].Quota == null && Tray.Columns[c][r].Count >= 2) crates.Add((c, r, CrateAt(c, r)));
            crates.Sort((x, y) => x.row != y.row ? x.row - y.row : x.column - y.column); // the front ones first
            for (int j = 1; j < crates.Count; j++)
                for (int i = 0; i < j; i++)
                {
                    BlockDefinition a = crates[i].crate, b = crates[j].crate;
                    if (a.Color == b.Color) continue;
                    int swap = Math.Min(a.Count, b.Count) / 2;
                    return SetCrateQuota(crates[i].column, crates[i].row, new[] { new ColorQuota(a.Color, a.Count - swap), new ColorQuota(b.Color, swap) }) &&
                           SetCrateQuota(crates[j].column, crates[j].row, new[] { new ColorQuota(b.Color, b.Count - swap), new ColorQuota(a.Color, swap) });
                }
            return false;
        }

        void TakeOff(int color, int trucks)
        {
            int deepest = Tray.Columns.Max(c => c.Length);
            for (int row = deepest - 1; row >= 0 && trucks > 0; row--)
                for (int c = Tray.Columns.Length - 1; c >= 0 && trucks > 0; c--)
                {
                    if (row >= Tray.Columns[c].Length) continue;
                    BlockDefinition b = Tray.Columns[c][row];
                    int has = b.TrucksOf(color), take = Math.Min(has, trucks);
                    if (take == 0) continue;
                    trucks -= take;
                    if (b.Quota == null)
                    {
                        if (take == has) Tray.Columns[c] = Tray.Columns[c].Where((_, k) => k != row).ToArray();
                        else Tray.Columns[c][row] = new BlockDefinition(b.Id, color, has - take);
                    }
                    else Tray.Columns[c][row] = Crate(b.Id, b.Quota.Select(q => (q.Color, q.Color == color ? q.Count - take : q.Count)));
                }
        }

        /// <summary>A crate of these colors: a color with no trucks left out, the same color's added up, one color left a classic crate.</summary>
        static BlockDefinition Crate(int id, IEnumerable<(int color, int count)> parts)
        {
            var quota = new List<ColorQuota>();
            foreach ((int color, int count) in parts)
            {
                if (count <= 0) continue;
                int k = quota.FindIndex(q => q.Color == color);
                if (k < 0) quota.Add(new ColorQuota(color, count));
                else quota[k] = new ColorQuota(color, quota[k].Count + count);
            }
            return quota.Count == 1 ? new BlockDefinition(id, quota[0].Color, quota[0].Count) : new BlockDefinition(id, quota.ToArray());
        }

        void RecolorTray(Func<int, int> map)
        {
            foreach (BlockDefinition[] column in Tray.Columns)
                for (int k = 0; k < column.Length; k++)
                    column[k] = column[k].Quota == null
                        ? new BlockDefinition(column[k].Id, map(column[k].Color), column[k].Count)
                        : Crate(column[k].Id, column[k].Quota.Select(q => (map(q.Color), q.Count)));
        }

        bool Holds(int column, int row) => Tray != null && column >= 0 && column < Tray.Columns.Length && row >= 0 && row < Tray.Columns[column].Length;

        bool IsCrate(int color, int count) =>
            color >= 0 && color < picture.Palette.Length && count >= LevelValidator.MinCrateCount && count <= LevelValidator.MaxCrateCount;

        int NextCrateId()
        {
            int last = -1;
            foreach (BlockDefinition[] column in Tray.Columns)
                foreach (BlockDefinition b in column) last = Math.Max(last, b.Id);
            return last + 1;
        }

        void HandChanged()
        {
            TrayIsHandMade = true;
            // The settings written with the level say its column count (the validator's S3).
            generation.Columns = Math.Max(LevelValidator.MinColumns, Math.Min(LevelValidator.MaxColumns, Tray.Columns.Length));
            Changed();
        }
    }
}
