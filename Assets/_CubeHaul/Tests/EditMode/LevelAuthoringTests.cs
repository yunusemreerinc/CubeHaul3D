using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Publishing;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
using CubeHaul.Levels.Boss;
using CubeHaul.Levels.Editing;
using CubeHaul.Levels.Generation;
using CubeHaul.Levels.Images;
using CubeHaul.Levels.Json;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 59 (docs/LEVEL_EDITOR.md): the level editor's tools for the mechanics of Tasks 42–50, without Unity. A level of
    /// every mechanic is made, checked, saved and read back; what is wrong is said with its place; trays are made by hand and
    /// balanced color by color; a check says solved, not verified and unsupported apart, can be stopped, and gives a solution
    /// that replays; only a checked level enters the catalog and nothing published ever changes; bosses and whole folders are
    /// handled with the same rules.
    /// </summary>
    public class LevelAuthoringTests
    {
        static readonly string[] Every = { null, "mystery", "ice", "keys", "multiColor", "stacked", "roads", "bigTrucks", "challenge" };
        static readonly string[] EveryMechanic = Every.Skip(1).ToArray();
        static readonly VerifyOptions NoHurry = new VerifyOptions { TimeLimit = TimeSpan.FromMinutes(2) };

        static LevelDraft Open(LevelDefinition level) => LevelDraft.FromDefinition(level);
        static LevelDefinition Example(string name) => LevelDefinitionReader.Read(File.ReadAllText(ProjectPaths.Of("LevelFormat/examples/" + name + ".level.json"))).Level;
        static List<DraftIssue> Errors(LevelDraft d) => d.Issues().Where(i => i.IsError).ToList();
        static string Text(IEnumerable<DraftIssue> issues) => string.Join("\n", issues);

        // ---- A level of every mechanic ----

        [TestCaseSource(nameof(Every))]
        public void ALevelOfEveryMechanicIsMadeCheckedSavedAndReadBack(string mechanic)
        {
            Assert.That(EveryMechanic, Is.EqualTo(Mechanics.All.Select(m => m.Name)), "a new mechanic needs a template and a row here");
            LevelDraft d = MechanicTemplates.Create(mechanic);
            Assert.That(Errors(d), Is.Empty, Text(d.Issues()));
            Assert.That(d.ActiveMechanics, Is.EqualTo(mechanic == null ? new string[0] : new[] { mechanic }));
            Assert.That(d.TrayBalance().All(b => b.Even), Is.True, string.Join("; ", d.TrayBalance()));

            VerifyReport report = LevelVerifier.Verify(d.ToDefinition(), NoHurry);
            Assert.That((report.State, report.ByGreedy), Is.EqualTo((VerifyState.Solved, true)), report.ToString());
            Assert.That(d.TakeDifficulty(report), Is.True);
            Assert.That(d.Difficulty.WinRate, Is.EqualTo(RandomPlayer.WinRate(d.ToDefinition())), "as every shipped level is measured");
            Assert.That(d.Problems(), Is.Empty, string.Join("; ", d.Problems()));
            Assert.That(report.IsFor(d.ToDefinition()), Is.True, "keeping the difficulty does not make the report stale");

            string json = d.ToJson();
            LevelDraft again = LevelDraft.FromJson(json, out IReadOnlyList<LevelIssue> errors);
            Assert.That(errors, Is.Empty);
            Assert.That(again.ToJson(), Is.EqualTo(json), "opened and saved: the same file");
            LevelDefinition level = LevelDefinitionReader.Read(json).Level;
            Assert.That(level.SchemaVersion, Is.EqualTo(mechanic == null ? 1 : 2));
            Assert.That(level.CreateGame().Board.Remaining, Is.EqualTo(level.CubeCount));

            // The sample solution, on the game's engine.
            var replay = new SolutionReplay(level, report.Solution);
            Assert.That((replay.Wins, replay.Length, replay.TapCount), Is.EqualTo((true, report.Greedy.Value.Ticks, report.Greedy.Value.Taps)));
            Assert.That(replay.Game.Board.Remaining, Is.EqualTo(level.CubeCount), "it starts at the start");
            replay.MoveTo(replay.Length / 2);
            int half = replay.Game.Board.Remaining, taps = replay.TapsDone;
            Assert.That(half, Is.GreaterThan(0).And.LessThan(level.CubeCount));
            replay.MoveTo(replay.Length);
            Assert.That((replay.Game.Status, replay.Game.Board.Remaining), Is.EqualTo((GameStatus.Won, 0)));
            replay.MoveTo(replay.Length / 2);
            Assert.That((replay.Game.Board.Remaining, replay.TapsDone), Is.EqualTo((half, taps)), "back: the same step again");
        }

        [TestCaseSource(nameof(EveryMechanic))]
        public void TheTemplateShowsItsMechanicInThePreview(string mechanic)
        {
            LevelDefinition level = MechanicTemplates.Create(mechanic).ToDefinition();
            LevelDefinition without = level.DeepCopy();
            without.Rules = null;
            bool drawn = mechanic != "bigTrucks" && mechanic != "challenge" && mechanic != "multiColor"; // those are in the line under the name, or the tray
            RgbaImage a = LevelPreview.Render(level), b = LevelPreview.Render(without);
            if (drawn) Assert.That(a.Rgba, Is.Not.EqualTo(b.Rgba));
            if (mechanic == "bigTrucks" || mechanic == "challenge" || mechanic == "stacked" || mechanic == "roads")
                Assert.That(LevelPreview.Describe(level), Is.Not.EqualTo(LevelPreview.Describe(without)));
        }

        // ---- Old files ----

        [Test]
        public void EveryLevelInTheGameOpensAndSavesByteForByte()
        {
            foreach (string f in Directory.GetFiles(TestLevels.ContentDir, "*.level.json"))
            {
                string text = File.ReadAllText(f).Replace("\r\n", "\n");
                LevelDraft d = LevelDraft.FromJson(text, out IReadOnlyList<LevelIssue> errors);
                Assert.That(errors, Is.Empty, f);
                Assert.That(d.ToJson(), Is.EqualTo(text), Path.GetFileName(f));
            }
        }

        [Test]
        public void EveryExampleKeepsWhatItHadAndGetsNothingAdded()
        {
            foreach (string f in Directory.GetFiles(ProjectPaths.Of("LevelFormat/examples"), "*.level.json"))
            {
                LevelDefinition level = LevelDefinitionReader.Read(File.ReadAllText(f)).Level;
                Assert.That(Open(level).ToJson(), Is.EqualTo(LevelDefinitionWriter.ToJson(level)), Path.GetFileName(f));
            }
            // A hand-written classic level without settings stays without them, until the generator is used.
            LevelDraft ring = Open(Example("ring.static"));
            Assert.That((ring.TrayIsHandMade, ring.ToDefinition().Generation), Is.EqualTo((true, (GenerationSettings)null)));
            ring.Generate();
            Assert.That((ring.TrayIsHandMade, ring.ToDefinition().Generation == null), Is.EqualTo((false, false)));
        }

        [Test]
        public void TheSchemaFollowsTheVersionAndExtensionsAreKept()
        {
            LevelDefinition level = Example("ring.static");
            level.SchemaUri = "../level-definition.v1.schema.json";
            level.Extensions = JsonParser.Parse("{\"note\": \"mine\"}");
            LevelDraft d = Open(level);
            Assert.That(d.SetCargoCapacity(2), Is.True);
            LevelDefinition two = d.ToDefinition();
            Assert.That((two.SchemaVersion, two.SchemaUri), Is.EqualTo((2, "../level-definition.v2.schema.json")));
            Assert.That(two.Extensions.Get("note").String, Is.EqualTo("mine"));
            Assert.That(d.SetCargoCapacity(1), Is.True);
            Assert.That((d.ToDefinition().SchemaVersion, d.ToDefinition().SchemaUri), Is.EqualTo((1, "../level-definition.v1.schema.json")));
        }

        // ---- What is wrong, and where ----

        [Test]
        public void AnIssueSaysItsPlace()
        {
            LevelDraft keys = MechanicTemplates.Create("keys");
            Assert.That(keys.SetLock(6, 6, "silver"), Is.True, "a key no cube holds");
            DraftIssue unknown = Errors(keys).Single();
            Assert.That((unknown.Code, unknown.Location), Is.EqualTo((IssueCodes.UnknownKey, IssueLocation.Cell(6, 6))));
            Assert.That(keys.SetLock(6, 6, null), Is.True);

            LevelDraft ice = MechanicTemplates.Create("ice");
            Assert.That(ice.SetIce(0, 7, 3), Is.True, "a corner with two neighbors");
            Assert.That(Errors(ice).Select(i => (i.Code, i.Location)), Has.Member((IssueCodes.IceNeverMelts, IssueLocation.Cell(0, 7))));

            LevelDraft roads = MechanicTemplates.Create("roads");
            roads.Edges = OpenEdges.Sides; // the side the road opens is open now
            Assert.That(Errors(roads).Select(i => (i.Code, i.Location)), Has.Member((IssueCodes.RoadAlreadyOpen, IssueLocation.Road(0, 3, Side.Left))));

            LevelDraft tray = MechanicTemplates.Create("multiColor");
            Assert.That(tray.AddCrate(0, 1, 2), Is.GreaterThan(0));
            DraftIssue total = Errors(tray).Single();
            Assert.That((total.Code, total.Location), Is.EqualTo((IssueCodes.TrayTotalMismatch, IssueLocation.OfColor(1))));

            LevelDraft challenge = MechanicTemplates.Create("challenge");
            Assert.That(challenge.SetChallenge(1, new Dictionary<string, int> { [ChallengeActions.Hint] = 5 }), Is.True);
            DraftIssue warning = challenge.Issues().Single();
            Assert.That((warning.IsError, warning.Code, warning.Location), Is.EqualTo((false, IssueCodes.ChallengeActionUnaffordable, IssueLocation.OfSetting("challenge"))));

            keys.LevelId = "Not An Id";
            Assert.That(Errors(keys).Single().Location, Is.EqualTo(IssueLocation.OfSetting("levelId")));
        }

        [Test]
        public void EveryPathTheValidatorGivesHasAPlace()
        {
            int crates = 0, cells = 0;
            foreach (string f in Directory.GetFiles(ProjectPaths.Of("LevelFormat/fixtures/invalid"), "*.json"))
            {
                LevelReadResult read = LevelDefinitionReader.Read(File.ReadAllText(f));
                LevelDefinition level = Example("key-vault"); // any level: what a path names may not be there
                foreach (LevelIssue i in read.Errors)
                {
                    IssueLocation at = DraftIssue.Locate(level, i.Path);
                    Assert.That(at.ToString(), Is.Not.Empty, i.Path);
                    if (at.Place == IssuePlace.Crate) crates++;
                    if (at.Place == IssuePlace.Cell) cells++;
                }
            }
            Assert.That(crates, Is.GreaterThan(0));
            Assert.That(cells, Is.GreaterThan(0));
            LevelDefinition mixed = Example("mixed-cargo");
            Assert.That(DraftIssue.Locate(mixed, "/tray/columns/1/2/colors/0/color"), Is.EqualTo(IssueLocation.Crate(1, 2)));
            Assert.That(DraftIssue.Locate(mixed, "/picture/cells/9"), Is.EqualTo(IssueLocation.Cell(2, 1)));
            Assert.That(DraftIssue.Locate(mixed, "/rules/keys/cubes/7/cell"), Is.EqualTo(IssueLocation.OfSetting("keys")), "no such entry");
        }

        [Test]
        public void AGateThatWallsInItsOwnKeyIsRefusedEverywhere()
        {
            // Only the bottom is open, and a row of gates below everything waits for a key above it.
            var cells = Enumerable.Repeat(0, 12).Concat(Enumerable.Repeat(Cells.Empty, 4)).ToArray();
            LevelDraft d = Open(new LevelDefinition
            {
                LevelId = "walled-in", ThemeId = "animals", Name = "Walled In", Edges = OpenEdges.Bottom, SlotCount = 3,
                Picture = new PictureDefinition(4, 4, cells, new[] { "#4f86c6" }), Generation = new GenerationSettings { Seed = 1, Shuffle = 0, Columns = 2 },
            });
            d.Generate();
            Assert.That(Errors(d), Is.Empty);
            Assert.That(d.SetKey(1, 1, "gold"), Is.True);
            for (int x = 0; x < 4; x++) Assert.That(d.SetLock(x, 3, "gold"), Is.True);
            List<DraftIssue> errors = Errors(d);
            Assert.That(errors.Select(i => (i.Code, i.Location)), Has.Member((IssueCodes.KeyNeverCollected, IssueLocation.Cell(1, 1))));
            Assert.That(errors.Count(i => i.Code == IssueCodes.LockNeverOpens), Is.EqualTo(4));
            Assert.That(LevelVerifier.Verify(d.ToDefinition()).State, Is.EqualTo(VerifyState.Invalid), "it is not even played");
            Assert.That(d.SetLock(1, 3, null), Is.True, "one way in is enough");
            Assert.That(Errors(d), Is.Empty, Text(d.Issues()));
        }

        [Test]
        public void ShowingTheSettingsChangesNothing()
        {
            // The window writes back what it shows on every repaint: a file that leaves its settings out must stay as it is.
            foreach (string f in Directory.GetFiles(ProjectPaths.Of("LevelFormat/examples"), "*.level.json"))
            {
                LevelDraft d = Open(LevelDefinitionReader.Read(File.ReadAllText(f)).Level);
                string before = d.ToJson();
                int version = d.Version;
                d.Edges = d.Edges;
                d.SlotCount = d.SlotCount;
                d.Seed = d.Seed;
                d.Shuffle = d.Shuffle;
                d.TargetWinRate = d.TargetWinRate;
                d.Columns = d.Columns;
                d.Candidates = d.Candidates;
                d.SetCargoCapacity(d.CargoCapacity);
                Assert.That((d.Version, d.ToJson()), Is.EqualTo((version, before)), Path.GetFileName(f));
            }
        }

        [Test]
        public void AHalfMadeDraftComesBackWithItsErrors()
        {
            LevelDraft d = MechanicTemplates.Create("keys");
            d.NewTray();
            d.AddCrate(0, 1, 7);
            d.SetLock(6, 6, "silver");
            Assert.That(LevelDraft.FromJson(d.ToJson(), out _), Is.Null, "no file: it has errors");
            LevelDraft again = LevelDraft.Reopen(d.ToJson());
            Assert.That(again.ToJson(), Is.EqualTo(d.ToJson()));
            Assert.That(again.CrateAt(0, 0).Count, Is.EqualTo(7));
            Assert.That(Errors(again).Select(i => i.Code), Is.EqualTo(Errors(d).Select(i => i.Code)));
            foreach (string bad in new[] { null, "", "{", "[]", "{}", "{\"schemaVersion\": 1}" }) Assert.That(LevelDraft.Reopen(bad), Is.Null, bad);

            BossDraft boss = TwoStages("ice", null);
            boss.RemoveStage(1);
            boss.Stages[0].Level.NewTray();
            Assert.That(BossDraft.Reopen(boss.ToJson()).ToJson(), Is.EqualTo(boss.ToJson()));
            foreach (string bad in new[] { null, "{", "[]", "{}" }) Assert.That(BossDraft.Reopen(bad), Is.Null, bad);
        }

        // ---- Combinations ----

        [TestCaseSource(nameof(EveryMechanic))]
        public void AMechanicIsAddedOnlyWhereItCombines(string mechanic)
        {
            foreach (string other in EveryMechanic)
            {
                LevelDraft d = MechanicTemplates.Create(mechanic);
                if (other == "roads" || other == "multiColor")
                {
                    if (!d.TrayIsHandMade) d.StartTray(); // a tray that stays: refused for the combination, not for want of a crate
                    d.Edges = OpenEdges.Bottom;
                }
                bool may = other == mechanic || Mechanics.CanCombine(mechanic, other);
                Assert.That(d.BlockedBy(other), Is.EqualTo(may ? null : mechanic), other);
                if (other == mechanic) continue;
                string before = d.ToJson();
                Assert.That(Add(d, other), Is.EqualTo(may), $"{other} in a level with {mechanic}");
                if (!may) Assert.That(d.ToJson(), Is.EqualTo(before), "refused: nothing changed");
            }
        }

        static bool Add(LevelDraft d, string mechanic)
        {
            switch (mechanic)
            {
                case "mystery": return d.SetMystery(3, 4, MysteryReveal.Exposed);
                case "ice": return d.SetIce(3, 4, 1);
                case "keys": return d.SetKey(2, 7, "red");
                case "multiColor": return d.SetCrateQuota(0, 0, new[] { new ColorQuota(0, 1), new ColorQuota(1, 1) });
                case "stacked": return d.SetUnder(2, 7, 1);
                case "roads": return d.SetRoadOnCollect(0, 4, Side.Left, 0, 7);
                case "bigTrucks": return d.SetCargoCapacity(3);
                default: return d.SetChallenge(2, null);
            }
        }

        [Test]
        public void ACombinationNoOnePlaysIsUnsupportedNotUnsolved()
        {
            LevelDefinition level = MechanicTemplates.Create("ice").ToDefinition();
            level.Rules.Mechanics = new[] { "ice", "bigTrucks" };
            level.Rules.BigTrucks = new BigTruckRules(2);
            VerifyReport r = LevelVerifier.Verify(level);
            Assert.That((r.State, r.IsSolved, r.Solution.Count, r.WinRate), Is.EqualTo((VerifyState.Unsupported, false, 0, (double?)null)));
            Assert.That(r.Message, Does.Contain("cannot be combined"));
        }

        [Test]
        public void TheSupportMatrixSaysWhatTheGeneratorAndTheSolverDo()
        {
            Assert.That(SupportMatrix.All.Select(s => s.Mechanic), Is.EqualTo(Every));
            foreach (MechanicSupport s in SupportMatrix.All.Skip(1))
            {
                LevelDefinition level = MechanicTemplates.Create(s.Mechanic).ToDefinition();
                if (s.Generator == Support.None) Assert.Throws<NotSupportedException>(() => LevelBaker.Bake(level), s.ToString());
                else Assert.That(LevelBaker.Bake(level).Level.HasStaticTray, Is.True, s.ToString());
                Assert.That(GreedySolver.Check(level).Verdict != SolveVerdict.Unsupported, Is.EqualTo(s.Solver != Support.None), s.ToString());
                // As a boss stage, by the boss validator itself.
                BossDraft boss = TwoStages(null, s.Mechanic);
                Assert.That(boss.Issues().Any(i => i.Code == IssueCodes.BossStageMechanic), Is.EqualTo(!s.BossStage), s.ToString());
            }
            Assert.That(SupportMatrix.Of("keys").CombinesWith, Is.EqualTo(new[] { "roads" }));
            Assert.That(SupportMatrix.Of("multiColor").Generator, Is.EqualTo(Support.None));
            Assert.That(SupportMatrix.Of("ice").Generator, Is.EqualTo(Support.Partial));
        }

        // ---- The tray by hand ----

        [Test]
        public void ATrayMadeByHandIsBalancedColorByColor()
        {
            LevelDraft d = MechanicTemplates.Create(null);
            Assert.That(d.TrayIsHandMade, Is.False);
            int[] cubes = d.TrayBalance().Select(b => b.Cubes).ToArray();
            d.NewTray();
            Assert.That((d.TrayIsHandMade, d.Tray.Columns.Length, d.Tray.BlockCount), Is.EqualTo((true, 3, 0)));
            Assert.That(Errors(d).Select(i => i.Code), Has.Member(IssueCodes.TrayEmpty));

            Assert.That(d.AddCrate(0, 0, cubes[0] + 2), Is.EqualTo(0));
            Assert.That(d.AddCrate(1, 1, cubes[1] - 3), Is.EqualTo(0));
            Assert.That(d.AddCrate(1, 9, 1), Is.EqualTo(-1), "no such color");
            Assert.That(d.AddCrate(7, 1, 1), Is.EqualTo(-1), "no such column");
            Assert.That(d.AddCrate(0, 1, 0), Is.EqualTo(-1), "an empty crate");
            Assert.That(d.TrayBalance().Select(b => b.Missing), Is.EqualTo(new[] { -2, 3, cubes[2] }));
            Assert.That(Errors(d).Count(i => i.Code == IssueCodes.TrayTotalMismatch), Is.EqualTo(3), "one for each color");

            Assert.That(d.BalanceTray(), Is.True);
            Assert.That(d.TrayBalance().All(b => b.Even), Is.True);
            Assert.That(d.BalanceTray(), Is.False);
            Assert.That(Errors(d), Is.Empty, Text(d.Issues()));
            Assert.That(d.CrateAt(0, 0).Count, Is.EqualTo(cubes[0]), "the two too many taken off it");
            var ids = d.Tray.Columns.SelectMany(c => c).Select(b => b.Id).ToList();
            Assert.That(ids.Distinct().Count(), Is.EqualTo(ids.Count));

            // Painting keeps a tray made by hand, and says what it is now short of.
            Assert.That(d.SetCell(3, 7, 1), Is.True);
            Assert.That(d.IsGenerated, Is.True);
            Assert.That(d.TrayBalance().Select(b => b.Missing), Is.EqualTo(new[] { -1, 1, 0 }));
            d.Seed = 5;
            d.Columns = 9;
            Assert.That((d.IsGenerated, d.Columns), Is.EqualTo((true, 3)), "it has the columns it has");
            d.DiscardTray();
            Assert.That((d.IsGenerated, d.TrayIsHandMade), Is.EqualTo((false, false)));
        }

        [Test]
        public void CratesAreMovedSplitAndRemoved()
        {
            LevelDraft d = MechanicTemplates.Create(null);
            BlockDefinition first = d.CrateAt(0, 0);
            Assert.That(d.MoveCrate(0, 0, 1, 0), Is.True);
            Assert.That(d.CrateAt(1, 0).Id, Is.EqualTo(first.Id));
            Assert.That(d.MoveCrate(1, 0, 1, 1), Is.True, "one back in its column");
            Assert.That(d.CrateAt(1, 1).Id, Is.EqualTo(first.Id));
            Assert.That(d.MoveCrate(1, 1, 1, 1), Is.False, "already there");
            Assert.That(d.MoveCrate(1, 1, 5, 0), Is.False);
            Assert.That(d.TrayBalance().All(b => b.Even), Is.True, "moving changes no total");

            Assert.That(d.SetCrateQuota(1, 1, new[] { new ColorQuota(0, 2) }), Is.False, "one color is a classic crate");
            Assert.That(d.SetCrateQuota(1, 1, new[] { new ColorQuota(0, 2), new ColorQuota(0, 1) }), Is.False, "the same color twice");
            Assert.That(d.SetCrateQuota(1, 1, new[] { new ColorQuota(0, 2), new ColorQuota(1, 3), new ColorQuota(2, 4) }), Is.True);
            Assert.That((d.HasMultiColor, d.CrateAt(1, 1).TrucksOf(2), d.CrateAt(1, 1).Id), Is.EqualTo((true, 4, first.Id)));
            d.BalanceTray();
            Assert.That(d.TrayBalance().All(b => b.Even), Is.True);
            Assert.That(Errors(d), Is.Empty, Text(d.Issues()));

            // Merging colors merges them in the crates too.
            Assert.That(d.MergeColor(2, 1), Is.True);
            Assert.That(d.TrayBalance().All(b => b.Even), Is.True, string.Join("; ", d.TrayBalance()));
            Assert.That(Errors(d), Is.Empty, Text(d.Issues()));

            Assert.That(d.AddColumn(), Is.True);
            Assert.That(d.RemoveColumn(0), Is.EqualTo(d.CrateAt(0, 0) == null), "only an empty column goes");
            Assert.That(d.RemoveColumn(d.Tray.Columns.Length - 1), Is.True);
            Assert.That(d.RemoveCrate(1, 0), Is.True);
            Assert.That(d.TrayBalance().Any(b => b.Missing > 0), Is.True);
        }

        [Test]
        public void StackedCubesCountInTheBalance()
        {
            LevelDraft d = MechanicTemplates.Create("stacked");
            int before = d.TrayBalance()[2].Cubes;
            Assert.That(d.SetUnder(2, 2, 2), Is.True);
            Assert.That((d.TrayBalance()[2].Cubes, d.TrayBalance()[2].Missing), Is.EqualTo((before + 1, 1)));
            Assert.That(d.BalanceTray(), Is.True);
            Assert.That(Errors(d), Is.Empty, Text(d.Issues()));
        }

        // ---- Checking ----

        /// <summary>One slot, two colors, the wrong one in front: the only tray, and it cannot be won.</summary>
        static LevelDraft Hopeless()
        {
            LevelDraft d = Open(new LevelDefinition
            {
                LevelId = "hopeless", ThemeId = "animals", Name = "Hopeless", Edges = OpenEdges.Bottom, SlotCount = 1,
                Picture = new PictureDefinition(4, 4, Enumerable.Repeat(0, 8).Concat(Enumerable.Repeat(1, 8)).ToArray(), new[] { "#4f86c6", "#d1495b" }),
                Generation = new GenerationSettings { Seed = 1, Shuffle = 0, Columns = 1 },
            });
            d.NewTray();
            d.AddCrate(0, 0, 8);
            d.AddCrate(0, 1, 8);
            return d;
        }

        [Test]
        public void NotVerifiedCancelledAndOutOfTimeAreSaidApart()
        {
            LevelDefinition level = Hopeless().ToDefinition();
            VerifyReport no = LevelVerifier.Verify(level, new VerifyOptions { Attempts = 10 });
            Assert.That((no.State, no.ByGreedy, no.Solution.Count, no.WinRate), Is.EqualTo((VerifyState.NotVerified, false, 0, (double?)null)), no.ToString());
            Assert.That(no.Message, Does.Contain("not proof"));

            LevelDefinition good = MechanicTemplates.Create("ice").ToDefinition();
            using (var stop = new CancellationTokenSource())
            {
                stop.Cancel();
                Assert.That(LevelVerifier.Verify(good, NoHurry, stop.Token).State, Is.EqualTo(VerifyState.Cancelled));
            }
            Assert.That(LevelVerifier.Verify(good, new VerifyOptions { TimeLimit = TimeSpan.Zero }).State, Is.EqualTo(VerifyState.TimedOut));
            good.Tray = null;
            Assert.That(LevelVerifier.Verify(good).State, Is.EqualTo(VerifyState.Invalid));
        }

        [Test]
        public void ARandomSolutionIsTheSameForTheSameSeedAndSaysTheGreedyPlayerFailed()
        {
            // Levels the greedy player loses but some random game wins: found among small shuffled trays.
            VerifyReport found = null;
            LevelDefinition level = null;
            for (int seed = 1; seed < 600 && found == null; seed++)
            {
                LevelDraft d = MechanicTemplates.Create(null);
                d.SlotCount = 2 + seed % 2;
                d.Edges = OpenEdges.Bottom;
                LevelDefinition l = d.ToDefinition();
                l.Tray = LevelGenerator.Generate(l.Picture, GenerationOptions.For(l).With(seed, 3));
                if (GreedySolver.Solve(l).Solved) continue;
                VerifyReport r = LevelVerifier.Verify(l, NoHurry);
                if (!r.IsSolved) continue;
                found = r;
                level = l;
            }
            Assert.That(found, Is.Not.Null);
            Assert.That((found.ByGreedy, found.SolutionSeed.HasValue, found.Greedy.Value.Solved), Is.EqualTo((false, true, false)));
            Assert.That(new SolutionReplay(level, found.Solution).Wins, Is.True, "proof: it replays to a win");
            VerifyReport again = LevelVerifier.Verify(level, NoHurry);
            Assert.That(again.SolutionSeed, Is.EqualTo(found.SolutionSeed));
            Assert.That(again.Solution, Is.EqualTo(found.Solution));
        }

        [Test]
        public void AReportIsOnlyAboutTheLevelItChecked()
        {
            LevelDraft d = MechanicTemplates.Create("mystery");
            VerifyReport r = LevelVerifier.Verify(d.ToDefinition(), NoHurry);
            Assert.That(d.SetMystery(2, 6, MysteryReveal.None), Is.True);
            Assert.That(r.IsFor(d.ToDefinition()), Is.False);
            Assert.That(d.TakeDifficulty(r), Is.False);
            Assert.That(new SolutionReplay(d.ToDefinition(), new SolutionTap[0]).Wins, Is.False, "no taps, no win");
        }

        // ---- Publishing ----

        /// <summary>A small project: two levels in two themes, a shelved one, a difficulty, and their locks.</summary>
        sealed class Project : IDisposable
        {
            public readonly string Root = Path.Combine(Path.GetTempPath(), "cubehaul-" + Guid.NewGuid().ToString("N"));

            public Project()
            {
                Directory.CreateDirectory(At(CatalogState.ContentFolder));
                Directory.CreateDirectory(At("LevelShelf/Content"));
                LevelDefinition a = TestLevels.Content.Get("letter-a"), b = TestLevels.Content.Get("letter-b"), shelved = TestLevels.Content.Get("letter-c");
                b.ThemeId = "cars";
                File.WriteAllText(At(CatalogState.ContentFolder + "/level-01-letter-a.level.json"), LevelDefinitionWriter.ToJson(a));
                File.WriteAllText(At(CatalogState.ContentFolder + "/level-02-letter-b.level.json"), LevelDefinitionWriter.ToJson(b));
                File.WriteAllText(At("LevelShelf/Content/level-03-letter-c.level.json"), LevelDefinitionWriter.ToJson(shelved));
                File.WriteAllText(At(CatalogState.ThemesPath), ThemeSet.Write(ThemeSet.Of(
                    new ThemeDefinition { ThemeId = a.ThemeId, Name = "Letters", LevelIds = new[] { "letter-a" } },
                    new ThemeDefinition { ThemeId = "cars", Name = "Cars", LevelIds = new[] { "letter-b" } }).WithRetired(new[] { "old-one" })));
                File.WriteAllText(At(CatalogState.LockPath), PublishedLevels.Write(new[] { Entry(a), Entry(b) }));
                File.WriteAllText(At("LevelShelf/published-levels.json"), PublishedLevels.Write(new[] { Entry(shelved) }));
                File.WriteAllText(At("Assets/_CubeHaul/Levels/published-tiers.json"), PublishedLevels.Write(new[] { new PublishedLevel("letter-a-easy", a.ThemeId, "00") }));
            }

            static PublishedLevel Entry(LevelDefinition d) => new PublishedLevel(d.LevelId, d.ThemeId, PublishedLevels.Fingerprint(d));
            public string At(string relative) => Path.Combine(Root, relative);
            public string Snapshot() => string.Join("\n", Directory.GetFiles(Root, "*", SearchOption.AllDirectories).OrderBy(f => f, StringComparer.Ordinal).Select(f => f + ":" + File.ReadAllText(f)));
            public void Dispose() => Directory.Delete(Root, true);
        }

        static PublishRequest Ready(LevelDraft d)
        {
            VerifyReport r = LevelVerifier.Verify(d.ToDefinition(), NoHurry);
            if (d.Difficulty == null) d.TakeDifficulty(r);
            return new PublishRequest(d.ToDefinition(), r);
        }

        [Test]
        public void ACheckedLevelGoesInAtTheEndAndNothingPublishedChanges()
        {
            using (var project = new Project())
            {
                CatalogState before = CatalogState.Load(project.Root);
                Assert.That(before.Problems, Is.Empty, string.Join("\n", before.Problems));
                LevelDraft d = MechanicTemplates.Create(null);
                d.ThemeId = "cars";
                string[] old = Directory.GetFiles(project.Root, "*.level.json", SearchOption.AllDirectories);
                var texts = old.ToDictionary(f => f, File.ReadAllText);

                PublishPlan plan = CatalogPublisher.Plan(before, new[] { Ready(d) });
                Assert.That(plan.Ok, Is.True, string.Join("\n", plan.Problems));
                Assert.That(plan.Files.Single().Name, Is.EqualTo("level-04-my-classic-level.level.json"), "after the shelf's too");
                CatalogPublisher.Write(plan, project.Root);

                CatalogState after = CatalogState.Load(project.Root);
                Assert.That(after.Problems, Is.Empty, string.Join("\n", after.Problems));
                Assert.That(after.Published.Take(2).Select(p => (p.LevelId, p.Sha256)), Is.EqualTo(before.Published.Select(p => (p.LevelId, p.Sha256))), "the published entries as they were");
                Assert.That(after.Published.Count, Is.EqualTo(3));
                Assert.That(after.Themes.Find("cars").LevelIds, Is.EqualTo(new[] { "letter-b", "my-classic-level" }));
                Assert.That(after.Themes.Retired, Is.EqualTo(new[] { "old-one" }));
                foreach (KeyValuePair<string, string> t in texts) Assert.That(File.ReadAllText(t.Key), Is.EqualTo(t.Value), t.Key);
                // The same plan again: the file is there now, and stays as it is.
                Assert.Throws<IOException>(() => CatalogPublisher.Write(plan, project.Root));
            }
        }

        [Test]
        public void WhatIsNotCheckedDoesNotGoIn()
        {
            using (var project = new Project())
            {
                CatalogState state = CatalogState.Load(project.Root);
                string snapshot = project.Snapshot();
                void Refused(PublishRequest r, string why, bool approved = false)
                {
                    PublishPlan plan = CatalogPublisher.Plan(state, new[] { r }, approved);
                    Assert.That((plan.Ok, plan.Files.Count), Is.EqualTo((false, 0)));
                    Assert.That(plan.Problems, Has.Some.Contains(why), string.Join("\n", plan.Problems));
                    Assert.Throws<InvalidOperationException>(() => CatalogPublisher.Write(plan, project.Root));
                }

                LevelDraft d = MechanicTemplates.Create(null);
                d.ThemeId = "cars";
                PublishRequest ready = Ready(d);
                Refused(new PublishRequest(d.ToDefinition(), null), "not checked");
                Assert.That(d.SetCrate(0, 0, d.CrateAt(0, 0).Color, d.CrateAt(0, 0).Count), Is.False);
                d.Name = "Another Name";
                Refused(new PublishRequest(d.ToDefinition(), ready.Report), "changed since");
                Refused(new PublishRequest(d.ToDefinition(), LevelVerifier.Verify(d.ToDefinition(), new VerifyOptions { TimeLimit = TimeSpan.Zero })), "not verified");
                LevelDraft hopeless = Hopeless();
                hopeless.ThemeId = "cars";
                Refused(new PublishRequest(hopeless.ToDefinition(), LevelVerifier.Verify(hopeless.ToDefinition(), new VerifyOptions { Attempts = 3 })), "not verified");
                LevelDraft broken = MechanicTemplates.Create("keys");
                broken.ThemeId = "cars";
                broken.SetLock(6, 6, "silver");
                Refused(new PublishRequest(broken.ToDefinition(), LevelVerifier.Verify(broken.ToDefinition())), IssueCodes.UnknownKey, approved: true);

                // Ids: a published level's, a difficulty's, the shelf's, a retired level's.
                foreach ((string id, string who) in new[] { ("letter-a", "the game"), ("letter-a-easy", "a difficulty"), ("letter-c", "the shelf"), ("old-one", "retired") })
                {
                    LevelDraft copy = MechanicTemplates.Create(null);
                    copy.LevelId = id;
                    copy.ThemeId = "cars";
                    Refused(Ready(copy), who);
                }
                LevelDraft lost = MechanicTemplates.Create(null);
                lost.ThemeId = "space";
                Refused(Ready(lost), "no theme");
                // One bad level keeps the whole batch out.
                PublishPlan both = CatalogPublisher.Plan(state, new[] { ready, ready });
                Assert.That((both.Ok, both.Files.Count, both.Problems.Single()), Is.EqualTo((false, 0, "\"my-classic-level\": another level of this batch has the same id")));
                Assert.That(project.Snapshot(), Is.EqualTo(snapshot), "nothing was written");
            }
        }

        [Test]
        public void ALevelWithMechanicsNeedsAnApprovedPlan()
        {
            using (var project = new Project())
            {
                CatalogState state = CatalogState.Load(project.Root);
                LevelDraft d = MechanicTemplates.Create("stacked");
                d.ThemeId = "cars";
                PublishRequest r = Ready(d);
                Assert.That(CatalogPublisher.Plan(state, new[] { r }).Problems.Single(), Does.Contain("approved content plan"));
                PublishPlan plan = CatalogPublisher.Plan(state, new[] { r }, mechanicsApproved: true);
                Assert.That(plan.Ok, Is.True, string.Join("\n", plan.Problems));
                CatalogPublisher.Write(plan, project.Root);
                CatalogState after = CatalogState.Load(project.Root);
                Assert.That(after.Problems, Is.Empty);
                Assert.That(after.Content.Get(d.LevelId).Rules.Has("stacked"), Is.True);
            }
        }

        [Test]
        public void ACatalogThatIsNotRightTakesNothing()
        {
            using (var project = new Project())
            {
                string file = project.At(CatalogState.ContentFolder + "/level-02-letter-b.level.json");
                LevelDefinition b = LevelDefinitionReader.Read(File.ReadAllText(file)).Level;
                b.Name = "Changed By Hand";
                File.WriteAllText(file, LevelDefinitionWriter.ToJson(b));
                CatalogState state = CatalogState.Load(project.Root);
                Assert.That(state.Problems.Single(), Does.Contain("has changed"));
                LevelDraft d = MechanicTemplates.Create(null);
                d.ThemeId = "cars";
                Assert.That(CatalogPublisher.Plan(state, new[] { Ready(d) }).Ok, Is.False);
            }
        }

        [Test]
        public void ADraftIsToldApartFromThePublishedLevel()
        {
            using (var project = new Project())
            {
                CatalogState state = CatalogState.Load(project.Root);
                LevelDraft d = Open(state.Content.Get("letter-a"));
                Assert.That(state.Compare(d.ToDefinition()).Status, Is.EqualTo(DraftStatus.SameAsPublished));
                d.SetCell(0, 0, d.CellAt(0, 0) == 0 ? 1 : 0);
                d.Name = "Mine";
                d.SetCargoCapacity(2);
                DraftComparison c = state.Compare(d.ToDefinition());
                Assert.That((c.Status, c.Where, c.FreeId), Is.EqualTo((DraftStatus.DiffersFromPublished, "the game", "letter-a-2")));
                Assert.That(c.Differences, Is.SupersetOf(new[] { "name", "picture: 1 cells", "rules (added)", "tray (removed)" }));
                d.LevelId = c.FreeId;
                Assert.That(state.Compare(d.ToDefinition()).Status, Is.EqualTo(DraftStatus.New));
                d.LevelId = "letter-c";
                Assert.That((state.Compare(d.ToDefinition()).Status, state.Compare(d.ToDefinition()).Where), Is.EqualTo((DraftStatus.IdTaken, "the shelf")));
                Assert.That(state.FreeId("letter-a", new[] { "letter-a-2" }), Is.EqualTo("letter-a-3"));
                Assert.That(state.FreeId(new string('x', 64)), Is.EqualTo(new string('x', 64)));
            }
        }

        [Test]
        public void TheRealCatalogIsRightAndItsFoldersAreNotExportedInto()
        {
            CatalogState state = CatalogState.Load(ProjectPaths.Root);
            Assert.That(state.Problems, Is.Empty, string.Join("\n", state.Problems));
            Assert.That(state.WhoHas("strawberry"), Is.Not.Null, "retired, its id still taken");
            if (TestLevels.Shelf.Count > 0) Assert.That(state.WhoHas(TestLevels.Shelf.LevelIds[0]), Is.EqualTo("the shelf"));
            string root = ProjectPaths.Root;
            foreach (string inside in new[] { "Assets/_CubeHaul/Levels/Content/level-01-heart.level.json", "Assets/_CubeHaul/Levels/Content/Tiers/x.level.json",
                "LevelShelf/Content/x.level.json", "Drafts/../LevelShelf/Content/x.level.json", "assets/_cubehaul/levels/content/x.level.json" })
                Assert.That(LevelFiles.IsPublishedPlace(root, inside), Is.True, inside);
            foreach (string outside in new[] { "Drafts/x.level.json", "LevelFormat/examples/x.level.json", "LevelShelfOther/x.level.json" })
                Assert.That(LevelFiles.IsPublishedPlace(root, outside), Is.False, outside);
            Assert.That(LevelFiles.IsPublishedPlace(root, Path.Combine(root, "LevelShelf", "x.json")), Is.True);
            Assert.That((LevelFiles.IdOf("level-12-an3-fox.level.json"), LevelFiles.IdOf("notes.txt")), Is.EqualTo(("an3-fox", (string)null)));
        }

        // ---- Bosses ----

        static BossDraft TwoStages(string a, string b)
        {
            var boss = new BossDraft { BossId = "my-final", Name = "My Final" };
            boss.SetTheme("animals");
            Assert.That(boss.AddStage(MechanicTemplates.Create(a), "Clear the board."), Is.True);
            Assert.That(boss.AddStage(MechanicTemplates.Create(b), "Then this one."), Is.True);
            return boss;
        }

        [Test]
        public void ABossIsMadeOfDraftsAndSavedAsItsOwnFile()
        {
            string text = File.ReadAllText(ProjectPaths.Of("LevelFormat/bosses/animals-final.boss.json")).Replace("\r\n", "\n");
            BossDraft sample = BossDraft.FromJson(text, out IReadOnlyList<LevelIssue> errors);
            Assert.That(errors, Is.Empty);
            Assert.That(sample.ToJson(), Is.EqualTo(BossWriter.ToJson(BossValidator.Read(text).Boss)), "opened and saved: the same boss");

            BossDraft boss = TwoStages("ice", "keys");
            Assert.That(boss.Issues().Where(i => i.IsError), Is.Empty, Text(boss.Issues()));
            Assert.That(boss.Verify(NoHurry).All(r => r.ByGreedy), Is.True);
            Assert.That(boss.AddStage(MechanicTemplates.Create("roads"), "Last."), Is.True);
            Assert.That(boss.AddStage(MechanicTemplates.Create("mystery"), "One too many."), Is.False);
            Assert.That(boss.MoveStage(2, 0), Is.True);
            Assert.That(boss.Stages.Select(s => s.Level.LevelId), Is.EqualTo(new[] { "my-roads-level", "my-ice-level", "my-keys-level" }));
            string json = boss.ToJson();
            Assert.That(BossValidator.Read(json).Ok, Is.True, BossValidator.Read(json).Describe());
            Assert.That(BossDraft.FromJson(json, out _).ToJson(), Is.EqualTo(json));
        }

        [Test]
        public void ABossIssueSaysItsStageAndPlace()
        {
            BossDraft boss = TwoStages("ice", "keys");
            Assert.That(boss.Stages[1].Level.SetLock(6, 6, "silver"), Is.True);
            DraftIssue key = boss.Issues().Single(i => i.IsError);
            Assert.That((key.Code, key.Location), Is.EqualTo((IssueCodes.UnknownKey, IssueLocation.Cell(6, 6).InStage(1))));
            boss.Stages[1].Level.SetLock(6, 6, null);

            boss.Stages[1].Level.LevelId = "my-ice-level";
            Assert.That(boss.Issues().Single(i => i.IsError).Code, Is.EqualTo(IssueCodes.BossStageId));
            boss.Stages[1].Level.LevelId = "letter-a";
            DraftIssue taken = boss.Issues(new HashSet<string> { "letter-a" }).Single(i => i.IsError);
            Assert.That((taken.Code, taken.Location), Is.EqualTo((IssueCodes.DuplicateLevelId, IssueLocation.OfSetting("levelId").InStage(1))));
            boss.Stages[1].Goal = " ";
            Assert.That(boss.Issues().Where(i => i.IsError).Select(i => i.Location), Is.EqualTo(new[] { IssueLocation.OfSetting("goal").InStage(1) }));
            Assert.That(boss.RemoveStage(1), Is.True);
            Assert.That(boss.Issues().Single(i => i.IsError).Location, Is.EqualTo(IssueLocation.OfSetting("stages")), "one stage is no boss");

            // A stage edited in the level tab goes back into its place.
            LevelDraft edited = Open(boss.Stages[0].Level.ToDefinition());
            edited.SetIce(2, 3, 2);
            Assert.That(boss.SetStage(0, edited), Is.True);
            Assert.That((boss.Stages[0].Level.IceAt(2, 3), boss.Stages[0].Goal), Is.EqualTo((2, "Clear the board.")));
        }

        // ---- Many at once ----

        [Test]
        public void AFolderIsReadBakedCheckedAndGivenItsTheme()
        {
            LevelDefinition noTray = MechanicTemplates.Create(null).ToDefinition();
            noTray.LevelId = "no-tray";
            noTray.Tray = null;
            noTray.DifficultyMetadata = null;
            LevelDefinition broken = MechanicTemplates.Create("ice").ToDefinition();
            broken.LevelId = "broken";
            broken.Rules.Ice.Cubes[0].Cell = 0; // an empty cell
            byte[] Bytes(LevelDefinition l) => Encoding.UTF8.GetBytes(LevelDefinitionWriter.ToJson(l));
            byte[] png = PngCodec.Encode(LevelPreview.Render(MechanicTemplates.Create("keys").ToDefinition()));
            var sources = new[]
            {
                new BatchSource("a.level.json", Bytes(noTray)),
                new BatchSource("b.level.json", Bytes(MechanicTemplates.Create("stacked").ToDefinition())),
                new BatchSource("c.level.json", Bytes(broken)),
                new BatchSource("d.level.json", Encoding.UTF8.GetBytes("{ not json")),
                new BatchSource("My Picture.png", png),
                new BatchSource("e.level.json", Bytes(noTray)),
                new BatchSource("bad.png", new byte[] { 1, 2, 3 }),
                new BatchSource("f.level.json", Bytes(Hopeless().ToDefinition())),
            };
            var seen = new List<int>();
            List<BatchItem> items = LevelBatch.Run(sources, new BatchOptions { ThemeId = "cars", MaxSide = 12, MaxColors = 3, Verify = NoHurry }, (n, i) => seen.Add(n));
            Assert.That(seen, Is.EqualTo(Enumerable.Range(1, sources.Length)));
            Assert.That(items.Select(i => i.Ready), Is.EqualTo(new[] { true, true, false, false, true, false, false, false }), string.Join("\n", items));
            Assert.That((items[0].Baked, items[1].Baked, items[4].Baked), Is.EqualTo((true, false, true)));
            Assert.That(items.Where(i => i.Draft != null).All(i => i.Draft.ThemeId == "cars"), Is.True);
            Assert.That(items.Where(i => i.Ready).All(i => i.Draft.Difficulty != null), Is.True, "measured, ready to publish");
            Assert.That(items[2].Problems.Single(), Does.Contain(IssueCodes.IceCell));
            Assert.That(items[4].Draft.LevelId, Is.EqualTo("my-picture"));
            Assert.That(items[5].Problems.Single(), Does.Contain("used by a.level.json too"));
            Assert.That(items[7].Report.State, Is.EqualTo(VerifyState.NotVerified));

            // A taken id is marked; stopping leaves the rest unchecked, not unlisted.
            BatchItem taken = LevelBatch.Run(new[] { sources[0] }, new BatchOptions { TakenIds = new[] { "no-tray" } }).Single();
            Assert.That(taken.Problems.Single(), Does.Contain("already in the game"));
            using (var stop = new CancellationTokenSource())
            {
                List<BatchItem> some = LevelBatch.Run(sources, new BatchOptions(), (n, i) => { if (n == 1) stop.Cancel(); }, stop.Token);
                Assert.That((some.Count, some[0].Ready, some.Skip(1).All(i => i.Problems.Single().StartsWith("cancelled"))), Is.EqualTo((sources.Length, true, true)));
            }
        }
    }
}
