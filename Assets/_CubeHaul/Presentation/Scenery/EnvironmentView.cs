using System;
using System.Collections.Generic;
using System.Linq;
using CubeHaul.Gameplay.Environments;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Layout;
using CubeHaul.Gameplay.Visual;
using CubeHaul.Presentation.Fx;
using UnityEngine;
using UnityEngine.Rendering;

namespace CubeHaul.Presentation.Scenery
{
    /// <summary>
    /// Dresses the ground around the play area in a theme's environment (Task 39, docs/ENVIRONMENTS.md): the table's
    /// ground (wood, grass, tiles or one of the shelf themes' own) and tint, the sun's color and strength and the ambient
    /// light, the decoration around the board, and a few ambient particles beside it on wide screens. Only a look: nothing here touches the session, the routes, the
    /// board's coordinates or the taps (props have no colliders; the rules keep them out of the play area).
    ///
    /// The props the quality level draws (<see cref="EnvironmentRules.Draws"/>) are built by <see cref="PropBuilder"/>,
    /// then merged into one mesh per color and shadow setting, so a whole environment is a handful of draw calls; on Low
    /// there are fewer props, no realtime prop shadows and no ambient particles. An environment with a prefab set
    /// (<see cref="SetPrefab"/>) shows the prefab instead of the built props. Showing another environment (or the same
    /// at another quality level) first destroys everything the last one made: objects, merged meshes, materials and the
    /// table's old ground texture, so changing themes again and again never grows memory. The same environment at the
    /// same quality is not built again (a theme's next level costs nothing).
    /// </summary>
    public sealed class EnvironmentView : MonoBehaviour
    {
        /// <summary>A prefab drawn instead of an environment's built props.</summary>
        [Serializable]
        public struct EnvironmentPrefab
        {
            public string Id;
            public GameObject Prefab;
        }

        [SerializeField, Tooltip("Gameplay/Environments/environments.json. None (or a broken file): the built-in environments.")]
        TextAsset catalogAsset;
        [SerializeField, Tooltip("Prefabs drawn instead of an environment's built props, by environment id.")]
        EnvironmentPrefab[] prefabs = new EnvironmentPrefab[0];
        [SerializeField] TableView table;
        [SerializeField] Light sun;
        [SerializeField] VisualQualityApplier quality;
        [SerializeField, Tooltip("Base material (URP Lit) the props' colors are set on copies of.")]
        Material baseMaterial;
        [SerializeField, Tooltip("Ambient particle material (URP Particles/Unlit). None: made at run time.")]
        Material particleMaterial;

        EnvironmentCatalog catalog;
        IReadOnlyList<string> catalogProblems = new string[0];
        Color themeTint = Color.white;
        (string id, QualityTier tier, bool particles) built;
        bool hasBuilt;

        GameObject root;
        readonly Dictionary<string, Material> materials = new Dictionary<string, Material>(StringComparer.Ordinal);
        readonly List<Mesh> meshes = new List<Mesh>();
        readonly List<Renderer> renderers = new List<Renderer>();
        readonly List<(PropPlacement prop, Bounds bounds)> props = new List<(PropPlacement, Bounds)>();
        readonly List<ParticleSystem> ambient = new List<ParticleSystem>();

        public void Configure(TableView tableView, Light sunLight, VisualQualityApplier qualityApplier, Material material, Material particles = null)
        {
            table = tableView;
            sun = sunLight;
            quality = qualityApplier;
            baseMaterial = material;
            particleMaterial = particles;
        }

        public TextAsset CatalogAsset
        {
            get => catalogAsset;
            set
            {
                catalogAsset = value;
                catalog = null;
            }
        }

        /// <summary>The environments: the file's, else (none, or refused) the built-in ones.</summary>
        public EnvironmentCatalog Catalog
        {
            get
            {
                if (catalog != null) return catalog;
                catalogProblems = new string[0];
                if (catalogAsset != null)
                {
                    catalog = EnvironmentCatalog.Read(catalogAsset.text, out IReadOnlyList<string> problems);
                    catalogProblems = problems;
                    if (catalog == null) Debug.LogWarning("CubeHaul: environments.json refused, the built-in environments are used: " + string.Join("; ", problems));
                }
                return catalog ?? (catalog = EnvironmentCatalog.Builtin);
            }
        }

        /// <summary>Why the file was refused (empty when it was used, or there is none).</summary>
        public IReadOnlyList<string> CatalogProblems
        {
            get
            {
                _ = Catalog;
                return catalogProblems;
            }
        }

        /// <summary>Uses these environments (tests, tools).</summary>
        public void UseCatalog(EnvironmentCatalog environments)
        {
            catalog = environments ?? throw new ArgumentNullException(nameof(environments));
            catalogProblems = new string[0];
            hasBuilt = false;
        }

        /// <summary>Adds or replaces the prefab of an environment (null: the built props again).</summary>
        public void SetPrefab(string id, GameObject prefab)
        {
            for (int i = 0; i < prefabs.Length; i++)
                if (prefabs[i].Id == id)
                {
                    prefabs[i].Prefab = prefab;
                    hasBuilt = false;
                    return;
                }
            Array.Resize(ref prefabs, prefabs.Length + 1);
            prefabs[prefabs.Length - 1] = new EnvironmentPrefab { Id = id, Prefab = prefab };
            hasBuilt = false;
        }

        GameObject PrefabOf(string id)
        {
            foreach (EnvironmentPrefab p in prefabs)
                if (p.Id == id && p.Prefab != null) return p.Prefab;
            return null;
        }

        /// <summary>The id last asked for (a theme's; null: none), before falling back to the table.</summary>
        public string RequestedId { get; private set; }
        /// <summary>The environment shown, or null before the first.</summary>
        public EnvironmentDefinition Current { get; private set; }
        /// <summary>The quality level the environment was built for.</summary>
        public QualityTier BuiltTier => built.tier;
        /// <summary>How many times an environment was built (tests: the same one at the same quality is built once).</summary>
        public int Builds { get; private set; }
        /// <summary>The root of everything the environment made (null when nothing is shown).</summary>
        public Transform Root => root != null ? root.transform : null;
        /// <summary>The merged renderers (or the prefab's).</summary>
        public IReadOnlyList<Renderer> Renderers => renderers;
        /// <summary>Each built prop and its world bounds (before merging).</summary>
        public IReadOnlyList<(PropPlacement prop, Bounds bounds)> Props => props;
        /// <summary>Materials and meshes this view made and owns (destroyed with the environment).</summary>
        public int OwnedMaterials => materials.Count;
        public int OwnedMeshes => meshes.Count;
        /// <summary>The ambient particles alive at once (0: none).</summary>
        public int AmbientParticles => ambient.Sum(a => a != null ? a.main.maxParticles : 0);
        /// <summary>The ambient particle systems (one an area of <see cref="EnvironmentRules.AmbientAreas"/>).</summary>
        public IReadOnlyList<ParticleSystem> Ambient => ambient;

        /// <summary>The quality level's look: the applier's, else the current quality level's.</summary>
        public VisualProfile Profile
        {
            get
            {
                if (quality != null) return quality.Profile;
                int level = QualitySettings.GetQualityLevel();
                string[] names = QualitySettings.names;
                return VisualProfile.ForLevel(level >= 0 && level < names.Length ? names[level] : null);
            }
        }

        /// <summary>
        /// Shows the environment of this id (a theme's visual "environment"; null or unknown: the plain table), the
        /// table tinted by <paramref name="tableTint"/> too (the theme's own table tint).
        /// </summary>
        public void Show(string environmentId, Color tableTint)
        {
            RequestedId = environmentId;
            themeTint = tableTint;
            Current = Catalog.Resolve(environmentId);
            ApplyGround();
            ApplyLight(Current.Light);
            Refresh();
        }

        /// <summary>Builds the environment again if the quality level (or effects setting) changed since.</summary>
        public void Refresh()
        {
            if (Current == null) return;
            VisualProfile profile = Profile;
            var key = (Current.Id, profile.Tier, profile.HasParticles);
            if (hasBuilt && key == built) return;
            Build(profile);
            built = key;
            hasBuilt = true;
        }

        void LateUpdate() => Refresh();

        void OnDisable() => Clear(false);

        void OnDestroy() => Clear(false);

        void ApplyGround()
        {
            if (table == null) return;
            table.SetGround(Current.Ground);
            PaletteColor g = Current.GroundTint;
            table.SetTint(new Color(g.R / 255f * themeTint.r, g.G / 255f * themeTint.g, g.B / 255f * themeTint.b, 1));
        }

        void ApplyLight(EnvironmentLight l)
        {
            if (sun != null)
            {
                sun.color = ToColor(l.Sun);
                sun.intensity = (float)l.Intensity;
            }
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = ToColor(l.Sky);
            RenderSettings.ambientEquatorColor = ToColor(l.Equator);
            RenderSettings.ambientGroundColor = ToColor(l.Ground);
        }

        static Color ToColor(PaletteColor c) => new Color32(c.R, c.G, c.B, 255);

        /// <summary>Destroys everything the shown environment made (objects, merged meshes, materials).</summary>
        public void Clear() => Clear(true);

        /// <param name="detach">
        /// Takes the built objects out of sight and off the table at once (Destroy in Play mode waits for the end of the
        /// frame). Not while the table itself is being disabled or destroyed: Unity refuses to reparent then, and the
        /// objects go with the table anyway.
        /// </param>
        void Clear(bool detach)
        {
            if (root != null)
            {
                if (detach)
                {
                    root.SetActive(false);
                    root.transform.SetParent(null, false);
                }
                DestroyNow(root);
            }
            root = null;
            ambient.Clear();
            foreach (Mesh m in meshes) DestroyNow(m);
            meshes.Clear();
            foreach (Material m in materials.Values) DestroyNow(m);
            materials.Clear();
            renderers.Clear();
            props.Clear();
            hasBuilt = false;
        }

        void Build(VisualProfile profile)
        {
            Clear();
            Builds++;
            root = new GameObject("Environment " + Current.Id) { hideFlags = HideFlags.DontSave };
            root.transform.SetParent(transform, false);
            GameObject prefab = PrefabOf(Current.Id);
            if (prefab != null)
            {
                GameObject instance = Instantiate(prefab, root.transform, false);
                instance.SetActive(true);
                foreach (Renderer r in instance.GetComponentsInChildren<Renderer>(true))
                {
                    r.shadowCastingMode = profile.RealtimeShadows && (profile.SoftShadows || r.bounds.size.y >= EnvironmentRules.LargeProp * WorldMapper.UnitsPerDesign)
                        ? ShadowCastingMode.On : ShadowCastingMode.Off;
                    renderers.Add(r);
                }
            }
            else BuildProps(profile);
            BuildAmbient(profile);
        }

        Material MaterialFor(string color)
        {
            if (materials.TryGetValue(color, out Material m)) return m;
            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            m = baseMaterial != null ? new Material(baseMaterial) : new Material(lit != null ? lit : Shader.Find("Standard"));
            m.name = "Environment " + color;
            m.hideFlags = HideFlags.DontSave;
            m.mainTexture = null;
            if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", null);
            Color c = ToColor(EnvironmentPalette.Of(color));
            m.SetColor("_BaseColor", c);
            m.color = c;
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.12f);
            m.enableInstancing = true;
            materials.Add(color, m);
            return m;
        }

        void BuildProps(VisualProfile profile)
        {
            // Build every prop the quality level draws, then merge the parts by material and shadow setting.
            var groups = new Dictionary<(Material, bool), List<CombineInstance>>();
            var order = new List<(Material, bool)>();
            Matrix4x4 toRoot = root.transform.worldToLocalMatrix;
            foreach (PropPlacement p in Current.PropsFor(profile.Tier))
            {
                GameObject made = PropBuilder.Build(p, MaterialFor, root.transform);
                bool shadow = EnvironmentRules.CastsShadow(p, profile);
                Bounds bounds = default;
                bool first = true;
                foreach (MeshRenderer r in made.GetComponentsInChildren<MeshRenderer>())
                {
                    if (first) bounds = r.bounds;
                    else bounds.Encapsulate(r.bounds);
                    first = false;
                    var key = (r.sharedMaterial, shadow);
                    if (!groups.TryGetValue(key, out List<CombineInstance> list))
                    {
                        groups.Add(key, list = new List<CombineInstance>());
                        order.Add(key);
                    }
                    list.Add(new CombineInstance { mesh = r.GetComponent<MeshFilter>().sharedMesh, transform = toRoot * r.transform.localToWorldMatrix });
                }
                props.Add((p, bounds));
                // At once, also in Play mode: only the merged meshes stay.
                DestroyImmediate(made);
            }
            foreach ((Material material, bool shadow) key in order)
            {
                List<CombineInstance> parts = groups[key];
                var mesh = new Mesh { name = $"Environment {Current.Id} {key.material.name}", hideFlags = HideFlags.DontSave };
                int vertices = 0;
                foreach (CombineInstance c in parts) vertices += c.mesh.vertexCount;
                if (vertices > 65000) mesh.indexFormat = IndexFormat.UInt32;
                mesh.CombineMeshes(parts.ToArray(), true, true);
                meshes.Add(mesh);
                var go = new GameObject(key.material.name + (key.shadow ? " (shadows)" : ""), typeof(MeshFilter), typeof(MeshRenderer)) { hideFlags = HideFlags.DontSave };
                go.transform.SetParent(root.transform, false);
                go.GetComponent<MeshFilter>().sharedMesh = mesh;
                var r = go.GetComponent<MeshRenderer>();
                r.sharedMaterial = key.material;
                r.shadowCastingMode = key.shadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
                r.receiveShadows = true;
                r.lightProbeUsage = LightProbeUsage.Off;
                r.reflectionProbeUsage = ReflectionProbeUsage.Off;
                renderers.Add(r);
            }
        }

        void BuildAmbient(VisualProfile profile)
        {
            int count = EnvironmentRules.AmbientParticles(Current, profile);
            IReadOnlyList<RectD> areas = EnvironmentRules.AmbientAreas;
            // The count shared out among the areas (the first ones take the remainder).
            for (int i = 0; i < areas.Count; i++)
            {
                int share = count / areas.Count + (i < count % areas.Count ? 1 : 0);
                if (share > 0) BuildAmbient(areas[i], share);
            }
        }

        void BuildAmbient(RectD area, int count)
        {
            var go = new GameObject("Ambient " + Current.Ambient) { hideFlags = HideFlags.DontSave };
            go.transform.SetParent(root.transform, false);
            double midHeight = (EnvironmentRules.AmbientMinHeight + EnvironmentRules.AmbientMaxHeight) / 2;
            go.transform.localPosition = WorldMapper.FromDesign(area.CenterX, area.CenterY, midHeight);
            var system = go.AddComponent<ParticleSystem>();
            ambient.Add(system);
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            float u = WorldMapper.UnitsPerDesign;
            float life = (float)EnvironmentRules.AmbientLifetime;
            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = false;
            main.loop = true;
            main.prewarm = true;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = count;
            main.startLifetime = life;
            // Speeds so a particle drifts at most AmbientDrift across the ground in its life (the rules' margin).
            float fastest = (float)(EnvironmentRules.AmbientDrift / EnvironmentRules.AmbientLifetime) * u;
            main.startSpeed = new ParticleSystem.MinMaxCurve(fastest * 0.3f, fastest);
            main.startSize = new ParticleSystem.MinMaxCurve(2.2f * u, 4f * u);
            main.startRotation = new ParticleSystem.MinMaxCurve(0, Mathf.PI * 2);
            main.gravityModifier = 0;
            main.startColor = AmbientColors(Current.Ambient);
            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = count / life;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3((float)area.Width * u, (float)(EnvironmentRules.AmbientMaxHeight - EnvironmentRules.AmbientMinHeight) * u, (float)area.Height * u);
            shape.randomDirectionAmount = 1;
            ParticleSystem.ColorOverLifetimeModule fade = system.colorOverLifetime;
            fade.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(0.85f, 0.2f), new GradientAlphaKey(0.85f, 0.8f), new GradientAlphaKey(0, 1) });
            fade.color = g;
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.sharedMaterial = particleMaterial != null ? particleMaterial : RuntimeParticleMaterial();
            system.Play();
        }

        static ParticleSystem.MinMaxGradient AmbientColors(AmbientKind kind)
        {
            switch (kind)
            {
                case AmbientKind.Leaves: return new ParticleSystem.MinMaxGradient(ToColor(EnvironmentPalette.Of("leaf")), ToColor(EnvironmentPalette.Of("savanna")));
                case AmbientKind.Petals: return new ParticleSystem.MinMaxGradient(ToColor(EnvironmentPalette.Of("petalPink")), ToColor(EnvironmentPalette.Of("petalWhite")));
                case AmbientKind.Snow: return new ParticleSystem.MinMaxGradient(ToColor(EnvironmentPalette.Of("snow")), ToColor(EnvironmentPalette.Of("ice")));
                case AmbientKind.Bubbles: return new ParticleSystem.MinMaxGradient(ToColor(EnvironmentPalette.Of("glass")), ToColor(EnvironmentPalette.Of("snow")));
                case AmbientKind.Confetti: return new ParticleSystem.MinMaxGradient(ToColor(EnvironmentPalette.Of("rose")), ToColor(EnvironmentPalette.Of("paintYellow")));
                default: return new ParticleSystem.MinMaxGradient(ToColor(EnvironmentPalette.Of("paper")), ToColor(EnvironmentPalette.Of("petalYellow")));
            }
        }

        static Material runtimeParticles;

        static Material RuntimeParticleMaterial()
        {
            if (runtimeParticles != null) return runtimeParticles;
            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Sprites/Default");
            runtimeParticles = new Material(shader) { name = "CubeHaul Ambient Particles", hideFlags = HideFlags.DontSave };
            Trucks.TruckModelBuilder.MakeTransparent(runtimeParticles, Color.white);
            return runtimeParticles;
        }

        static void DestroyNow(UnityEngine.Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) Destroy(o);
            else DestroyImmediate(o);
        }
    }
}
