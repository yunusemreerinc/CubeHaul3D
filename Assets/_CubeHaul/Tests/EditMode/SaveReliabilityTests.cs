using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Settings;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 29 (docs/SAVE_RELIABILITY.md): the progress and the settings are written so that a stop at any step of a write
    /// (an exception thrown before the step, or a write that leaves half its text) leaves at least the last good save
    /// readable when there was one. A bad or newer save never becomes the backup. Disk full and access denied are
    /// reported, not thrown, and change nothing. Schema version 1 saves read as before. Writes to one file are serial.
    /// </summary>
    public class SaveReliabilityTests
    {
        const string P = "saves/progress.json";
        const int NewValue = 5, LaterValue = 6;

        // ---- A kind of save: the progress or the settings, each value numbered ----

        sealed class Kind
        {
            public Func<int, string> Text;
            public Func<string, bool> IsUsable;
            public Func<IProgressStorage, int, bool> Save;
            /// <summary>The outcome and the loaded value's text (fresh: the text of a new player's or the defaults).</summary>
            public Func<IProgressStorage, (ProgressLoadOutcome outcome, string text)> Load;
            public string Fresh;
        }

        static PlayerProgress ProgressValue(int i)
        {
            var p = new PlayerProgress { SelectedLevelId = "lvl" + i };
            for (int k = 0; k < i; k++) p.MarkCompleted("lvl" + k);
            return p;
        }

        static PlayerSettings SettingsValue(int i) => new PlayerSettings
        {
            Sound = (i & 1) == 0,
            Music = (i & 2) == 0,
            Vibration = (i & 4) == 0,
            ColorSymbols = (i & 8) != 0,
            ReducedMotion = (i & 16) != 0,
            Effects = (EffectsLevel)(i % 3),
        };

        static readonly Kind ProgressKind = new Kind
        {
            Text = i => ProgressCodec.Write(ProgressValue(i)),
            IsUsable = ProgressStore.IsUsable,
            Save = (storage, i) => new ProgressStore(storage).Save(ProgressValue(i)),
            Load = storage =>
            {
                var store = new ProgressStore(storage);
                PlayerProgress p = store.Load();
                return (store.LastOutcome, ProgressCodec.Write(p));
            },
            Fresh = ProgressCodec.Write(new PlayerProgress()),
        };

        static readonly Kind SettingsKind = new Kind
        {
            Text = i => SettingsCodec.Write(SettingsValue(i)),
            IsUsable = SettingsStore.IsUsable,
            Save = (storage, i) => new SettingsStore(storage).Save(SettingsValue(i)),
            Load = storage =>
            {
                var store = new SettingsStore(storage);
                PlayerSettings s = store.Load();
                return (store.LastOutcome, SettingsCodec.Write(s));
            },
            Fresh = SettingsCodec.Write(new PlayerSettings()),
        };

        static Kind KindOf(string name) => name == "progress" ? ProgressKind : SettingsKind;
        static string Cut(string text) => text.Substring(0, text.Length / 2);
        static string Newer(string text) => System.Text.RegularExpressions.Regex.Replace(text, "\"schemaVersion\": [0-9]+", "\"schemaVersion\": 999");

        // ---- The states a write can start from: the files there are (by suffix) and the last good value ----

        sealed class Start
        {
            public string Name;
            public Func<Kind, Dictionary<string, string>> Files;
            public int? LastGood;
        }

        static readonly Start[] Starts =
        {
            new Start { Name = "a new player", Files = k => new Dictionary<string, string>(), LastGood = null },
            new Start { Name = "one save", Files = k => new Dictionary<string, string> { [""] = k.Text(1) }, LastGood = 1 },
            new Start { Name = "a save and its backup", Files = k => new Dictionary<string, string> { [""] = k.Text(2), [".bak"] = k.Text(1) }, LastGood = 2 },
            new Start { Name = "a damaged save, a good backup", Files = k => new Dictionary<string, string> { [""] = Cut(k.Text(2)), [".bak"] = k.Text(1) }, LastGood = 1 },
            new Start { Name = "a newer game's save, a good backup", Files = k => new Dictionary<string, string> { [""] = Newer(k.Text(2)), [".bak"] = k.Text(1) }, LastGood = 1 },
            new Start { Name = "a save and a cut write", Files = k => new Dictionary<string, string> { [""] = k.Text(2), [".bak"] = k.Text(1), [".tmp"] = Cut(k.Text(3)) }, LastGood = 2 },
            new Start { Name = "a write stopped between its renames", Files = k => new Dictionary<string, string> { [".bak"] = k.Text(1), [".tmp"] = k.Text(2) }, LastGood = 2 },
            new Start { Name = "nothing good but a complete write", Files = k => new Dictionary<string, string> { [""] = "garbage", [".bak"] = "{ garbage", [".tmp"] = k.Text(2) }, LastGood = 2 },
            new Start { Name = "a damaged save, no backup", Files = k => new Dictionary<string, string> { [""] = "\0\0\0" }, LastGood = null },
        };

        static MemorySaveFileSystem Memory(Dictionary<string, string> files)
        {
            var mem = new MemorySaveFileSystem();
            foreach (KeyValuePair<string, string> f in files) mem[P + f.Key] = f.Value;
            return mem;
        }

        static MemorySaveFileSystem Copy(MemorySaveFileSystem from)
        {
            var mem = new MemorySaveFileSystem();
            foreach (string path in from.Paths) mem[path] = from[path];
            return mem;
        }

        /// <summary>The texts a load may give after a stopped write: the last good value or the new one (or a fresh start when there was none).</summary>
        static List<string> Allowed(Kind kind, string lastGood, int newValue)
        {
            var allowed = new List<string> { kind.Text(newValue) };
            allowed.Add(lastGood ?? kind.Fresh);
            return allowed;
        }

        // ---- Every stop point of a write ----

        [TestCase("progress")]
        [TestCase("settings")]
        public void AWriteStoppedAtAnyStepLeavesTheLastGoodSaveOrTheNewOne(string kindName)
        {
            Kind kind = KindOf(kindName);
            int checkedStops = 0;
            foreach (Start start in Starts)
            {
                string lastGood = start.LastGood.HasValue ? kind.Text(start.LastGood.Value) : null;
                Dictionary<string, string> files = start.Files(kind);
                string badMain = files.TryGetValue("", out string m) && !kind.IsUsable(m) ? m : null;

                // Without a fault: the new save is there, the last good one is the backup, nothing is left behind.
                var clean = new FaultySaveFileSystem(Memory(files));
                Assert.That(kind.Save(new FileProgressStorage(P, clean), NewValue), Is.True, start.Name);
                MemorySaveFileSystem done = clean.Inner;
                Assert.That(kind.Load(new FileProgressStorage(P, done)), Is.EqualTo((ProgressLoadOutcome.Loaded, kind.Text(NewValue))), start.Name);
                Assert.That(done[P + ".tmp"], Is.Null, start.Name + ": nothing half-written left");
                if (lastGood != null) Assert.That(done[P + ".bak"], Is.EqualTo(lastGood), start.Name + ": the last good save is the backup");
                if (badMain != null) Assert.That(done[P + ".bak"], Is.Not.EqualTo(badMain), start.Name + ": a bad save never becomes the backup");
                if (badMain != null) Assert.That(done[P + ".unreadable"], Is.EqualTo(badMain), start.Name + ": the bad save is kept aside");

                int steps = clean.Steps;
                Assert.That(steps, Is.GreaterThan(0), start.Name);
                for (int stop = 1; stop <= steps; stop++)
                {
                    foreach (bool torn in new[] { false, true })
                    {
                        if (torn && !clean.Ops[stop - 1].StartsWith("write", StringComparison.Ordinal)) continue;
                        string where = $"{start.Name}, stopped at step {stop} ({clean.Ops[stop - 1]}{(torn ? ", half written" : "")})";
                        var faulty = new FaultySaveFileSystem(Memory(files)) { FailAt = stop, Torn = torn };
                        Assert.That(kind.Save(new FileProgressStorage(P, faulty), NewValue), Is.False, where + ": the failure is reported");

                        // The game is opened again.
                        MemorySaveFileSystem after = faulty.Inner;
                        (ProgressLoadOutcome outcome, string text) = kind.Load(new FileProgressStorage(P, Copy(after)));
                        Assert.That(Allowed(kind, lastGood, NewValue), Has.Member(text), where);
                        if (lastGood != null)
                            Assert.That(outcome, Is.Not.EqualTo(ProgressLoadOutcome.Reset).And.Not.EqualTo(ProgressLoadOutcome.New), where + ": a good save was there");
                        if (badMain != null) Assert.That(after[P + ".bak"], Is.Not.EqualTo(badMain), where + ": a bad save never becomes the backup");

                        // And the next write stops at any step too: what was loaded, or the newer value.
                        string loaded = text == kind.Fresh ? null : text;
                        var probe = new FaultySaveFileSystem(Copy(after));
                        Assert.That(kind.Save(new FileProgressStorage(P, probe), LaterValue), Is.True, where + ": the next write works");
                        Assert.That(kind.Load(new FileProgressStorage(P, probe.Inner)), Is.EqualTo((ProgressLoadOutcome.Loaded, kind.Text(LaterValue))), where);
                        for (int second = 1; second <= probe.Steps; second++)
                        {
                            var again = new FaultySaveFileSystem(Copy(after)) { FailAt = second };
                            kind.Save(new FileProgressStorage(P, again), LaterValue);
                            (ProgressLoadOutcome o2, string t2) = kind.Load(new FileProgressStorage(P, again.Inner));
                            Assert.That(Allowed(kind, loaded, LaterValue), Has.Member(t2), $"{where}, then at step {second} of the next write");
                            if (loaded != null) Assert.That(o2, Is.Not.EqualTo(ProgressLoadOutcome.Reset).And.Not.EqualTo(ProgressLoadOutcome.New), where);
                        }
                        checkedStops++;
                    }
                }
            }
            Assert.That(checkedStops, Is.GreaterThan(50), "every stop point of every start was checked");
        }

        [Test]
        public void OnRealFilesAStoppedWriteLeavesTheLastGoodSave()
        {
            Kind kind = ProgressKind;
            string dir = TempDir();
            try
            {
                foreach (Start start in Starts)
                {
                    string lastGood = start.LastGood.HasValue ? kind.Text(start.LastGood.Value) : null;
                    int steps = int.MaxValue;
                    for (int stop = 0; stop <= Math.Min(steps, 40); stop++)
                    {
                        string path = Path.Combine(dir, $"s{Array.IndexOf(Starts, start)}-{stop}", "progress.json");
                        Directory.CreateDirectory(Path.GetDirectoryName(path));
                        foreach (KeyValuePair<string, string> f in start.Files(kind)) File.WriteAllText(path + f.Key, f.Value);
                        var faulty = new FaultySaveFileSystem(DiskSaveFileSystem.Instance) { FailAt = stop, Torn = true };
                        bool saved = kind.Save(new FileProgressStorage(path, faulty), NewValue);
                        if (stop == 0)
                        {
                            Assert.That(saved, Is.True, start.Name);
                            steps = faulty.Steps;
                        }
                        (ProgressLoadOutcome outcome, string text) = kind.Load(new FileProgressStorage(path));
                        string where = $"{start.Name} on disk, stopped at step {stop}";
                        if (stop == 0) Assert.That(text, Is.EqualTo(kind.Text(NewValue)), where);
                        else Assert.That(Allowed(kind, lastGood, NewValue), Has.Member(text), where);
                        if (lastGood != null) Assert.That(outcome, Is.Not.EqualTo(ProgressLoadOutcome.Reset), where);
                    }
                }
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        // ---- The device says no ----

        [TestCase("progress")]
        [TestCase("settings")]
        public void ADiskFullOrAccessDeniedWriteIsReportedAndChangesNothing(string kindName)
        {
            Kind kind = KindOf(kindName);
            foreach (Func<Exception> fault in new Func<Exception>[] { () => new IOException("No space left on device"), () => new UnauthorizedAccessException("Access denied") })
            {
                // A full disk takes no text (a write leaves part of it, then fails); a read-only folder takes no change at all.
                var files = new Dictionary<string, string> { [""] = kind.Text(2), [".bak"] = kind.Text(1) };
                // The device refuses every change (a full disk, a read-only folder).
                bool denied = fault() is UnauthorizedAccessException;
                var faulty = new FaultySaveFileSystem(Memory(files)) { FailWrites = !denied, FailAll = denied, Torn = true, Fault = fault };
                IProgressStorage storage = new FileProgressStorage(P, faulty);
                string problem = null;
                bool saved = kindName == "progress" ? Saved(new ProgressStore(storage), out problem) : SavedSettings(new SettingsStore(storage), out problem);
                Assert.That(saved, Is.False);
                StringAssert.Contains(fault().Message, problem);
                MemorySaveFileSystem after = faulty.Inner;
                Assert.That(after[P], Is.EqualTo(kind.Text(2)), "the save is untouched");
                Assert.That(after[P + ".bak"], Is.EqualTo(kind.Text(1)), "the backup is untouched");
                Assert.That(after[P + ".tmp"], Is.Null, "a half-written file is cleared away");
                Assert.That(kind.Load(new FileProgressStorage(P, after)), Is.EqualTo((ProgressLoadOutcome.Loaded, kind.Text(2))));

                // The device is fine again: the next save works.
                Assert.That(kind.Save(new FileProgressStorage(P, after), NewValue), Is.True);
                Assert.That(kind.Load(new FileProgressStorage(P, after)).text, Is.EqualTo(kind.Text(NewValue)));
            }

            static bool Saved(ProgressStore s, out string problem)
            {
                bool ok = s.Save(ProgressValue(NewValue));
                problem = s.LastProblem;
                return ok;
            }

            static bool SavedSettings(SettingsStore s, out string problem)
            {
                bool ok = s.Save(SettingsValue(NewValue));
                problem = s.LastProblem;
                return ok;
            }
        }

        [Test]
        public void AFileThatDoesNotReadBackAsWrittenIsNotUsed()
        {
            var files = new Dictionary<string, string> { [""] = ProgressKind.Text(2), [".bak"] = ProgressKind.Text(1) };
            // The device keeps something other than what was written (a bad sector, a full disk that truncates).
            var faulty = new FaultySaveFileSystem(Memory(files)) { Garble = true };
            var store = new ProgressStore(new FileProgressStorage(P, faulty));
            Assert.That(store.Save(ProgressValue(NewValue)), Is.False);
            StringAssert.Contains("read back", store.LastProblem);
            Assert.That(faulty.Inner[P], Is.EqualTo(ProgressKind.Text(2)));
            Assert.That(faulty.Inner[P + ".bak"], Is.EqualTo(ProgressKind.Text(1)));
            Assert.That(faulty.Inner[P + ".tmp"], Is.Null);
        }

        [Test]
        public void OnlyAUsableTextIsWritten()
        {
            var storage = new MemoryProgressStorage { Main = ProgressKind.Text(1) };
            Assert.Throws<InvalidDataException>(() => storage.Write("{ not a save", ProgressStore.IsUsable));
            Assert.That(storage.Main, Is.EqualTo(ProgressKind.Text(1)));
            Assert.That(storage.Files.Paths, Is.EqualTo(new[] { "progress.json" }), "nothing else was written");
            Assert.That(SaveLoader.TrySave(storage, "{ not a save", ProgressStore.IsUsable, out string problem), Is.False);
            StringAssert.Contains("would not read back", problem);
        }

        // ---- The backup ----

        [Test]
        public void ADamagedSaveNeverOverwritesTheGoodBackup()
        {
            // Task 19 copied the save over the backup before writing: a damaged save then took the good backup with it.
            var storage = new MemoryProgressStorage { Main = Cut(ProgressKind.Text(2)), Backup = ProgressKind.Text(1) };
            var store = new ProgressStore(storage);
            PlayerProgress p = store.Load();
            Assert.That(store.LastOutcome, Is.EqualTo(ProgressLoadOutcome.FromBackup));
            p.MarkCompleted("lvl1");
            Assert.That(store.Save(p), Is.True);
            Assert.That(storage.Backup, Is.EqualTo(ProgressKind.Text(1)), "the good backup stays");
            Assert.That(storage.Aside, Has.Member(Cut(ProgressKind.Text(2))), "the damaged save is kept aside");

            // A newer game's save (an app update rolled back) is not made the backup either.
            var newer = new MemoryProgressStorage { Main = Newer(ProgressKind.Text(3)), Backup = ProgressKind.Text(1) };
            var s2 = new ProgressStore(newer);
            s2.Load();
            Assert.That(s2.Save(ProgressValue(4)), Is.True);
            Assert.That(newer.Backup, Is.EqualTo(ProgressKind.Text(1)));
            Assert.That(newer.Aside.Last(), Is.EqualTo(Newer(ProgressKind.Text(3))), "kept aside as it was");
        }

        [Test]
        public void SavingTheSameAgainKeepsTheBackup()
        {
            var storage = new MemoryProgressStorage();
            var store = new ProgressStore(storage);
            store.Save(ProgressValue(1));
            store.Save(ProgressValue(2));
            store.Save(ProgressValue(2));
            store.Save(ProgressValue(2));
            Assert.That(storage.Main, Is.EqualTo(ProgressKind.Text(2)));
            Assert.That(storage.Backup, Is.EqualTo(ProgressKind.Text(1)), "the save before is still there to fall back to");
        }

        [Test]
        public void ACompleteWriteStoppedBeforeItsLastRenameIsUsedAndPutInPlace()
        {
            var storage = new MemoryProgressStorage { Backup = ProgressKind.Text(1), Temp = ProgressKind.Text(2) };
            var store = new ProgressStore(storage);
            PlayerProgress p = store.Load();
            Assert.That(store.LastOutcome, Is.EqualTo(ProgressLoadOutcome.FromUnfinishedWrite));
            Assert.That(ProgressCodec.Write(p), Is.EqualTo(ProgressKind.Text(2)));
            Assert.That(storage.Temp, Is.EqualTo(ProgressKind.Text(2)), "loading changes no file");

            Assert.That(store.Save(ProgressValue(3)), Is.True);
            Assert.That((storage.Main, storage.Backup, storage.Temp), Is.EqualTo((ProgressKind.Text(3), ProgressKind.Text(2), (string)null)),
                "the unfinished write became the save, then the backup");

            // A cut-short .tmp with no save is still a new player, and is cleared by the first save.
            var cut = new MemoryProgressStorage { Temp = Cut(ProgressKind.Text(1)) };
            var s2 = new ProgressStore(cut);
            s2.Load();
            Assert.That(s2.LastOutcome, Is.EqualTo(ProgressLoadOutcome.New));
            Assert.That(s2.Save(ProgressValue(1)), Is.True);
            Assert.That(cut.Temp, Is.Null);
        }

        // ---- Schema version 1 ----

        /// <summary>A progress save as the first game (schema version 1) wrote it.</summary>
        const string ProgressV1 = "{\n  \"format\": \"cubehaul.progress\",\n  \"schemaVersion\": 1,\n  \"selectedLevelId\": \"mushroom\",\n" +
                                  "  \"completedLevelIds\": [\"strawberry\", \"fish\"],\n  \"checksum\": \"ed319de3\"\n}\n";

        /// <summary>A settings file as the first game (schema version 1) wrote it.</summary>
        const string SettingsV1 = "{\n  \"format\": \"cubehaul.settings\",\n  \"schemaVersion\": 1,\n  \"sound\": false,\n  \"music\": true,\n" +
                                  "  \"vibration\": true,\n  \"colorSymbols\": true,\n  \"reducedMotion\": false,\n  \"effects\": \"low\",\n" +
                                  "  \"checksum\": \"6bbddd29\"\n}\n";

        [Test]
        public void SchemaVersion1SavesReadAsBeforeAndAreNotRewrittenByLoading()
        {
            var storage = new MemoryProgressStorage { Main = ProgressV1 };
            var store = new ProgressStore(storage);
            PlayerProgress p = store.Load();
            Assert.That(store.LastOutcome, Is.EqualTo(ProgressLoadOutcome.Loaded));
            Assert.That((p.SelectedLevelId, p.IsCompleted("strawberry"), p.IsCompleted("fish"), p.CompletedCount), Is.EqualTo(("mushroom", true, true, 2)));
            Assert.That(p.TutorialVersion, Is.Zero, "schema 1 had no tutorial");
            Assert.That(storage.Main, Is.EqualTo(ProgressV1), "loading does not touch the file");
            // The next save writes it as the current schema (5 since Task 38), with the same content.
            string v2 = ProgressCodec.Write(p);
            StringAssert.Contains("\"schemaVersion\": " + PlayerProgress.CurrentSchemaVersion, v2);
            StringAssert.Contains("\"tutorialVersion\": 0", v2);
            Assert.That(ProgressCodec.Read(v2).Progress.ContentEquals(p), Is.True);

            var settingsFile = new MemoryProgressStorage { Main = SettingsV1 };
            var settings = new SettingsStore(settingsFile);
            PlayerSettings s = settings.Load();
            Assert.That(settings.LastOutcome, Is.EqualTo(ProgressLoadOutcome.Loaded));
            Assert.That((s.Sound, s.Music, s.Vibration, s.ColorSymbols, s.ReducedMotion, s.Effects),
                Is.EqualTo((false, true, true, true, false, EffectsLevel.Low)));
            Assert.That(settingsFile.Main, Is.EqualTo(SettingsV1));
            Assert.That(SettingsCodec.Write(s), Is.EqualTo(SettingsV1));
        }

        // ---- The tutorial (Task 31) ----

        [Test]
        public void ATutorialWhoseSaveFailedOrWasCutShowsAgainConsistently()
        {
            // A new player's save, then the tutorial finished: a full disk keeps the save before it (not finished, so the
            // tutorial starts again next time); a write stopped at any change reads as finished or not, never broken.
            var start = new MemorySaveFileSystem();
            Assert.That(new ProgressStore(new FileProgressStorage(P, start)).Save(new PlayerProgress()), Is.True);
            for (int stop = 0; stop <= 12; stop++)
            {
                var faulty = new FaultySaveFileSystem(Copy(start)) { FailAt = stop, FailWrites = stop == 0, Torn = true };
                var done = new PlayerProgress();
                done.MarkTutorialDone(1);
                bool saved = new ProgressStore(new FileProgressStorage(P, faulty)).Save(done);
                var store = new ProgressStore(new FileProgressStorage(P, faulty.Inner));
                PlayerProgress after = store.Load();
                Assert.That(store.LastOutcome, Is.Not.EqualTo(ProgressLoadOutcome.Reset), $"stop {stop}");
                Assert.That(after.TutorialVersion, Is.InRange(0, 1), $"stop {stop}");
                if (!saved && stop == 0) Assert.That(after.TutorialVersion, Is.Zero, "a full disk keeps the save before");
                if (saved) Assert.That(after.TutorialVersion, Is.EqualTo(1));
                Assert.That(CubeHaul.Gameplay.Tutorial.TutorialPolicy.ShouldStartOnLaunch(after), Is.EqualTo(after.TutorialVersion == 0), $"stop {stop}");
            }
        }

        // ---- One writer at a time ----

        [Test]
        public void WritesToOneFileFromManyThreadsAreMadeOneAtATime()
        {
            string dir = TempDir();
            try
            {
                string path = Path.Combine(dir, "progress.json");
                const int threads = 4, each = 15;
                var failures = new List<string>();
                var workers = new List<Thread>();
                for (int t = 0; t < threads; t++)
                {
                    int id = t;
                    var worker = new Thread(() =>
                    {
                        // Each its own store on the same file, as two parts of the game would.
                        var store = new ProgressStore(new FileProgressStorage(path));
                        for (int i = 0; i < each; i++)
                        {
                            if (!store.Save(ProgressValue(1 + id * each + i)))
                                lock (failures) failures.Add(store.LastProblem);
                        }
                    });
                    workers.Add(worker);
                    worker.Start();
                }
                foreach (Thread w in workers) w.Join();
                Assert.That(failures, Is.Empty);
                var reopened = new ProgressStore(new FileProgressStorage(path));
                reopened.Load();
                Assert.That(reopened.LastOutcome, Is.EqualTo(ProgressLoadOutcome.Loaded), reopened.LastProblem);
                Assert.That(ProgressStore.IsUsable(File.ReadAllText(path + ".bak")), Is.True);
                Assert.That(File.Exists(path + ".tmp"), Is.False);
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        static string TempDir() => Path.Combine(Path.GetTempPath(), "cubehaul-saves-" + Guid.NewGuid().ToString("N"));

        /// <summary>
        /// A file system that fails on purpose. <see cref="FailAt"/>: the game stops at that change (it throws before the
        /// change happens, or a write leaves half its text), and nothing after it happens either. <see cref="FailWrites"/>:
        /// every write fails (a full disk). <see cref="FailAll"/>: every change fails (a read-only folder). Reads work.
        /// </summary>
        sealed class FaultySaveFileSystem : ISaveFileSystem
        {
            readonly ISaveFileSystem inner;
            bool stopped;

            public FaultySaveFileSystem(ISaveFileSystem inner) => this.inner = inner;

            /// <summary>The 1-based change where the game stops; 0: it does not.</summary>
            public int FailAt { get; set; }
            public bool FailWrites { get; set; }
            public bool FailAll { get; set; }
            /// <summary>A failing write leaves the first half of its text.</summary>
            public bool Torn { get; set; }
            /// <summary>Every write keeps its text with the last character changed.</summary>
            public bool Garble { get; set; }
            public Func<Exception> Fault { get; set; } = () => new IOException("injected stop");
            /// <summary>The changes asked for (failed or not), and what they were.</summary>
            public int Steps { get; private set; }
            public List<string> Ops { get; } = new List<string>();
            public MemorySaveFileSystem Inner => (MemorySaveFileSystem)inner;

            bool Fails(string op, string path)
            {
                Steps++;
                Ops.Add(op + " " + Path.GetFileName(path));
                if (Steps == FailAt) stopped = true;
                return stopped || FailAll || FailWrites && op == "write";
            }

            public bool Exists(string path) => inner.Exists(path);
            public string ReadAllText(string path) => inner.ReadAllText(path);

            public void WriteDurable(string path, string text)
            {
                if (Fails("write", path))
                {
                    if (Torn && !FailAll && (!stopped || Steps == FailAt)) inner.WriteDurable(path, text.Substring(0, text.Length / 2));
                    throw Fault();
                }
                inner.WriteDurable(path, Garble && text.Length > 0 ? text.Substring(0, text.Length - 1) + "#" : text);
            }

            public void Move(string from, string to)
            {
                if (Fails("move", from)) throw Fault();
                inner.Move(from, to);
            }

            public void Delete(string path)
            {
                if (Fails("delete", path)) throw Fault();
                inner.Delete(path);
            }

            public void CreateDirectory(string path)
            {
                if (Fails("mkdir", path)) throw Fault();
                inner.CreateDirectory(path);
            }
        }
    }
}
