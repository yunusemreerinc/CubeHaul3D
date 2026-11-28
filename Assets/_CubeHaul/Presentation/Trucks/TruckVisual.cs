using UnityEngine;

namespace CubeHaul.Presentation.Trucks
{
    /// <summary>
    /// The look of a truck (Task 14, docs/TRUCKS.md), and the only thing the game needs from a truck model: which
    /// renderers take the crate's color, which take a darker shade of it, the cargo cube, and the wheels to spin.
    /// A new model (an artist's FBX, say) replaces the placeholder by putting this on its root and filling these in:
    /// the model faces +Z, its origin on the ground between the wheels, one unit = one design unit (21.4 long).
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

        double lastOdometer;
        Vector3 cargoScale;
        bool cargoScaleKnown;

        public Renderer[] Paint => paint;
        public Renderer[] Trim => trim;
        public Renderer Cargo => cargo;
        public Transform[] Wheels => wheels;
        public Renderer[] Accent => accent;
        public Renderer BlobShadow => blobShadow;
        public int ModelVersion => modelVersion;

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

        /// <summary>Colors the truck: shared materials per color, so trucks of one color batch together.</summary>
        public void SetPaint(Material paintMaterial, Material trimMaterial, Material accentMaterial = null)
        {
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
    }
}
