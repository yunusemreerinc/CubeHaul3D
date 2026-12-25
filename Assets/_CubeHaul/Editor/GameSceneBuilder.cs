using System.IO;
using System.Linq;
using CubeHaul.Presentation;
using CubeHaul.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CubeHaul.EditorTools
{
    /// <summary>
    /// CubeHaul > Setup > Create Game Scene: builds Assets/_CubeHaul/Scenes/GameScene.unity with
    /// <see cref="GameSceneComposer"/>, a LevelLibrary asset holding the ten level files, and puts the scene first in
    /// the build. When the project opens without the scene, it is created once automatically (docs/SCENE_LAYOUT.md).
    /// </summary>
    [InitializeOnLoad]
    public static class GameSceneBuilder
    {
        public const string ScenePath = "Assets/_CubeHaul/Scenes/GameScene.unity";
        public const string LibraryPath = "Assets/_CubeHaul/Levels/LevelLibrary.asset";
        public const string CubeMaterialPath = "Assets/_CubeHaul/Art/Materials/Cube.mat";
        const string LevelsFolder = "Assets/_CubeHaul/Levels/Content";
        const string ThemesPath = "Assets/_CubeHaul/Levels/themes.json";
        const string DifficultiesPath = "Assets/_CubeHaul/Levels/difficulties.json";
        const string DailyPoolPath = "Assets/_CubeHaul/Levels/daily-pool.json";
        const string AchievementsPath = "Assets/_CubeHaul/Gameplay/Achievements/achievements.json";
        const string WeeklyPath = "Assets/_CubeHaul/Gameplay/Weekly/weekly.json";
        const string EndlessPath = "Assets/_CubeHaul/Gameplay/Endless/endless.json";
        const string DifficultyBandsPath = "Assets/_CubeHaul/Gameplay/Difficulty/difficulty-bands.json";
        const string EconomyPath = "Assets/_CubeHaul/Gameplay/Economy/economy.json";
        const string SkinsPath = "Assets/_CubeHaul/Gameplay/Garage/skins.json";
        const string EnvironmentsPath = "Assets/_CubeHaul/Gameplay/Environments/environments.json";
        const string AutoKey = "CubeHaul.GameSceneBuilder.AutoChecked";

        static GameSceneBuilder()
        {
            if (Application.isBatchMode || SessionState.GetBool(AutoKey, false)) return;
            SessionState.SetBool(AutoKey, true);
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode || File.Exists(ScenePath)) return;
                Scene active = SceneManager.GetActiveScene();
                bool untitled = string.IsNullOrEmpty(active.path);
                if (untitled && active.isDirty)
                {
                    Debug.Log("CubeHaul: " + ScenePath + " is missing. Create it with CubeHaul > Setup > Create Game Scene.");
                    return;
                }
                Debug.Log("CubeHaul: " + ScenePath + " is missing; creating it (CubeHaul > Setup > Create Game Scene).");
                // An untitled, unchanged scene is replaced; otherwise the new scene is built beside the open one and closed.
                Build(openAfterwards: untitled);
            };
        }

        [MenuItem("CubeHaul/Setup/Create Game Scene")]
        public static void CreateFromMenu()
        {
            if (File.Exists(ScenePath) && !EditorUtility.DisplayDialog("Create Game Scene", ScenePath + " exists. Build it again from scratch?", "Rebuild", "Cancel"))
                return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Build(openAfterwards: true);
        }

        [MenuItem("CubeHaul/Setup/Open Game Scene")]
        public static void Open()
        {
            if (!File.Exists(ScenePath)) CreateFromMenu();
            else if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) EditorSceneManager.OpenScene(ScenePath);
        }

        static void Build(bool openAfterwards)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            Scene previous = SceneManager.GetActiveScene();
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, openAfterwards ? NewSceneMode.Single : NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            // Only now: opening a scene unloads the assets no scene uses, and a LevelLibrary loaded before it would be a
            // destroyed object here (== null), leaving the placeholder title and the checkerboard preview.
            LevelLibrary library = EnsureLevelLibrary();
            if (library == null)
            {
                Debug.LogError("CubeHaul: could not load " + LibraryPath + "; the scene was not built.");
                return;
            }
            GameSceneComposer.Composition built = GameSceneComposer.Compose(library, EnsureCubeMaterial(), TruckPrefabBuilder.EnsurePrefab(), EnsureParticleMaterial());
            // The game scene keeps the player's progress in its save file (Task 19); composed elsewhere (tests) it stays in memory.
            built.Session.SaveProgress = true;
            // The economy's prices and rewards (Task 37); the economy itself stays off (classic play) until turned on.
            built.Session.EconomyConfigAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(EconomyPath);
            // The truck skins (Task 38): the catalog, and a prefab per model (made if missing; the classic one is Truck.prefab).
            built.Session.SkinCatalogAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(SkinsPath);
            // Task 39: the theme environments (built in code from the file; none of them needs an asset).
            built.Environment.CatalogAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(EnvironmentsPath);
            foreach (var model in TruckPrefabBuilder.EnsureSkinPrefabs())
                if (model.Key != CubeHaul.Gameplay.Garage.TruckModels.Classic) built.TruckSkins.SetModel(model.Key, model.Value);
            // And the settings in theirs (Task 23).
            built.Settings.SaveSettings = true;
            // And opens on Home (Task 30; before it, the theme cards of Task 20); composed elsewhere Home stays closed.
            built.Home.ShowOnStart = true;
            // And shows a new player the tutorial first (Task 31); composed elsewhere it starts only when asked.
            built.Tutorial.AutoStart = true;
            EditorSceneManager.SaveScene(scene, ScenePath);
            if (!openAfterwards)
            {
                if (previous.IsValid()) SceneManager.SetActiveScene(previous);
                EditorSceneManager.CloseScene(scene, true);
            }
            var scenes = EditorBuildSettings.scenes.Where(s => s.path != ScenePath).ToList();
            scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            AssetDatabase.SaveAssets();
            if (EditorBuildSettings.scenes.Length == 0 || EditorBuildSettings.scenes[0].path != ScenePath)
                Debug.LogWarning("CubeHaul: could not put " + ScenePath + " first in Build Settings; add it in File > Build Profiles > Scene List.");
            Debug.Log("CubeHaul: " + ScenePath + " created. Commit it with its .meta, ProjectSettings/EditorBuildSettings.asset, " + LibraryPath + ", " + CubeMaterialPath + ", " + ParticleMaterialPath + ", " + TruckPrefabBuilder.PrefabPath + " and " + TruckPrefabBuilder.SkinPrefabFolder + " (with their materials).");
        }

        /// <summary>The cubes' base material: URP Lit, GPU instancing on. The grid makes one copy per palette color.</summary>
        public static Material EnsureCubeMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(CubeMaterialPath);
            if (material != null) return material;
            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit == null)
            {
                Debug.LogWarning("CubeHaul: URP Lit shader not found; the cubes will pick a shader at runtime.");
                return null;
            }
            material = new Material(lit) { name = "Cube", enableInstancing = true };
            material.SetFloat("_Smoothness", 0.25f);
            AssetDatabase.CreateAsset(material, CubeMaterialPath);
            AssetDatabase.SaveAssets();
            return material;
        }

        public const string ParticleMaterialPath = "Assets/_CubeHaul/Art/Materials/Particles.mat";

        /// <summary>
        /// The particles' material (URP Particles/Unlit, alpha blended): saved as an asset so the shader is part of a player
        /// build (a shader only found by name at run time would be stripped).
        /// </summary>
        public static Material EnsureParticleMaterial()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(ParticleMaterialPath);
            if (material != null) return material;
            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader == null)
            {
                Debug.LogWarning("CubeHaul: URP Particles/Unlit shader not found; the particles will pick a shader at runtime.");
                return null;
            }
            material = new Material(shader) { name = "Particles" };
            CubeHaul.Presentation.Trucks.TruckModelBuilder.MakeTransparent(material, Color.white);
            AssetDatabase.CreateAsset(material, ParticleMaterialPath);
            AssetDatabase.SaveAssets();
            return material;
        }

        /// <summary>The LevelLibrary asset listing every level file in play order (their names start with the number).</summary>
        public static LevelLibrary EnsureLevelLibrary()
        {
            var library = AssetDatabase.LoadAssetAtPath<LevelLibrary>(LibraryPath);
            if (library == null)
            {
                library = ScriptableObject.CreateInstance<LevelLibrary>();
                AssetDatabase.CreateAsset(library, LibraryPath);
            }
            string[] files = Directory.GetFiles(LevelsFolder, "*.level.json").Select(f => f.Replace('\\', '/')).OrderBy(f => f, CubeHaul.Levels.LevelFileOrder.Instance).ToArray();
            var so = new SerializedObject(library);
            SerializedProperty levels = so.FindProperty("levels");
            levels.arraySize = files.Length;
            for (int i = 0; i < files.Length; i++) levels.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<TextAsset>(files[i]);
            // The themes (Task 20).
            so.FindProperty("themes").objectReferenceValue = AssetDatabase.LoadAssetAtPath<TextAsset>(ThemesPath);
            // Every level's other difficulties and which they are (docs/DIFFICULTY.md).
            string tiersFolder = LevelsFolder + "/Tiers";
            string[] tierFiles = Directory.Exists(tiersFolder)
                ? Directory.GetFiles(tiersFolder, "*.level.json").Select(f => f.Replace('\\', '/')).OrderBy(f => f, System.StringComparer.Ordinal).ToArray()
                : new string[0];
            SerializedProperty tiers = so.FindProperty("tierLevels");
            tiers.arraySize = tierFiles.Length;
            for (int i = 0; i < tierFiles.Length; i++) tiers.GetArrayElementAtIndex(i).objectReferenceValue = AssetDatabase.LoadAssetAtPath<TextAsset>(tierFiles[i]);
            so.FindProperty("difficulties").objectReferenceValue = AssetDatabase.LoadAssetAtPath<TextAsset>(DifficultiesPath);
            // The Daily Puzzle's pictures (Task 51).
            so.FindProperty("dailyPool").objectReferenceValue = AssetDatabase.LoadAssetAtPath<TextAsset>(DailyPoolPath);
            // The achievements (Task 53).
            so.FindProperty("achievements").objectReferenceValue = AssetDatabase.LoadAssetAtPath<TextAsset>(AchievementsPath);
            // The weekly tasks (Task 54).
            so.FindProperty("weekly").objectReferenceValue = AssetDatabase.LoadAssetAtPath<TextAsset>(WeeklyPath);
            // The Endless mode (Task 55).
            so.FindProperty("endless").objectReferenceValue = AssetDatabase.LoadAssetAtPath<TextAsset>(EndlessPath);
            // The difficulties an Endless run can have (Task 56).
            so.FindProperty("difficultyBands").objectReferenceValue = AssetDatabase.LoadAssetAtPath<TextAsset>(DifficultyBandsPath);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(library);
            AssetDatabase.SaveAssets();
            return library;
        }
    }
}
