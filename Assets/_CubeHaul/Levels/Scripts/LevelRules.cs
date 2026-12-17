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
        internal MechanicDefinition(string name, int sinceSchemaVersion, string summary)
        {
            Name = name;
            SinceSchemaVersion = sinceSchemaVersion;
            Summary = summary;
        }

        /// <summary>The name in <c>rules.mechanics</c> (and of its data section in <c>rules</c>).</summary>
        public string Name { get; }
        public int SinceSchemaVersion { get; }
        public string Summary { get; }

        public override string ToString() => Name;
    }

    /// <summary>The mechanics this reader knows, by name (the feature flags of <c>rules.mechanics</c>).</summary>
    public static class Mechanics
    {
        public const string MysteryName = "mystery";

        /// <summary>Mystery cubes (Task 42): a cube's color is hidden until a set condition reveals it.</summary>
        public static readonly MechanicDefinition Mystery = new MechanicDefinition(MysteryName, LevelDefinition.MechanicsSchemaVersion,
            "a cube's real color is fixed but hidden until it is first exposed or a neighbor is collected");

        static readonly MechanicDefinition[] all = { Mystery };

        /// <summary>Every mechanic known, in a fixed order.</summary>
        public static IReadOnlyList<MechanicDefinition> All => all;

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
        };

        /// <summary>
        /// The rules for a board (Domain). Only mechanics that are turned on count: a data section without its flag (which
        /// the validator rejects anyway) changes nothing.
        /// </summary>
        public BoardRules ToBoardRules()
        {
            var mystery = new List<MysteryCube>();
            if (Has(Levels.Mechanics.MysteryName) && Mystery?.Cubes != null)
                foreach (MysteryCubeDefinition m in Mystery.Cubes)
                    if (m != null) mystery.Add(new MysteryCube(m.Cell, m.Reveal));
            return mystery.Count == 0 ? BoardRules.Classic : new BoardRules(mystery);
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
