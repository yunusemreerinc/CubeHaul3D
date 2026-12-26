using System.Collections.Generic;

namespace CubeHaul.Levels
{
    /// <summary>Issue codes, identical to the TypeScript validator's (Tools/level-format/src/validate.ts).</summary>
    public static class IssueCodes
    {
        public const string JsonSyntax = "JSON_SYNTAX";
        public const string WrongType = "WRONG_TYPE";
        public const string MissingField = "MISSING_FIELD";
        public const string UnknownField = "UNKNOWN_FIELD";
        public const string UnsupportedSchemaVersion = "UNSUPPORTED_SCHEMA_VERSION";
        public const string InvalidValue = "INVALID_VALUE";
        public const string OutOfRange = "OUT_OF_RANGE";
        public const string CellsLength = "CELLS_LENGTH";
        public const string CellColor = "CELL_COLOR";
        public const string EmptyPicture = "EMPTY_PICTURE";
        public const string TrayEmpty = "TRAY_EMPTY";
        public const string DuplicateCrateId = "DUPLICATE_CRATE_ID";
        public const string CrateColor = "CRATE_COLOR";
        public const string TrayTotalMismatch = "TRAY_TOTAL_MISMATCH";
        public const string ColumnCountMismatch = "COLUMN_COUNT_MISMATCH";
        public const string NoTrayOrGeneration = "NO_TRAY_OR_GENERATION";
        public const string DifficultyWithoutTray = "DIFFICULTY_WITHOUT_TRAY";
        public const string DifficultyLabelMismatch = "DIFFICULTY_LABEL_MISMATCH";
        // mechanics (schema version 2, Task 42, docs/MECHANICS.md)
        public const string UnknownMechanic = "UNKNOWN_MECHANIC";
        public const string DuplicateMechanic = "DUPLICATE_MECHANIC";
        public const string MechanicWithoutData = "MECHANIC_WITHOUT_DATA";
        public const string MechanicNotEnabled = "MECHANIC_NOT_ENABLED";
        public const string MechanicsNeedTray = "MECHANICS_NEED_TRAY";
        public const string MysteryCell = "MYSTERY_CELL";
        public const string DuplicateMysteryCell = "DUPLICATE_MYSTERY_CELL";
        public const string MysteryNeverRevealed = "MYSTERY_NEVER_REVEALED";
        public const string MechanicsNotCombinable = "MECHANICS_NOT_COMBINABLE";
        public const string IceCell = "ICE_CELL";
        public const string DuplicateIceCell = "DUPLICATE_ICE_CELL";
        public const string IceNeverMelts = "ICE_NEVER_MELTS";
        public const string KeyCell = "KEY_CELL";
        public const string DuplicateKey = "DUPLICATE_KEY";
        public const string DuplicateKeyCell = "DUPLICATE_KEY_CELL";
        public const string LockCell = "LOCK_CELL";
        public const string DuplicateLockCell = "DUPLICATE_LOCK_CELL";
        public const string UnknownKey = "UNKNOWN_KEY";
        public const string KeyNeverCollected = "KEY_NEVER_COLLECTED";
        public const string LockNeverOpens = "LOCK_NEVER_OPENS";
        public const string DuplicateCrateColor = "DUPLICATE_CRATE_COLOR";
        public const string StackedCell = "STACKED_CELL";
        public const string DuplicateStackedCell = "DUPLICATE_STACKED_CELL";
        public const string StackedColor = "STACKED_COLOR";
        public const string RoadCell = "ROAD_CELL";
        public const string DuplicateRoad = "DUPLICATE_ROAD";
        public const string RoadAlreadyOpen = "ROAD_ALREADY_OPEN";
        public const string RoadCondition = "ROAD_CONDITION";
        public const string RoadCollectCell = "ROAD_COLLECT_CELL";
        public const string RoadUnknownKey = "ROAD_UNKNOWN_KEY";
        public const string RoadNeverOpens = "ROAD_NEVER_OPENS";
        // boss files (Task 50, docs/BOSS.md)
        public const string BossStageId = "BOSS_STAGE_ID";
        public const string BossStageTheme = "BOSS_STAGE_THEME";
        public const string BossStageNeedsTray = "BOSS_STAGE_NEEDS_TRAY";
        public const string BossStageMechanic = "BOSS_STAGE_MECHANIC";
        // repository (C# only: a set of level files, not one file)
        /// <summary>A boss stage the greedy solver does not win (BossCatalog, Task 50).</summary>
        public const string BossStageUnsolved = "BOSS_STAGE_UNSOLVED";
        public const string DuplicateLevelId = "DUPLICATE_LEVEL_ID";
        // warnings
        public const string UnusedPaletteColor = "UNUSED_PALETTE_COLOR";
        public const string DuplicatePaletteColor = "DUPLICATE_PALETTE_COLOR";
        public const string BlockSizeOverride = "BLOCK_SIZE_OVERRIDE";
        public const string MysteryRevealedAtStart = "MYSTERY_REVEALED_AT_START";
        public const string KeyWithoutLock = "KEY_WITHOUT_LOCK";
        public const string CargoCapacityUnused = "CARGO_CAPACITY_UNUSED";
        public const string ChallengeActionUnaffordable = "CHALLENGE_ACTION_UNAFFORDABLE";
    }

    public sealed class LevelIssue
    {
        public string Code { get; }
        /// <summary>JSON Pointer (RFC 6901) to the offending value; "" is the whole document.</summary>
        public string Path { get; }
        public string Message { get; }

        public LevelIssue(string code, string path, string message)
        {
            Code = code;
            Path = path;
            Message = message;
        }

        public override string ToString() => $"{Code} {(Path.Length == 0 ? "(root)" : Path)}: {Message}";
    }

    public sealed class LevelReadResult
    {
        public bool Ok => Errors.Count == 0;
        /// <summary>Set only when there are no errors.</summary>
        public LevelDefinition Level { get; }
        public IReadOnlyList<LevelIssue> Errors { get; }
        public IReadOnlyList<LevelIssue> Warnings { get; }

        public LevelReadResult(LevelDefinition level, IReadOnlyList<LevelIssue> errors, IReadOnlyList<LevelIssue> warnings)
        {
            Level = level;
            Errors = errors;
            Warnings = warnings;
        }

        /// <summary>
        /// A readable report, one issue per line, e.g.
        /// <code>
        /// 2 errors:
        ///   - CELLS_LENGTH at /picture/cells: has 8 cells, expected width * height = 9
        ///   - DUPLICATE_CRATE_ID at /tray/columns/1/0/id: crate id 0 is used more than once
        /// </code>
        /// </summary>
        public string Describe()
        {
            var sb = new System.Text.StringBuilder();
            void Section(IReadOnlyList<LevelIssue> issues, string one, string many)
            {
                if (issues.Count == 0) return;
                if (sb.Length > 0) sb.Append('\n');
                sb.Append(issues.Count).Append(' ').Append(issues.Count == 1 ? one : many).Append(':');
                foreach (LevelIssue i in issues)
                    sb.Append("\n  - ").Append(i.Code).Append(" at ").Append(i.Path.Length == 0 ? "(root)" : i.Path).Append(": ").Append(i.Message);
            }
            Section(Errors, "error", "errors");
            Section(Warnings, "warning", "warnings");
            return sb.Length == 0 ? "no issues" : sb.ToString();
        }
    }
}
