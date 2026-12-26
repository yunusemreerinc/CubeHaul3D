using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CubeHaul.Levels.Boss;

namespace CubeHaul.Levels.Editing
{
    /// <summary>One stage being edited: its goal and its level, a draft like any other.</summary>
    public sealed class BossDraftStage
    {
        public BossDraftStage(string goal, LevelDraft level)
        {
            Goal = goal;
            Level = level ?? throw new ArgumentNullException(nameof(level));
        }

        public string Goal { get; set; }
        public LevelDraft Level { get; }
    }

    /// <summary>
    /// A boss being made in the level editor (Task 59, docs/BOSS.md): two or three stages, each an ordinary
    /// <see cref="LevelDraft"/> edited with the same tools, saved as one *.boss.json. The rules are the boss format's own
    /// (<see cref="BossValidator"/>); every issue says its stage and where in it. Engine-free.
    /// </summary>
    public sealed class BossDraft
    {
        public const string Extension = ".boss.json";

        readonly List<BossDraftStage> stages = new List<BossDraftStage>();
        string schemaUri;

        public string BossId { get; set; } = "my-boss";
        public string ThemeId { get; set; } = "default";
        public string Name { get; set; } = "My Boss";
        public IReadOnlyList<BossDraftStage> Stages => stages;

        /// <summary>Adds a copy of this level as the last stage, in the boss's theme. False when there are three already.</summary>
        public bool AddStage(LevelDraft level, string goal)
        {
            if (level == null || level.Width == 0 || stages.Count >= BossLevelDefinition.MaxStages) return false;
            LevelDraft copy = LevelDraft.FromDefinition(level.ToDefinition());
            copy.ThemeId = ThemeId;
            stages.Add(new BossDraftStage(goal, copy));
            return true;
        }

        /// <summary>Puts a level edited elsewhere back into its stage (its goal stays).</summary>
        public bool SetStage(int stage, LevelDraft level)
        {
            if (stage < 0 || stage >= stages.Count || level == null || level.Width == 0) return false;
            stages[stage] = new BossDraftStage(stages[stage].Goal, LevelDraft.FromDefinition(level.ToDefinition()));
            return true;
        }

        public bool RemoveStage(int stage)
        {
            if (stage < 0 || stage >= stages.Count) return false;
            stages.RemoveAt(stage);
            return true;
        }

        public bool MoveStage(int from, int to)
        {
            if (from < 0 || from >= stages.Count || to < 0 || to >= stages.Count || from == to) return false;
            BossDraftStage s = stages[from];
            stages.RemoveAt(from);
            stages.Insert(to, s);
            return true;
        }

        /// <summary>Gives the boss and every stage this theme (they must share one).</summary>
        public void SetTheme(string themeId)
        {
            ThemeId = themeId;
            foreach (BossDraftStage s in stages) s.Level.ThemeId = themeId;
        }

        public BossLevelDefinition ToDefinition() => new BossLevelDefinition
        {
            SchemaUri = schemaUri,
            BossId = BossId,
            ThemeId = ThemeId,
            Name = Name,
            Stages = stages.Select(s => new BossStageDefinition(s.Goal, s.Level.ToDefinition())).ToArray(),
        };

        public static BossDraft FromDefinition(BossLevelDefinition boss)
        {
            if (boss == null) throw new ArgumentNullException(nameof(boss));
            var draft = new BossDraft { schemaUri = boss.SchemaUri, BossId = boss.BossId, ThemeId = boss.ThemeId, Name = boss.Name };
            foreach (BossStageDefinition s in boss.Stages) draft.stages.Add(new BossDraftStage(s.Goal, LevelDraft.FromDefinition(s.Level)));
            return draft;
        }

        /// <summary>Reads a boss file: a draft, or null and the reasons.</summary>
        public static BossDraft FromJson(string text, out IReadOnlyList<LevelIssue> errors)
        {
            BossReadResult read = BossValidator.Read(text);
            errors = read.Errors;
            return read.Ok ? FromDefinition(read.Boss) : null;
        }

        /// <summary>A boss the editor put aside itself, back as it was, errors and all (as <see cref="LevelDraft.Reopen"/>).</summary>
        public static BossDraft Reopen(string text)
        {
            try
            {
                Json.JsonValue root = Json.JsonParser.Parse(text ?? "");
                string Text(Json.JsonValue v, string key) => v.Has(key) && v.Get(key).Kind == Json.JsonKind.String ? v.Get(key).String : null;
                if (!root.IsObject || !root.Has("stages")) return null;
                var draft = new BossDraft { schemaUri = Text(root, "$schema"), BossId = Text(root, "bossId"), ThemeId = Text(root, "themeId"), Name = Text(root, "name") };
                foreach (Json.JsonValue s in root.Get("stages").Items)
                {
                    LevelDefinition level = LevelValidator.BuildUnchecked(s.Get("level"));
                    if (level?.Picture?.Cells == null) return null;
                    draft.stages.Add(new BossDraftStage(Text(s, "goal"), LevelDraft.FromDefinition(level)));
                }
                return draft;
            }
            catch (Json.JsonParseException)
            {
                return null;
            }
        }

        /// <summary>The boss file's text. Only for a boss without errors (<see cref="Issues"/>).</summary>
        public string ToJson() => BossWriter.ToJson(ToDefinition());

        /// <summary>Everything wrong with the boss, each with its stage and where in it. Not whether it can be won: <see cref="Verify"/>.</summary>
        /// <param name="takenIds">Ids of the game's levels and other bosses: neither the boss nor a stage may use one.</param>
        public List<DraftIssue> Issues(ICollection<string> takenIds = null)
        {
            BossLevelDefinition boss = ToDefinition();
            var issues = new List<DraftIssue>();
            BossReadResult read = BossValidator.Validate(boss);
            foreach (LevelIssue e in read.Errors) issues.Add(new DraftIssue(true, e.Code, e.Path, e.Message, Locate(boss, e.Path)));
            foreach (LevelIssue w in read.Warnings) issues.Add(new DraftIssue(false, w.Code, w.Path, w.Message, Locate(boss, w.Path)));
            if (takenIds == null) return issues;
            void Taken(string id, string path)
            {
                if (id != null && takenIds.Contains(id))
                    issues.Add(new DraftIssue(true, IssueCodes.DuplicateLevelId, path, $"\"{id}\" is already a level's or a boss's id", Locate(boss, path)));
            }
            Taken(BossId, "/bossId");
            for (int k = 0; k < stages.Count; k++) Taken(stages[k].Level.LevelId, Pointer.At("/stages", k) + "/level/levelId");
            return issues;
        }

        /// <summary>Every stage checked by itself, in order (docs/BOSS.md: a boss can be won when all of its stages can).</summary>
        public VerifyReport[] Verify(VerifyOptions options = null, CancellationToken cancel = default) =>
            stages.Select(s => LevelVerifier.Verify(s.Level.ToDefinition(), options, cancel)).ToArray();

        static IssueLocation Locate(BossLevelDefinition boss, string path)
        {
            string[] p = path.Split('/');
            if (p.Length < 3 || p[1] != "stages" || !int.TryParse(p[2], out int stage)) return IssueLocation.OfSetting(p.Length > 1 ? p[1] : "boss");
            if (p.Length < 5 || p[3] != "level" || stage >= boss.Stages.Length) return IssueLocation.OfSetting(p.Length > 3 ? p[3] : "stages").InStage(stage);
            return DraftIssue.Locate(boss.Stages[stage].Level, "/" + string.Join("/", p.Skip(4))).InStage(stage);
        }
    }
}
