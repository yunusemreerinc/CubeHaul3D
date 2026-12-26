using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Gameplay.Publishing;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using UnityEditor;
using UnityEngine;

namespace CubeHaul.EditorTools
{
    /// <summary>
    /// The Batch tab (Task 59): a folder of level files and pictures read, given a theme, their trays baked, checked and
    /// measured in the background; then looked at one by one, exported, or added to the catalog together. The folder's own
    /// files are never changed.
    /// </summary>
    public sealed partial class LevelEditorWindow
    {
        string batchFolder;
        /// <summary>The theme every level gets; empty: each keeps its own.</summary>
        string batchTheme = "";
        bool batchBake = true, batchApproved, onlyProblems;
        List<BatchItem> batch;
        BatchItem shownItem;

        void DrawBatch()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Choose a folder…", GUILayout.Width(130))) Later(ChooseFolder);
                EditorGUILayout.LabelField(string.IsNullOrEmpty(batchFolder) ? "Level files (*.level.json) and pictures (*.png)" : batchFolder, EditorStyles.wordWrappedMiniLabel);
            }
            string[] themes = new[] { "(each keeps its own)" }.Concat(ThemeIds()).ToArray();
            int theme = EditorGUILayout.Popup("Theme", Mathf.Max(0, System.Array.IndexOf(themes, batchTheme)), themes);
            batchTheme = theme == 0 ? "" : themes[theme];
            batchBake = EditorGUILayout.Toggle(new GUIContent("Bake missing trays", "Generate the tray of a level that has none (a picture never has one)."), batchBake);
            EditorGUILayout.LabelField($"Pictures: at most {maxSide} cells and {maxColors} colors, see-through below {alphaThreshold}. Checks: {timeLimit:0} s for each level, seed {solverSeed} (all set in the Level tab).", EditorStyles.wordWrappedMiniLabel);
            using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(batchFolder) || work != null))
                if (GUILayout.Button("Read, bake and check")) Later(RunBatch);
            if (batch == null) return;

            List<BatchItem> ready = batch.Where(i => i.Ready).ToList();
            EditorGUILayout.HelpBox($"{batch.Count} files: {ready.Count} ready, {batch.Count - ready.Count} with problems.", ready.Count == batch.Count ? MessageType.Info : MessageType.Warning);
            onlyProblems = EditorGUILayout.Toggle("Only those with problems", onlyProblems);
            foreach (BatchItem i in batch)
            {
                if (onlyProblems && i.Ready) continue;
                using (new EditorGUILayout.HorizontalScope())
                {
                    string about = i.Draft == null ? "" : $"  {i.Draft.LevelId}, {i.Draft.CubeCount} cubes" + (i.Report?.WinRate != null ? $", {i.Report.WinRate.Value:P0} won" : "") + (i.Baked ? ", tray baked" : "");
                    if (GUILayout.Button(new GUIContent($"{(i.Ready ? "✔" : "✖")} {i.Name}{about}" + (i.Ready ? "" : "\n" + string.Join("\n", i.Problems)), "Click to see it."), IssueStyle)) shownItem = shownItem == i ? null : i;
                    using (new EditorGUI.DisabledScope(i.Draft == null))
                        if (GUILayout.Button("Edit", GUILayout.Width(44))) EditItem(i);
                }
                if (shownItem == i && i.Draft != null) DrawPicture(i.Draft);
            }
            EditorGUILayout.Space();
            if (ready.Any(i => i.Draft.HasMechanics)) batchApproved = EditorGUILayout.ToggleLeft("The content plan of the levels with mechanics is approved", batchApproved);
            using (new EditorGUILayout.HorizontalScope())
            using (new EditorGUI.DisabledScope(ready.Count == 0 || work != null))
            {
                if (GUILayout.Button($"Export the {ready.Count} ready…")) Later(() => ExportBatch(ready));
                if (GUILayout.Button($"Add the {ready.Count} ready to the catalog")) Later(() =>
                {
                    if (Publish(ready.Select(i => new PublishRequest(i.Draft.ToDefinition(), i.Report)).ToList(), batchApproved)) batchApproved = false;
                });
            }
        }

        void ChooseFolder()
        {
            string folder = EditorUtility.OpenFolderPanel("Levels and pictures", string.IsNullOrEmpty(batchFolder) ? Root : batchFolder, "");
            if (string.IsNullOrEmpty(folder)) return;
            batchFolder = folder;
            batch = null;
            shownItem = null;
        }

        void RunBatch()
        {
            string folder = batchFolder;
            ReloadCatalog();
            var options = new BatchOptions
            {
                ThemeId = batchTheme, MaxSide = maxSide, MaxColors = maxColors, AlphaThreshold = alphaThreshold, Bake = batchBake,
                Verify = Options(), TakenIds = Catalog == null ? null : new HashSet<string>(Catalog.TakenIds),
            };
            batch = null;
            shownItem = null;
            StartWork("Checking the folder", stop =>
            {
                List<BatchSource> sources = LevelBatch.Read(folder);
                Work running = work;
                List<BatchItem> items = LevelBatch.Run(sources, options, (n, i) => { if (running != null) running.Progress = (float)n / sources.Count; }, stop);
                return () =>
                {
                    batch = items;
                    if (items.Count == 0) Say("No *.level.json or *.png file in that folder.", MessageType.Warning);
                };
            }, aboutTheDraft: false);
        }

        void EditItem(BatchItem item)
        {
            draft = LevelDraft.FromDefinition(item.Draft.ToDefinition());
            sourcePath = null;
            Opened();
            report = item.Report;
            tab = 0;
            Say($"A copy of {item.Name} from the batch.", MessageType.Info);
        }

        void ExportBatch(List<BatchItem> ready)
        {
            string folder = EditorUtility.OpenFolderPanel("Export the ready levels to", Path.Combine(Root, DraftsFolder), "");
            if (string.IsNullOrEmpty(folder)) return;
            if (LevelFiles.IsPublishedPlace(Root, Path.Combine(folder, "x")))
            {
                Say("That folder holds the published levels: nothing is written there by hand.", MessageType.Error);
                return;
            }
            string[] there = ready.Select(i => i.Draft.LevelId + LevelFiles.Extension).Where(n => File.Exists(Path.Combine(folder, n))).ToArray();
            if (there.Length > 0 && !EditorUtility.DisplayDialog("Level Editor", $"{there.Length} of the files are there already ({string.Join(", ", there.Take(5))}{(there.Length > 5 ? ", …" : "")}). Replace them?", "Replace", "Cancel")) return;
            foreach (BatchItem i in ready) File.WriteAllText(Path.Combine(folder, i.Draft.LevelId + LevelFiles.Extension), i.Draft.ToJson());
            AssetDatabase.Refresh();
            Say($"Exported {ready.Count} levels to {folder}.", MessageType.Info);
        }
    }
}
