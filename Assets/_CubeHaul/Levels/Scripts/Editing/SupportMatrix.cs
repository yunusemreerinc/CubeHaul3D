using System;
using System.Collections.Generic;
using CubeHaul.Levels.Generation;

namespace CubeHaul.Levels.Editing
{
    /// <summary>How far a tool goes with a mechanic (Task 59).</summary>
    public enum Support
    {
        Full,
        /// <summary>With a limit, said in the note.</summary>
        Partial,
        None,
    }

    /// <summary>What the generator and the solver do with one mechanic.</summary>
    public sealed class MechanicSupport
    {
        /// <summary>The mechanic's JSON name, or null: the classic level.</summary>
        public string Mechanic { get; internal set; }
        public Support Generator { get; internal set; }
        public string GeneratorNote { get; internal set; }
        public Support Solver { get; internal set; }
        public string SolverNote { get; internal set; }
        /// <summary>The mechanics it can share a level with.</summary>
        public IReadOnlyList<string> CombinesWith { get; internal set; }
        /// <summary>May a boss stage use it?</summary>
        public bool BossStage { get; internal set; }

        public override string ToString() => $"{Mechanic ?? "classic"}: generator {Generator}, solver {Solver}";
    }

    /// <summary>
    /// What the generator and the solver can and cannot do, mechanic by mechanic (Task 59, docs/LEVEL_EDITOR.md). Asked of the
    /// code that does it (<see cref="LevelBaker.Refusal"/>, <see cref="MechanicDefinition.BoardPlaysIt"/>,
    /// <see cref="Mechanics.CanCombine"/>), so the table cannot promise what they refuse.
    /// </summary>
    public static class SupportMatrix
    {
        /// <summary>The classic level first, then every mechanic in the order of <see cref="Mechanics.All"/>.</summary>
        public static IReadOnlyList<MechanicSupport> All
        {
            get
            {
                var list = new List<MechanicSupport> { Of(null) };
                foreach (MechanicDefinition m in Mechanics.All) list.Add(Of(m.Name));
                return list;
            }
        }

        public static MechanicSupport Of(string mechanic)
        {
            if (mechanic == null)
                return new MechanicSupport
                {
                    Generator = Support.Full, GeneratorNote = "makes trays and checks them",
                    Solver = Support.Full, SolverNote = "plays its rules",
                    CombinesWith = new string[0], BossStage = true,
                };
            MechanicDefinition m = Mechanics.Find(mechanic) ?? throw new ArgumentException($"\"{mechanic}\" is not a mechanic", nameof(mechanic));
            string refusal = LevelBaker.Refusal(mechanic);
            var with = new List<string>();
            foreach (MechanicDefinition o in Mechanics.All)
                if (o.Name != mechanic && Mechanics.CanCombine(mechanic, o.Name)) with.Add(o.Name);
            // A challenge is played on the classic board: the generator's own check holds for it.
            bool classicBoard = mechanic == Mechanics.ChallengeName;
            return new MechanicSupport
            {
                Mechanic = mechanic,
                Generator = refusal != null ? Support.None : classicBoard ? Support.Full : Support.Partial,
                GeneratorNote = refusal ?? (classicBoard ? "makes trays and checks them" : "makes the classic picture's tray, then checks it by the level's rules"),
                Solver = m.BoardPlaysIt ? Support.Full : Support.None,
                SolverNote = m.BoardPlaysIt ? "plays its rules" : "does not play it: no claim either way",
                CombinesWith = with,
                BossStage = mechanic != Mechanics.ChallengeName, // docs/BOSS.md §1
            };
        }
    }
}
