using System.IO;
using CubeHaul.Gameplay.Progress;
using UnityEditor;
using UnityEngine;

namespace CubeHaul.EditorTools
{
    /// <summary>
    /// The player's saved progress in the Editor (Task 19, docs/PROGRESS.md): show it, or remove it to play as a new
    /// player. The game scene saves to Application.persistentDataPath/progress.json.
    /// </summary>
    static class ProgressMenu
    {
        static string MainPath => Path.Combine(Application.persistentDataPath, "progress.json");

        [MenuItem("CubeHaul/Progress/Show Saved Progress")]
        static void Show()
        {
            var storage = new FileProgressStorage(MainPath);
            var store = new ProgressStore(storage);
            PlayerProgress p = store.Load();
            Debug.Log($"CubeHaul progress ({storage.MainPath}): {store.LastOutcome}" +
                      (store.LastProblem != null ? $" ({store.LastProblem})" : "") +
                      $"; selected {p.SelectedLevelId ?? "(none)"}, completed [{string.Join(", ", p.CompletedLevelIds)}]");
        }

        [MenuItem("CubeHaul/Progress/Reset Saved Progress")]
        static void Reset()
        {
            if (!EditorUtility.DisplayDialog("Reset saved progress", "Remove the saved progress (and its backup)? The game then starts as a new player.", "Remove", "Cancel")) return;
            var storage = new FileProgressStorage(MainPath);
            foreach (string path in new[] { storage.MainPath, storage.BackupPath, storage.TempPath, storage.AsidePath })
                if (File.Exists(path)) File.Delete(path);
            Debug.Log("CubeHaul: saved progress removed (" + storage.MainPath + ").");
        }

        [MenuItem("CubeHaul/Progress/Open Save Folder")]
        static void OpenFolder() => EditorUtility.RevealInFinder(Application.persistentDataPath);
    }
}
