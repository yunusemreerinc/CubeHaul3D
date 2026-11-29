using System.Collections.Generic;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Visual;
using CubeHaul.Gameplay.Layout;
using CubeHaul.Levels;
using UnityEngine;
using UnityEngine.Rendering;

namespace CubeHaul.Presentation.Grid
{
    /// <summary>
    /// The 3D cube field (Task 12, docs/GRID_VIEW.md): one cube per non-empty cell of the level's picture, in its palette
    /// color, on cube-hunt's cell grid. The game is followed only through cell indices (<see cref="CubeField"/>): a claimed
    /// cube stays, a collected one is released to the <see cref="CubePool"/>. No physics: there are no colliders, and
    /// nothing is decided by collisions.
    ///
    /// Rendering: cubes share one mesh and one material per palette color (GPU instancing enabled); the cube GameObjects
    /// come from a pool and are reused between levels. In Play mode the cubes on the board are drawn with GPU instancing,
    /// one instanced draw per palette color (and one per color in the shadow map) instead of one per cube: their own
    /// renderers are kept but switched off (<c>forceRenderingOff</c>), so the GameObjects, their places and their
    /// materials stay what the rest of the game and the tests read. A cube a truck takes (<see cref="TakeCube"/>)
    /// leaves the instanced set and is drawn by its own renderer while it flies into the bed.
    ///
    /// Beds: under each cube lies a flat square the size of its cell in a darker tone of its color
    /// (<see cref="CubeField.BedColor"/>), so the gaps between cubes read as seams instead of light stripes of board.
    /// One mesh per palette color; a bed goes when its cube leaves the cell (taken by a truck, or collected).
    /// </summary>
    [ExecuteAlways]
    public sealed class GridPresenter : MonoBehaviour
    {
        /// <summary>Top of the board the cubes stand on, design units (LayoutPreview's board box).</summary>
        public const float BoardTop = 2f;
        /// <summary>How far the beds lie above the board, design units: just enough never to fight with its top.</summary>
        public const float BedLift = 0.1f;

        [SerializeField, Tooltip("Shows this level of the library when enabled (and in the Editor).")]
        LevelLibrary library;
        [SerializeField, Min(0)] int levelIndex;
        [SerializeField, Tooltip("Base material for the cubes (URP Lit, GPU instancing); one copy per palette color.")]
        Material cubeMaterial;
        [SerializeField, Range(0f, 0.4f), Tooltip("Gap between neighbouring cubes, as a share of the cell.")]
        float gap = 0.1f;
        [SerializeField, Tooltip("Flat palette colors without lighting (tests, color checks).")]
        bool unlit;

        readonly List<int> changed = new List<int>();
        CubeField field;
        GameObject[] cubes = new GameObject[0];
        Material[] materials = new Material[0];
        CubePool pool;
        Transform cubeRoot;
        Mesh mesh;
        // Color symbols (Task 23): a flat symbol on each cube's top, one instanced draw per color, in dark or light ink.
        bool showSymbols;
        Mesh[] symbolMeshes = new Mesh[0];
        Material inkDark, inkLight;
        Matrix4x4[][] symbolInstances = new Matrix4x4[0][];
        RenderParams[] symbolParams = new RenderParams[0];
        static readonly Matrix4x4 SymbolOnTop = Matrix4x4.TRS(new Vector3(0, 0.505f, 0), Quaternion.identity, new Vector3(0.74f, 1, 0.74f));
        Board board;
        Transform bedRoot;
        GameObject[] bedObjects = new GameObject[0];
        Mesh[] bedMeshes = new Mesh[0];
        Vector3[][] bedVertices = new Vector3[0][];
        Material[] bedMaterials = new Material[0];
        bool[] bedDirty = new bool[0];
        /// <summary>Per cell: its bed's quad in its color's mesh, or -1 (no bed).</summary>
        int[] bedQuad = new int[0];
        // Instanced drawing (Play mode): per palette color, the board's cubes' matrices.
        const int InstanceChunk = 500;
        bool instanced, instancesDirty;
        Matrix4x4[][] instances = new Matrix4x4[0][];
        int[] instanceCounts = new int[0];
        RenderParams[] instanceParams = new RenderParams[0];

        public CubeField Field => field;
        public CubePool Pool => pool;
        public Board BoundBoard => board;

        public LevelLibrary Library
        {
            get => library;
            set => library = value;
        }

        public Material CubeMaterial
        {
            get => cubeMaterial;
            set => cubeMaterial = value;
        }

        public bool Unlit
        {
            get => unlit;
            set => unlit = value;
        }

        /// <summary>The cubes' mesh (rounded), shared with the cargo cube in the trucks' beds.</summary>
        public Mesh CubeMeshShared => mesh;

        /// <summary>The material of a palette color's cubes, or null.</summary>
        public Material MaterialOf(int color) => color >= 0 && color < materials.Length ? materials[color] : null;

        /// <summary>The material of the beds under a palette color's cubes, or null.</summary>
        public Material BedMaterialOf(int color) => color >= 0 && color < bedMaterials.Length ? bedMaterials[color] : null;

        /// <summary>The mesh of the beds under a palette color's cubes (a taken cube's bed is collapsed to a point), or null.</summary>
        public Mesh BedMeshOf(int color) => color >= 0 && color < bedMeshes.Length ? bedMeshes[color] : null;

        /// <summary>A symbol on every cube for its color (Task 23); drawn in Play mode, with the instanced cubes.</summary>
        public bool ShowSymbols
        {
            get => showSymbols;
            set
            {
                if (showSymbols == value) return;
                showSymbols = value;
                instancesDirty = true;
            }
        }

        /// <summary>Symbol draws issued in the last frame.</summary>
        public int SymbolDraws { get; private set; }

        /// <summary>Symbols drawn in the last frame (one per cube on the board with symbols on).</summary>
        public int SymbolCount { get; private set; }

        /// <summary>The mesh of color <paramref name="color"/>'s symbol (tests), or null.</summary>
        public Mesh SymbolMeshOf(int color) => color >= 0 && color < symbolMeshes.Length ? symbolMeshes[color] : null;

        /// <summary>True when the board's cubes are drawn instanced (Play mode) rather than by their own renderers.</summary>
        public bool DrawsInstanced => instanced;

        /// <summary>Cubes in the instanced draws now (refreshed each frame).</summary>
        public int InstancedCount { get; private set; }

        /// <summary>Instanced draws issued in the last frame (the shadow map's come on top).</summary>
        public int InstancedDraws { get; private set; }

        /// <summary>Whether the cell has a bed under it: exactly while its cube is on the board.</summary>
        public bool HasBed(int cell) => cell >= 0 && cell < bedQuad.Length && bedQuad[cell] >= 0;

        /// <summary>Side of a cube, design units.</summary>
        public float CubeSize => field == null ? 0f : (float)(field.CellSize * (1 - gap));

        void OnEnable()
        {
            if (field == null && library != null)
            {
                LevelRepository repo = library.Load();
                if (!repo.HasErrors && repo.Count > 0) Show(repo.GetAt(Mathf.Clamp(levelIndex, 0, repo.Count - 1)).Picture);
            }
        }

        void OnDisable()
        {
            Clear();
            pool?.DestroyAll();
            pool = null;
            DestroyNow(mesh);
            mesh = null;
            if (cubeRoot != null) DestroyNow(cubeRoot.gameObject);
            cubeRoot = null;
            if (bedRoot != null) DestroyNow(bedRoot.gameObject);
            bedRoot = null;
            DestroyNow(inkDark);
            DestroyNow(inkLight);
            inkDark = inkLight = null;
        }

        void LateUpdate()
        {
            if (board != null) SyncNow();
            FlushBeds();
            DrawInstanced();
        }

        /// <summary>Shows a picture's cubes, all present. Any game previously bound is unbound.</summary>
        public void Show(PictureDefinition picture)
        {
            Clear();
            EnsurePool();
            field = new CubeField(picture);
            materials = new Material[field.Palette.Length];
            for (int c = 0; c < materials.Length; c++) materials[c] = MaterialFor(field.Palette[c]);
            cubes = new GameObject[field.CellCount];
            instanced = Application.isPlaying;
            float size = CubeSize;
            Vector3 scale = Vector3.one * (size * WorldMapper.UnitsPerDesign);
            for (int i = 0; i < field.CellCount; i++)
            {
                if (!field.IsVisible(i)) continue;
                GameObject go = pool.Get("Cube " + i, materials[field.ColorOf(i)]);
                (double x, double y) = field.DesignCenter(i);
                go.transform.localPosition = WorldMapper.FromDesign(x, y, BoardTop + size / 2);
                go.transform.localRotation = Quaternion.identity;
                go.transform.localScale = scale;
                go.GetComponent<MeshRenderer>().forceRenderingOff = instanced;
                cubes[i] = go;
            }
            BuildBeds();
            BuildInstances();
        }

        /// <summary>Follows this board from now on: every frame, cubes of cells it has emptied go; claimed ones stay.</summary>
        public void Bind(Board gameBoard)
        {
            board = gameBoard;
            if (board != null) SyncNow();
        }

        /// <summary>Applies the board's changes now. Returns how many cells changed.</summary>
        public int SyncNow()
        {
            if (field == null || board == null) return 0;
            changed.Clear();
            int n = field.Sync(board, changed);
            for (int k = 0; k < changed.Count; k++)
            {
                int cell = changed[k];
                if (field.StateOf(cell) != CubeState.Empty) continue; // claimed: the cube stays where it is
                if (cubes[cell] == null) continue; // taken by its truck (TakeCube)
                pool.Release(cubes[cell]);
                cubes[cell] = null;
                HideBed(cell);
                instancesDirty = true;
            }
            FlushBeds();
            return n;
        }

        /// <summary>The cube shown for this cell, or null (empty cell, or already collected).</summary>
        public GameObject CubeAt(int cell) => field != null && cell >= 0 && cell < cubes.Length ? cubes[cell] : null;

        /// <summary>
        /// Hands this cell's cube over, e.g. to the truck loading it (Task 15): from now on the caller moves it, and gives
        /// it back with <see cref="ReturnCube"/>. Null when the cell has no cube shown.
        /// </summary>
        public GameObject TakeCube(int cell)
        {
            GameObject go = CubeAt(cell);
            if (go != null)
            {
                cubes[cell] = null;
                HideBed(cell);
                // Out of the instanced draws: from now on it is drawn by its own renderer, wherever it is carried.
                go.GetComponent<MeshRenderer>().forceRenderingOff = false;
                instancesDirty = true;
            }
            return go;
        }

        /// <summary>A cube taken with <see cref="TakeCube"/> goes back to the pool.</summary>
        public void ReturnCube(GameObject cube)
        {
            if (cube != null) pool?.Release(cube);
        }

        /// <summary>The center of the top face of this cell's cube, world units.</summary>
        public Vector3 TopCenter(int cell)
        {
            (double x, double y) = field.DesignCenter(cell);
            return transform.TransformPoint(WorldMapper.FromDesign(x, y, BoardTop + CubeSize));
        }

        void Clear()
        {
            board = null;
            if (pool != null)
                foreach (GameObject go in cubes)
                    if (go != null) pool.Release(go);
            cubes = new GameObject[0];
            foreach (Material m in materials) DestroyNow(m);
            materials = new Material[0];
            foreach (GameObject go in bedObjects) DestroyNow(go);
            foreach (Mesh m in bedMeshes) DestroyNow(m);
            foreach (Material m in bedMaterials) DestroyNow(m);
            bedObjects = new GameObject[0];
            bedMeshes = new Mesh[0];
            bedVertices = new Vector3[0][];
            bedMaterials = new Material[0];
            bedDirty = new bool[0];
            bedQuad = new int[0];
            instances = new Matrix4x4[0][];
            instanceCounts = new int[0];
            instanceParams = new RenderParams[0];
            InstancedCount = 0;
            foreach (Mesh m in symbolMeshes) DestroyNow(m);
            symbolMeshes = new Mesh[0];
            symbolInstances = new Matrix4x4[0][];
            symbolParams = new RenderParams[0];
            SymbolCount = 0;
            field = null;
        }

        /// <summary>Room for each color's matrices (the most it will hold: its cubes at the start).</summary>
        void BuildInstances()
        {
            int colors = field.Palette.Length;
            var counts = new int[colors];
            for (int i = 0; i < field.CellCount; i++)
                if (cubes[i] != null) counts[field.ColorOf(i)]++;
            instances = new Matrix4x4[colors][];
            for (int c = 0; c < colors; c++) instances[c] = new Matrix4x4[counts[c]];
            instanceCounts = new int[colors];
            instanceParams = new RenderParams[colors];
            for (int c = 0; c < colors; c++)
                instanceParams[c] = new RenderParams(materials[c])
                {
                    shadowCastingMode = ShadowCastingMode.On,
                    receiveShadows = true,
                    layer = gameObject.layer,
                    lightProbeUsage = LightProbeUsage.Off,
                    reflectionProbeUsage = ReflectionProbeUsage.Off,
                };
            // The symbols' meshes and their places, the same size as the cubes'.
            symbolMeshes = new Mesh[colors];
            symbolInstances = new Matrix4x4[colors][];
            symbolParams = new RenderParams[colors];
            for (int c = 0; c < colors; c++)
            {
                symbolMeshes[c] = SymbolMesh(c);
                symbolInstances[c] = new Matrix4x4[counts[c]];
                symbolParams[c] = new RenderParams(InkFor(field.Palette[c]))
                {
                    shadowCastingMode = ShadowCastingMode.Off,
                    receiveShadows = true,
                    layer = gameObject.layer,
                    lightProbeUsage = LightProbeUsage.Off,
                    reflectionProbeUsage = ReflectionProbeUsage.Off,
                };
            }
            instancesDirty = true;
        }

        Material InkFor(PaletteColor color)
        {
            bool dark = ColorSymbols.DarkInk(color);
            if (dark && inkDark == null) inkDark = MaterialFor(ColorSymbols.Dark);
            if (!dark && inkLight == null) inkLight = MaterialFor(ColorSymbols.Light);
            return dark ? inkDark : inkLight;
        }

        /// <summary>Color <paramref name="color"/>'s symbol as a flat mesh in the cube's top plane, seen from both sides.</summary>
        static Mesh SymbolMesh(int color)
        {
            float[] t = ColorSymbols.Triangles(color);
            int n = t.Length / 2;
            var vertices = new Vector3[n];
            var normals = new Vector3[n];
            // The picture's top (design y up) is the board's far side (+z).
            for (int k = 0; k < n; k++)
            {
                vertices[k] = new Vector3(t[2 * k], 0, t[2 * k + 1]);
                normals[k] = Vector3.up;
            }
            var tris = new int[n * 2];
            for (int k = 0; k < n; k += 3)
            {
                // Both windings: visible from above whichever way the shape was wound.
                tris[2 * k] = k;
                tris[2 * k + 1] = k + 1;
                tris[2 * k + 2] = k + 2;
                tris[2 * k + 3] = k;
                tris[2 * k + 4] = k + 2;
                tris[2 * k + 5] = k + 1;
            }
            var mesh = new Mesh { name = "Symbol " + color, hideFlags = HideFlags.DontSave };
            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>Issues this frame's instanced draws (Play mode): one per color, in chunks. Allocation-free.</summary>
        void DrawInstanced()
        {
            InstancedDraws = 0;
            if (!instanced || field == null || mesh == null) return;
            if (instancesDirty) GatherInstances();
            for (int c = 0; c < instances.Length; c++)
                for (int start = 0; start < instanceCounts[c]; start += InstanceChunk)
                {
                    Graphics.RenderMeshInstanced(instanceParams[c], mesh, 0, instances[c], Mathf.Min(InstanceChunk, instanceCounts[c] - start), start);
                    InstancedDraws++;
                }
            SymbolDraws = 0;
            if (!showSymbols) return;
            for (int c = 0; c < symbolInstances.Length; c++)
                for (int start = 0; start < instanceCounts[c]; start += InstanceChunk)
                {
                    Graphics.RenderMeshInstanced(symbolParams[c], symbolMeshes[c], 0, symbolInstances[c], Mathf.Min(InstanceChunk, instanceCounts[c] - start), start);
                    SymbolDraws++;
                }
        }

        /// <summary>The matrices of the cubes still on the board, and the box round them for culling.</summary>
        void GatherInstances()
        {
            instancesDirty = false;
            for (int c = 0; c < instanceCounts.Length; c++) instanceCounts[c] = 0;
            Bounds bounds = default;
            bool any = false;
            InstancedCount = 0;
            for (int i = 0; i < cubes.Length; i++)
            {
                GameObject go = cubes[i];
                if (go == null) continue;
                int c = field.ColorOf(i);
                Matrix4x4 m = go.transform.localToWorldMatrix;
                if (showSymbols) symbolInstances[c][instanceCounts[c]] = m * SymbolOnTop;
                instances[c][instanceCounts[c]++] = m;
                InstancedCount++;
                Bounds b = go.GetComponent<MeshRenderer>().bounds;
                if (any) bounds.Encapsulate(b);
                else bounds = b;
                any = true;
            }
            for (int c = 0; c < instanceParams.Length; c++)
            {
                RenderParams rp = instanceParams[c];
                rp.worldBounds = bounds;
                instanceParams[c] = rp;
            }
            for (int c = 0; c < symbolParams.Length; c++)
            {
                RenderParams rp = symbolParams[c];
                rp.worldBounds = bounds;
                symbolParams[c] = rp;
            }
            SymbolCount = showSymbols ? InstancedCount : 0;
        }

        /// <summary>One mesh per palette color: a flat square over each of its cubes' cells, just above the board.</summary>
        void BuildBeds()
        {
            if (bedRoot == null)
            {
                var root = new GameObject("Beds") { hideFlags = HideFlags.DontSave };
                root.transform.SetParent(transform, false);
                bedRoot = root.transform;
            }
            int colors = field.Palette.Length;
            var counts = new int[colors];
            bedQuad = new int[field.CellCount];
            for (int i = 0; i < field.CellCount; i++)
            {
                if (!field.IsVisible(i)) { bedQuad[i] = -1; continue; }
                bedQuad[i] = counts[field.ColorOf(i)]++;
            }
            bedObjects = new GameObject[colors];
            bedMeshes = new Mesh[colors];
            bedVertices = new Vector3[colors][];
            bedMaterials = new Material[colors];
            bedDirty = new bool[colors];
            for (int c = 0; c < colors; c++)
            {
                if (counts[c] == 0) continue;
                var vertices = new Vector3[4 * counts[c]];
                var normals = new Vector3[vertices.Length];
                var triangles = new int[6 * counts[c]];
                for (int i = 0; i < field.CellCount; i++)
                {
                    if (bedQuad[i] < 0 || field.ColorOf(i) != c) continue;
                    int q = bedQuad[i], v = 4 * q, t = 6 * q;
                    RectD r = field.CellRect(i);
                    // Front left, back left, back right, front right (y down in design, so the back is the smaller y):
                    // seen from above, clockwise, so the square faces up.
                    vertices[v] = WorldMapper.FromDesign(r.XMin, r.YMax, BoardTop + BedLift);
                    vertices[v + 1] = WorldMapper.FromDesign(r.XMin, r.YMin, BoardTop + BedLift);
                    vertices[v + 2] = WorldMapper.FromDesign(r.XMax, r.YMin, BoardTop + BedLift);
                    vertices[v + 3] = WorldMapper.FromDesign(r.XMax, r.YMax, BoardTop + BedLift);
                    for (int k = 0; k < 4; k++) normals[v + k] = Vector3.up;
                    triangles[t] = v;
                    triangles[t + 1] = v + 1;
                    triangles[t + 2] = v + 2;
                    triangles[t + 3] = v;
                    triangles[t + 4] = v + 2;
                    triangles[t + 5] = v + 3;
                }
                var m = new Mesh { name = "Beds " + field.Palette[c], hideFlags = HideFlags.DontSave };
                if (vertices.Length > 65535) m.indexFormat = IndexFormat.UInt32;
                m.MarkDynamic();
                m.vertices = vertices;
                m.normals = normals;
                m.triangles = triangles;
                m.RecalculateBounds();

                Material material = MaterialFor(field.BedColor(c));
                material.name = "Bed " + field.Palette[c];
                if (!unlit) material.SetFloat("_Smoothness", 0.2f); // a matte seam, no highlight of its own

                var go = new GameObject("Beds " + field.Palette[c], typeof(MeshFilter), typeof(MeshRenderer)) { hideFlags = HideFlags.DontSave };
                go.transform.SetParent(bedRoot, false);
                go.GetComponent<MeshFilter>().sharedMesh = m;
                var renderer = go.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = material;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = true;
                renderer.lightProbeUsage = LightProbeUsage.Off;
                renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;

                bedObjects[c] = go;
                bedMeshes[c] = m;
                bedVertices[c] = vertices;
                bedMaterials[c] = material;
            }
        }

        /// <summary>The cell's cube has left it: its bed collapses to a point (drawn as nothing) on the next flush.</summary>
        void HideBed(int cell)
        {
            if (!HasBed(cell)) return;
            int c = field.ColorOf(cell), v = 4 * bedQuad[cell];
            Vector3[] vertices = bedVertices[c];
            vertices[v + 1] = vertices[v + 2] = vertices[v + 3] = vertices[v];
            bedQuad[cell] = -1;
            bedDirty[c] = true;
        }

        /// <summary>Uploads the bed meshes that changed. Allocation-free.</summary>
        void FlushBeds()
        {
            for (int c = 0; c < bedDirty.Length; c++)
            {
                if (!bedDirty[c]) continue;
                bedMeshes[c].vertices = bedVertices[c];
                bedDirty[c] = false;
            }
        }

        void EnsurePool()
        {
            if (pool != null) return;
            var root = new GameObject("Cubes") { hideFlags = HideFlags.DontSave };
            root.transform.SetParent(transform, false);
            cubeRoot = root.transform;
            mesh = CubeMesh.CreateRounded();
            mesh.hideFlags = HideFlags.DontSave;
            pool = new CubePool(cubeRoot, mesh);
        }

        Material MaterialFor(PaletteColor p)
        {
            Material m;
            if (unlit) m = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            else if (cubeMaterial != null) m = new Material(cubeMaterial);
            else m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            var color = new Color32(p.R, p.G, p.B, 255);
            m.name = "Cube " + p;
            m.hideFlags = HideFlags.DontSave;
            m.enableInstancing = true;
            m.SetColor("_BaseColor", color);
            m.color = color;
            // Glossy like cube-hunt's cubes: a clear highlight rolls over the rounded edges.
            if (!unlit) m.SetFloat("_Smoothness", 0.62f);
            return m;
        }

        static void DestroyNow(Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) Destroy(o);
            else DestroyImmediate(o);
        }
    }
}
