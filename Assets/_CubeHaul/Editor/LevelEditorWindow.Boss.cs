using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Levels;
using CubeHaul.Levels.Boss;
using CubeHaul.Levels.Editing;
using CubeHaul.Presentation.Session;
using UnityEditor;
using UnityEngine;

namespace CubeHaul.EditorTools
{
    /// <summary>
    /// The Boss tab (Task 59, docs/BOSS.md): two or three stages with their goals, each edited in the Level tab, checked
    /// together, saved as one *.boss.json and tried in Play Mode. Bosses are not published from here.
    /// </summary>
    public sealed partial class LevelEditorWindow
    {
        BossDraft boss;
        VerifyReport[] stageReports;
        /// <summary>The boss the reports are about, as text.</summary>
        string stageReportsOf;
        List<DraftIssue> bossIssues;
        string bossIssuesOf;

        void DrawBoss()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("New boss")) NewBoss(new BossDraft());
                if (GUILayout.Button("Import boss JSON…")) Later(ImportBoss);
            }
            if (boss == null)
            {
                EditorGUILayout.HelpBox("A boss is two or three levels played one after another. Start a new one, or open a *.boss.json file.", MessageType.Info);
                return;
            }
            boss.BossId = EditorGUILayout.TextField("Boss id", boss.BossId);
            boss.Name = EditorGUILayout.TextField("Name", boss.Name);
            string theme = ThemePopup("Theme", boss.ThemeId);
            if (theme != boss.ThemeId) boss.SetTheme(theme);
            EditorGUILayout.Space();
            string text = boss.ToJson();
            bool fresh = stageReports != null && stageReportsOf == text && stageReports.Length == boss.Stages.Count;
            for (int k = 0; k < boss.Stages.Count; k++)
                if (DrawStage(k, fresh ? stageReports[k] : null)) return; // the stages changed: drawn with the next event
            using (new EditorGUI.DisabledScope(draft == null || boss.Stages.Count >= BossLevelDefinition.MaxStages))
                if (GUILayout.Button(new GUIContent("Add the level of the Level tab as a stage", "A copy of it, in the boss's theme.")))
                {
                    boss.AddStage(draft, "Clear the board.");
                    return;
                }
            EditorGUILayout.Space();

            if (bossIssuesOf != text)
            {
                bossIssues = boss.Issues(Catalog?.TakenIds);
                bossIssuesOf = text;
            }
            List<DraftIssue> wrong = bossIssues;
            foreach (DraftIssue i in wrong)
                if (GUILayout.Button(new GUIContent($"{(i.IsError ? "✖" : "⚠")} {i.Location}: {i.Message}", i.Code + " " + i.Path + "\nClick to open the stage there."), IssueStyle) && i.Location.Stage >= 0 && i.Location.Stage < boss.Stages.Count)
                {
                    EditStage(i.Location.Stage);
                    Show(i.Location);
                }
            bool ok = !wrong.Any(i => i.IsError);
            if (ok) EditorGUILayout.HelpBox(fresh && stageReports.All(r => r.IsSolved) ? "Ready: every stage can be won." : "No errors. Whether it can be won: Verify every stage.", MessageType.Info);
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(!ok || work != null))
                {
                    if (GUILayout.Button("Verify every stage")) VerifyBoss(text);
                    if (GUILayout.Button("Test in Play Mode")) Later(TestBoss);
                }
                if (GUILayout.Button("Save boss JSON…")) Later(SaveBoss);
            }
        }

        /// <summary>True when the stages themselves changed (removed, moved).</summary>
        bool DrawStage(int k, VerifyReport checkedAs)
        {
            BossDraftStage stage = boss.Stages[k];
            EditorGUILayout.LabelField($"Stage {k + 1}: {stage.Level}" + (editedStage == k ? "   (open in the Level tab)" : ""), EditorStyles.boldLabel);
            stage.Goal = EditorGUILayout.TextField(new GUIContent("Goal", $"What the player reads before the stage (at most {BossLevelDefinition.MaxGoalLength} characters)."), stage.Goal ?? "");
            stage.Level.LevelId = EditorGUILayout.TextField("Level id", stage.Level.LevelId);
            if (checkedAs != null) EditorGUILayout.HelpBox(checkedAs.ToString(), checkedAs.ByGreedy ? MessageType.Info : MessageType.Warning);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Edit in the Level tab")) EditStage(k);
                using (new EditorGUI.DisabledScope(k == 0))
                    if (GUILayout.Button("Up", GUILayout.Width(50))) return Rearranged(boss.MoveStage(k, k - 1));
                using (new EditorGUI.DisabledScope(k == boss.Stages.Count - 1))
                    if (GUILayout.Button("Down", GUILayout.Width(50))) return Rearranged(boss.MoveStage(k, k + 1));
                if (GUILayout.Button("Remove", GUILayout.Width(60))) return Rearranged(boss.RemoveStage(k));
            }
            EditorGUILayout.Space();
            return false;
        }

        /// <summary>The stage open in the Level tab may be another one now: it is a level of its own again.</summary>
        bool Rearranged(bool changed)
        {
            if (changed) editedStage = -1;
            return changed;
        }

        void NewBoss(BossDraft to)
        {
            boss = to;
            stageReports = null;
            editedStage = -1;
            GUIUtility.keyboardControl = 0;
        }

        void EditStage(int k)
        {
            draft = LevelDraft.FromDefinition(boss.Stages[k].Level.ToDefinition());
            sourcePath = null;
            Opened();
            editedStage = k;
            tab = 0;
        }

        void ImportBoss()
        {
            string path = EditorUtility.OpenFilePanel("Import boss", Path.Combine(Root, "LevelFormat", "bosses"), "json");
            if (string.IsNullOrEmpty(path)) return;
            BossDraft read = BossDraft.FromJson(File.ReadAllText(path), out IReadOnlyList<LevelIssue> errors);
            if (read == null)
            {
                Say("Not a boss file:\n" + string.Join("\n", errors.Select(e => $"{e.Path}: {e.Message}")), MessageType.Error);
                return;
            }
            NewBoss(read);
            Say($"Imported {boss.Name}, {boss.Stages.Count} stages.", MessageType.Info);
        }

        void VerifyBoss(string text)
        {
            LevelDefinition[] levels = boss.Stages.Select(s => s.Level.ToDefinition()).ToArray();
            VerifyOptions options = Options();
            StartWork("Verifying the stages", stop =>
            {
                VerifyReport[] reports = levels.Select(l => LevelVerifier.Verify(l, options, stop)).ToArray();
                return () =>
                {
                    stageReports = reports;
                    stageReportsOf = text; // changed since: shown as not verified
                };
            }, aboutTheDraft: false);
        }

        void SaveBoss()
        {
            string path = AskWhere("Save boss", boss.BossId + BossDraft.Extension);
            if (path == null) return;
            File.WriteAllText(path, boss.ToJson());
            AssetDatabase.Refresh();
            int errors = boss.Issues().Count(i => i.IsError);
            Say("Saved " + path + (errors > 0 ? $". It has {errors} problem(s): the game cannot read it until they are fixed." : "."), errors > 0 ? MessageType.Warning : MessageType.Info);
        }

        void TestBoss()
        {
            if (Playing()) return;
            EditorTestLevel.PutBoss(boss.ToJson());
            EnterPlayMode();
        }
    }
}
