using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using CubeHaul.Levels.Generation;

namespace CubeHaul.Levels.Boss
{
    /// <summary>
    /// Can every stage of a boss be won, each on its own (Task 50, docs/BOSS.md)? Each stage is played by the greedy
    /// solver from its own start, by its own rules and without boosters: nothing of one stage helps or hurts another, so
    /// a boss is winnable when all of its stages are.
    /// </summary>
    public static class BossCheck
    {
        public static SolveCheck[] Stages(BossLevelDefinition boss)
        {
            if (boss == null) throw new ArgumentNullException(nameof(boss));
            var checks = new SolveCheck[boss.StageCount];
            for (int k = 0; k < checks.Length; k++) checks[k] = GreedySolver.Check(boss.Stages[k].Level);
            return checks;
        }

        /// <summary>True when every stage is solved; else <paramref name="problem"/> names those that are not.</summary>
        public static bool AllSolved(BossLevelDefinition boss, out string problem)
        {
            var sb = new StringBuilder();
            SolveCheck[] checks = Stages(boss);
            for (int k = 0; k < checks.Length; k++)
                if (!checks[k].Solved)
                    sb.Append(sb.Length > 0 ? "; " : "").Append("stage ").Append(k + 1).Append(" (").Append(boss.Stages[k].Level.LevelId).Append("): ").Append(checks[k]);
            problem = sb.Length > 0 ? sb.ToString() : null;
            return checks.Length > 0 && problem == null;
        }
    }

    /// <summary>
    /// A set of boss files, apart from the levels (Task 50): for now the development catalog LevelFormat/bosses, which the
    /// game does not ship. A boss that does not read, is not solvable, or uses an id of the game's levels or of another
    /// boss is left out and listed in <see cref="Errors"/>.
    /// </summary>
    public sealed class BossCatalog
    {
        readonly List<BossLevelDefinition> bosses = new List<BossLevelDefinition>();
        readonly List<LevelLoadError> errors = new List<LevelLoadError>();

        BossCatalog() { }

        public int Count => bosses.Count;
        public IReadOnlyList<LevelLoadError> Errors => errors;

        /// <summary>A copy of the boss at this index.</summary>
        public BossLevelDefinition GetAt(int index) => bosses[index].DeepCopy();

        /// <param name="takenIds">The game's level ids: neither a boss nor a stage may use one (progress is kept by id).</param>
        public static BossCatalog Load(IEnumerable<LevelSource> sources, IEnumerable<string> takenIds = null)
        {
            if (sources == null) throw new ArgumentNullException(nameof(sources));
            var catalog = new BossCatalog();
            var used = new HashSet<string>(takenIds ?? new string[0], StringComparer.Ordinal);
            foreach (LevelSource source in sources)
            {
                BossReadResult read = BossValidator.Read(source.Text);
                var issues = new List<LevelIssue>(read.Errors);
                if (read.Ok)
                {
                    if (used.Contains(read.Boss.BossId)) issues.Add(Taken("/bossId", read.Boss.BossId));
                    for (int k = 0; k < read.Boss.StageCount; k++)
                        if (used.Contains(read.Boss.Stages[k].Level.LevelId))
                            issues.Add(Taken(Pointer.At("/stages", k) + "/level/levelId", read.Boss.Stages[k].Level.LevelId));
                    if (!BossCheck.AllSolved(read.Boss, out string problem))
                        issues.Add(new LevelIssue(IssueCodes.BossStageUnsolved, "/stages", problem));
                }
                if (issues.Count > 0)
                {
                    catalog.errors.Add(new LevelLoadError(source.Name, issues));
                    continue;
                }
                used.Add(read.Boss.BossId);
                foreach (BossStageDefinition s in read.Boss.Stages) used.Add(s.Level.LevelId);
                catalog.bosses.Add(read.Boss);
            }
            return catalog;
        }

        /// <summary>Every *.boss.json of a folder, by file name (tools and tests).</summary>
        public static BossCatalog LoadDirectory(string directory, IEnumerable<string> takenIds = null)
        {
            string[] files = Directory.GetFiles(directory, "*.boss.json");
            Array.Sort(files, StringComparer.Ordinal);
            var sources = new List<LevelSource>();
            foreach (string f in files) sources.Add(new LevelSource(Path.GetFileName(f), File.ReadAllText(f, Encoding.UTF8)));
            return Load(sources, takenIds);
        }

        static LevelIssue Taken(string path, string id) => new LevelIssue(IssueCodes.DuplicateLevelId, path, $"\"{id}\" is already a level's or a boss's id");
    }
}
