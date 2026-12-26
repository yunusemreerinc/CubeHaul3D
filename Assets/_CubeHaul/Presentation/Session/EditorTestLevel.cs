using System.IO;
using CubeHaul.Levels;
using CubeHaul.Levels.Boss;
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

        /// <summary>Project/Temp/CubeHaul/test-boss.json: a boss handed over the same way (Task 50, docs/BOSS.md).</summary>
        public static string BossFilePath => Path.Combine(Path.GetDirectoryName(FilePath), "test-boss.json");

        /// <summary>Writes the boss for the next Play Mode (the Play Boss Sample menu).</summary>
        public static void PutBoss(string bossJson)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(BossFilePath));
            File.Delete(FilePath); // one thing waits at a time
            File.WriteAllText(BossFilePath, bossJson);
        }

        /// <summary>The waiting boss, once (the file is deleted); false if there is none or it cannot be read.</summary>
        public static bool TryTakeBoss(out BossLevelDefinition boss)
        {
            boss = null;
            if (!Application.isEditor || !File.Exists(BossFilePath)) return false;
            string text = File.ReadAllText(BossFilePath);
            File.Delete(BossFilePath);
            BossReadResult read = BossValidator.Read(text);
            if (!read.Ok)
            {
                Debug.LogWarning("CubeHaul: the boss could not be played: " + read.Describe());
                return false;
            }
            boss = read.Boss;
            return true;
        }

        /// <summary>Writes the level for the next Play Mode (the editor).</summary>
        public static void Put(string levelJson)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            File.Delete(BossFilePath);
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
