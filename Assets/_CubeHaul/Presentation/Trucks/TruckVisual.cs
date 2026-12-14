using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace CubeHaul.Presentation.Trucks
{
    /// <summary>
    /// The look of a truck (Task 14, docs/TRUCKS.md), and the only thing the game needs from a truck model: which
    /// renderers take the crate's color, which take a darker shade of it, the cargo cube, and the wheels to spin.
    /// A new model (an artist's FBX, say) replaces the placeholder by putting this on its root and filling these in:
    /// the model faces +Z, its origin on the ground between the wheels, one unit = one design unit (21.4 long).
    ///
    /// In Play mode the parts that never move on their own (everything but the wheels, the cargo cube and the blob
    /// shadow) are merged, the first time the truck is painted, into one mesh with one submesh per material: one
    /// renderer and one shadow caster instead of about twenty, so a board full of trucks stays cheap to draw. The
    /// parts stay where they are (their renderers off), so the model's structure and its paint lists are unchanged.
    /// </summary>
    public sealed class TruckVisual : MonoBehaviour
    {
        [SerializeField, Tooltip("Painted in the crate's color (cabin, hood, bed sides).")]
        Renderer[] paint = new Renderer[0];
        [SerializeField, Tooltip("Painted in a darker shade of it (chassis, bed floor).")]
        Renderer[] trim = new Renderer[0];
        [SerializeField, Tooltip("The cube it carries home; shown only with cargo, in the crate's color.")]
        Renderer cargo;
        [SerializeField] Transform[] wheels = new Transform[0];
        [SerializeField, Min(0.01f), Tooltip("Wheel radius, model units, for spinning them as the truck drives.")]
        float wheelRadius = 2.2f;
        [SerializeField, Tooltip("Painted in a lighter tint of the crate's color (roof, bed rim). Optional.")]
        Renderer[] accent = new Renderer[0];
        [SerializeField, Tooltip("A soft dark patch under the truck, shown when there are no realtime shadows. Optional.")]
        Renderer blobShadow;
        [SerializeField, Tooltip("Which TruckModelBuilder design made it (the scene builder rebuilds an older prefab).")]
        int modelVersion;
        [SerializeField, Tooltip("The truck model (Task 38, TruckModels: classic, mini, retro, offroad, electric, hauler). Empty: classic.")]
        string model;

        enum Role : byte { Paint, Trim, Accent, Fixed }

        MeshRenderer merged;
        Mesh mergedMesh;
        Material[] mergedMaterials;
        Role[] mergedRoles;
        bool mergeTried;
        double lastOdometer;
        Vector3 cargoScale;
        bool cargoScaleKnown;
        GameObject wildMark;

        public Renderer[] Paint => paint;
        public Renderer[] Trim => trim;
        public Renderer Cargo => cargo;
        public Transform[] Wheels => wheels;
        public Renderer[] Accent => accent;
        public Renderer BlobShadow => blobShadow;
        public int ModelVersion => modelVersion;
        /// <summary>The truck model it is (Task 38, docs/TRUCK_SKINS.md); "classic" for a prefab made before skins.</summary>
        public string Model => string.IsNullOrEmpty(model) ? Gameplay.Garage.TruckModels.Classic : model;

        /// <summary>The merged body (Play mode, once painted), or null.</summary>
        public MeshRenderer MergedBody => merged;

        /// <summary>The parts merged into <see cref="MergedBody"/> (their renderers are off).</summary>
        public int MergedPartCount { get; private set; }

        /// <summary>Sets every part (used by the model builder).</summary>
        public void Configure(Renderer[] paintParts, Renderer[] trimParts, Renderer cargoCube, Transform[] wheelParts, float radius)
        {
            paint = paintParts;
            trim = trimParts;
            cargo = cargoCube;
            wheels = wheelParts;
            wheelRadius = radius;
        }

        /// <summary>The Task 18 parts: accent renderers, the blob shadow, and the design version.</summary>
        public void ConfigureLook(Renderer[] accentParts, Renderer shadow, int version)
        {
            accent = accentParts ?? new Renderer[0];
            blobShadow = shadow;
            modelVersion = version;
        }

        /// <summary>Names the truck model it is (used by the model builder).</summary>
        public void ConfigureModel(string modelId) => model = modelId;

        /// <summary>Colors the truck: shared materials per color, so trucks of one color batch together.</summary>
        public void SetPaint(Material paintMaterial, Material trimMaterial, Material accentMaterial = null)
        {
            if (Application.isPlaying) EnsureMerged();
            if (merged != null)
            {
                for (int k = 0; k < mergedRoles.Length; k++)
                {
                    if (mergedRoles[k] == Role.Paint) mergedMaterials[k] = paintMaterial;
                    else if (mergedRoles[k] == Role.Trim) mergedMaterials[k] = trimMaterial;
                    else if (mergedRoles[k] == Role.Accent && accentMaterial != null) mergedMaterials[k] = accentMaterial;
                }
                merged.sharedMaterials = mergedMaterials;
            }
            foreach (Renderer r in paint) if (r != null) r.sharedMaterial = paintMaterial;
            foreach (Renderer r in trim) if (r != null) r.sharedMaterial = trimMaterial;
            if (accentMaterial != null)
                foreach (Renderer r in accent) if (r != null) r.sharedMaterial = accentMaterial;
            if (cargo != null) cargo.sharedMaterial = paintMaterial;
        }

        /// <summary>The cargo cube looks like the board's cubes (same mesh and material).</summary>
        public void SetCargoLook(Mesh mesh, Material material)
        {
            if (cargo == null) return;
            var filter = cargo.GetComponent<MeshFilter>();
            if (mesh != null && filter != null && filter.sharedMesh != mesh) filter.sharedMesh = mesh;
            if (material != null) cargo.sharedMaterial = material;
        }

        /// <summary>The cube settling into the bed: a little bigger as it lands, back to size (1 = at rest).</summary>
        public void SetCargoSettle(float scale)
        {
            if (cargo == null) return;
            if (!cargoScaleKnown)
            {
                cargoScale = cargo.transform.localScale;
                cargoScaleKnown = true;
            }
            cargo.transform.localScale = new Vector3(cargoScale.x * scale, cargoScale.y / Mathf.Max(0.01f, scale), cargoScale.z * scale);
        }

        /// <summary>
        /// The Wild Truck's mark (Task 34, docs/WILD_TRUCK.md): a gold diamond over the cab, so a truck the player
        /// sent stands out from the rule trucks. Made the first time it is needed (in this <paramref name="material"/>,
        /// shared), hidden with null; the pool reuses it.
        /// </summary>
        public void SetWild(Material material)
        {
            if (material == null)
            {
                if (wildMark != null && wildMark.activeSelf) wildMark.SetActive(false);
                return;
            }
            if (wildMark == null)
            {
                wildMark = GameObject.CreatePrimitive(PrimitiveType.Cube);
                wildMark.name = "Wild Mark";
                var collider = wildMark.GetComponent<Collider>();
                if (collider != null)
                {
                    if (Application.isPlaying) Destroy(collider);
                    else DestroyImmediate(collider);
                }
                wildMark.transform.SetParent(transform, false);
                wildMark.transform.localPosition = WildMarkAt;
                wildMark.transform.localScale = new Vector3(4.2f, 4.2f, 4.2f);
                wildMark.transform.localRotation = Quaternion.Euler(45f, 0f, 45f);
                var r = wildMark.GetComponent<Renderer>();
                r.shadowCastingMode = ShadowCastingMode.Off;
                // Made at rest: it takes the body's pose now.
                if (merged != null && (posePitch != 0 || poseLift != 0))
                    Lean(wildMark.transform, ref markRest, Quaternion.Euler(posePitch * Mathf.Rad2Deg, 0f, 0f), new Vector3(0f, wheelRadius, 0f), poseLift);
            }
            wildMark.GetComponent<Renderer>().sharedMaterial = material;
            if (!wildMark.activeSelf) wildMark.SetActive(true);
        }

        /// <summary>Where the Wild Truck's mark floats, model units: over the cab.</summary>
        public static readonly Vector3 WildMarkAt = new Vector3(0f, 19f, 4f);

        /// <summary>The Wild Truck's mark is showing.</summary>
        public bool WildMarkShown => wildMark != null && wildMark.activeSelf;
        public Transform WildMark => wildMark != null ? wildMark.transform : null;

        /// <summary>
        /// How the body sits on its wheels (Task 40, TruckFeel, docs/FEEL.md): pitched by <paramref name="pitch"/>
        /// radians (+: nose down) about the axles' height and raised by <paramref name="lift"/> model units. The merged
        /// body, the cargo cube and the Wild Truck's mark move; the wheels and the blob shadow stay on the road. Only on a
        /// merged body (Play mode); 0, 0 puts it back.
        /// </summary>
        public void SetBodyPose(float pitch, float lift)
        {
            if (merged == null || (pitch == posePitch && lift == poseLift)) return;
            posePitch = pitch;
            poseLift = lift;
            Quaternion turn = Quaternion.Euler(pitch * Mathf.Rad2Deg, 0f, 0f);
            Vector3 pivot = new Vector3(0f, wheelRadius, 0f);
            Lean(merged.transform, ref bodyRest, turn, pivot, lift);
            if (cargo != null) Lean(cargo.transform, ref cargoRest, turn, pivot, lift);
            if (wildMark != null) Lean(wildMark.transform, ref markRest, turn, pivot, lift);
        }

        /// <summary>The body's pitch and lift now (0, 0 at rest).</summary>
        public Vector2 BodyPose => new Vector2(posePitch, poseLift);

        struct Rest
        {
            public bool Known;
            public Vector3 Position;
            public Quaternion Rotation;
            /// <summary>The part's parent in the truck's own space (a cargo cube sits in the model's bed group).</summary>
            public Vector3 ParentPosition;
            public Quaternion ParentRotation;
            public float ParentScale;
        }

        float posePitch, poseLift;
        Rest bodyRest, cargoRest, markRest;

        void Lean(Transform t, ref Rest rest, Quaternion turn, Vector3 pivot, float lift)
        {
            if (!rest.Known)
            {
                rest.Known = true;
                rest.Position = t.localPosition;
                rest.Rotation = t.localRotation;
                Matrix4x4 parent = t.parent == null || t.parent == transform ? Matrix4x4.identity : LocalMatrix(t.parent);
                rest.ParentPosition = parent.GetColumn(3);
                rest.ParentRotation = parent.rotation;
                rest.ParentScale = Mathf.Max(1e-4f, parent.lossyScale.x);
            }
            // The turn about the pivot and the lift, in the truck's space, said in the parent's.
            Quaternion back = Quaternion.Inverse(rest.ParentRotation);
            Vector3 at = back * (pivot - rest.ParentPosition) / rest.ParentScale;
            Quaternion turnHere = back * turn * rest.ParentRotation;
            t.localPosition = at + turnHere * (rest.Position - at) + back * Vector3.up * (lift / rest.ParentScale);
            t.localRotation = turnHere * rest.Rotation;
        }

        public void SetBlobShadow(bool shown)
        {
            if (blobShadow != null && blobShadow.gameObject.activeSelf != shown) blobShadow.gameObject.SetActive(shown);
        }

        public void SetCargo(bool loaded)
        {
            if (cargo != null && cargo.gameObject.activeSelf != loaded) cargo.gameObject.SetActive(loaded);
        }

        /// <summary>Turns the wheels by the distance driven since the last call, in model units.</summary>
        public void Roll(double odometer, float modelUnitsPerDesignUnit = 1f)
        {
            double d = (odometer - lastOdometer) * modelUnitsPerDesignUnit;
            lastOdometer = odometer;
            if (d <= 0) return;
            float degrees = (float)(d / wheelRadius * Mathf.Rad2Deg);
            foreach (Transform w in wheels)
                if (w != null) w.Rotate(Vector3.right, degrees, Space.Self);
        }

        public void ResetWheels() => lastOdometer = 0;

        void OnDestroy()
        {
            if (mergedMesh == null) return;
            if (Application.isPlaying) Destroy(mergedMesh);
            else DestroyImmediate(mergedMesh);
        }

        /// <summary>Merges the still parts into one renderer (once; see the class notes).</summary>
        void EnsureMerged()
        {
            if (mergeTried) return;
            mergeTried = true;
            var parts = new List<MeshRenderer>();
            foreach (MeshRenderer r in GetComponentsInChildren<MeshRenderer>(true))
            {
                if (r == cargo || r == blobShadow || !r.enabled || !r.gameObject.activeSelf || OnAWheel(r.transform)) continue;
                var f = r.GetComponent<MeshFilter>();
                if (f == null || f.sharedMesh == null || f.sharedMesh.subMeshCount != 1 || r.sharedMaterials.Length != 1) continue;
                parts.Add(r);
            }
            if (parts.Count < 2) return;

            // One group per role (the colors change per truck) and per fixed material (glass, lights, ...).
            var roles = new List<Role>();
            var materials = new List<Material>();
            var groups = new List<List<CombineInstance>>();
            foreach (MeshRenderer r in parts)
            {
                Role role = RoleOf(r);
                Material m = r.sharedMaterial;
                int g = -1;
                for (int k = 0; k < roles.Count && g < 0; k++)
                    if (roles[k] == role && (role != Role.Fixed || materials[k] == m)) g = k;
                if (g < 0)
                {
                    g = roles.Count;
                    roles.Add(role);
                    materials.Add(m);
                    groups.Add(new List<CombineInstance>());
                }
                groups[g].Add(new CombineInstance { mesh = r.GetComponent<MeshFilter>().sharedMesh, transform = LocalMatrix(r.transform) });
            }
            var submeshes = new CombineInstance[groups.Count];
            var pieces = new List<Mesh>();
            for (int g = 0; g < groups.Count; g++)
            {
                var piece = new Mesh { hideFlags = HideFlags.DontSave };
                piece.CombineMeshes(groups[g].ToArray(), true, true);
                pieces.Add(piece);
                submeshes[g] = new CombineInstance { mesh = piece, transform = Matrix4x4.identity };
            }
            mergedMesh = new Mesh { name = "Truck Body (merged)", hideFlags = HideFlags.DontSave };
            mergedMesh.CombineMeshes(submeshes, false, false);
            foreach (Mesh piece in pieces) Destroy(piece);

            var go = new GameObject("Merged Body", typeof(MeshFilter), typeof(MeshRenderer)) { hideFlags = HideFlags.DontSave, layer = gameObject.layer };
            go.transform.SetParent(transform, false);
            go.GetComponent<MeshFilter>().sharedMesh = mergedMesh;
            merged = go.GetComponent<MeshRenderer>();
            merged.shadowCastingMode = parts[0].shadowCastingMode;
            merged.receiveShadows = parts[0].receiveShadows;
            mergedRoles = roles.ToArray();
            mergedMaterials = materials.ToArray();
            merged.sharedMaterials = mergedMaterials;
            foreach (MeshRenderer r in parts) r.enabled = false;
            MergedPartCount = parts.Count;
        }

        Role RoleOf(Renderer r)
        {
            if (System.Array.IndexOf(paint, r) >= 0) return Role.Paint;
            if (System.Array.IndexOf(trim, r) >= 0) return Role.Trim;
            if (System.Array.IndexOf(accent, r) >= 0) return Role.Accent;
            return Role.Fixed;
        }

        bool OnAWheel(Transform t)
        {
            foreach (Transform w in wheels)
                if (w != null && t.IsChildOf(w)) return true;
            return false;
        }

        /// <summary>A part's placement in the truck's own space, from its local transforms (whatever the truck's scale now).</summary>
        Matrix4x4 LocalMatrix(Transform part)
        {
            Matrix4x4 m = Matrix4x4.identity;
            for (Transform t = part; t != null && t != transform; t = t.parent)
                m = Matrix4x4.TRS(t.localPosition, t.localRotation, t.localScale) * m;
            return m;
        }
    }
}
