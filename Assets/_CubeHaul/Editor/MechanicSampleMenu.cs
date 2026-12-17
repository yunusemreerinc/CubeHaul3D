using System.IO;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using UnityEditor;
using UnityEngine;

namespace CubeHaul.EditorTools
{
    /// <summary>
    /// CubeHaul > Levels > Play Mystery Sample (Task 42, docs/MECHANICS.md): plays LevelFormat/examples/mystery-gift.level.json
    /// in the game scene, the way the level editor's test button does (<see cref="EditorTestLevel"/>). The sample is not
    /// in the catalog and never published; this is how it is looked at by hand.
    /// </summary>
    public static class MechanicSampleMenu
    {
        public const string SamplePath = "LevelFormat/examples/mystery-gift.level.json";

        [MenuItem("CubeHaul/Levels/Play Mystery Sample")]
        public static void PlayMysterySample()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("CubeHaul: stop Play Mode first, then play the sample again.");
                return;
            }
            string path = Path.GetFullPath(Path.Combine(Application.dataPath, "..", SamplePath));
            if (!File.Exists(path))
            {
                Debug.LogError("CubeHaul: the mystery sample is missing: " + path);
                return;
            }
            string text = File.ReadAllText(path);
            LevelReadResult read = LevelDefinitionReader.Read(text);
            if (!read.Ok)
            {
                Debug.LogError("CubeHaul: the mystery sample does not read: " + read.Describe());
                return;
            }
            EditorTestLevel.Put(text);
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().path != GameSceneBuilder.ScenePath) GameSceneBuilder.Open();
            EditorApplication.EnterPlaymode();
        }
    }
}
