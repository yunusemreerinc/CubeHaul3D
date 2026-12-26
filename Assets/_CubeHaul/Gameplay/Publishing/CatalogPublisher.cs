using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using CubeHaul.Levels.Json;

namespace CubeHaul.Gameplay.Publishing
{
    /// <summary>How a draft stands against what is published (Task 59).</summary>
    public enum DraftStatus
    {
        /// <summary>Its id is free: a new level.</summary>
        New,
        /// <summary>The level in the game, unchanged.</summary>
        SameAsPublished,
        /// <summary>The game has a level of this id with other content: this is a changed copy, and cannot replace it.</summary>
        DiffersFromPublished,
        /// <summary>The id belongs to something else published: a shelved level, or one of a level's difficulties.</summary>
        IdTaken,
    }

    /// <summary>A draft compared with what is published under its id.</summary>
    public sealed class DraftComparison
    {
        public DraftStatus Status { get; internal set; }
        /// <summary>Where the id is taken ("the game", "the shelf", ...), or null.</summary>
        public string Where { get; internal set; }
        /// <summary>What differs from the published level, part by part; empty when nothing does or it was not compared.</summary>
        public IReadOnlyList<string> Differences { get; internal set; } = new string[0];
        /// <summary>The next free id, when this one is not.</summary>
        public string FreeId { get; internal set; }
    }

    /// <summary>
    /// What is published, read once: the game's levels, themes and lock, and the locks of the difficulties and the shelf
    /// (enough to know every id ever taken without reading thousands of files). Read-only.
    /// </summary>
    public sealed class CatalogState
    {
        public const string ContentFolder = "Assets/_CubeHaul/Levels/Content";
        public const string ThemesPath = "Assets/_CubeHaul/Levels/themes.json";
        public const string LockPath = "Assets/_CubeHaul/Levels/published-levels.json";
        const string TiersLockPath = "Assets/_CubeHaul/Levels/published-tiers.json";
        const string ShelfFolder = "LevelShelf/Content";
        const string ShelfLockPath = "LevelShelf/published-levels.json", ShelfTiersLockPath = "LevelShelf/published-tiers.json";

        readonly Dictionary<string, string> takenBy = new Dictionary<string, string>(StringComparer.Ordinal);

        CatalogState() { }

        public LevelRepository Content { get; private set; }
        public ThemeSet Themes { get; private set; }
        public IReadOnlyList<PublishedLevel> Published { get; private set; }
        /// <summary>The level files' names, in the game and on the shelf: a new one is numbered after them all.</summary>
        public IReadOnlyList<string> FileNames { get; private set; }
        /// <summary>What is wrong with the catalog as it is (a published level changed or missing, a bad file): nothing is published until it is right.</summary>
        public IReadOnlyList<string> Problems { get; private set; }
        /// <summary>Every id in use.</summary>
        public ICollection<string> TakenIds => takenBy.Keys;

        /// <summary>Who uses this id ("the game", "the shelf", "a difficulty of a level", ...), or null when it is free.</summary>
        public string WhoHas(string levelId) => levelId != null && takenBy.TryGetValue(levelId, out string who) ? who : null;

        /// <param name="root">The project's folder (the one holding Assets and LevelShelf).</param>
        public static CatalogState Load(string root)
        {
            string At(string relative) => Path.Combine(root, relative.Replace('/', Path.DirectorySeparatorChar));
            List<PublishedLevel> Lock(string relative) => File.Exists(At(relative)) ? PublishedLevels.Read(File.ReadAllText(At(relative), Encoding.UTF8)) : new List<PublishedLevel>();
            string[] Files(string relative) => Directory.Exists(At(relative)) ? Directory.GetFiles(At(relative), "*" + LevelFiles.Extension).Select(Path.GetFileName).ToArray() : new string[0];

            var state = new CatalogState
            {
                Content = LevelRepository.LoadDirectory(At(ContentFolder)),
                Themes = ThemeSet.Read(File.ReadAllText(At(ThemesPath), Encoding.UTF8)),
                Published = Lock(LockPath),
            };
            string[] shelf = Files(ShelfFolder);
            state.FileNames = Files(ContentFolder).Concat(shelf).ToList();
            void Take(IEnumerable<string> ids, string who)
            {
                foreach (string id in ids)
                    if (id != null && !state.takenBy.ContainsKey(id)) state.takenBy.Add(id, who);
            }
            Take(state.Content.LevelIds, "the game");
            Take(state.Published.Select(p => p.LevelId), "the game");
            Take(state.Themes.Retired, "a retired level");
            Take(state.Themes.Themes.SelectMany(t => t.LevelIds), "the game");
            Take(Lock(TiersLockPath).Select(p => p.LevelId), "a difficulty of one of the game's levels");
            Take(Lock(ShelfLockPath).Select(p => p.LevelId), "the shelf");
            Take(shelf.Select(LevelFiles.IdOf), "the shelf");
            Take(Lock(ShelfTiersLockPath).Select(p => p.LevelId), "a difficulty of a shelved level");

            var problems = new List<string>(state.Themes.Problems.Select(p => "themes.json: " + p));
            foreach (LevelLoadError e in state.Content.Errors) problems.Add(e.ToString());
            problems.AddRange(PublishedLevels.Compare(state.Published, PublishedLevels.Of(state.Content), out List<PublishedLevel> unlocked));
            foreach (PublishedLevel u in unlocked) problems.Add($"\"{u.LevelId}\" is in {ContentFolder} but not in published-levels.json");
            state.Problems = problems;
            return state;
        }

        /// <summary>The draft against what is published under its id.</summary>
        public DraftComparison Compare(LevelDefinition draft)
        {
            if (draft == null) throw new ArgumentNullException(nameof(draft));
            string who = WhoHas(draft.LevelId);
            if (who == null) return new DraftComparison { Status = DraftStatus.New };
            var c = new DraftComparison { Status = DraftStatus.IdTaken, Where = who, FreeId = FreeId(draft.LevelId) };
            if (!Content.TryGet(draft.LevelId, out LevelDefinition published)) return c;
            c.Differences = Differences(published, draft);
            c.Status = c.Differences.Count == 0 ? DraftStatus.SameAsPublished : DraftStatus.DiffersFromPublished;
            return c;
        }

        /// <summary>The first of id-2, id-3, ... that nothing uses (the id itself when it is free).</summary>
        /// <param name="also">Ids to leave out too (a batch's own).</param>
        public string FreeId(string id, ICollection<string> also = null)
        {
            if (!LevelDraft.IsValidId(id)) id = LevelDraft.IdFrom(id);
            bool Free(string s) => !takenBy.ContainsKey(s) && (also == null || !also.Contains(s));
            if (Free(id)) return id;
            for (int n = 2; ; n++)
            {
                string tail = "-" + n.ToString(System.Globalization.CultureInfo.InvariantCulture);
                string s = (id.Length + tail.Length > 64 ? id.Substring(0, 64 - tail.Length) : id) + tail;
                if (Free(s)) return s;
            }
        }

        /// <summary>The parts of the level file that differ, in the file's order: "name", "picture: 12 cells", "tray", ...</summary>
        public static List<string> Differences(LevelDefinition from, LevelDefinition to)
        {
            var list = new List<string>();
            JsonValue a = LevelDefinitionWriter.ToJsonValue(from), b = LevelDefinitionWriter.ToJsonValue(to);
            foreach (string key in b.Members.Concat(a.Members).Select(m => m.Key).Distinct())
            {
                JsonValue x = a.Has(key) ? a.Get(key) : null, y = b.Has(key) ? b.Get(key) : null;
                if (x != null && y != null && x.DeepEquals(y)) continue;
                if (key != "picture")
                {
                    list.Add(key + (x == null ? " (added)" : y == null ? " (removed)" : ""));
                    continue;
                }
                PictureDefinition p = from.Picture, q = to.Picture;
                if (p.Width != q.Width || p.Height != q.Height) list.Add($"picture: {p.Width} x {p.Height}, now {q.Width} x {q.Height}");
                else
                {
                    int cells = 0;
                    for (int i = 0; i < p.Cells.Length && i < q.Cells.Length; i++)
                        if (p.Cells[i] != q.Cells[i]) cells++;
                    list.Add(cells > 0 ? $"picture: {cells} cells" : "picture: its colors");
                }
            }
            return list;
        }
    }

    /// <summary>A level to publish, with the check that was run on it.</summary>
    public sealed class PublishRequest
    {
        public PublishRequest(LevelDefinition level, VerifyReport report)
        {
            Level = level ?? throw new ArgumentNullException(nameof(level));
            Report = report;
        }

        public LevelDefinition Level { get; }
        public VerifyReport Report { get; }
    }

    /// <summary>What publishing would write, or why it does not. Nothing is written until <see cref="CatalogPublisher.Write"/>.</summary>
    public sealed class PublishPlan
    {
        internal PublishPlan() { }

        public List<string> Problems { get; } = new List<string>();
        public bool Ok => Problems.Count == 0 && Files.Count > 0;
        /// <summary>The new level files: name and text, in order.</summary>
        public List<LevelSource> Files { get; } = new List<LevelSource>();
        public string ThemesText { get; internal set; }
        public string LockText { get; internal set; }
    }

    /// <summary>
    /// A draft into the game's catalog (Task 59, docs/LEVEL_EDITOR.md): the only way in. "Published" means the levels the game
    /// ships with, nothing about a store. The gate lets in a level only with a fresh check of exactly this content that the
    /// greedy player won, a measured difficulty, a free id and a theme that exists; one with mechanics only when its content
    /// plan was approved (docs/MECHANICS.md). It only ever adds: a new file at the end, the level last in its theme, a new
    /// line at the end of the lock; every published id and hash stays as it was. Engine-free.
    /// </summary>
    public static class CatalogPublisher
    {
        /// <param name="mechanicsApproved">The author says the levels with mechanics have an approved content plan.</param>
        public static PublishPlan Plan(CatalogState state, IReadOnlyList<PublishRequest> requests, bool mechanicsApproved = false)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));
            var plan = new PublishPlan();
            if (requests == null || requests.Count == 0)
            {
                plan.Problems.Add("nothing to publish");
                return plan;
            }
            foreach (string p in state.Problems) plan.Problems.Add("the catalog is not right, so nothing is added to it: " + p);
            var names = state.FileNames.ToList();
            var ids = new HashSet<string>(StringComparer.Ordinal);
            var published = state.Published.ToList();
            ThemeSet themes = state.Themes;
            foreach (PublishRequest r in requests)
            {
                LevelDefinition level = r.Level;
                List<string> problems = Refusals(state, r, mechanicsApproved);
                if (!ids.Add(level.LevelId ?? "")) problems.Add("another level of this batch has the same id");
                if (problems.Count > 0)
                {
                    foreach (string p in problems) plan.Problems.Add($"\"{level.LevelId}\": {p}");
                    continue;
                }
                string name = LevelFiles.NextFileName(names, level.LevelId);
                names.Add(name);
                plan.Files.Add(new LevelSource(name, LevelDefinitionWriter.ToJson(level)));
                themes = themes.WithLevel(level.ThemeId, level.LevelId);
                published.Add(new PublishedLevel(level.LevelId, level.ThemeId, PublishedLevels.Fingerprint(level)));
            }
            if (plan.Problems.Count > 0)
            {
                plan.Files.Clear(); // all or nothing
                return plan;
            }
            plan.ThemesText = ThemeSet.Write(themes);
            plan.LockText = PublishedLevels.Write(published);
            return plan;
        }

        /// <summary>What keeps one level out of the catalog; empty when it may go in.</summary>
        public static List<string> Refusals(CatalogState state, PublishRequest request, bool mechanicsApproved)
        {
            LevelDefinition level = request.Level;
            VerifyReport report = request.Report;
            var problems = new List<string>();
            LevelReadResult read = LevelValidator.Validate(level);
            foreach (LevelIssue e in read.Errors) problems.Add(e.ToString());
            string who = state.WhoHas(level.LevelId);
            if (who != null) problems.Add($"the id is already used by {who}: a published level is never replaced (a free one: \"{state.FreeId(level.LevelId)}\")");
            if (state.Themes.Find(level.ThemeId) == null) problems.Add($"no theme \"{level.ThemeId}\" in themes.json");
            if (!read.Ok) return problems;
            if (level.HasMechanics && !mechanicsApproved)
                problems.Add($"it uses {string.Join(", ", level.Rules.Mechanics)}: a level with mechanics is published only with an approved content plan");
            if (level.Tray == null) problems.Add("it has no tray");
            else if (report == null) problems.Add("it was not checked: verify it first");
            else if (!report.IsFor(level)) problems.Add("it changed since it was checked: verify it again");
            else if (!report.IsSolved) problems.Add($"it is not verified ({report})");
            else if (!report.ByGreedy) problems.Add("only a random game wins it: every level in the game is won by the greedy player");
            else if (level.DifficultyMetadata == null) problems.Add("its difficulty was not measured");
            return problems;
        }

        /// <summary>Writes the plan into the project. Never over an existing level file.</summary>
        public static void Write(PublishPlan plan, string root)
        {
            if (plan == null) throw new ArgumentNullException(nameof(plan));
            if (!plan.Ok) throw new InvalidOperationException("the plan has problems: " + string.Join("; ", plan.Problems));
            string At(string relative) => Path.Combine(root, relative.Replace('/', Path.DirectorySeparatorChar));
            var utf8 = new UTF8Encoding(false);
            foreach (LevelSource f in plan.Files)
                if (File.Exists(Path.Combine(At(CatalogState.ContentFolder), f.Name))) throw new IOException($"{f.Name} exists already; nothing was written");
            foreach (LevelSource f in plan.Files)
                using (var stream = new FileStream(Path.Combine(At(CatalogState.ContentFolder), f.Name), FileMode.CreateNew, FileAccess.Write))
                {
                    byte[] bytes = utf8.GetBytes(f.Text);
                    stream.Write(bytes, 0, bytes.Length);
                }
            File.WriteAllText(At(CatalogState.ThemesPath), plan.ThemesText, utf8);
            File.WriteAllText(At(CatalogState.LockPath), plan.LockText, utf8);
        }
    }
}
