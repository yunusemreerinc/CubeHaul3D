using CubeHaul.Gameplay.Visual;
using UnityEngine;
using UnityEngine.Rendering;

namespace CubeHaul.Presentation.Scenery
{
    /// <summary>
    /// The wooden table the board stands on (Task 18, docs/VISUALS.md): a large plane just under the board, covering
    /// everything the camera sees around it, with <see cref="WoodPattern"/>'s planks (made in code, no texture asset)
    /// running up the screen, about 60 design units apart like cube-hunt's. It takes the board's shadow. A theme
    /// environment (Task 39, docs/ENVIRONMENTS.md) may lay another ground on it (<see cref="SetGround"/>: grass, tiles):
    /// the one texture is made again and the old one destroyed, so changing themes never piles textures up.
    /// </summary>
    [ExecuteAlways]
    public sealed class TableView : MonoBehaviour
    {
        /// <summary>
        /// The table's extent, design units (y down): far past the screen on every side, whatever the window's shape
        /// (a wide editor Game view shows much more than a phone does). One quad, so the size costs nothing.
        /// </summary>
        public const float Left = -8000, Right = 8420, Top = -8000, Bottom = 9000;
        /// <summary>Design units per texture repeat (four planks of 60).</summary>
        public const float Repeat = 240;
        const int TextureSize = 256;

        [SerializeField, Tooltip("Base material (URP Lit); the wood texture is set on a copy.")]
        Material baseMaterial;

        GameObject plane;
        Mesh mesh;
        Material material;
        Texture2D texture;

        Color tint = Color.white;
        GroundKind ground = GroundKind.Wood;

        /// <summary>The ground the table shows (Task 39; wood: cube-hunt's planks).</summary>
        public GroundKind Ground => ground;

        /// <summary>Lays another ground on the table (Task 39): its texture is made again, the old one destroyed.</summary>
        public void SetGround(GroundKind kind)
        {
            if (kind == ground) return;
            ground = kind;
            if (material == null) return;
            Texture2D old = texture;
            texture = MakeTexture(ground);
            material.SetTexture("_BaseMap", texture);
            material.mainTexture = texture;
            DestroyNow(old);
        }

        public Renderer Renderer => plane != null ? plane.GetComponent<Renderer>() : null;

        /// <summary>The wood's tint (a theme's table tint, Task 20; white: as it is).</summary>
        public Color Tint => tint;

        public void SetTint(Color color)
        {
            tint = color;
            if (material == null) return;
            material.SetColor("_BaseColor", color);
            material.color = color;
        }
        public Texture2D Texture => texture;

        public Material BaseMaterial
        {
            get => baseMaterial;
            set => baseMaterial = value;
        }

        void OnEnable() => Build();

        void OnDisable()
        {
            DestroyNow(plane);
            DestroyNow(mesh);
            DestroyNow(material);
            DestroyNow(texture);
            plane = null;
        }

        void Build()
        {
            if (plane != null) return;
            texture = MakeTexture(ground);

            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            material = baseMaterial != null ? new Material(baseMaterial) : new Material(lit != null ? lit : Shader.Find("Standard"));
            material.name = "Table Wood";
            material.hideFlags = HideFlags.DontSave;
            material.SetColor("_BaseColor", tint);
            material.color = tint;
            material.SetTexture("_BaseMap", texture);
            material.mainTexture = texture;
            material.SetFloat("_Smoothness", 0.18f);

            // One quad on the ground, just under the board (whose box starts at height 0); UVs in texture repeats.
            Vector3 a = WorldMapper.FromDesign(Left, Bottom, -0.4), b = WorldMapper.FromDesign(Right, Top, -0.4);
            float u = (Right - Left) / Repeat, v = (Bottom - Top) / Repeat;
            mesh = new Mesh { name = "Table", hideFlags = HideFlags.DontSave };
            mesh.vertices = new[] { new Vector3(a.x, a.y, a.z), new Vector3(a.x, a.y, b.z), new Vector3(b.x, a.y, b.z), new Vector3(b.x, a.y, a.z) };
            mesh.normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up };
            mesh.uv = new[] { new Vector2(0, 0), new Vector2(0, v), new Vector2(u, v), new Vector2(u, 0) };
            mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            mesh.RecalculateBounds();

            plane = new GameObject("Table", typeof(MeshFilter), typeof(MeshRenderer)) { hideFlags = HideFlags.DontSave };
            plane.transform.SetParent(transform, false);
            plane.GetComponent<MeshFilter>().sharedMesh = mesh;
            var r = plane.GetComponent<MeshRenderer>();
            r.sharedMaterial = material;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = true;
            r.lightProbeUsage = LightProbeUsage.Off;
            r.reflectionProbeUsage = ReflectionProbeUsage.Off;
        }

        static Texture2D MakeTexture(GroundKind kind)
        {
            var t = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, true) { name = kind == GroundKind.Wood ? "Wood" : kind.ToString(), hideFlags = HideFlags.DontSave };
            t.wrapMode = TextureWrapMode.Repeat;
            t.filterMode = FilterMode.Bilinear;
            t.anisoLevel = 2;
            // Only the top mip level's pixels; Apply makes the smaller levels. (LoadRawTextureData would want every level's
            // data for a mipmapped texture, and throws on one level's worth.)
            t.SetPixelData(GroundPattern.Pixels(kind, TextureSize), 0);
            t.Apply(true, true);
            return t;
        }

        static void DestroyNow(Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) Destroy(o);
            else DestroyImmediate(o);
        }
    }
}
