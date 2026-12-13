using System.Collections.Generic;
using System.IO;
using CubeHaul.Gameplay.Garage;
using CubeHaul.Presentation.Trucks;
using UnityEditor;
using UnityEngine;

namespace CubeHaul.EditorTools
{
    /// <summary>
    /// CubeHaul > Setup > Create Truck Prefab: saves the placeholder low-poly truck (TruckModelBuilder) as
    /// Art/Prefabs/Truck.prefab with its materials in Art/Materials (docs/TRUCKS.md). To use another model, make a prefab
    /// with a TruckVisual on its root and assign it to World > Trucks.
    ///
    /// CubeHaul > Setup > Create Truck Skin Prefabs (Task 38, docs/TRUCK_SKINS.md): the same for every truck model of the
    /// skins, Art/Prefabs/Trucks/Truck-&lt;model&gt;.prefab, all sharing the Truck*.mat materials (one more: TruckChrome).
    /// Reproducible: the models are built in code (TruckModelBuilder), so running it again gives the same prefabs.
    /// </summary>
    public static class TruckPrefabBuilder
    {
        public const string PrefabPath = "Assets/_CubeHaul/Art/Prefabs/Truck.prefab";
        const string MaterialsFolder = "Assets/_CubeHaul/Art/Materials";
        public const string SkinPrefabFolder = "Assets/_CubeHaul/Art/Prefabs/Trucks";

        /// <summary>Where a skin model's prefab is saved (the classic model is <see cref="PrefabPath"/>).</summary>
        public static string SkinPrefabPath(string model) =>
            model == TruckModels.Classic ? PrefabPath : SkinPrefabFolder + "/Truck-" + model + ".prefab";

        [MenuItem("CubeHaul/Setup/Create Truck Skin Prefabs")]
        public static void CreateSkinsFromMenu()
        {
            if (!EditorUtility.DisplayDialog("Create Truck Skin Prefabs", "Build every truck model of the skins again into " + SkinPrefabFolder + "?", "Rebuild", "Cancel"))
                return;
            foreach (string model in TruckModels.All) Build(model);
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(SkinPrefabPath(TruckModels.Mini));
        }

        /// <summary>Every skin model's prefab, made if missing or of an older design (model id → prefab).</summary>
        public static IEnumerable<KeyValuePair<string, TruckVisual>> EnsureSkinPrefabs()
        {
            foreach (string model in TruckModels.All)
            {
                string path = SkinPrefabPath(model);
                var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                TruckVisual visual = existing != null ? existing.GetComponent<TruckVisual>() : null;
                if (visual == null || visual.ModelVersion < TruckModelBuilder.ModelVersion || visual.Model != model) visual = Build(model);
                yield return new KeyValuePair<string, TruckVisual>(model, visual);
            }
        }

        [MenuItem("CubeHaul/Setup/Create Truck Prefab")]
        public static void CreateFromMenu()
        {
            if (File.Exists(PrefabPath) && !EditorUtility.DisplayDialog("Create Truck Prefab", PrefabPath + " exists. Build it again?", "Rebuild", "Cancel"))
                return;
            Build();
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        }

        /// <summary>The truck prefab, made if it does not exist yet.</summary>
        public static TruckVisual EnsurePrefab()
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            TruckVisual visual = existing != null ? existing.GetComponent<TruckVisual>() : null;
            // An older design (Task 14's) is rebuilt, so the scene always gets the current truck.
            if (visual != null && visual.ModelVersion >= TruckModelBuilder.ModelVersion) return visual;
            return Build(TruckModels.Classic);
        }

        static TruckVisual Build(string model = TruckModels.Classic)
        {
            var materials = new TruckModelBuilder.Materials
            {
                Paint = MaterialAsset("TruckPaint", new Color(0.92f, 0.92f, 0.92f), 0.35f),
                Trim = MaterialAsset("TruckTrim", new Color(0.35f, 0.35f, 0.38f), 0.2f),
                Tire = MaterialAsset("TruckTire", new Color(0.12f, 0.1f, 0.09f), 0.1f),
                Glass = MaterialAsset("TruckGlass", new Color(0.16f, 0.24f, 0.32f), 0.8f),
                Light = MaterialAsset("TruckLight", new Color(1f, 0.97f, 0.78f), 0.5f),
                Accent = MaterialAsset("TruckAccent", new Color(1f, 1f, 1f), 0.4f),
                Tail = MaterialAsset("TruckTail", new Color(1f, 0.3f, 0.3f), 0.5f),
                Shadow = ShadowAsset("TruckShadow"),
                Chrome = MaterialAsset("TruckChrome", TruckModelBuilder.ChromeColor, 0.85f),
            };
            TruckVisual truck = TruckModelBuilder.Build(materials, model);
            string path = SkinPrefabPath(model);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            // Saved over the old one at the same path, so its GUID (and every reference to it) is kept.
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(truck.gameObject, path);
            Object.DestroyImmediate(truck.gameObject);
            Debug.Log("CubeHaul: " + path + " saved. Commit it with its .meta and the Truck*.mat materials.");
            return saved.GetComponent<TruckVisual>();
        }

        static Material ShadowAsset(string name)
        {
            string path = MaterialsFolder + "/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            m = TruckModelBuilder.ShadowMaterial(name);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }

        static Material MaterialAsset(string name, Color color, float smoothness)
        {
            string path = MaterialsFolder + "/" + name + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m != null) return m;
            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            m = new Material(lit) { name = name, enableInstancing = true };
            m.SetColor("_BaseColor", color);
            m.SetFloat("_Smoothness", smoothness);
            AssetDatabase.CreateAsset(m, path);
            return m;
        }
    }
}
