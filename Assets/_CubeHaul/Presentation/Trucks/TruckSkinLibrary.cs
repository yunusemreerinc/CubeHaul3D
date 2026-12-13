using System;
using System.Collections.Generic;
using CubeHaul.Gameplay.Garage;
using UnityEngine;

namespace CubeHaul.Presentation.Trucks
{
    /// <summary>
    /// The truck models of the skins (Task 38, docs/TRUCK_SKINS.md): a prefab per model id (made by CubeHaul ▸ Setup ▸
    /// Create Truck Skin Prefabs and assigned by the scene builder). A model without a prefab is built once at run time
    /// by <see cref="TruckModelBuilder"/>, with materials shared by every such truck, and kept hidden as the template the
    /// truck pool copies. The classic model is the scene's own truck. Only the look: the trucks drive, load and animate
    /// the same whatever the model (one <see cref="TruckVisual"/> contract, the same frame and cargo anchor).
    /// </summary>
    public sealed class TruckSkinLibrary : MonoBehaviour
    {
        /// <summary>A model id and its prefab.</summary>
        [Serializable]
        public struct ModelPrefab
        {
            public string Model;
            public TruckVisual Prefab;
        }

        [SerializeField, Tooltip("Truck prefabs by model id (TruckModels). A model without one is built at run time.")]
        ModelPrefab[] models = new ModelPrefab[0];

        readonly Dictionary<string, TruckVisual> built = new Dictionary<string, TruckVisual>(StringComparer.Ordinal);
        Transform templates;

        public IReadOnlyList<ModelPrefab> Models => models;

        /// <summary>Models built at run time so far (no prefab for them).</summary>
        public int BuiltCount => built.Count;

        /// <summary>Adds or replaces the prefab of a model.</summary>
        public void SetModel(string model, TruckVisual prefab)
        {
            for (int i = 0; i < models.Length; i++)
                if (models[i].Model == model)
                {
                    models[i].Prefab = prefab;
                    return;
                }
            Array.Resize(ref models, models.Length + 1);
            models[models.Length - 1] = new ModelPrefab { Model = model, Prefab = prefab };
        }

        /// <summary>The prefab assigned to a model, or null.</summary>
        public TruckVisual PrefabOf(string model)
        {
            foreach (ModelPrefab m in models)
                if (m.Model == model && m.Prefab != null) return m.Prefab;
            return null;
        }

        /// <summary>
        /// The truck to pool for a model: its prefab, else one built now (once; hidden, inactive). The classic model is
        /// <paramref name="standard"/>, the scene's own truck (null: the pool's built-in placeholder). An unknown model
        /// id is the classic one.
        /// </summary>
        public TruckVisual ModelFor(string model, TruckVisual standard)
        {
            if (!TruckModels.IsKnown(model)) model = TruckModels.Classic;
            if (model == TruckModels.Classic) return standard != null ? standard : PrefabOf(model);
            TruckVisual prefab = PrefabOf(model);
            if (prefab != null) return prefab;
            if (built.TryGetValue(model, out TruckVisual t) && t != null) return t;
            if (templates == null)
            {
                var go = new GameObject("Truck Skin Models") { hideFlags = HideFlags.DontSave };
                go.SetActive(false);
                go.transform.SetParent(transform, false);
                templates = go.transform;
            }
            t = TruckModelBuilder.Build(TruckModelBuilder.SharedMaterials(), model);
            t.name = "Truck (" + model + ")";
            t.gameObject.hideFlags = HideFlags.DontSave;
            t.transform.SetParent(templates, false);
            // The copies the pool makes start inactive too; the pool shows them when it hands them out.
            t.gameObject.SetActive(false);
            built[model] = t;
            return t;
        }

        void OnDestroy()
        {
            foreach (TruckVisual t in built.Values)
                if (t != null)
                {
                    if (Application.isPlaying) Destroy(t.gameObject);
                    else DestroyImmediate(t.gameObject);
                }
            built.Clear();
        }
    }
}
