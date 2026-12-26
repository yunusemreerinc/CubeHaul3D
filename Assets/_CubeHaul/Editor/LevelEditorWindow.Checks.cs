using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Publishing;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using CubeHaul.Levels.Generation;
using CubeHaul.Levels.Images;
using UnityEditor;
using UnityEngine;

namespace CubeHaul.EditorTools
{
    /// <summary>
    /// What is wrong with the level as it stands, looked at after every change, and the slow checks (Task 59): generating and
    /// verifying on a worker thread with a time limit and a cancel button, the solution replayed on the grid, the support
    /// matrix, and the level's picture.
    /// </summary>
    public sealed partial class LevelEditorWindow
    {
        sealed class Work
        {
            public string Name;
            public Task<Action> Task;
            public CancellationTokenSource Stop;
            public double Started;
            public LevelDraft Draft;
            public int Version;
            /// <summary>0..1, or -1: how far it is, set by the worker.</summary>
            public volatile float Progress = -1;
        }

        Work work;
        VerifyReport report;
        string workResult;
        int solverSeed = 1, attempts = 200, randomGames = RandomPlayer.DefaultGames;
        float timeLimit = 20;

        // What was found out at the last Layout about the draft as it is.
        LevelDraft lookedAt;
        (int version, string id, string name, string theme) lookedAtKey;
        List<DraftIssue> issues = new List<DraftIssue>();
        DraftComparison comparison;
        bool reportFresh;
        IssueLocation marked = IssueLocation.Level;
        bool scrollToMark;

        SolutionReplay replay;
        bool replayRuns;
        double replayClock;
        bool showMatrix, showPreview;
        Texture2D preview;
        string previewKey;

        /// <summary>Looks at the draft again if anything in it changed: what is wrong, how it stands against the catalog.</summary>
        void Look()
        {
            if (draft == null || draft.Width == 0) return;
            var key = (draft.Version, draft.LevelId, draft.Name, draft.ThemeId);
            if (lookedAt == draft && lookedAtKey.Equals(key)) return;
            LevelDefinition level = draft.ToDefinition();
            if (lookedAt != draft || lookedAtKey.version != draft.Version) replay = null; // of another level
            lookedAt = draft;
            lookedAtKey = key;
            issues = draft.Issues();
            comparison = Catalog?.Compare(level);
            reportFresh = report != null && report.IsFor(level);
        }

        void LookAgain() => lookedAt = null;

        // ---- Work on another thread ----

        /// <summary>Starts work off the main thread. What it returns runs on the main thread, if the level is still the same.</summary>
        void StartWork(string name, Func<CancellationToken, Action> run, bool aboutTheDraft = true)
        {
            StopWork();
            var stop = new CancellationTokenSource();
            work = new Work { Name = name, Stop = stop, Started = EditorApplication.timeSinceStartup, Draft = aboutTheDraft ? draft : null, Version = aboutTheDraft ? draft.Version : 0 };
            work.Task = Task.Run(() => run(stop.Token));
            workResult = null;
            Repaint();
        }

        void StopWork()
        {
            work?.Stop.Cancel();
            work = null;
        }

        void TakeFinishedWork()
        {
            if (work == null || !work.Task.IsCompleted) return;
            Work done = work;
            work = null;
            if (done.Task.IsCanceled || done.Task.Exception?.GetBaseException() is OperationCanceledException)
            {
                Say(done.Name + ": stopped (cancelled, or out of time).", MessageType.Warning);
                return;
            }
            if (done.Task.IsFaulted)
            {
                Say(done.Name + ": " + done.Task.Exception.GetBaseException().Message, MessageType.Error);
                return;
            }
            if (done.Draft != null && (done.Draft != draft || done.Version != draft.Version))
            {
                Say(done.Name + ": the level changed meanwhile, so the result was not used. Start it again.", MessageType.Warning);
                return;
            }
            try
            {
                done.Task.Result?.Invoke();
            }
            catch (Exception e)
            {
                Say(done.Name + ": " + e.Message, MessageType.Error);
            }
        }

        void Update()
        {
            if (work != null) Repaint();
            if (replay == null || !replayRuns) return;
            double now = EditorApplication.timeSinceStartup;
            if (now - replayClock < 0.05) return;
            replayClock = now;
            replay.MoveTo(replay.Tick + Mathf.Max(1, replay.Length / 200));
            if (replay.Tick >= replay.Length) replayRuns = false;
            Repaint();
        }

        /// <summary>The bar over the tabs while something runs.</summary>
        void DrawWork()
        {
            if (work == null) return;
            double seconds = EditorApplication.timeSinceStartup - work.Started;
            using (new EditorGUILayout.HorizontalScope())
            {
                Rect bar = GUILayoutUtility.GetRect(100, 20, GUILayout.ExpandWidth(true));
                EditorGUI.ProgressBar(bar, work.Progress >= 0 ? work.Progress : Mathf.PingPong((float)seconds * 0.5f, 1), $"{work.Name}… {seconds:0.0} s");
                if (GUILayout.Button("Cancel", GUILayout.Width(60))) work.Stop.Cancel();
            }
        }

        // ---- Generate and verify ----

        VerifyOptions Options() => new VerifyOptions { Seed = solverSeed, Attempts = attempts, RandomGames = randomGames, TimeLimit = TimeSpan.FromSeconds(timeLimit) };

        void DrawChecks()
        {
            EditorGUILayout.LabelField("Generate and verify", EditorStyles.boldLabel);
            timeLimit = EditorGUILayout.Slider(new GUIContent("Time limit (s)", "Generating or verifying stops after this long."), timeLimit, 1, 120);
            solverSeed = EditorGUILayout.IntField(new GUIContent("Solver seed", "The first of the random games tried when the greedy player fails: the same seed finds the same solution."), solverSeed);
            attempts = EditorGUILayout.IntSlider(new GUIContent("Random tries", "How many random games look for a solution when the greedy player fails."), attempts, 0, 2000);
            randomGames = EditorGUILayout.IntSlider(new GUIContent("Win rate games", "Random games played to estimate the difficulty (24 in every shipped level)."), randomGames, 1, 2000);
            string refusal = draft.ActiveMechanics.Select(LevelBaker.Refusal).FirstOrDefault(r => r != null);
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(work != null || refusal != null))
                    if (GUILayout.Button("Generate tray")) Later(() => { if (ReplaceTray()) Generate(); });
                using (new EditorGUI.DisabledScope(work != null || !draft.IsGenerated))
                    if (GUILayout.Button(new GUIContent("Verify", "solveGreedy, then random games; randomWinRate for the difficulty."))) Verify();
            }
            if (refusal != null) EditorGUILayout.HelpBox("The generator: " + refusal, MessageType.Info);
            if (workResult != null) EditorGUILayout.LabelField(workResult, EditorStyles.wordWrappedMiniLabel);
            DrawReport();
            DrawReplay();
            EditorGUILayout.Space();
        }

        void Generate()
        {
            LevelDefinition level = draft.ForGenerator();
            TimeSpan limit = TimeSpan.FromSeconds(timeLimit);
            StartWork("Generating the tray", stop =>
            {
                using (CancellationTokenSource timed = CancellationTokenSource.CreateLinkedTokenSource(stop))
                {
                    timed.CancelAfter(limit);
                    BakeResult baked = LevelBaker.Bake(level, timed.Token);
                    return () =>
                    {
                        draft.Take(baked);
                        string result = $"Generated {draft.Tray.Columns.Length} columns, {draft.Tray.BlockCount} crates" + (baked.Verified ? "." : ", but no tray tried was won: change the settings or the seed.");
                        Verify(); // the same check as for a tray by hand: its solution and its report
                        workResult = result;
                    };
                }
            });
        }

        void Verify()
        {
            LevelDefinition level = draft.ToDefinition();
            VerifyOptions options = Options();
            StartWork("Verifying", stop =>
            {
                VerifyReport r = LevelVerifier.Verify(level, options, stop);
                return () =>
                {
                    report = r;
                    if (draft.Difficulty == null) draft.TakeDifficulty(r); // a tray by hand, or rules changed since
                    LookAgain();
                };
            });
        }

        void DrawReport()
        {
            if (report == null)
            {
                EditorGUILayout.HelpBox("Not verified yet.", MessageType.None);
                return;
            }
            if (!reportFresh)
            {
                EditorGUILayout.HelpBox("The level changed since it was verified: verify it again.", MessageType.Warning);
                return;
            }
            string title = report.State == VerifyState.Solved ? "SOLVED" : report.State == VerifyState.NotVerified ? "NOT VERIFIED" : report.State == VerifyState.Unsupported ? "UNSUPPORTED"
                : report.State == VerifyState.Invalid ? "HAS ERRORS" : report.State == VerifyState.TimedOut ? "OUT OF TIME" : "CANCELLED";
            string text = title + ": " + report.Message + ".";
            if (report.WinRate.HasValue) text += $"\n{report.WinRate.Value:P0} of {report.RandomGames} random games won: about {DifficultyLabels.ToJson(DifficultyLabels.FromWinRate(report.WinRate.Value))}.";
            EditorGUILayout.HelpBox(text, report.ByGreedy ? MessageType.Info : report.State == VerifyState.Invalid ? MessageType.Error : MessageType.Warning);
        }

        void DrawReplay()
        {
            if (report == null || !reportFresh || !report.IsSolved) return;
            if (replay == null)
            {
                if (GUILayout.Button("Replay the solution on the grid"))
                {
                    replay = new SolutionReplay(draft.ToDefinition(), report.Solution);
                    replayRuns = true;
                }
                return;
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(replayRuns ? "Pause" : "Play", GUILayout.Width(56)))
                {
                    replayRuns = !replayRuns;
                    if (replayRuns && replay.Tick >= replay.Length) replay.MoveTo(0);
                }
                if (GUILayout.Button("◄", GUILayout.Width(26))) StepReplay(-1);
                if (GUILayout.Button("►", GUILayout.Width(26))) StepReplay(1);
                int tick = EditorGUILayout.IntSlider(replay.Tick, 0, replay.Length);
                if (tick != replay.Tick)
                {
                    replayRuns = false;
                    replay.MoveTo(tick);
                }
                if (GUILayout.Button("Close", GUILayout.Width(50))) replay = null;
            }
            if (replay == null) return;
            GameState s = replay.Game.State;
            var slots = new List<string>();
            for (int k = 0; k < s.SlotCount; k++) slots.Add(s.SlotAt(k) == null ? "–" : draft.Palette[s.SlotAt(k).Color] + " " + s.SlotAt(k).Count);
            string next = replay.TapsDone < replay.TapCount ? $"next: column {report.Solution[replay.TapsDone].Column + 1} at step {report.Solution[replay.TapsDone].Tick}" : "no tap left";
            EditorGUILayout.LabelField($"Taps {replay.TapsDone} of {replay.TapCount} ({next}). {replay.Game.Board.Remaining} cubes left. Slots: {string.Join(", ", slots)}", EditorStyles.wordWrappedMiniLabel);
        }

        void StepReplay(int by)
        {
            replayRuns = false;
            replay.MoveTo(replay.Tick + by);
        }

        // ---- What is wrong ----

        void DrawIssues()
        {
            EditorGUILayout.LabelField("Problems", EditorStyles.boldLabel);
            if (issues.Count == 0) EditorGUILayout.HelpBox(reportFresh && report.IsSolved ? "Ready: a playable level." : "No errors. Whether it can be won: Verify.", MessageType.Info);
            const int Shown = 30;
            foreach (DraftIssue i in issues.Take(Shown))
                if (GUILayout.Button(new GUIContent($"{(i.IsError ? "✖" : "⚠")} {i.Location}: {i.Message}", i.Code + " " + i.Path + "\nClick to show where."), IssueStyle)) Show(i.Location);
            if (issues.Count > Shown) EditorGUILayout.LabelField($"… and {issues.Count - Shown} more.", EditorStyles.miniLabel);
            EditorGUILayout.Space();
        }

        static GUIStyle issueStyle;
        static GUIStyle IssueStyle => issueStyle ?? (issueStyle = new GUIStyle(EditorStyles.helpBox) { alignment = TextAnchor.MiddleLeft, wordWrap = true });

        /// <summary>Marks the place and scrolls to it.</summary>
        void Show(IssueLocation at)
        {
            marked = at;
            scrollToMark = true;
            replay = null;
            if (at.Place == IssuePlace.Crate)
            {
                showTray = true;
                (crateColumn, crateRow) = (at.Column, at.Row);
            }
            if (at.Place == IssuePlace.Cell && draft.UnderAt(at.X, at.Y) >= 0) shownLayer = 1;
            GUIUtility.keyboardControl = 0;
            Repaint();
        }

        /// <summary>After a section's title: scrolls here when the marked place is in it, and names a marked setting.</summary>
        void MarkSection(IssuePlace place)
        {
            if (marked.Place != place) return;
            if (scrollToMark && Event.current.type == EventType.Repaint)
            {
                scroll.y = Mathf.Max(0, GUILayoutUtility.GetLastRect().y - 10);
                scrollToMark = false;
                Repaint();
            }
            if (place == IssuePlace.Setting) EditorGUILayout.LabelField("► " + marked.Setting, EditorStyles.miniBoldLabel);
        }

        // ---- What the tools can do ----

        void DrawMatrix()
        {
            showMatrix = EditorGUILayout.Foldout(showMatrix, "What the generator and the solver support", true);
            if (!showMatrix) return;
            foreach (MechanicSupport s in SupportMatrix.All)
            {
                EditorGUILayout.LabelField(s.Mechanic ?? "classic", EditorStyles.miniBoldLabel);
                EditorGUILayout.LabelField($"Generator: {s.Generator} ({s.GeneratorNote}). Solver: {s.Solver} ({s.SolverNote}). " +
                    $"Together with: {(s.CombinesWith.Count == 0 ? "nothing else" : string.Join(", ", s.CombinesWith))}. Boss stage: {(s.BossStage ? "yes" : "no")}.", EditorStyles.wordWrappedMiniLabel);
            }
        }

        // ---- Its picture ----

        void DrawPreview()
        {
            showPreview = EditorGUILayout.Foldout(showPreview, "Preview (board, marks and tray)", true);
            if (showPreview) DrawPicture(draft);
        }

        /// <summary>The level as LevelPreview draws it, kept until the level changes.</summary>
        void DrawPicture(LevelDraft level)
        {
            string key = $"{System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(level)}/{level.Version}/{level.LevelId}/{level.Name}/{level.ThemeId}";
            if (Event.current.type == EventType.Layout && key != previewKey)
            {
                previewKey = key;
                if (preview != null) DestroyImmediate(preview);
                preview = null;
                try
                {
                    preview = ToTexture(LevelPreview.Render(level.ToDefinition()));
                }
                catch (Exception e)
                {
                    Say("No preview: " + e.Message, MessageType.Warning);
                }
            }
            if (preview == null) return;
            float width = Mathf.Min(preview.width, position.width - 30);
            Rect r = GUILayoutUtility.GetRect(width, width * preview.height / preview.width, GUILayout.ExpandWidth(false));
            GUI.DrawTexture(r, preview, ScaleMode.ScaleToFit);
        }

        static Texture2D ToTexture(RgbaImage image)
        {
            var texture = new Texture2D(image.Width, image.Height, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave };
            var pixels = new Color32[image.Width * image.Height];
            for (int y = 0; y < image.Height; y++)
                for (int x = 0; x < image.Width; x++)
                {
                    int i = (y * image.Width + x) * 4;
                    // Texture2D rows run bottom to top.
                    pixels[(image.Height - 1 - y) * image.Width + x] = new Color32(image.Rgba[i], image.Rgba[i + 1], image.Rgba[i + 2], image.Rgba[i + 3]);
                }
            texture.SetPixels32(pixels);
            texture.Apply();
            return texture;
        }
    }
}
