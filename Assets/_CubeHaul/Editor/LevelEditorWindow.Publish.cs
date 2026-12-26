using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Gameplay.Publishing;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using CubeHaul.Presentation.Session;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CubeHaul.EditorTools
{
    /// <summary>
    /// Draft and published (Task 59): how the draft stands against the game's catalog, where files may be written, and the way
    /// into the catalog, which is <see cref="CatalogPublisher"/>'s gate and nothing else.
    /// </summary>
    public sealed partial class LevelEditorWindow
    {
        /// <summary>The project's folder (Unity's working directory).</summary>
        static string Root => Path.GetFullPath(Path.Combine(Application.dataPath, ".."));

        CatalogState catalog;
        bool catalogFailed, mechanicsApproved;

        /// <summary>The published content, read once (and again after publishing, or with Reload). Null when it cannot be read.</summary>
        CatalogState Catalog
        {
            get
            {
                if (catalog != null || catalogFailed) return catalog;
                try
                {
                    catalog = CatalogState.Load(Root);
                }
                catch (Exception e)
                {
                    catalogFailed = true;
                    Say("The catalog could not be read: " + e.Message, MessageType.Error);
                }
                return catalog;
            }
        }

        void ReloadCatalog()
        {
            catalog = null;
            catalogFailed = false;
            bossIssuesOf = null;
            LookAgain();
        }

        /// <summary>Draft or published: over everything else, so a changed copy is never taken for the level in the game.</summary>
        void DrawStatus()
        {
            if (editedStage >= 0 && boss != null && editedStage < boss.Stages.Count)
                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.HelpBox($"Stage {editedStage + 1} of the boss \"{boss.Name}\". It changes there only when it is put back.", MessageType.Info);
                    if (GUILayout.Button("Put back", GUILayout.Width(70), GUILayout.Height(38)))
                    {
                        boss.SetStage(editedStage, draft);
                        tab = 1;
                        stageReports = null;
                        Say($"Stage {editedStage + 1} is the level as edited.", MessageType.Info);
                    }
                }
            if (comparison == null) return;
            switch (comparison.Status)
            {
                case DraftStatus.New:
                    EditorGUILayout.HelpBox($"DRAFT: a new level. The id \"{draft.LevelId}\" is free.", MessageType.None);
                    return;
                case DraftStatus.SameAsPublished:
                    EditorGUILayout.HelpBox($"PUBLISHED: this is \"{draft.LevelId}\" as it is in the game. Change it, and it is a draft; the one in the game stays as it is.", MessageType.Info);
                    break;
                case DraftStatus.DiffersFromPublished:
                    EditorGUILayout.HelpBox($"DRAFT: \"{draft.LevelId}\" is in the game too, and this one differs: {string.Join(", ", comparison.Differences)}. It cannot replace it: give it a new id to publish it.", MessageType.Warning);
                    break;
                default:
                    EditorGUILayout.HelpBox($"DRAFT: the id \"{draft.LevelId}\" is taken ({comparison.Where}): give this level a new one.", MessageType.Warning);
                    break;
            }
            if (GUILayout.Button($"New id: {comparison.FreeId}"))
            {
                draft.LevelId = comparison.FreeId;
                GUIUtility.keyboardControl = 0;
            }
        }

        // ---- Files ----

        void DrawFiles()
        {
            EditorGUILayout.LabelField("Level file", EditorStyles.boldLabel);
            bool playable = draft != null && draft.IsGenerated && !issues.Any(i => i.IsError);
            if (draft != null && draft.HasMechanics)
                mechanicsApproved = EditorGUILayout.ToggleLeft(new GUIContent("The content plan of this level's mechanics is approved", "A level with mechanics is added to the catalog only with an approved plan (docs/MECHANICS.md)."), mechanicsApproved);
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(draft == null))
                    if (GUILayout.Button("Export JSON…")) Later(ExportJson);
                using (new EditorGUI.DisabledScope(!playable || work != null))
                {
                    if (GUILayout.Button(new GUIContent("Add to catalog", "Publishes it in the game's own content (no store): only a level verified as it is now."))) Later(AddToCatalog);
                    if (GUILayout.Button("Test in Play Mode")) Later(TestInPlayMode);
                }
                if (GUILayout.Button(new GUIContent("Reload catalog", "Reads the published levels again, after they changed outside this window."), GUILayout.ExpandWidth(false))) ReloadCatalog();
            }
        }

        /// <summary>A file chosen to write to, or null: cancelled, or in a published folder (said then).</summary>
        string AskWhere(string title, string name)
        {
            Directory.CreateDirectory(Path.Combine(Root, DraftsFolder));
            string path = EditorUtility.SaveFilePanel(title, Path.Combine(Root, DraftsFolder), name, "json");
            if (string.IsNullOrEmpty(path)) return null;
            if (!LevelFiles.IsPublishedPlace(Root, path)) return path;
            Say("That folder holds the published levels: nothing is written there by hand. Export elsewhere, or use Add to catalog.", MessageType.Error);
            return null;
        }

        void ExportJson()
        {
            string path = AskWhere("Export level", draft.LevelId + LevelFiles.Extension);
            if (path == null) return;
            File.WriteAllText(path, draft.ToJson());
            AssetDatabase.Refresh();
            int errors = issues.Count(i => i.IsError);
            Say("Exported " + path + (errors > 0 ? $". It has {errors} problem(s): the game cannot read it, and neither can Import, until they are fixed." : draft.IsGenerated ? "." : " (no tray yet: the game cannot play it until it is generated)."), errors == 0 && draft.IsGenerated ? MessageType.Info : MessageType.Warning);
        }

        /// <summary>Publishes the draft (<see cref="Publish"/>) with the check made of it.</summary>
        void AddToCatalog()
        {
            if (Publish(new[] { new PublishRequest(draft.ToDefinition(), report) }, mechanicsApproved)) mechanicsApproved = false;
        }

        /// <summary>
        /// Through the gate: the levels written as new files in Levels/Content, last in their themes and in the
        /// published-levels lock, and the level library rebuilt. Asks first; says what keeps a level out.
        /// </summary>
        bool Publish(IReadOnlyList<PublishRequest> requests, bool approved)
        {
            ReloadCatalog(); // as it is on disk now
            if (Catalog == null) return false;
            PublishPlan plan = CatalogPublisher.Plan(Catalog, requests, approved);
            if (!plan.Ok)
            {
                Say("Not added to the catalog:\n" + string.Join("\n", plan.Problems), MessageType.Error);
                return false;
            }
            string names = string.Join("\n", plan.Files.Take(10).Select(f => f.Name)) + (plan.Files.Count > 10 ? $"\n… and {plan.Files.Count - 10} more" : "");
            if (!EditorUtility.DisplayDialog("Add to catalog", $"Write into the game's content, each last in its theme, and publish:\n{names}", "Add", "Cancel")) return false;
            CatalogPublisher.Write(plan, Root);
            AssetDatabase.Refresh();
            GameSceneBuilder.EnsureLevelLibrary();
            ReloadCatalog();
            Say($"Added {plan.Files.Count} level(s). Commit the new file(s) with their .meta, themes.json, published-levels.json and LevelLibrary.asset.", MessageType.Info);
            return true;
        }

        void TestInPlayMode()
        {
            if (Playing()) return;
            EditorTestLevel.Put(draft.ToJson());
            EnterPlayMode();
        }

        bool Playing()
        {
            if (!EditorApplication.isPlaying) return false;
            Say("Stop Play Mode first, then test again.", MessageType.Warning);
            return true;
        }

        static void EnterPlayMode()
        {
            if (EditorSceneManager.GetActiveScene().path != GameSceneBuilder.ScenePath) GameSceneBuilder.Open();
            EditorApplication.EnterPlaymode();
        }
    }
}
