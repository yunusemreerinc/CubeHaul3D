using System.Collections.Generic;

namespace CubeHaul.Levels.Boss
{
    /// <summary>
    /// A boss (Task 50, docs/BOSS.md): a theme's special final puzzle, not a fight. Two or three stages played one after
    /// another as one level; each stage is a whole level of its own (its board, tray, slots and mechanic), read and
    /// checked by the same <see cref="LevelValidator"/>. The boss has its own id: progress, stars and coins are kept
    /// under it once every stage is cleared, never under a stage's id. A file of its own format (*.boss.json), so the
    /// level format, the published levels and their order do not change.
    /// </summary>
    public sealed class BossLevelDefinition
    {
        /// <summary>The boss format's version (separate from the level format's).</summary>
        public const int CurrentSchemaVersion = 1;
        public const int MinStages = 2, MaxStages = 3;
        public const int MaxGoalLength = 80;

        /// <summary>"$schema": where editors find the JSON Schema; the game ignores it. Null if absent.</summary>
        public string SchemaUri { get; set; }
        public int SchemaVersion { get; set; } = CurrentSchemaVersion;
        public string BossId { get; set; }
        /// <summary>The theme this is the final of; every stage has the same.</summary>
        public string ThemeId { get; set; }
        public string Name { get; set; }
        public BossStageDefinition[] Stages { get; set; } = new BossStageDefinition[0];

        public int StageCount => Stages?.Length ?? 0;

        /// <summary>A fully independent copy.</summary>
        public BossLevelDefinition DeepCopy()
        {
            var copy = new BossLevelDefinition
            {
                SchemaUri = SchemaUri,
                SchemaVersion = SchemaVersion,
                BossId = BossId,
                ThemeId = ThemeId,
                Name = Name,
            };
            if (Stages == null)
            {
                copy.Stages = null;
                return copy;
            }
            copy.Stages = new BossStageDefinition[Stages.Length];
            for (int k = 0; k < Stages.Length; k++)
                if (Stages[k] != null) copy.Stages[k] = new BossStageDefinition(Stages[k].Goal, Stages[k].Level?.DeepCopy());
            return copy;
        }
    }

    /// <summary>One stage: what the player is told to do, and the level played.</summary>
    public sealed class BossStageDefinition
    {
        public BossStageDefinition() { }

        public BossStageDefinition(string goal, LevelDefinition level)
        {
            Goal = goal;
            Level = level;
        }

        /// <summary>The stage's goal in a few words ("Break the ice on the pond"), shown before and during the stage.</summary>
        public string Goal { get; set; }
        public LevelDefinition Level { get; set; }
    }

    public sealed class BossReadResult
    {
        public BossReadResult(BossLevelDefinition boss, IReadOnlyList<LevelIssue> errors, IReadOnlyList<LevelIssue> warnings)
        {
            Boss = boss;
            Errors = errors;
            Warnings = warnings;
        }

        public bool Ok => Errors.Count == 0;
        /// <summary>Set only when there are no errors.</summary>
        public BossLevelDefinition Boss { get; }
        public IReadOnlyList<LevelIssue> Errors { get; }
        public IReadOnlyList<LevelIssue> Warnings { get; }

        /// <summary>A readable report, one issue per line (as <see cref="LevelReadResult.Describe"/>).</summary>
        public string Describe() => new LevelReadResult(null, Errors, Warnings).Describe();
    }
}
