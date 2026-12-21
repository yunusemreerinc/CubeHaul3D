using System.IO;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using UnityEditor;
using UnityEngine;

namespace CubeHaul.EditorTools
{
    /// <summary>
    /// CubeHaul > Levels > Play Mystery Sample / Play Ice Sample / Play Keys Sample / Play Multi-Color Sample / Play Stacked Sample / Play Road Sample / Play Big Truck Sample / Play Challenge Sample (Tasks 42–49, docs/MECHANICS.md): plays a mechanic's sample
    /// level from LevelFormat/examples in the game scene, the way the level editor's test button does
    /// (<see cref="EditorTestLevel"/>). The samples are not in the catalog and never published; this is how they are looked
    /// at by hand.
    /// </summary>
    public static class MechanicSampleMenu
    {
        public const string SamplePath = "LevelFormat/examples/mystery-gift.level.json";
        public const string IceSamplePath = "LevelFormat/examples/ice-window.level.json";
        public const string KeysSamplePath = "LevelFormat/examples/key-vault.level.json";
        public const string MultiColorSamplePath = "LevelFormat/examples/mixed-cargo.level.json";
        public const string StackedSamplePath = "LevelFormat/examples/layer-cake.level.json";
        public const string RoadSamplePath = "LevelFormat/examples/side-door.level.json";
        public const string BigTruckSamplePath = "LevelFormat/examples/heavy-haul.level.json";
        public const string ChallengeSamplePath = "LevelFormat/examples/tactic-budget.level.json";

        [MenuItem("CubeHaul/Levels/Play Mystery Sample")]
        public static void PlayMysterySample() => Play(SamplePath);

        [MenuItem("CubeHaul/Levels/Play Ice Sample")]
        public static void PlayIceSample() => Play(IceSamplePath);

        [MenuItem("CubeHaul/Levels/Play Keys Sample")]
        public static void PlayKeysSample() => Play(KeysSamplePath);

        [MenuItem("CubeHaul/Levels/Play Multi-Color Sample")]
        public static void PlayMultiColorSample() => Play(MultiColorSamplePath);

        [MenuItem("CubeHaul/Levels/Play Stacked Sample")]
        public static void PlayStackedSample() => Play(StackedSamplePath);

        [MenuItem("CubeHaul/Levels/Play Road Sample")]
        public static void PlayRoadSample() => Play(RoadSamplePath);

        [MenuItem("CubeHaul/Levels/Play Big Truck Sample")]
        public static void PlayBigTruckSample() => Play(BigTruckSamplePath);

        [MenuItem("CubeHaul/Levels/Play Challenge Sample")]
        public static void PlayChallengeSample() => Play(ChallengeSamplePath);

        static void Play(string samplePath)
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("CubeHaul: stop Play Mode first, then play the sample again.");
                return;
            }
            string path = Path.GetFullPath(Path.Combine(Application.dataPath, "..", samplePath));
            if (!File.Exists(path))
            {
                Debug.LogError("CubeHaul: the sample is missing: " + path);
                return;
            }
            string text = File.ReadAllText(path);
            LevelReadResult read = LevelDefinitionReader.Read(text);
            if (!read.Ok)
            {
                Debug.LogError("CubeHaul: the sample does not read: " + read.Describe());
                return;
            }
            EditorTestLevel.Put(text);
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().path != GameSceneBuilder.ScenePath) GameSceneBuilder.Open();
            EditorApplication.EnterPlaymode();
        }
    }
}
