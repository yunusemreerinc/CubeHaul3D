using System;
using System.Collections.Generic;
using CubeHaul.Domain;

namespace CubeHaul.Levels
{
    /// <summary>
    /// A mechanic a level can turn on (Task 42, docs/MECHANICS.md): its JSON name, the schema version that brought it,
    /// and what it does. A level lists the ones it uses in <c>rules.mechanics</c>; nothing is on unless listed, and a
    /// classic (version 1) level has none.
    /// </summary>
    public sealed class MechanicDefinition
    {
        internal MechanicDefinition(string name, int sinceSchemaVersion, string summary, bool boardPlaysIt = true)
        {
            Name = name;
            SinceSchemaVersion = sinceSchemaVersion;
            Summary = summary;
            BoardPlaysIt = boardPlaysIt;
        }

        /// <summary>The name in <c>rules.mechanics</c> (and of its data section in <c>rules</c>).</summary>
        public string Name { get; }
        public int SinceSchemaVersion { get; }
        public string Summary { get; }
        /// <summary>
        /// Does the game's <see cref="Board"/> play by it (and so the solvers, which play through it)? A mechanic the
        /// format knows before the game does must say no: such a level is then refused, never played as a classic one.
        /// </summary>
        public bool BoardPlaysIt { get; }

        public override string ToString() => Name;
    }

    /// <summary>The mechanics this reader knows, by name (the feature flags of <c>rules.mechanics</c>).</summary>
    public static class Mechanics
    {
        public const string MysteryName = "mystery";
        public const string IceName = "ice";
        public const string KeysName = "keys";
        public const string MultiColorName = "multiColor";
        public const string StackedName = "stacked";
        public const string RoadsName = "roads";
        public const string BigTrucksName = "bigTrucks";
        public const string ChallengeName = "challenge";

        /// <summary>Mystery cubes (Task 42): a cube's color is hidden until a set condition reveals it.</summary>
        public static readonly MechanicDefinition Mystery = new MechanicDefinition(MysteryName, LevelDefinition.MechanicsSchemaVersion,
            "a cube's real color is fixed but hidden until it is first exposed or a neighbor is collected");

        /// <summary>Iced cubes (Task 43): 1 to 3 layers of ice, one lost per collection of a cube right next to it.</summary>
        public static readonly MechanicDefinition Ice = new MechanicDefinition(IceName, LevelDefinition.MechanicsSchemaVersion,
            "a cube is frozen under 1 to 3 layers of ice; each collection of an orthogonal neighbor takes one layer off");

        /// <summary>Keys and locks (Task 44): collecting a key cube opens the locked cubes and gates of its key.</summary>
        public static readonly MechanicDefinition Keys = new MechanicDefinition(KeysName, LevelDefinition.MechanicsSchemaVersion,
            "collecting a key cube opens every locked cube and gate of its key; until then they block the way");

        /// <summary>
        /// Multi-color crates (Task 45): a tray crate with a quota per color (3 red + 2 blue). Its data is in the tray (the
        /// crates written with "colors"), not in a section of rules; the engine plays it, the board is the classic one.
        /// </summary>
        public static readonly MechanicDefinition MultiColor = new MechanicDefinition(MultiColorName, LevelDefinition.MechanicsSchemaVersion,
            "a tray crate carries a quota per color; each truck hauls one of its colors with trucks left, and only that quota goes down");

        /// <summary>
        /// Stacked cubes (Task 46): a cube on top of another in the same cell. Only the top one can be taken; the cell stays
        /// full until both are collected.
        /// </summary>
        public static readonly MechanicDefinition Stacked = new MechanicDefinition(StackedName, LevelDefinition.MechanicsSchemaVersion,
            "a cube stands on another in the same cell; the one under it can be taken only once the top one is collected, and the cell blocks the way until both are gone");

        /// <summary>
        /// Road openings (Task 47, docs/ROADS.md): a walled side of a boundary cell opens for good, a new way in for the
        /// trucks, once a set cube is collected or a set key is earned.
        /// </summary>
        public static readonly MechanicDefinition Roads = new MechanicDefinition(RoadsName, LevelDefinition.MechanicsSchemaVersion,
            "a walled side of a boundary cell opens for good as a new way in for the trucks once a set cube is collected or a set key is earned");

        /// <summary>
        /// Big trucks (Task 48, docs/MECHANICS.md): every truck hauls up to <c>rules.bigTrucks.cargoCapacity</c> cubes of its
        /// color in one trip. A crate's count stays one unit per cube; the board is the classic one, the engine plays it.
        /// </summary>
        public static readonly MechanicDefinition BigTrucks = new MechanicDefinition(BigTrucksName, LevelDefinition.MechanicsSchemaVersion,
            "a truck hauls up to cargoCapacity cubes of its color in one trip, claiming the next reachable one after each collection; a crate's count is still one per cube");

        /// <summary>
        /// Challenge budget (Task 49, docs/CHALLENGE.md): a special level's tactics (hint, undo, Wild Truck, shuffle, +1 Slot)
        /// are paid for from a budget of its own, <c>rules.challenge</c>; tapping crates stays free. The board and the engine
        /// play the classic game, so the solvers do too; only the scene around the game (GameSessionDriver) spends it.
        /// </summary>
        public static readonly MechanicDefinition Challenge = new MechanicDefinition(ChallengeName, LevelDefinition.MechanicsSchemaVersion,
            "the level allows a set of tactics (hint, undo, Wild Truck, shuffle, +1 Slot), each with a cost paid from its own budget; tapping crates is free and the game is the classic one");

        static readonly MechanicDefinition[] all = { Mystery, Ice, Keys, MultiColor, Stacked, Roads, BigTrucks, Challenge };

        /// <summary>Every mechanic known, in a fixed order.</summary>
        public static IReadOnlyList<MechanicDefinition> All => all;

        /// <summary>
        /// May one level turn both on? Combinations are allowed one by one, once their rules together are defined and
        /// tested (Gate H, docs/MECHANICS.md). The only one so far: road openings with keys (Task 47), so that an opening
        /// can wait for a key. Any other pair is MECHANICS_NOT_COMBINABLE.
        /// </summary>
        public static bool CanCombine(string a, string b) =>
            (string.Equals(a, KeysName, StringComparison.Ordinal) && string.Equals(b, RoadsName, StringComparison.Ordinal)) ||
            (string.Equals(a, RoadsName, StringComparison.Ordinal) && string.Equals(b, KeysName, StringComparison.Ordinal));

        /// <summary>The mechanic of this JSON name (case-sensitive), or null.</summary>
        public static MechanicDefinition Find(string name)
        {
            foreach (MechanicDefinition m in all)
                if (string.Equals(m.Name, name, StringComparison.Ordinal)) return m;
            return null;
        }
    }

    /// <summary>
    /// A level's rules beyond cube-hunt's (schema version 2, Task 42, docs/MECHANICS.md): the mechanics turned on, and each
    /// one's data. Plain, mutable data like the rest of the model; <see cref="DeepCopy"/> shares nothing.
    /// </summary>
    public sealed class LevelRules
    {
        /// <summary>The mechanics turned on, by JSON name, in the file's order.</summary>
        public string[] Mechanics { get; set; }
        /// <summary>The mystery cubes, or null when the level has none.</summary>
        public MysteryRules Mystery { get; set; }
        /// <summary>The iced cubes (Task 43), or null when the level has none.</summary>
        public IceRules Ice { get; set; }
        /// <summary>The key cubes and locks (Task 44), or null when the level has none.</summary>
        public KeyRules Keys { get; set; }
        /// <summary>The cubes under other cubes (Task 46), or null when the level has none.</summary>
        public StackedRules Stacked { get; set; }
        /// <summary>The road openings (Task 47), or null when the level has none.</summary>
        public RoadRules Roads { get; set; }
        /// <summary>The trucks' cargo capacity (Task 48), or null when the level has no big trucks.</summary>
        public BigTruckRules BigTrucks { get; set; }
        /// <summary>The challenge budget and the tactics it pays for (Task 49), or null when the level is no challenge.</summary>
        public ChallengeRules Challenge { get; set; }

        /// <summary>Is this mechanic listed?</summary>
        public bool Has(string mechanic)
        {
            if (Mechanics == null) return false;
            foreach (string m in Mechanics)
                if (string.Equals(m, mechanic, StringComparison.Ordinal)) return true;
            return false;
        }

        public LevelRules DeepCopy() => new LevelRules
        {
            Mechanics = (string[])Mechanics?.Clone(),
            Mystery = Mystery?.DeepCopy(),
            Ice = Ice?.DeepCopy(),
            Keys = Keys?.DeepCopy(),
            Stacked = Stacked?.DeepCopy(),
            Roads = Roads?.DeepCopy(),
            BigTrucks = BigTrucks?.DeepCopy(),
            Challenge = Challenge?.DeepCopy(),
        };

        /// <summary>
        /// The challenge (Task 49): <c>rules.challenge</c> when the mechanic is turned on, else null (a normal level, every
        /// tactic as the game's settings have it). A section without its flag changes nothing.
        /// </summary>
        public ChallengeRules ActiveChallenge() => Has(Levels.Mechanics.ChallengeName) ? Challenge : null;

        /// <summary>
        /// Cubes a truck hauls in one trip (Task 48): <c>rules.bigTrucks.cargoCapacity</c> when big trucks are turned on,
        /// else 1 (classic). A section without its flag changes nothing, as for the board's mechanics.
        /// </summary>
        public int CargoCapacity() => Has(Levels.Mechanics.BigTrucksName) && BigTrucks != null ? BigTrucks.CargoCapacity : 1;

        /// <summary>
        /// The first mechanic turned on that the board does not play by (unknown, or <see cref="MechanicDefinition.BoardPlaysIt"/>
        /// false), or null when the board plays them all.
        /// </summary>
        public string Unsupported()
        {
            if (Mechanics == null) return null;
            foreach (string m in Mechanics)
            {
                MechanicDefinition d = Levels.Mechanics.Find(m);
                if (d == null || !d.BoardPlaysIt) return m ?? "(null)";
            }
            return null;
        }

        /// <summary>
        /// The rules for a board (Domain). Only mechanics that are turned on count: a data section without its flag (which
        /// the validator rejects anyway) changes nothing. A mechanic the board does not play by is refused
        /// (<see cref="NotSupportedException"/>): playing the level without it would be another level, and a solver's
        /// "solvable" about it a false one.
        /// </summary>
        public BoardRules ToBoardRules()
        {
            string unsupported = Unsupported();
            if (unsupported != null)
                throw new NotSupportedException($"mechanic \"{unsupported}\" is not played by this game's board, so the level cannot be played or solved");
            var mystery = new List<MysteryCube>();
            if (Has(Levels.Mechanics.MysteryName) && Mystery?.Cubes != null)
                foreach (MysteryCubeDefinition m in Mystery.Cubes)
                    if (m != null) mystery.Add(new MysteryCube(m.Cell, m.Reveal));
            var ice = new List<IceCube>();
            if (Has(Levels.Mechanics.IceName) && Ice?.Cubes != null)
                foreach (IceCubeDefinition c in Ice.Cubes)
                    if (c != null) ice.Add(new IceCube(c.Cell, c.Layers));
            var keys = new List<KeyCube>();
            var locks = new List<KeyLock>();
            if (Has(Levels.Mechanics.KeysName) && Keys != null)
            {
                // Keys are numbered by their order in rules.keys.cubes; a lock naming no key gets -1, which the board refuses.
                if (Keys.Cubes != null)
                    foreach (KeyCubeDefinition k in Keys.Cubes)
                        if (k != null) keys.Add(new KeyCube(k.Cell, Keys.IndexOf(k.Key)));
                if (Keys.Locks != null)
                    foreach (LockDefinition l in Keys.Locks)
                        if (l != null) locks.Add(new KeyLock(l.Cell, Keys.IndexOf(l.Key)));
            }
            var stacked = new List<StackedCube>();
            if (Has(Levels.Mechanics.StackedName) && Stacked?.Cubes != null)
                foreach (StackedCubeDefinition c in Stacked.Cubes)
                    if (c != null) stacked.Add(new StackedCube(c.Cell, c.Color));
            var roads = new List<RoadOpening>();
            if (Has(Levels.Mechanics.RoadsName) && Roads?.Openings != null)
                foreach (RoadOpeningDefinition o in Roads.Openings)
                {
                    if (o == null) continue;
                    // A key is numbered as the keys' own (the order of rules.keys.cubes); one naming no key gets -1, and
                    // an opening with no condition or two, which the board refuses.
                    int key = o.Key == null ? -1 : Has(Levels.Mechanics.KeysName) && Keys != null ? Keys.IndexOf(o.Key) : -1;
                    roads.Add(new RoadOpening(o.Cell, o.Side, o.Collect ?? -1, key));
                }
            return mystery.Count == 0 && ice.Count == 0 && keys.Count == 0 && locks.Count == 0 && stacked.Count == 0 && roads.Count == 0
                ? BoardRules.Classic
                : new BoardRules(mystery, ice, keys, locks, stacked, roads);
        }

        /// <summary>
        /// The colors of the cubes under the picture's cubes (Task 46), one per cell (<see cref="LevelDefinition.Empty"/>
        /// where there is none), or null when the level turns no stacks on. For views that show the level before a board.
        /// </summary>
        public int[] UnderColors(int cellCount)
        {
            if (!Has(Levels.Mechanics.StackedName) || Stacked?.Cubes == null) return null;
            var under = new int[cellCount];
            for (int i = 0; i < cellCount; i++) under[i] = LevelDefinition.Empty;
            foreach (StackedCubeDefinition c in Stacked.Cubes)
                if (c != null && c.Cell >= 0 && c.Cell < cellCount) under[c.Cell] = c.Color;
            return under;
        }
    }

    /// <summary>The <c>rules.mystery</c> section: which cubes are mystery cubes and how each is revealed.</summary>
    public sealed class MysteryRules
    {
        public MysteryCubeDefinition[] Cubes { get; set; }

        public MysteryRules() { }

        /// <summary>Copies the array and its entries.</summary>
        public MysteryRules(MysteryCubeDefinition[] cubes)
        {
            if (cubes == null) return;
            Cubes = new MysteryCubeDefinition[cubes.Length];
            for (int k = 0; k < cubes.Length; k++) Cubes[k] = cubes[k]?.DeepCopy();
        }

        public MysteryRules DeepCopy() => new MysteryRules(Cubes);

        /// <summary>The entry for this cell, or null.</summary>
        public MysteryCubeDefinition At(int cell)
        {
            if (Cubes == null) return null;
            foreach (MysteryCubeDefinition m in Cubes)
                if (m != null && m.Cell == cell) return m;
            return null;
        }
    }

    /// <summary>One mystery cube: its cell (row-major index into <c>picture.cells</c>, whose value is its real color).</summary>
    public sealed class MysteryCubeDefinition
    {
        public int Cell { get; set; }
        public MysteryReveal Reveal { get; set; }

        public MysteryCubeDefinition() { }

        public MysteryCubeDefinition(int cell, MysteryReveal reveal)
        {
            Cell = cell;
            Reveal = reveal;
        }

        public MysteryCubeDefinition DeepCopy() => new MysteryCubeDefinition(Cell, Reveal);

        public override string ToString() => $"mystery cube {Cell}: {MysteryRevealJson.ToJson(Reveal)}";
    }

    /// <summary>The <c>rules.ice</c> section (Task 43): which cubes are iced and under how many layers.</summary>
    public sealed class IceRules
    {
        public IceCubeDefinition[] Cubes { get; set; }

        public IceRules() { }

        /// <summary>Copies the array and its entries.</summary>
        public IceRules(IceCubeDefinition[] cubes)
        {
            if (cubes == null) return;
            Cubes = new IceCubeDefinition[cubes.Length];
            for (int k = 0; k < cubes.Length; k++) Cubes[k] = cubes[k]?.DeepCopy();
        }

        public IceRules DeepCopy() => new IceRules(Cubes);

        /// <summary>The entry for this cell, or null.</summary>
        public IceCubeDefinition At(int cell)
        {
            if (Cubes == null) return null;
            foreach (IceCubeDefinition c in Cubes)
                if (c != null && c.Cell == cell) return c;
            return null;
        }
    }

    /// <summary>One iced cube: its cell (row-major index into <c>picture.cells</c>) and its layers of ice, 1 to 3.</summary>
    public sealed class IceCubeDefinition
    {
        public int Cell { get; set; }
        public int Layers { get; set; }

        public IceCubeDefinition() { }

        public IceCubeDefinition(int cell, int layers)
        {
            Cell = cell;
            Layers = layers;
        }

        public IceCubeDefinition DeepCopy() => new IceCubeDefinition(Cell, Layers);

        public override string ToString() => $"iced cube {Cell}: {Layers} layers";
    }

    /// <summary>
    /// The <c>rules.stacked</c> section (Task 46): the cubes under the picture's cubes. The picture shows the top cube of
    /// each cell (what is seen from above); each entry puts a cube of its color under the one in its cell.
    /// </summary>
    public sealed class StackedRules
    {
        public StackedCubeDefinition[] Cubes { get; set; }

        public StackedRules() { }

        /// <summary>Copies the array and its entries.</summary>
        public StackedRules(StackedCubeDefinition[] cubes)
        {
            if (cubes == null) return;
            Cubes = new StackedCubeDefinition[cubes.Length];
            for (int k = 0; k < cubes.Length; k++) Cubes[k] = cubes[k]?.DeepCopy();
        }

        public StackedRules DeepCopy() => new StackedRules(Cubes);

        /// <summary>The entry for this cell, or null.</summary>
        public StackedCubeDefinition At(int cell)
        {
            if (Cubes == null) return null;
            foreach (StackedCubeDefinition c in Cubes)
                if (c != null && c.Cell == cell) return c;
            return null;
        }
    }

    /// <summary>
    /// One cube under another (Task 46): its cell (row-major index into <c>picture.cells</c>, whose value is the top cube's
    /// color) and its own palette color.
    /// </summary>
    public sealed class StackedCubeDefinition
    {
        public int Cell { get; set; }
        public int Color { get; set; }

        public StackedCubeDefinition() { }

        public StackedCubeDefinition(int cell, int color)
        {
            Cell = cell;
            Color = color;
        }

        public StackedCubeDefinition DeepCopy() => new StackedCubeDefinition(Cell, Color);

        public override string ToString() => $"cube under {Cell}: color {Color}";
    }

    /// <summary>The <c>rules.bigTrucks</c> section (Task 48): how many cubes a truck hauls in one trip.</summary>
    public sealed class BigTruckRules
    {
        /// <summary>The smallest capacity worth the mechanic (1 is the classic game).</summary>
        public const int MinCargoCapacity = 2;
        /// <summary>The biggest (GameEngine.MaxCargoCapacity).</summary>
        public const int MaxCargoCapacity = GameEngine.MaxCargoCapacity;

        public int CargoCapacity { get; set; }

        public BigTruckRules() { }

        public BigTruckRules(int cargoCapacity) => CargoCapacity = cargoCapacity;

        public BigTruckRules DeepCopy() => new BigTruckRules(CargoCapacity);

        public override string ToString() => $"cargo capacity {CargoCapacity}";
    }

    /// <summary>
    /// The tactics a challenge level may pay for (Task 49, docs/CHALLENGE.md), by the names <c>rules.challenge.actions</c>
    /// uses: the same as the coin economy's product ids (Gameplay.Economy.EconomyProducts), in a fixed order (the one the
    /// writer uses). Tapping a crate is never one of them: it is always free.
    /// </summary>
    public static class ChallengeActions
    {
        public const string Hint = "hint";
        public const string Undo = "undo";
        public const string WildTruck = "wild-truck";
        public const string Shuffle = "shuffle";
        public const string AddSlot = "add-slot";

        static readonly string[] all = { Hint, Undo, WildTruck, Shuffle, AddSlot };

        public static IReadOnlyList<string> All => all;

        public static bool IsKnown(string action) => action != null && Array.IndexOf(all, action) >= 0;
    }

    /// <summary>
    /// The <c>rules.challenge</c> section (Task 49, docs/CHALLENGE.md): a budget of tactic points for the whole play and the
    /// tactics allowed, each with its cost in points. A tactic not listed cannot be used in the level; a budget of 0 allows
    /// none. Coins (Task 37) are another matter: with the economy on, a tactic costs its coins too.
    /// </summary>
    public sealed class ChallengeRules
    {
        public const int MinBudget = 0, MaxBudget = 99;
        public const int MinCost = 1, MaxCost = 99;

        public int Budget { get; set; }
        /// <summary>Allowed tactic → its cost; the keys are <see cref="ChallengeActions"/> names.</summary>
        public Dictionary<string, int> Actions { get; set; } = new Dictionary<string, int>();

        public ChallengeRules() { }

        public ChallengeRules(int budget, IEnumerable<KeyValuePair<string, int>> actions)
        {
            Budget = budget;
            if (actions != null)
                foreach (KeyValuePair<string, int> a in actions) Actions[a.Key] = a.Value;
        }

        /// <summary>Is the tactic allowed, and at what cost (0: not allowed).</summary>
        public int CostOf(string action) => action != null && Actions != null && Actions.TryGetValue(action, out int cost) ? cost : 0;

        public bool Allows(string action) => CostOf(action) > 0;

        public ChallengeRules DeepCopy() => new ChallengeRules(Budget, Actions);

        public override string ToString()
        {
            var parts = new List<string>();
            foreach (string a in ChallengeActions.All)
                if (Allows(a)) parts.Add(a + " " + CostOf(a));
            return $"budget {Budget}" + (parts.Count > 0 ? ": " + string.Join(", ", parts) : ", no tactics");
        }
    }

    /// <summary>The <c>rules.roads</c> section (Task 47): the ways in that open during play, in the order they open.</summary>
    public sealed class RoadRules
    {
        public RoadOpeningDefinition[] Openings { get; set; }

        public RoadRules() { }

        /// <summary>Copies the array and its entries.</summary>
        public RoadRules(RoadOpeningDefinition[] openings)
        {
            if (openings == null) return;
            Openings = new RoadOpeningDefinition[openings.Length];
            for (int k = 0; k < openings.Length; k++) Openings[k] = openings[k]?.DeepCopy();
        }

        public RoadRules DeepCopy() => new RoadRules(Openings);

        /// <summary>The opening on this side of this cell, or null.</summary>
        public RoadOpeningDefinition At(int cell, Side side)
        {
            if (Openings == null) return null;
            foreach (RoadOpeningDefinition o in Openings)
                if (o != null && o.Cell == cell && o.Side == side) return o;
            return null;
        }
    }

    /// <summary>
    /// One road opening (Task 47): the side <see cref="Side"/> of the boundary cell <see cref="Cell"/> (row-major index
    /// into <c>picture.cells</c>), walled at the start, and its one condition: <see cref="Collect"/>, the cell of the cube
    /// whose collection opens it, or <see cref="Key"/>, the name of the key (rules.keys) whose earning does.
    /// </summary>
    public sealed class RoadOpeningDefinition
    {
        public int Cell { get; set; }
        public Side Side { get; set; }
        public int? Collect { get; set; }
        public string Key { get; set; }

        public RoadOpeningDefinition() { }

        public RoadOpeningDefinition(int cell, Side side, int? collect, string key = null)
        {
            Cell = cell;
            Side = side;
            Collect = collect;
            Key = key;
        }

        public RoadOpeningDefinition DeepCopy() => new RoadOpeningDefinition(Cell, Side, Collect, Key);

        public override string ToString() => Collect.HasValue
            ? $"road into {Cell} from the {SideJson.ToJson(Side)}: collect {Collect.Value}"
            : $"road into {Cell} from the {SideJson.ToJson(Side)}: key {Key}";
    }

    /// <summary>JSON names of a board <see cref="Side"/> (Task 47), case-sensitive.</summary>
    public static class SideJson
    {
        public const string Top = "top";
        public const string Right = "right";
        public const string Bottom = "bottom";
        public const string Left = "left";

        /// <summary>Every name, in <see cref="Side"/>'s order.</summary>
        public static readonly string[] Names = { Top, Right, Bottom, Left };

        public static bool TryParse(string text, out Side side)
        {
            for (int k = 0; k < Names.Length; k++)
                if (string.Equals(Names[k], text, StringComparison.Ordinal))
                {
                    side = (Side)k;
                    return true;
                }
            side = Side.Top;
            return false;
        }

        public static string ToJson(Side side) => (int)side >= 0 && (int)side < Names.Length ? Names[(int)side] : ((int)side).ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// The <c>rules.keys</c> section (Task 44): the key cubes, each holding a named key, and the locks each key opens (on a
    /// cube: a locked cube; on an empty cell: a gate).
    /// </summary>
    public sealed class KeyRules
    {
        public KeyCubeDefinition[] Cubes { get; set; }
        public LockDefinition[] Locks { get; set; }

        public KeyRules() { }

        /// <summary>Copies the arrays and their entries.</summary>
        public KeyRules(KeyCubeDefinition[] cubes, LockDefinition[] locks)
        {
            if (cubes != null)
            {
                Cubes = new KeyCubeDefinition[cubes.Length];
                for (int k = 0; k < cubes.Length; k++) Cubes[k] = cubes[k]?.DeepCopy();
            }
            if (locks != null)
            {
                Locks = new LockDefinition[locks.Length];
                for (int k = 0; k < locks.Length; k++) Locks[k] = locks[k]?.DeepCopy();
            }
        }

        public KeyRules DeepCopy() => new KeyRules(Cubes, Locks);

        /// <summary>The key's number on the board: the index of the first cube holding it in <see cref="Cubes"/>, or -1.</summary>
        public int IndexOf(string key)
        {
            if (Cubes == null || key == null) return -1;
            for (int k = 0; k < Cubes.Length; k++)
                if (Cubes[k] != null && string.Equals(Cubes[k].Key, key, StringComparison.Ordinal)) return k;
            return -1;
        }

        /// <summary>The key cube in this cell, or null.</summary>
        public KeyCubeDefinition KeyAt(int cell)
        {
            if (Cubes == null) return null;
            foreach (KeyCubeDefinition k in Cubes)
                if (k != null && k.Cell == cell) return k;
            return null;
        }

        /// <summary>The lock on this cell, or null.</summary>
        public LockDefinition LockAt(int cell)
        {
            if (Locks == null) return null;
            foreach (LockDefinition l in Locks)
                if (l != null && l.Cell == cell) return l;
            return null;
        }
    }

    /// <summary>One key cube (Task 44): its cell (a cube of the picture) and the name of the key it holds.</summary>
    public sealed class KeyCubeDefinition
    {
        public int Cell { get; set; }
        public string Key { get; set; }

        public KeyCubeDefinition() { }

        public KeyCubeDefinition(int cell, string key)
        {
            Cell = cell;
            Key = key;
        }

        public KeyCubeDefinition DeepCopy() => new KeyCubeDefinition(Cell, Key);

        public override string ToString() => $"key cube {Cell}: {Key}";
    }

    /// <summary>One lock (Task 44): its cell (a cube: locked cube; empty: gate) and the name of the key that opens it.</summary>
    public sealed class LockDefinition
    {
        public int Cell { get; set; }
        public string Key { get; set; }

        public LockDefinition() { }

        public LockDefinition(int cell, string key)
        {
            Cell = cell;
            Key = key;
        }

        public LockDefinition DeepCopy() => new LockDefinition(Cell, Key);

        public override string ToString() => $"lock {Cell}: {Key}";
    }

    /// <summary>JSON names of <see cref="MysteryReveal"/>, culture-independent and case-sensitive.</summary>
    public static class MysteryRevealJson
    {
        public const string Exposed = "exposed";
        public const string NeighborCollected = "neighborCollected";

        public static bool TryParse(string text, out MysteryReveal reveal)
        {
            switch (text)
            {
                case Exposed:
                    reveal = MysteryReveal.Exposed;
                    return true;
                case NeighborCollected:
                    reveal = MysteryReveal.NeighborCollected;
                    return true;
                default:
                    reveal = MysteryReveal.None;
                    return false;
            }
        }

        /// <summary>The JSON name; for a value that has none (None, Never), its number, which the validator rejects.</summary>
        public static string ToJson(MysteryReveal reveal)
        {
            switch (reveal)
            {
                case MysteryReveal.Exposed: return Exposed;
                case MysteryReveal.NeighborCollected: return NeighborCollected;
                default: return ((int)reveal).ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
        }
    }
}
