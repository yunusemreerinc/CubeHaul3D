using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Tutorial;
using CubeHaul.Levels;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 31 (docs/TUTORIAL.md): the tutorial's own level and steps. A step moves on only on the event it waits for;
    /// the input filter takes only the taps a step asks for and never one the classic rules would refuse; the board
    /// cannot get stuck whatever the player does; skipping ends it; the texts have keys; the save keeps the version
    /// finished (schema 2), and a schema 1 save reads as not finished.
    /// </summary>
    public class TutorialTests
    {
        const double Frame = 1.0 / 60;

        static TutorialScript Script => TutorialScript.Default;

        static (GameSession session, TutorialRun run) Start()
        {
            GameSession session = GameSession.For(Script.Level);
            return (session, new TutorialRun(Script, session));
        }

        static List<int> TargetsOf(TutorialRun run)
        {
            var list = new List<int>();
            run.Targets(list);
            return list;
        }

        /// <summary>Advances the session until <paramref name="done"/>, or fails after <paramref name="maxFrames"/>.</summary>
        static void AdvanceUntil(GameSession session, Func<bool> done, string what, int maxFrames = 20_000)
        {
            for (int f = 0; f < maxFrames && !done(); f++) session.Advance(Frame);
            Assert.That(done(), Is.True, what);
        }

        // ---- The level ----

        [Test]
        public void TheTutorialLevelIsSmallSolvableAndNotOneOfTheGamesLevels()
        {
            LevelDefinition level = Script.Level;
            Assert.That((level.LevelId, level.Picture.Width, level.Picture.Height, level.SlotCount), Is.EqualTo(("tutorial", 4, 4, 3)));
            Assert.That(LevelValidator.Validate(level).Ok, Is.True);
            Assert.That(Script.Steps.Count, Is.InRange(3, 5), "3-5 short steps");
            Assert.That(Script.Steps.Select(s => s.Id).Distinct().Count(), Is.EqualTo(Script.Steps.Count));

            // Never in the level library, the published lock or a theme: the classic levels are as they were.
            LevelRepository repo = TestLevels.Content;
            Assert.That(repo.LevelIds, Has.No.Member("tutorial"));
            Assert.That(File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Levels/published-levels.json")), Does.Not.Contain("\"tutorial\""));
            Assert.That(File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Levels/themes.json")), Does.Not.Contain("\"tutorial\""));

            // Every run starts from the same board: the script's level is never played itself.
            var (session, run) = Start();
            session.Tap(0);
            AdvanceUntil(session, () => session.Game.Board.Remaining < 16, "a cube is collected");
            Assert.That(GameSession.For(Script.Level).Game.Board.Remaining, Is.EqualTo(16));
            run.Dispose();
        }

        // ---- Step transitions ----

        [Test]
        public void EachStepMovesOnOnlyOnTheEventItWaitsFor()
        {
            var (session, run) = Start();
            var changes = new List<int>();
            run.Changed += r => changes.Add(r.StepIndex);
            GameState state = session.Game.State;

            // 1. match: only the red crate (column 0) goes; blue cannot be reached yet.
            Assert.That(run.Step.Id, Is.EqualTo("match"));
            Assert.That(TargetsOf(run), Is.EqualTo(new[] { 0 }));
            Assert.That((run.CanTap(1), run.CanTap(2)), Is.EqualTo((false, false)));
            session.Advance(2); // waiting does nothing
            Assert.That(run.StepIndex, Is.Zero);
            Assert.That(session.Tap(0), Is.GreaterThanOrEqualTo(0));

            // 2. truck: nothing can be tapped while the truck drives; the step moves on when a cube is collected.
            Assert.That(run.Step.Id, Is.EqualTo("truck"));
            Assert.That(TargetsOf(run), Is.Empty);
            Assert.That(Enumerable.Range(0, 3).Any(run.CanTap), Is.False);
            int remaining = session.Game.Board.Remaining;
            AdvanceUntil(session, () => run.StepIndex == 2, "the first cube is collected");
            Assert.That(session.Game.Board.Remaining, Is.EqualTo(remaining - 1), "on the first cube, not later");

            // 3. opened: the blue crates (columns 1 and 2); the yellow one in column 0 cannot be reached.
            Assert.That(run.Step.Id, Is.EqualTo("opened"));
            Assert.That(state.Front(0).Color, Is.EqualTo(TutorialScript.Yellow));
            Assert.That(TargetsOf(run), Is.EqualTo(new[] { 1, 2 }));
            Assert.That(session.Tap(1), Is.GreaterThanOrEqualTo(0));

            // 4. blocked: yellow still cannot be reached (one blue crate clears the lower blue row only): red or blue.
            Assert.That(run.Step.Id, Is.EqualTo("blocked"));
            Assert.That(session.Game.Board.ReachableCount(TutorialScript.Yellow), Is.Zero);
            Assert.That(TargetsOf(run), Is.EqualTo(new[] { 1, 2 }));
            Assert.That(run.CanTap(0), Is.False);
            Assert.That(session.Tap(2), Is.GreaterThanOrEqualTo(0));

            // 5. clear: every tap the classic rules take.
            Assert.That(run.Step.Id, Is.EqualTo("clear"));
            Assert.That(run.Step.Kind, Is.EqualTo(TutorialStepKind.ClearBoard));
            Assert.That(run.CanTap(0), Is.True, "even the yellow crate: it is the player's choice now");
            Assert.That(run.IsOver, Is.False);
            Assert.That(CarefulPlayer.Play(session, Frame), Is.EqualTo(GameStatus.Won));
            Assert.That((run.IsFinished, run.IsSkipped, run.IsOver, run.Step), Is.EqualTo((true, false, true, (TutorialStep)null)));
            Assert.That(changes, Is.EqualTo(new[] { 1, 2, 3, 4, Script.Steps.Count }));
            run.Dispose();
        }

        [Test]
        public void ATapTheFilterRefusesDoesNotMoveAStepOn()
        {
            // The UI never lets these through; if one did, the step would not count it.
            var (session, run) = Start();
            Assert.That(run.CanTap(1), Is.False);
            session.Tap(1); // a blue crate that cannot go: classic rules take it, the step does not
            Assert.That(run.Step.Id, Is.EqualTo("match"));
            session.Tap(0);
            Assert.That(run.Step.Id, Is.EqualTo("truck"));
            session.Tap(2); // tapped while watching: no step moves on a tap here
            Assert.That(run.Step.Id, Is.EqualTo("truck"));
            run.Dispose();
        }

        [Test]
        public void TheFilterNeverAllowsATapTheClassicRulesWouldRefuse()
        {
            var (session, run) = Start();
            GameState state = session.Game.State;
            var random = new Random(7);
            for (int f = 0; f < 20_000 && !session.IsOver; f++)
            {
                for (int col = 0; col < state.ColumnCount; col++)
                    if (run.CanTap(col) && !run.IsOver)
                    {
                        // A step that asks for a crate asks only for one the game takes; the last step passes every tap
                        // on (the game refuses one with every slot full, as in any level).
                        if (run.Step.Kind == TutorialStepKind.TapCrate) Assert.That(state.CanTap(col), Is.True, $"step {run.Step.Id}, column {col}");
                        if (random.Next(4) == 0) session.Tap(col);
                    }
                session.Advance(Frame);
            }
            Assert.That(run.IsFinished, Is.True);
            run.Dispose();
        }

        [Test]
        public void TheTutorialCannotGetStuckOrEndWhateverThePlayerDoes([Range(0, 59)] int seed)
        {
            // A player who taps any allowed crate at random moments, at any speed.
            var (session, run) = Start();
            session.SetSpeed(1 + seed % 3);
            GameState state = session.Game.State;
            var random = new Random(seed);
            var seen = new HashSet<string>();
            int frames = 0;
            while (!session.IsOver && frames++ < 30_000)
            {
                Assert.That(state.IsStuck(), Is.False, $"stuck at step {run.Step?.Id}");
                if (run.Step != null) seen.Add(run.Step.Id);
                // In a tap step there is always a crate to tap, or one about to open (never a dead end).
                if (run.Step != null && run.Step.Kind == TutorialStepKind.TapCrate)
                    Assert.That(TargetsOf(run).Count > 0 || session.TrucksOut > 0 || session.Scheduler.FlightCount > 0 || session.Game.Board.Pending > 0, Is.True, $"nothing to tap at {run.Step.Id}");
                if (random.Next(6) == 0)
                {
                    int col = random.Next(state.ColumnCount);
                    if (run.CanTap(col)) session.Tap(col);
                }
                session.Advance(Frame);
            }
            Assert.That(session.Game.Status, Is.EqualTo(GameStatus.Won));
            Assert.That(run.IsFinished, Is.True);
            Assert.That(seen, Is.EquivalentTo(Script.Steps.Select(s => s.Id)), "every step shown");
            run.Dispose();
        }

        [Test]
        public void SkippingEndsTheRunAndLetsEveryTapThrough()
        {
            var (session, run) = Start();
            int changed = 0;
            run.Changed += _ => changed++;
            run.Skip();
            Assert.That((run.IsSkipped, run.IsFinished, run.IsOver, run.Step), Is.EqualTo((true, false, true, (TutorialStep)null)));
            Assert.That(Enumerable.Range(0, 3).All(run.CanTap), Is.True);
            Assert.That(TargetsOf(run), Is.Empty);
            run.Skip();
            Assert.That(changed, Is.EqualTo(1), "once");
            // The run no longer follows the game.
            session.Tap(0);
            AdvanceUntil(session, () => session.Game.Board.Remaining < 16, "a cube is collected");
            Assert.That(run.IsFinished, Is.False);
            run.Dispose();
        }

        [Test]
        public void ADisposedRunNoLongerListens()
        {
            var (session, run) = Start();
            run.Dispose();
            session.Tap(0);
            Assert.That(run.StepIndex, Is.Zero);
            run.Dispose(); // twice is fine
            Assert.Throws<ArgumentNullException>(() => new TutorialRun(null, session));
            Assert.Throws<ArgumentNullException>(() => new TutorialRun(Script, null));
        }

        // ---- Texts ----

        [Test]
        public void EveryStepHasATextByKey()
        {
            var keys = new HashSet<string>(TutorialTexts.Keys);
            foreach (TutorialStep step in Script.Steps)
            {
                Assert.That(keys, Has.Member(step.TextKey), step.Id);
                if (step.WrongTapKey != null) Assert.That(keys, Has.Member(step.WrongTapKey), step.Id);
            }
            foreach (string key in keys)
            {
                StringAssert.StartsWith("tutorial.", key);
                Assert.That(TutorialTexts.Get(key), Is.Not.Empty.And.Not.EqualTo(key), key);
            }
            Assert.That(TutorialTexts.Get("tutorial.missing"), Is.EqualTo("tutorial.missing"), "a missing text shows its key");
            Assert.That(TutorialTexts.Get(null), Is.EqualTo(""));
        }

        // ---- The save ----

        [Test]
        public void TheSaveKeepsTheTutorialVersion()
        {
            var p = new PlayerProgress { SelectedLevelId = "cat" };
            p.MarkCompleted("strawberry");
            Assert.That(p.MarkTutorialDone(1), Is.True);
            Assert.That(p.MarkTutorialDone(1), Is.False, "already");
            Assert.That(p.MarkTutorialDone(0), Is.False, "never back");
            string text = ProgressCodec.Write(p);
            StringAssert.Contains("\"schemaVersion\": " + PlayerProgress.CurrentSchemaVersion, text); // the version this game writes
            StringAssert.Contains("\"tutorialVersion\": 1", text);
            ProgressReadResult r = ProgressCodec.Read(text);
            Assert.That(r.Status, Is.EqualTo(ProgressReadStatus.Ok), r.Problem);
            Assert.That((r.Progress.TutorialVersion, r.Progress.ContentEquals(p)), Is.EqualTo((1, true)));
            Assert.That(r.Progress.Clone().TutorialVersion, Is.EqualTo(1));

            // The checksum covers it: an edited or missing version is not used.
            Assert.That(ProgressCodec.Read(text.Replace("\"tutorialVersion\": 1", "\"tutorialVersion\": 0")).Status, Is.EqualTo(ProgressReadStatus.Corrupt));
            Assert.That(ProgressCodec.Read(text.Replace("\"tutorialVersion\": 1", "\"tutorialVersion\": -1")).Status, Is.EqualTo(ProgressReadStatus.Corrupt));
            Assert.That(ProgressCodec.Read(text.Replace("\"tutorialVersion\": 1,", "")).Status, Is.EqualTo(ProgressReadStatus.Corrupt));
            Assert.That(new PlayerProgress().ContentEquals(new PlayerProgress { TutorialVersion = 1 }), Is.False);
        }

        [Test]
        public void ASchemaVersion1SaveReadsAsTutorialNotDone()
        {
            var old = new PlayerProgress { SelectedLevelId = "mushroom" };
            string v1 = "{\n  \"format\": \"cubehaul.progress\",\n  \"schemaVersion\": 1,\n  \"selectedLevelId\": \"mushroom\",\n" +
                        "  \"completedLevelIds\": [],\n  \"checksum\": \"" + ProgressCodec.Checksum(1, "mushroom", new string[0]) + "\"\n}\n";
            ProgressReadResult r = ProgressCodec.Read(v1);
            Assert.That(r.Status, Is.EqualTo(ProgressReadStatus.Ok), r.Problem);
            Assert.That(r.Progress.ContentEquals(old), Is.True);
            Assert.That(r.Progress.TutorialVersion, Is.Zero);
            Assert.That(TutorialPolicy.ShouldStartOnLaunch(r.Progress), Is.True, "a player who has won nothing sees it");
            // The schema 1 checksum is as it was: a version given to it does not count.
            Assert.That(ProgressCodec.Checksum(1, "mushroom", new string[0], 5), Is.EqualTo(ProgressCodec.Checksum(1, "mushroom", new string[0])));
        }

        [Test]
        public void TheTutorialStartsByItselfOnlyForANewPlayer()
        {
            Assert.That(TutorialPolicy.ShouldStartOnLaunch(new PlayerProgress()), Is.True);
            Assert.That(TutorialPolicy.ShouldStartOnLaunch(new PlayerProgress { TutorialVersion = 1 }), Is.False, "finished or skipped");
            Assert.That(TutorialPolicy.ShouldStartOnLaunch(new PlayerProgress { TutorialVersion = TutorialScript.CurrentVersion + 1 }), Is.False);
            var veteran = new PlayerProgress();
            veteran.MarkCompleted("strawberry");
            Assert.That(TutorialPolicy.ShouldStartOnLaunch(veteran), Is.False, "a player from before the tutorial is not sent through it");
            Assert.That(TutorialPolicy.ShouldStartOnLaunch(null), Is.False);
        }

        [Test]
        public void FinishingOrSkippingTheTutorialCompletesNoLevel()
        {
            // The tutorial's level is not in the catalog: its id can never be marked completed through play, and
            // marking the tutorial done leaves the levels, the selection and the resume level as they were.
            var catalog = new LevelCatalog(new[] { new LevelInfo("strawberry", "default", "Strawberry"), new LevelInfo("cat", "default", "Cat") }, new PlayerProgress());
            int resume = catalog.ResumeIndex;
            catalog.Progress.MarkTutorialDone(TutorialScript.CurrentVersion);
            Assert.That((catalog.Progress.CompletedCount, catalog.ResumeIndex, catalog.Progress.SelectedLevelId), Is.EqualTo((0, resume, (string)null)));
            Assert.That(catalog.Progress.IsCompleted("tutorial"), Is.False);
        }
    }
}
