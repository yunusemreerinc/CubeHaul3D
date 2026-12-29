using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Publishing;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using CubeHaul.Levels.Generation;
using CubeHaul.Levels.Images;
using CubeHaul.Levels.Json;

namespace CubeHaul.LevelPack
{
    /// <summary>
    /// The mechanic pack (Task 60, docs/CONTENT_PACK_100.md): LevelSources/mechanics' drafts (drawn by
    /// Tools/level-art/draw_mechanics.py) made into levels with Task 59's own steps: <see cref="LevelDraft"/> makes the tray,
    /// <see cref="LevelBatch"/> checks and measures, <see cref="CatalogPublisher"/> adds. <c>mechanics tune</c> looks for each
    /// draft's settings, <c>mechanics build</c> writes the levels, their solutions and previews; a level already in the game
    /// must come out the same, byte for byte. <c>mechanics relabel</c> measures published levels again whose plan's
    /// <c>randomGames</c> was changed on purpose.
    /// </summary>
    static partial class Program
    {
        sealed class Planned
        {
            public string LevelId, ThemeId, Role;
            public double Goal;
            public int MixedCrates;
            /// <summary>The random games its file's win rate and label are from: 24, or more where 24 gave the wrong label.</summary>
            public int RandomGames;
            public string Path => System.IO.Path.Combine(MechanicsDir, LevelId + ".draft.json");
        }

        static string MechanicsDir => Path.Combine(root, "LevelSources/mechanics");
        static string SolutionsPath => Path.Combine(MechanicsDir, "solutions.json");
        /// <summary>No clock in what is written: a slow machine must give the same files.</summary>
        static VerifyOptions Patient(Planned p) => new VerifyOptions { TimeLimit = TimeSpan.FromMinutes(10), RandomGames = p.RandomGames };

        static List<Planned> ReadPlan()
        {
            JsonValue plan = JsonParser.Parse(File.ReadAllText(Path.Combine(MechanicsDir, "plan.json")));
            return plan.Get("levels").Items.Select(l => new Planned
            {
                LevelId = l.Get("levelId").String, ThemeId = l.Get("themeId").String, Role = l.Get("role").String,
                Goal = l.Get("goal").Number, MixedCrates = (int)(l.Get("mixedCrates")?.Number ?? 0),
                RandomGames = (int)(l.Get("randomGames")?.Number ?? RandomPlayer.DefaultGames),
            }).ToList();
        }

        /// <summary>A draft has no tray yet, so it is no level file: read as the editor reads its own unfinished work.</summary>
        static LevelDraft ReadDraft(string text, string name) => LevelDraft.Reopen(text) ?? throw new FormatException(name + ": not a draft");

        /// <summary>The draft with its tray: the generator's, or for what it does not make (stacked, multi-color) the start tray.</summary>
        static void MakeTray(LevelDraft d, Planned p)
        {
            if (!d.HasStacked && p.MixedCrates == 0)
            {
                d.Generate();
                return;
            }
            d.StartTray();
            if (p.MixedCrates > 0 && d.MixCrates(p.MixedCrates) != p.MixedCrates) throw new FormatException($"{p.LevelId}: not enough crates to mix {p.MixedCrates} pairs");
        }

        /// <summary>The careful player wins it in the game's own session, at both speeds and with no booster.</summary>
        static bool CarefulWinsAtBothSpeeds(LevelDefinition level)
        {
            foreach (int speed in new[] { 1, 3 })
            {
                GameSession s = GameSession.For(level);
                s.SetSpeed(speed);
                if (CarefulPlayer.Play(s, 1 / 60.0) != GameStatus.Won || s.SlotBoostUsed) return false;
            }
            return true;
        }

        const int LongGames = 240;
        /// <summary>The seeds of the 240 games, and of 240 others.</summary>
        const int LongSeed = 1001, OtherSeed = 50001;

        /// <summary>The careless player's win rate over ten times the games the level file's own figure is from, and other ones.</summary>
        static double LongWinRate(LevelDefinition level) => RandomPlayer.WinRate(level, LongGames, LongSeed);

        static int MechanicPack(string[] args)
        {
            switch (args.Length > 0 ? args[0] : "")
            {
                case "tune": return TuneMechanics(args.Skip(1).SelectMany(a => a.Split(',')).ToArray());
                case "build": return BuildMechanics();
                case "relabel": return Relabel(args.Skip(1).SelectMany(a => a.Split(',')).ToArray());
                case "report": return Report(args.Contains("--check"));
                default: throw new FormatException("mechanics tune [id,id] | mechanics build | mechanics relabel id,id | mechanics report [--check]");
            }
        }

        /// <summary>
        /// Settings for each draft (all, or the ids given): the tray closest to its goal among the ones tried, gentlest first,
        /// that the greedy player clears by the level's rules and the careful player wins without boosters.
        /// </summary>
        static int TuneMechanics(string[] only)
        {
            HashSet<string> published = PublishedLevels.Read(File.ReadAllText(LockPath)).Select(p => p.LevelId).ToHashSet();
            var plan = ReadPlan().Where(p => only.Length == 0 || only.Contains(p.LevelId)).ToList();
            int failures = 0;
            Parallel.ForEach(plan, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, p =>
            {
                if (published.Contains(p.LevelId))
                {
                    Console.WriteLine($"{p.LevelId}: published; its settings stay");
                    return;
                }
                string text = File.ReadAllText(p.Path);
                LevelDefinition source = ReadDraft(text, p.LevelId).ToDefinition();
                bool ownEdges = source.HasMechanics && (source.Rules.Has(Mechanics.RoadsName) || source.Rules.Has(Mechanics.KeysName));
                OpenEdges[] edges = ownEdges ? new[] { source.Edges } : new[] { OpenEdges.All, OpenEdges.Sides, OpenEdges.Bottom };
                (double off, OpenEdges edges, int slots, double shuffle, int seed, double win)? best = null;
                foreach (int slots in new[] { 5, 4, 3 })
                foreach (double shuffle in new[] { 0.2, 0.6, 1.0, 1.5, 2.0, 3.0 })
                foreach (OpenEdges e in edges)
                    for (int seed = 1; seed <= 8; seed++)
                    {
                        if (best.HasValue && best.Value.off < 0.03) goto done;
                        LevelDraft d = LevelDraft.FromDefinition(source);
                        d.Edges = e;
                        d.SlotCount = slots;
                        d.Shuffle = shuffle;
                        d.Seed = seed;
                        d.TargetWinRate = p.Goal;
                        VerifyReport r;
                        try
                        {
                            MakeTray(d, p);
                            LevelDefinition level = d.ToDefinition();
                            // Its difficulty first: most trays are not near enough to be worth the rest.
                            r = LevelVerifier.Verify(level, new VerifyOptions { TimeLimit = TimeSpan.FromMinutes(10), Attempts = 0, RandomGames = p.RandomGames });
                            if (!r.ByGreedy || !r.WinRate.HasValue) continue;
                            // Then over many more games: picked by its file's games alone, a tray is often just a lucky one.
                            double few = Math.Abs(r.WinRate.Value - p.Goal) - 0.05;
                            if (few >= (best?.off ?? 0.2)) continue;
                            // A level meant to be easy is labelled so.
                            if (p.Goal >= 0.9 && DifficultyLabels.FromWinRate(r.WinRate.Value) != DifficultyLabel.Easy) continue;
                            double win = LongWinRate(level), off = Math.Max(few, Math.Abs(win - p.Goal));
                            if (best.HasValue && off >= best.Value.off - 1e-9) continue;
                            if (!CarefulWinsAtBothSpeeds(level)) continue;
                            best = (off, e, slots, shuffle, seed, win);
                        }
                        catch (Exception x) when (x is FormatException || x is NotSupportedException) { continue; }
                    }
                done:
                if (!best.HasValue)
                {
                    System.Threading.Interlocked.Increment(ref failures);
                    Console.Error.WriteLine($"{p.LevelId}: NO TRAY both players win");
                    return;
                }
                var b = best.Value;
                // The last of a name is the generator's: a challenge has a "shuffle" of its own before it (what it costs).
                string Swap(string t, string key, string value) => System.Text.RegularExpressions.Regex.Replace(t, $"(.*)\"{key}\": [^,\\n]+", $"$1\"{key}\": {value}", System.Text.RegularExpressions.RegexOptions.Singleline);
                text = Swap(text, "edges", $"\"{OpenEdgesJson.ToJson(b.edges)}\"");
                text = Swap(text, "slotCount", b.slots.ToString(CultureInfo.InvariantCulture));
                text = Swap(text, "seed", b.seed.ToString(CultureInfo.InvariantCulture));
                text = Swap(text, "shuffle", b.shuffle.ToString(CultureInfo.InvariantCulture));
                text = Swap(text, "targetWinRate", p.Goal.ToString(CultureInfo.InvariantCulture));
                File.WriteAllText(p.Path, text);
                Console.WriteLine(FormattableString.Invariant($"{p.LevelId}: win {b.win:0.00} for {p.Goal:0.00} ({b.edges}, {b.slots} slots, shuffle {b.shuffle}, seed {b.seed})"));
            });
            return failures > 0 ? 1 : 0;
        }

        /// <summary>
        /// Published levels measured again over the games their plan now asks for: only the difficulty in the file changes
        /// (win rate, label, number of games) and the level's fingerprint in the lock. The picture, the rules and the tray
        /// stay, so the level plays the same and its recorded solution is still its own.
        /// </summary>
        static int Relabel(string[] ids)
        {
            Dictionary<string, Planned> plan = ReadPlan().ToDictionary(p => p.LevelId);
            Dictionary<string, string> files = Directory.GetFiles(Content, "*" + LevelFiles.Extension).ToDictionary(LevelIdOf);
            foreach (string id in ids)
                if (!plan.ContainsKey(id) || !files.ContainsKey(id)) throw new FormatException($"no level \"{id}\" with mechanics in the game");
            foreach (string id in ids)
            {
                LevelDefinition level = LevelDefinitionReader.Read(File.ReadAllText(files[id])).Level;
                DifficultyMetadata before = level.DifficultyMetadata;
                VerifyReport r = LevelVerifier.Verify(level, Patient(plan[id]));
                level.DifficultyMetadata = r.ToDifficulty() ?? throw new FormatException($"{id}: {r.Message}");
                File.WriteAllText(files[id], LevelDefinitionWriter.ToJson(level));
                Console.WriteLine(FormattableString.Invariant($"{id}: {before.WinRate:0.000} {before.Label} ({before.RandomGames} games) -> {r.WinRate:0.000} {level.DifficultyMetadata.Label} ({r.RandomGames} games)"));
            }
            Relock(LockPath, ids.Select(id => files[id]));
            return MechanicPreviews(ids);
        }

        /// <summary>
        /// These levels' pictures in docs/level-pack, with their difficulty in the heading (docs/levels too, by
        /// <see cref="Previews"/>). Only those that look different are written.
        /// </summary>
        static int MechanicPreviews(IEnumerable<string> ids)
        {
            ThemeSet themes = ReadThemes(ThemesPath);
            LevelRepository repo = LevelRepository.LoadDirectory(Content).ThrowIfErrors();
            foreach (string id in ids)
                if (WritePicture(Path.Combine(PreviewDir, id + ".png"), LevelPreview.Render(repo.Get(id), themes.Themes.First(t => t.LevelIds.Contains(id)).Visual?.BoardColor.ToString())))
                    Console.WriteLine($"written: docs/level-pack/{id}.png");
            return Previews(false);
        }

        static int BuildMechanics()
        {
            CatalogState state = CatalogState.Load(root);
            List<Planned> plan = ReadPlan();
            var made = new ConcurrentDictionary<string, (BatchItem item, string text)>();
            Parallel.ForEach(plan, p =>
            {
                LevelDraft d = ReadDraft(File.ReadAllText(p.Path), p.LevelId);
                if (d.LevelId != p.LevelId || d.ThemeId != p.ThemeId) throw new FormatException($"{p.LevelId}: the draft says {d.LevelId} in {d.ThemeId}");
                MakeTray(d, p);
                BatchItem item = LevelBatch.Run(new[] { new BatchSource(p.LevelId + LevelFiles.Extension, Encoding.UTF8.GetBytes(d.ToJson())) },
                    new BatchOptions { Bake = false, Verify = Patient(p) })[0];
                if (item.Draft == null || !item.Ready) throw new FormatException(item.ToString());
                item.Draft.TakeDifficulty(item.Report);
                if (!CarefulWinsAtBothSpeeds(item.Draft.ToDefinition())) throw new FormatException(p.LevelId + ": the careful player does not win it without boosters");
                if (!new SolutionReplay(item.Draft.ToDefinition(), item.Report.Solution).Wins) throw new FormatException(p.LevelId + ": its solution does not replay");
                made[p.LevelId] = (item, item.Draft.ToJson());
            });

            // Levels the game has already must come out as they are; the rest are added, in the plan's order.
            var requests = new List<PublishRequest>();
            int changed = 0;
            foreach (Planned p in plan)
            {
                LevelDefinition level = made[p.LevelId].item.Draft.ToDefinition();
                if (state.WhoHas(p.LevelId) == null)
                {
                    requests.Add(new PublishRequest(level, made[p.LevelId].item.Report));
                    continue;
                }
                DraftComparison c = state.Compare(level);
                if (c.Status == DraftStatus.SameAsPublished) continue;
                changed++;
                Console.Error.WriteLine($"{p.LevelId}: {c.Status} ({string.Join(", ", c.Differences)}); published levels never change");
            }
            if (changed > 0) return 1;
            if (requests.Count > 0)
            {
                // The content plan docs/CONTENT_PACK_100.md is what the approval of mechanics refers to.
                PublishPlan publish = CatalogPublisher.Plan(state, requests, mechanicsApproved: true);
                if (!publish.Ok) throw new FormatException(string.Join("\n", publish.Problems));
                CatalogPublisher.Write(publish, root);
                foreach (LevelSource f in publish.Files) WriteMeta(CatalogState.ContentFolder + "/" + f.Name);
                WriteLibrary();
            }
            Console.WriteLine($"{requests.Count} levels added, {plan.Count - requests.Count} already in the game and the same");
            File.WriteAllText(SolutionsPath, Solutions(plan, made.ToDictionary(m => m.Key, m => m.Value.item)));
            return MechanicPreviews(plan.Select(p => p.LevelId));
        }

        /// <summary>
        /// The winning games, to play again: per level the content they are for (LevelVerifier.KeyOf) and every tap as
        /// [step, column].
        /// </summary>
        static string Solutions(List<Planned> plan, Dictionary<string, BatchItem> made)
        {
            var sb = new StringBuilder("{\n  \"format\": \"cubehaul.solutions\",\n  \"schemaVersion\": 1,\n  \"levels\": [\n");
            for (int i = 0; i < plan.Count; i++)
            {
                VerifyReport r = made[plan[i].LevelId].Report;
                sb.Append("    { \"levelId\": \"").Append(plan[i].LevelId).Append("\", \"key\": \"").Append(r.Key).Append("\", \"player\": \"greedy\", \"steps\": ")
                    .Append(r.Greedy.Value.Ticks.ToString(CultureInfo.InvariantCulture)).Append(", \"taps\": [")
                    .Append(string.Join(", ", r.Solution.Select(t => FormattableString.Invariant($"[{t.Tick}, {t.Column}]")))).Append("] }")
                    .Append(i + 1 < plan.Count ? ",\n" : "\n");
            }
            return sb.Append("  ]\n}\n").ToString();
        }
    }
}
