using System.IO;
using CubeHaul.Levels;
using UnityEngine;

namespace CubeHaul.Presentation.Session
{
    /// <summary>
    /// A level handed from the level editor to Play Mode (Task 21, docs/LEVEL_EDITOR.md): the editor writes the level's
    /// JSON to Temp/CubeHaul/test-level.json and enters Play Mode; the game scene's driver takes it on start and plays
    /// it (on the start screen) instead of the saved level, and the theme menu stays closed. Only in the Editor; the file
    /// is used once and deleted.
    /// </summary>
    public static class EditorTestLevel
    {
        /// <summary>Project/Temp/CubeHaul/test-level.json (Temp is the project's scratch folder, never committed).</summary>
        public static string FilePath => Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Temp", "CubeHaul", "test-level.json"));

        /// <summary>True in the Editor while a level waits to be played.</summary>
        public static bool IsPending => Application.isEditor && File.Exists(FilePath);

        /// <summary>Writes the level for the next Play Mode (the editor).</summary>
        public static void Put(string levelJson)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            File.WriteAllText(FilePath, levelJson);
        }

        /// <summary>The waiting level, once (the file is deleted); false if there is none or it cannot be read.</summary>
        public static bool TryTake(out LevelDefinition level)
        {
            level = null;
            if (!IsPending) return false;
            string text = File.ReadAllText(FilePath);
            File.Delete(FilePath);
            LevelReadResult read = LevelDefinitionReader.Read(text);
            if (!read.Ok || !read.Level.HasStaticTray)
            {
                Debug.LogWarning("CubeHaul: the level from the level editor could not be played (" +
                                 (read.Ok ? "no tray: generate it first" : string.Join("; ", read.Errors)) + ").");
                return false;
            }
            level = read.Level;
            return true;
        }
    }
}
