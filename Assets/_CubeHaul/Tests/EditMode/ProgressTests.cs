using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Levels;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 19 (docs/PROGRESS.md): the level catalog and the player's progress. The save is versioned and checked,
    /// a bad or missing save falls back safely (the backup, else a fresh start, the bad one kept aside), progress
    /// survives closing and reopening, and a later version with more (or fewer, or moved) levels keeps it.
    /// </summary>
    public class ProgressTests
    {
        static readonly string[] Ten = { "strawberry", "mushroom", "sunset", "ringed-planet", "cat", "cactus", "rocket", "rubber-duck", "ice-cream", "watermelon" };

        static LevelCatalog Catalog(IEnumerable<string> ids, PlayerProgress progress) =>
            new LevelCatalog(ids.Select(id => new LevelInfo(id, "default", id)).ToList(), progress);

        static PlayerProgress Progress(string selected, params string[] completed)
        {
            var p = new PlayerProgress { SelectedLevelId = selected };
            foreach (string id in completed) p.MarkCompleted(id);
            return p;
        }

        // ---- The save's text ----

        [Test]
        public void TheSaveRoundTripsWithItsVersionAndChecksum()
        {
            PlayerProgress p = Progress("sunset", "strawberry", "mushroom");
            string text = ProgressCodec.Write(p);
            StringAssert.Contains("\"format\": \"cubehaul.progress\"", text);
            StringAssert.Contains("\"schemaVersion\": " + PlayerProgress.CurrentSchemaVersion, text); // the version this game writes
            StringAssert.Contains("\"tutorialVersion\": 0", text);
            StringAssert.Contains("\"checksum\": ", text);
            ProgressReadResult r = ProgressCodec.Read(text);
            Assert.That(r.Status, Is.EqualTo(ProgressReadStatus.Ok), r.Problem);
            Assert.That(r.Progress.ContentEquals(p), Is.True);
            Assert.That(r.Progress.CompletedLevelIds, Is.EqualTo(new[] { "strawberry", "mushroom" }), "in the order completed");
            // A new player too (nothing selected, nothing done).
            Assert.That(ProgressCodec.Read(ProgressCodec.Write(new PlayerProgress())).Progress.ContentEquals(new PlayerProgress()), Is.True);
            // Ids with quotes and non-ASCII letters survive.
            PlayerProgress odd = Progress("çilek \"özel\"", "a\\b");
            Assert.That(ProgressCodec.Read(ProgressCodec.Write(odd)).Progress.ContentEquals(odd), Is.True);
        }

        [TestCase("", "empty")]
        [TestCase("   ", "empty")]
        [TestCase("{ \"format\": \"cubehaul.progress\", \"schemaVersion\": 1, \"selectedLevelId\": \"x\"", "not JSON")]
        [TestCase("[1, 2]", "not a JSON object")]
        [TestCase("{ \"format\": \"other\", \"schemaVersion\": 1 }", "not a CubeHaul progress save")]
        [TestCase("{ \"format\": \"cubehaul.progress\", \"schemaVersion\": \"1\" }", "schemaVersion")]
        [TestCase("{ \"format\": \"cubehaul.progress\", \"schemaVersion\": 1, \"selectedLevelId\": null }", "completedLevelIds")]
        [TestCase("{ \"format\": \"cubehaul.progress\", \"schemaVersion\": 1, \"selectedLevelId\": 3, \"completedLevelIds\": [] }", "selectedLevelId")]
        [TestCase("{ \"format\": \"cubehaul.progress\", \"schemaVersion\": 1, \"selectedLevelId\": null, \"completedLevelIds\": [\"\"] }", "non-empty")]
        [TestCase("{ \"format\": \"cubehaul.progress\", \"schemaVersion\": 1, \"selectedLevelId\": null, \"completedLevelIds\": [] }", "checksum")]
        public void ABadSaveIsRecognisedAndNothingOfItIsUsed(string text, string problem)
        {
            ProgressReadResult r = ProgressCodec.Read(text);
            Assert.That(r.Status, Is.EqualTo(ProgressReadStatus.Corrupt));
            Assert.That(r.Progress, Is.Null);
            StringAssert.Contains(problem, r.Problem);
        }

        [Test]
        public void AnEditedOrCutShortSaveFailsItsChecksum()
        {
            string text = ProgressCodec.Write(Progress("mushroom", "strawberry"));
            // Hand-edited: one more level "completed".
            string edited = text.Replace("[\"strawberry\"]", "[\"strawberry\", \"mushroom\"]");
            Assert.That(ProgressCodec.Read(edited).Status, Is.EqualTo(ProgressReadStatus.Corrupt));
            StringAssert.Contains("checksum", ProgressCodec.Read(edited).Problem);
            // Cut short at every length: never read as a save.
            for (int n = 0; n < text.TrimEnd().Length - 1; n++)
                Assert.That(ProgressCodec.Read(text.Substring(0, n)).Ok, Is.False, $"cut at {n}");
        }

        [Test]
        public void ASaveFromANewerGameIsNotUsed()
        {
            int next = PlayerProgress.CurrentSchemaVersion + 1;
            string text = ProgressCodec.Write(Progress("cat", "strawberry")).Replace("\"schemaVersion\": " + PlayerProgress.CurrentSchemaVersion, "\"schemaVersion\": " + next);
            ProgressReadResult r = ProgressCodec.Read(text);
            Assert.That(r.Status, Is.EqualTo(ProgressReadStatus.NewerVersion));
            Assert.That(r.SchemaVersion, Is.EqualTo(next));
            Assert.That(r.Progress, Is.Null);
        }

        // ---- Loading with a fallback ----

        [Test]
        public void NoSaveIsANewPlayer()
        {
            var store = new ProgressStore(new MemoryProgressStorage());
            PlayerProgress p = store.Load();
            Assert.That(store.LastOutcome, Is.EqualTo(ProgressLoadOutcome.New));
            Assert.That((p.SelectedLevelId, p.CompletedCount), Is.EqualTo(((string)null, 0)));
        }

        [Test]
        public void ABadSaveFallsBackToTheOneBeforeItAndIsKeptAside()
        {
            var storage = new MemoryProgressStorage();
            var store = new ProgressStore(storage);
            store.Save(Progress("mushroom", "strawberry"));
            store.Save(Progress("sunset", "strawberry", "mushroom"));
            Assert.That(storage.Backup, Is.Not.Null, "the save before is kept");
            string good = storage.Main;
            storage.Main = good.Substring(0, good.Length / 2); // cut short (a crash while writing, a full disk)
            PlayerProgress p = store.Load();
            Assert.That(store.LastOutcome, Is.EqualTo(ProgressLoadOutcome.FromBackup), store.LastProblem);
            Assert.That(p.ContentEquals(Progress("mushroom", "strawberry")), Is.True, "one level back, not from the start");
            Assert.That(storage.Aside.Single(), Is.EqualTo(good.Substring(0, good.Length / 2)), "the bad save is kept aside");
        }

        [Test]
        public void WhenNothingCanBeReadTheGameStartsFreshAndLosesNoFile()
        {
            var storage = new MemoryProgressStorage { Main = "garbage", Backup = "{ also garbage" };
            var store = new ProgressStore(storage);
            PlayerProgress p = store.Load();
            Assert.That(store.LastOutcome, Is.EqualTo(ProgressLoadOutcome.Reset));
            Assert.That(p.CompletedCount, Is.Zero);
            StringAssert.Contains("save:", store.LastProblem);
            StringAssert.Contains("backup:", store.LastProblem);
            Assert.That(storage.Aside, Has.Member("garbage"));

            // A newer game's save is kept aside too before this game writes its own.
            var newer = new MemoryProgressStorage { Main = ProgressCodec.Write(Progress("cat")).Replace("\"schemaVersion\": " + PlayerProgress.CurrentSchemaVersion, "\"schemaVersion\": " + (PlayerProgress.CurrentSchemaVersion + 1)) };
            var s2 = new ProgressStore(newer);
            s2.Load();
            Assert.That(s2.LastOutcome, Is.EqualTo(ProgressLoadOutcome.Reset));
            StringAssert.Contains("newer", s2.LastProblem);
            Assert.That(newer.Aside, Has.Count.EqualTo(1));
        }

        [Test]
        public void OnDiskTheSaveSurvivesRestartsAndAnInterruptedWrite()
        {
            string dir = Path.Combine(Path.GetTempPath(), "cubehaul-progress-" + Guid.NewGuid().ToString("N"));
            try
            {
                var file = new FileProgressStorage(Path.Combine(dir, "progress.json"));
                // First launch: no save, play two levels.
                var store = new ProgressStore(file);
                LevelCatalog catalog = Catalog(Ten, store.Load());
                Assert.That(store.LastOutcome, Is.EqualTo(ProgressLoadOutcome.New));
                catalog.Complete(0);
                store.Save(catalog.Progress);
                catalog.Complete(1);
                store.Save(catalog.Progress);
                Assert.That(File.Exists(file.MainPath) && File.Exists(file.BackupPath), Is.True);
                Assert.That(File.Exists(file.TempPath), Is.False, "nothing left half-written");

                // Closed and opened again: a new store on the same file.
                var reopened = new ProgressStore(new FileProgressStorage(file.MainPath));
                LevelCatalog again = Catalog(Ten, reopened.Load());
                Assert.That(reopened.LastOutcome, Is.EqualTo(ProgressLoadOutcome.Loaded));
                Assert.That(again.ResumeIndex, Is.EqualTo(2), "back on level 3");
                Assert.That(again.CompletedCount, Is.EqualTo(2));

                // A write interrupted before it replaced the save: the half-written file is ignored.
                File.WriteAllText(file.TempPath, "{ \"format\": \"cubehaul.pro");
                Assert.That(Catalog(Ten, new ProgressStore(new FileProgressStorage(file.MainPath)).Load()).ResumeIndex, Is.EqualTo(2));

                // The save itself damaged: the backup (one level back) is used, the damaged file kept aside.
                File.WriteAllText(file.MainPath, "\0\0\0");
                var damaged = new ProgressStore(new FileProgressStorage(file.MainPath));
                LevelCatalog fromBackup = Catalog(Ten, damaged.Load());
                Assert.That(damaged.LastOutcome, Is.EqualTo(ProgressLoadOutcome.FromBackup));
                Assert.That(fromBackup.ResumeIndex, Is.EqualTo(1));
                Assert.That(File.Exists(file.AsidePath), Is.True);
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        // ---- The catalog ----

        [Test]
        public void TheCatalogListsThemeIdNumberLockCompletionAndNext()
        {
            LevelRepository repo = LevelRepository.LoadDirectory(ProjectPaths.Of("Assets/_CubeHaul/Levels/Content")).ThrowIfErrors();
            LevelCatalog catalog = LevelCatalog.For(repo, Progress(null, "strawberry"));
            Assert.That(catalog.Count, Is.EqualTo(repo.Count));
            Assert.That(catalog.LevelIds, Is.EqualTo(repo.LevelIds), "the library's order");
            LevelCatalogEntry first = catalog[0], second = catalog[1], third = catalog[2], last = catalog[repo.Count - 1];
            Assert.That((first.Number, first.LevelId, first.ThemeId, first.Name), Is.EqualTo((1, "strawberry", "default", "Strawberry")));
            Assert.That((first.IsCompleted, first.IsLocked, first.NextIndex), Is.EqualTo((true, false, 1)));
            Assert.That((second.Number, second.IsCompleted, second.IsLocked), Is.EqualTo((2, false, false)), "open: the one before is done");
            Assert.That(third.IsLocked, Is.True);
            Assert.That((last.IsLast, last.NextIndex), Is.EqualTo((true, -1)));
            Assert.That(catalog.IndexOf("mushroom"), Is.EqualTo(1));
            Assert.That(catalog.IndexOf("nope"), Is.EqualTo(-1));
        }

        [Test]
        public void ANewPlayerHasOnlyTheFirstLevelOpenAndWinningOpensTheNext()
        {
            LevelCatalog catalog = Catalog(Ten, new PlayerProgress());
            Assert.That(Enumerable.Range(0, 10).Select(catalog.IsUnlocked), Is.EqualTo(new[] { true }.Concat(Enumerable.Repeat(false, 9))));
            Assert.That(catalog.ResumeIndex, Is.EqualTo(0));
            Assert.That(catalog.Complete(0), Is.EqualTo(1));
            Assert.That(catalog.IsUnlocked(1), Is.True);
            Assert.That(catalog.Progress.SelectedLevelId, Is.EqualTo("mushroom"), "the game reopens on the next level");
            Assert.That(catalog.ResumeIndex, Is.EqualTo(1));
            // Winning a level again changes nothing but the selection.
            catalog.Complete(0);
            Assert.That(catalog.CompletedCount, Is.EqualTo(1));
            // After the last level: the first again.
            for (int i = 1; i < 10; i++) catalog.Complete(i);
            Assert.That(catalog.Progress.SelectedLevelId, Is.EqualTo("strawberry"));
            Assert.That(catalog.ResumeIndex, Is.EqualTo(0));
        }

        [Test]
        public void TheTopBarBrowsesOnlyOpenLevels()
        {
            LevelCatalog catalog = Catalog(Ten, Progress("sunset", "strawberry", "mushroom"));
            Assert.That(catalog.Browse(2, +1), Is.EqualTo(0), "past the open ones, round to the first");
            Assert.That(catalog.Browse(0, -1), Is.EqualTo(2), "before the first, the last open one");
            Assert.That(catalog.Browse(1, +1), Is.EqualTo(2));
            Assert.That(Catalog(Ten, new PlayerProgress()).Browse(0, +1), Is.EqualTo(0), "nowhere else to go");
            catalog.UnlockAll = true;
            Assert.That(catalog.Browse(2, +1), Is.EqualTo(3));
            Assert.That(catalog.Browse(0, -1), Is.EqualTo(9));
            Assert.That(catalog[9].IsLocked, Is.False);
        }

        [Test]
        public void TheGameReopensOnTheSelectedLevelOrTheFurthestOpenOne()
        {
            Assert.That(Catalog(Ten, Progress("mushroom", "strawberry", "mushroom", "sunset")).ResumeIndex, Is.EqualTo(1), "a level chosen again");
            Assert.That(Catalog(Ten, Progress("watermelon", "strawberry")).ResumeIndex, Is.EqualTo(1), "a locked selection: the next to play");
            Assert.That(Catalog(Ten, Progress("gone-level", "strawberry")).ResumeIndex, Is.EqualTo(1), "an unknown selection too");
            Assert.That(Catalog(new string[0], new PlayerProgress()).ResumeIndex, Is.EqualTo(-1));
            Assert.Throws<ArgumentException>(() => Catalog(new[] { "a", "a" }, null), "ids are unique");
        }

        // ---- A later version with other levels ----

        [Test]
        public void AddingLevelsKeepsAnOldSave()
        {
            // Saved by a version with ten levels: five done, on level six.
            PlayerProgress old = Progress("cactus", Ten.Take(5).ToArray());
            string saved = ProgressCodec.Write(old);

            // The next version adds two levels at the end.
            string[] twelve = Ten.Concat(new[] { "lighthouse", "robot" }).ToArray();
            LevelCatalog appended = Catalog(twelve, ProgressCodec.Read(saved).Progress);
            Assert.That(appended.CompletedCount, Is.EqualTo(5));
            Assert.That(appended.ResumeIndex, Is.EqualTo(5), "still on level six");
            Assert.That(appended.IsUnlocked(10), Is.False);

            // A player who had finished all ten finds the new ones open and continues there.
            LevelCatalog finished = Catalog(twelve, Progress("strawberry", Ten));
            Assert.That(finished.IsUnlocked(10), Is.True);
            Assert.That(finished.IsUnlocked(11), Is.False);
            Assert.That(Catalog(twelve, Progress(null, Ten)).ResumeIndex, Is.EqualTo(10));

            // A level put in between (a design change before publishing): progress stays with the levels, by id.
            string[] inserted = Ten.Take(3).Concat(new[] { "bonus" }).Concat(Ten.Skip(3)).ToArray();
            LevelCatalog withBonus = Catalog(inserted, ProgressCodec.Read(saved).Progress);
            Assert.That(withBonus.CompletedCount, Is.EqualTo(5));
            Assert.That(withBonus[withBonus.IndexOf("cat")].IsCompleted, Is.True);
            Assert.That(withBonus.IsUnlocked(withBonus.IndexOf("bonus")), Is.True, "after a completed level");
            Assert.That(withBonus.ResumeIndex, Is.EqualTo(withBonus.IndexOf("cactus")), "the selected level, still open");

            // A level taken out: its completion is kept (it may come back) and the rest is unharmed.
            string[] without = Ten.Where(id => id != "mushroom").ToArray();
            PlayerProgress read = ProgressCodec.Read(saved).Progress;
            LevelCatalog removed = Catalog(without, read);
            Assert.That(removed.CompletedCount, Is.EqualTo(4));
            Assert.That(removed.IsUnlocked(removed.IndexOf("cactus")), Is.True);
            Assert.That(read.IsCompleted("mushroom"), Is.True);
            Assert.That(ProgressCodec.Read(ProgressCodec.Write(read)).Progress.IsCompleted("mushroom"), Is.True, "and saved again");
        }
    }
}
