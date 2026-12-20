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
    ///
    /// Mystery cubes (Task 42, docs/MECHANICS.md): a cube the board still hides is drawn in one more group after the
    /// palette colors, gray (<see cref="MysteryLook"/>) with a question mark on top, its bed gray too, so nothing on screen
    /// gives its color away. When the board reveals it, it moves to its color's group (the beds are rebuilt: a few times a
    /// level) and pops briefly; with <see cref="ReducedMotion"/> it just changes. The view only shows the board's rule.
    ///
    /// Keys and locks (Task 44): a key cube carries its key, a locked cube a padlock, in the key's color on a dark round
    /// badge ringed in that color (<see cref="KeyLook"/>), and a gate on an empty cell is a low dark slab crossed in that
    /// color with a smaller padlock badge on top. They are a
    /// few per level, so each is a small object of its own (not instanced). When the board opens a lock its padlock or
    /// gate goes and a locked cube pops; a key goes with its cube.
    ///
    /// Stacked cubes (Task 46): a stacked cell has two cube objects, the one under on the ground like any cube (drawn in its
    /// color's group, its bed under it), the top one standing on it, smaller (<see cref="StackLook"/>), so a rim of the one
    /// under shows round it and the cell stands twice as tall. The top one is the cell's cube (<see cref="CubeAt"/>): a truck
    /// takes it, and the one under it becomes the cell's cube on the spot (it pops; its bed stays). The camera rig makes
    /// room for the taller cells (<see cref="ExtraHeight"/>).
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
        // Mystery cubes (Task 42): drawn as group "palette length" while hidden; the cells in their reveal pop.
        Material mysteryMaterial;
        bool[] shownHidden = new bool[0];
        int[] bedGroup = new int[0];
        readonly List<int> revealing = new List<int>();
        float[] revealProgress = new float[0];
        Vector3 cubeScale = Vector3.one;
        // Stacked cubes (Task 46): per cell the cube under the top one while there are two, else null.
        GameObject[] lowerCubes = new GameObject[0];
        Vector3 topScale = Vector3.one;
        Vector3 underScale = Vector3.one;
        // Task 46: the covered cubes, slabs in their colors' shade (StackLook.Covered), drawn in groups of their own.
        Material[] slabMaterials = new Material[0];
        Matrix4x4[][] slabInstances = new Matrix4x4[0][];
        int[] slabCounts = new int[0];
        RenderParams[] slabParams = new RenderParams[0];
        // Iced cubes (Task 43): the cube sealed in a see-through block of ice (the cube's mesh, a little larger, glossy and
        // pale blue, thicker and more frosted per layer: IceLook.ShellScale/ShellAlpha), and on the block's top white frost
        // and one dark, white-rimmed diamond per layer left. One block material, frost mesh and ink mesh per layer count
        // (1..3), drawn instanced, always shown. The cube and its symbol show through the block.
        static readonly Matrix4x4[] IceShell = IceMatrices(0, 0);
        static readonly Matrix4x4[] IceFrostOnTop = IceMatrices(1, 0.006f);
        static readonly Matrix4x4[] IceInkOnTop = IceMatrices(1, 0.012f);
        // Keys and locks (Task 44): one small object per key, padlock or gate, by cell.
        GameObject[] keyMarks = new GameObject[0];
        GameObject[] lockMarks = new GameObject[0];
        Material[] keyMaterials = new Material[0];
        Material keyDarkMaterial;
        Mesh keyMesh, padlockMesh, gateTopMesh;
        Transform markRoot;
        Material[] iceMaterials = new Material[0];
        Material iceInkMaterial, iceFrostMaterial;
        byte[] shownIce = new byte[0];
        Mesh[] iceMeshes = new Mesh[0];
        Mesh[] iceFrostMeshes = new Mesh[0];
        Matrix4x4[][] iceInstances = new Matrix4x4[0][];
        Matrix4x4[][] iceFrostInstances = new Matrix4x4[0][];
        Matrix4x4[][] iceInkInstances = new Matrix4x4[0][];
        int[] iceCounts = new int[0];
        RenderParams[] iceShellParams = new RenderParams[0];
        RenderParams[] iceFrostParams = new RenderParams[0];
        RenderParams[] iceParams = new RenderParams[0];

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

        /// <summary>No reveal pop for mystery cubes (the reduced-motion setting); they just change.</summary>
        public bool ReducedMotion { get; set; }

        /// <summary>The gray material of hidden mystery cubes (Task 42), or null before a picture is shown.</summary>
        public Material MysteryMaterial => mysteryMaterial;

        /// <summary>The material a covered cube of this color is drawn with: a slab in the color's shade (Task 46).</summary>
        public Material SlabMaterialOf(int color) => color >= 0 && color < slabMaterials.Length ? slabMaterials[color] : null;

        /// <summary>The question mark drawn on hidden cubes (tests), or null.</summary>
        public Mesh QuestionMarkMesh => field != null && symbolMeshes.Length > field.Palette.Length ? symbolMeshes[field.Palette.Length] : null;

        /// <summary>Is this cell's cube drawn as a hidden mystery cube (gray, question mark) now?</summary>
        public bool ShowsHidden(int cell) => cell >= 0 && cell < shownHidden.Length && shownHidden[cell];

        /// <summary>Hidden cubes drawn instanced in the last frame.</summary>
        public int HiddenDrawn { get; private set; }

        /// <summary>Mystery cubes revealed on screen since the picture was shown (each once).</summary>
        public int RevealsShown { get; private set; }

        /// <summary>Is this cell's cube in its reveal pop now?</summary>
        public bool IsRevealing(int cell) => revealing.Contains(cell);

        /// <summary>The see-through material of the ice block for this many layers left (1..3, Task 43), or null.</summary>
        public Material IceMaterialOf(int layers) => layers >= 1 && layers <= iceMaterials.Length ? iceMaterials[layers - 1] : null;

        /// <summary>The material of the layer diamonds' dark ink; null before a picture.</summary>
        public Material IceInkMaterial => iceInkMaterial;

        /// <summary>The material of the frost: the diamonds' white rims and the streaks; null before a picture.</summary>
        public Material IceFrostMaterial => iceFrostMaterial;

        /// <summary>The dark diamonds drawn for this many layers left (1..3, tests), or null.</summary>
        public Mesh IceMeshOf(int layers) => layers >= 1 && layers <= iceMeshes.Length ? iceMeshes[layers - 1] : null;

        /// <summary>The white frost drawn for this many layers left (rims and streaks; tests), or null.</summary>
        public Mesh IceFrostMeshOf(int layers) => layers >= 1 && layers <= iceFrostMeshes.Length ? iceFrostMeshes[layers - 1] : null;

        /// <summary>Layers of ice drawn on this cell's cube now (0 = none).</summary>
        public int IceShown(int cell) => cell >= 0 && cell < shownIce.Length ? shownIce[cell] : 0;

        /// <summary>The key drawn on this cell's cube (Task 44), or null.</summary>
        public GameObject KeyMarkAt(int cell) => cell >= 0 && cell < keyMarks.Length ? keyMarks[cell] : null;

        /// <summary>The padlock drawn on this cell's cube, or its gate (an empty cell), while its lock is closed; or null.</summary>
        public GameObject LockMarkAt(int cell) => cell >= 0 && cell < lockMarks.Length ? lockMarks[cell] : null;

        /// <summary>Keys drawn now.</summary>
        public int KeysShown { get; private set; }

        /// <summary>Padlocks and gates drawn now.</summary>
        public int LocksShown { get; private set; }

        /// <summary>Locks seen opening on screen since the picture was shown (each once).</summary>
        public int LocksOpenedShown { get; private set; }

        /// <summary>The material of this key's color (its number on the board), or null before it is first drawn.</summary>
        public Material KeyMaterialOf(int key) => key >= 0 && keyMaterials.Length > 0 ? keyMaterials[key % keyMaterials.Length] : null;

        /// <summary>The dark of the badges, keyholes and gate slabs, or null.</summary>
        public Material KeyDarkMaterial => keyDarkMaterial;

        /// <summary>The key's mesh (the dark badge, then its ring and the key in the key's color), or null.</summary>
        public Mesh KeyMesh => keyMesh;

        /// <summary>The padlock's mesh (the dark badge, its ring and the padlock in the key's color, the dark keyhole), or null.</summary>
        public Mesh PadlockMesh => padlockMesh;

        /// <summary>A gate's top (its frame and X in the key's color), or null.</summary>
        public Mesh GateTopMesh => gateTopMesh;

        /// <summary>Iced cubes drawn instanced in the last frame.</summary>
        public int IceDrawn { get; private set; }

        /// <summary>Layers of ice seen breaking on screen since the picture was shown (each once).</summary>
        public int CracksShown { get; private set; }

        /// <summary>The material of the bed under this cell's cube now (its color's, or the mystery gray), or null.</summary>
        public Material BedMaterialAt(int cell) => HasBed(cell) && bedGroup[cell] >= 0 && bedGroup[cell] < bedMaterials.Length ? bedMaterials[bedGroup[cell]] : null;

        /// <summary>The draw group of a cube: its palette color, or (hidden) the one after the palette.</summary>
        int GroupOf(int cell) => shownHidden[cell] ? field.Palette.Length : field.ColorOf(cell);

        /// <summary>The group of a cell's bed: the color of the cube on the ground (under a stack, the one under; Task 46).</summary>
        int BedGroupOf(int cell) => shownHidden[cell] ? field.Palette.Length : field.GroundColorOf(cell);

        /// <summary>The cube under this cell's top cube while there are two (Task 46), or null.</summary>
        public GameObject LowerCubeAt(int cell) => cell >= 0 && cell < lowerCubes.Length ? lowerCubes[cell] : null;

        /// <summary>Cells drawn with two cubes now (Task 46).</summary>
        public int StacksShown { get; private set; }

        /// <summary>Cubes seen uncovered on screen since the picture was shown (each once, Task 46).</summary>
        public int UncoversShown { get; private set; }

        /// <summary>
        /// How much taller than a cube the tallest cell stands, design units (Task 46): a stack's top cube while the picture
        /// has stacks, else 0. The camera rig keeps that much more above the board in view.
        /// </summary>
        public float ExtraHeight { get; private set; }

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
            if (markRoot != null) DestroyNow(markRoot.gameObject);
            markRoot = null;
            DestroyNow(inkDark);
            DestroyNow(inkLight);
            inkDark = inkLight = null;
        }

        void LateUpdate()
        {
            if (board != null) SyncNow();
            AnimateReveals();
            FlushBeds();
            DrawInstanced();
        }

        /// <summary>Shows a picture's cubes, all present. Any game previously bound is unbound.</summary>
        public void Show(PictureDefinition picture) => Show(picture, null);

        /// <summary>
        /// Shows a picture's cubes, all present, with a cube under each cell that <paramref name="under"/> gives a color
        /// (Task 46, <c>LevelRules.UnderColors</c>; null for none). Any game previously bound is unbound.
        /// </summary>
        public void Show(PictureDefinition picture, int[] under)
        {
            Clear();
            EnsurePool();
            field = new CubeField(picture, under);
            materials = new Material[field.Palette.Length];
            for (int c = 0; c < materials.Length; c++) materials[c] = MaterialFor(field.Palette[c]);
            slabMaterials = new Material[field.Palette.Length];
            for (int c = 0; c < slabMaterials.Length; c++)
            {
                slabMaterials[c] = MaterialFor(StackLook.Covered(field.Palette[c]));
                slabMaterials[c].name = "Cube " + field.Palette[c] + " covered";
            }
            mysteryMaterial = MaterialFor(MysteryLook.Cube);
            mysteryMaterial.name = "Cube mystery";
            cubes = new GameObject[field.CellCount];
            shownHidden = new bool[field.CellCount];
            shownIce = new byte[field.CellCount];
            CracksShown = 0;
            iceMaterials = new Material[IceCube.MaxLayers];
            for (int k = 0; k < iceMaterials.Length; k++) iceMaterials[k] = IceMaterial(k + 1);
            iceInkMaterial = MaterialFor(IceLook.Edge);
            iceInkMaterial.name = "Ice ink";
            iceFrostMaterial = MaterialFor(IceLook.Frost);
            iceFrostMaterial.name = "Ice frost";
            keyMarks = new GameObject[field.CellCount];
            lockMarks = new GameObject[field.CellCount];
            keyMaterials = new Material[KeyLook.Colors.Length];
            keyDarkMaterial = MaterialFor(KeyLook.Dark);
            keyDarkMaterial.name = "Key dark";
            keyMesh = GlyphMesh("Key", KeyLook.Badge(), Join(KeyLook.BadgeRing(), KeyLook.Key()));
            padlockMesh = GlyphMesh("Padlock", KeyLook.Badge(), Join(KeyLook.BadgeRing(), KeyLook.Padlock()), KeyLook.Keyhole());
            gateTopMesh = GlyphMesh("Gate top", KeyLook.GateTop());
            KeysShown = LocksShown = LocksOpenedShown = 0;
            revealProgress = new float[field.CellCount];
            revealing.Clear();
            RevealsShown = 0;
            instanced = Application.isPlaying;
            float size = CubeSize;
            Vector3 scale = Vector3.one * (size * WorldMapper.UnitsPerDesign);
            cubeScale = scale;
            topScale = scale * StackLook.TopScale;
            underScale = new Vector3(scale.x, scale.y * StackLook.UnderHeight, scale.z);
            lowerCubes = new GameObject[field.CellCount];
            UncoversShown = 0;
            for (int i = 0; i < field.CellCount; i++)
            {
                if (!field.IsVisible(i)) continue;
                GameObject go = pool.Get("Cube " + i, materials[field.ColorOf(i)]);
                (double x, double y) = field.DesignCenter(i);
                bool stacked = field.IsStacked(i);
                go.transform.localPosition = WorldMapper.FromDesign(x, y, BoardTop + (stacked ? StackLook.TopCenter(size) : size / 2));
                go.transform.localRotation = Quaternion.identity;
                go.transform.localScale = stacked ? topScale : scale;
                go.GetComponent<MeshRenderer>().forceRenderingOff = instanced;
                cubes[i] = go;
                if (!stacked) continue;
                // Task 46: the cube under it, a slab on the ground while it is covered (StackLook.UnderHeight).
                GameObject lower = pool.Get("Cube " + i + " under", slabMaterials[field.UnderOf(i)]);
                lower.transform.localPosition = WorldMapper.FromDesign(x, y, BoardTop + StackLook.UnderCenter(size));
                lower.transform.localRotation = Quaternion.identity;
                lower.transform.localScale = underScale;
                lower.GetComponent<MeshRenderer>().forceRenderingOff = instanced;
                lowerCubes[i] = lower;
            }
            StacksShown = field.StackedCount;
            ExtraHeight = field.StackedCount > 0 ? StackLook.StackTop(size) - size : 0f;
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
            bool regroup = false;
            for (int k = 0; k < changed.Count; k++)
            {
                int cell = changed[k];
                CubeState state = field.StateOf(cell);
                if (state == CubeState.Hidden != shownHidden[cell])
                {
                    // A mystery cube the board hides (it is gray from now on) or has just revealed (its color, a pop).
                    shownHidden[cell] = state == CubeState.Hidden;
                    Paint(cell);
                    if (!shownHidden[cell]) StartReveal(cell);
                    instancesDirty = true;
                    regroup = true;
                }
                int layers = field.IceOf(cell);
                if (layers != shownIce[cell])
                {
                    // Ice the board has put on (when bound) or broken: a layer less plays the pop, the rule is the board's.
                    bool cracked = layers < shownIce[cell];
                    shownIce[cell] = (byte)layers;
                    if (cracked)
                    {
                        CracksShown++;
                        StartPop(cell);
                    }
                    instancesDirty = true;
                }
                ShowMarks(cell);
                // Task 46: the board took a stack's top cube without a truck showing it (TakeCube): it just goes.
                if (lowerCubes[cell] != null && !field.IsStacked(cell)) Uncover(cell, true);
                if (state != CubeState.Empty) continue; // claimed: the cube stays where it is
                if (cubes[cell] == null) continue; // taken by its truck (TakeCube)
                pool.Release(cubes[cell]);
                cubes[cell] = null;
                HideBed(cell);
                instancesDirty = true;
            }
            if (regroup) RebuildBeds();
            FlushBeds();
            if (n > 0 && keyMarks.Length > 0)
            {
                KeysShown = CountMarks(keyMarks);
                LocksShown = CountMarks(lockMarks);
            }
            return n;
        }

        /// <summary>The cube's own renderer gets the material it is drawn with: gray while hidden, its color after.</summary>
        void Paint(int cell)
        {
            GameObject go = cubes[cell];
            if (go == null) return;
            go.GetComponent<MeshRenderer>().sharedMaterial = shownHidden[cell] ? mysteryMaterial : materials[field.ColorOf(cell)];
        }

        void StartReveal(int cell)
        {
            RevealsShown++;
            StartPop(cell);
        }

        /// <summary>The cube's short pop (a mystery revealed, a layer of ice broken), unless motion is reduced.</summary>
        void StartPop(int cell)
        {
            if (ReducedMotion || !Application.isPlaying || cubes[cell] == null) return;
            revealProgress[cell] = 0;
            if (!revealing.Contains(cell)) revealing.Add(cell);
        }

        /// <summary>
        /// The cube under a stack's top one is the cell's cube now (Task 46): it takes the top one's place in the cell (the top
        /// one goes back to the pool when <paramref name="releaseTop"/>; a truck carries it otherwise), grows from its slab
        /// into a whole cube where a single cube stands, and pops. Its bed was there all along.
        /// </summary>
        void Uncover(int cell, bool releaseTop)
        {
            GameObject top = cubes[cell];
            if (releaseTop && top != null)
            {
                StopReveal(cell);
                pool.Release(top);
            }
            Promote(cell);
            UncoversShown++;
            StartPop(cell);
        }

        /// <summary>The cube under is the cell's cube now: a whole cube, standing where a single cube stands.</summary>
        void Promote(int cell)
        {
            GameObject lower = lowerCubes[cell];
            Vector3 p = lower.transform.localPosition;
            p.y = (BoardTop + CubeSize / 2) * WorldMapper.UnitsPerDesign;
            lower.transform.localPosition = p;
            lower.transform.localScale = cubeScale;
            lower.GetComponent<MeshRenderer>().sharedMaterial = materials[field.GroundColorOf(cell)]; // out of the shade
            cubes[cell] = lower;
            lowerCubes[cell] = null;
            StacksShown--;
            instancesDirty = true;
        }

        /// <summary>
        /// Brings stacks in line with a board before it is bound (Task 46): cells whose top cube that board has collected
        /// show only the one under it, without a pop. For a session put back by undo, after the trucks have taken the cubes
        /// they are loading again (<c>TruckFleetView.Adopt</c>, which takes a loading top cube itself).
        /// </summary>
        public void Settle(Board stateOf)
        {
            if (field == null || stateOf == null || stateOf.CellCount != lowerCubes.Length) return;
            for (int cell = 0; cell < lowerCubes.Length; cell++)
            {
                if (lowerCubes[cell] == null || stateOf.IsStacked(cell)) continue;
                if (cubes[cell] != null) pool.Release(cubes[cell]);
                Promote(cell);
            }
        }

        /// <summary>The size a cell's cube is drawn at: a stack's top cube is smaller (Task 46).</summary>
        Vector3 ScaleOf(int cell) => cell < lowerCubes.Length && lowerCubes[cell] != null ? topScale : cubeScale;

        /// <summary>The reveal pops (<see cref="MysteryLook.RevealScale"/>), in real time. Allocation-free.</summary>
        void AnimateReveals()
        {
            for (int k = revealing.Count - 1; k >= 0; k--)
            {
                int cell = revealing[k];
                GameObject go = cubes[cell];
                if (go == null)
                {
                    revealing.RemoveAt(k);
                    continue;
                }
                revealProgress[cell] += Time.unscaledDeltaTime / (float)MysteryLook.RevealSeconds;
                bool done = revealProgress[cell] >= 1 || ReducedMotion;
                Vector3 size = ScaleOf(cell);
                go.transform.localScale = done ? size : size * (float)MysteryLook.RevealScale(revealProgress[cell], ReducedMotion);
                if (done) revealing.RemoveAt(k);
                instancesDirty = true;
            }
        }

        /// <summary>Ends a cell's reveal pop at once (its cube back to its size).</summary>
        void StopReveal(int cell)
        {
            int k = revealing.IndexOf(cell);
            if (k < 0) return;
            revealing.RemoveAt(k);
            if (cubes[cell] != null) cubes[cell].transform.localScale = ScaleOf(cell);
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
            if (go != null && lowerCubes[cell] != null)
            {
                // A stack's top cube (Task 46): the one under it stays, the cell's cube now, on its bed.
                StopReveal(cell);
                go.transform.localScale = topScale;
                Uncover(cell, false);
                go.GetComponent<MeshRenderer>().forceRenderingOff = false;
                return go;
            }
            if (go != null)
            {
                StopReveal(cell);
                cubes[cell] = null;
                DropMark(keyMarks, cell); // the key leaves with its cube
                KeysShown = CountMarks(keyMarks);
                HideBed(cell);
                // Out of the instanced draws: from now on it is drawn by its own renderer, wherever it is carried.
                go.GetComponent<MeshRenderer>().forceRenderingOff = false;
                instancesDirty = true;
            }
            return go;
        }

        /// <summary>
        /// <see cref="TakeCube(int)"/> for a truck hauling <paramref name="color"/> (Task 46): on a cell still shown stacked
        /// whose top cube is another color and whose cube under it is this one, that truck is loading the cube under (a
        /// session put back by undo, its top cube collected earlier): the top one goes first, and the one under it is taken.
        /// </summary>
        public GameObject TakeCube(int cell, int color)
        {
            if (field != null && cell >= 0 && cell < lowerCubes.Length && lowerCubes[cell] != null &&
                field.ColorOf(cell) != color && field.UnderOf(cell) == color)
            {
                Uncover(cell, true);
                StopReveal(cell);
            }
            return TakeCube(cell);
        }

        /// <summary>A cube taken with <see cref="TakeCube"/> goes back to the pool.</summary>
        public void ReturnCube(GameObject cube)
        {
            if (cube != null) pool?.Release(cube);
        }

        /// <summary>The center of the top face of this cell's cube (a stack's: the top cube's, Task 46), world units.</summary>
        public Vector3 TopCenter(int cell)
        {
            (double x, double y) = field.DesignCenter(cell);
            bool stacked = cell >= 0 && cell < lowerCubes.Length && lowerCubes[cell] != null;
            return transform.TransformPoint(WorldMapper.FromDesign(x, y, BoardTop + (stacked ? StackLook.StackTop(CubeSize) : CubeSize)));
        }

        void Clear()
        {
            board = null;
            if (pool != null)
            {
                foreach (GameObject go in cubes)
                    if (go != null) pool.Release(go);
                foreach (GameObject go in lowerCubes)
                    if (go != null) pool.Release(go);
            }
            cubes = new GameObject[0];
            lowerCubes = new GameObject[0];
            StacksShown = 0;
            ExtraHeight = 0f;
            foreach (Material m in materials) DestroyNow(m);
            materials = new Material[0];
            foreach (Material m in slabMaterials) DestroyNow(m);
            slabMaterials = new Material[0];
            slabInstances = new Matrix4x4[0][];
            slabCounts = new int[0];
            slabParams = new RenderParams[0];
            DestroyNow(mysteryMaterial);
            mysteryMaterial = null;
            foreach (GameObject go in keyMarks) DestroyNow(go);
            foreach (GameObject go in lockMarks) DestroyNow(go);
            keyMarks = new GameObject[0];
            lockMarks = new GameObject[0];
            foreach (Material m in keyMaterials) DestroyNow(m);
            keyMaterials = new Material[0];
            DestroyNow(keyDarkMaterial);
            keyDarkMaterial = null;
            DestroyNow(keyMesh);
            DestroyNow(padlockMesh);
            DestroyNow(gateTopMesh);
            keyMesh = padlockMesh = gateTopMesh = null;
            KeysShown = LocksShown = 0;
            foreach (Material m in iceMaterials) DestroyNow(m);
            iceMaterials = new Material[0];
            DestroyNow(iceInkMaterial);
            iceInkMaterial = null;
            DestroyNow(iceFrostMaterial);
            iceFrostMaterial = null;
            shownIce = new byte[0];
            foreach (Mesh m in iceMeshes) DestroyNow(m);
            iceMeshes = new Mesh[0];
            foreach (Mesh m in iceFrostMeshes) DestroyNow(m);
            iceFrostMeshes = new Mesh[0];
            iceInstances = new Matrix4x4[0][];
            iceFrostInstances = new Matrix4x4[0][];
            iceInkInstances = new Matrix4x4[0][];
            iceCounts = new int[0];
            iceShellParams = new RenderParams[0];
            iceFrostParams = new RenderParams[0];
            iceParams = new RenderParams[0];
            IceDrawn = 0;
            shownHidden = new bool[0];
            bedGroup = new int[0];
            revealProgress = new float[0];
            revealing.Clear();
            HiddenDrawn = 0;
            DestroyBeds();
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

        /// <summary>
        /// Room for each color's matrices (the most it will hold: its cubes at the start), and one more group for hidden
        /// mystery cubes (Task 42), sized when they are first known (<see cref="GatherInstances"/>).
        /// </summary>
        void BuildInstances()
        {
            int colors = field.Palette.Length;
            int groups = colors + 1;
            var counts = new int[groups];
            for (int i = 0; i < field.CellCount; i++)
            {
                if (cubes[i] != null) counts[field.ColorOf(i)]++;
                if (lowerCubes[i] != null) counts[field.UnderOf(i)]++; // Task 46: once uncovered it stays in its color's group
            }
            instances = new Matrix4x4[groups][];
            for (int c = 0; c < groups; c++) instances[c] = new Matrix4x4[counts[c]];
            instanceCounts = new int[groups];
            instanceParams = new RenderParams[groups];
            for (int c = 0; c < groups; c++)
                instanceParams[c] = new RenderParams(c < colors ? materials[c] : mysteryMaterial)
                {
                    shadowCastingMode = ShadowCastingMode.On,
                    receiveShadows = true,
                    layer = gameObject.layer,
                    lightProbeUsage = LightProbeUsage.Off,
                    reflectionProbeUsage = ReflectionProbeUsage.Off,
                };
            // Task 46: the covered cubes' slabs, one group per color in its shade.
            var slabs = new int[colors];
            for (int i = 0; i < field.CellCount; i++)
                if (lowerCubes[i] != null) slabs[field.UnderOf(i)]++;
            slabInstances = new Matrix4x4[colors][];
            slabCounts = new int[colors];
            slabParams = new RenderParams[colors];
            for (int c = 0; c < colors; c++)
            {
                slabInstances[c] = new Matrix4x4[slabs[c]];
                slabParams[c] = new RenderParams(slabMaterials[c])
                {
                    shadowCastingMode = ShadowCastingMode.On,
                    receiveShadows = true,
                    layer = gameObject.layer,
                    lightProbeUsage = LightProbeUsage.Off,
                    reflectionProbeUsage = ReflectionProbeUsage.Off,
                };
            }
            // The symbols' meshes and their places, the same size as the cubes'; the last group's is the question mark.
            symbolMeshes = new Mesh[groups];
            symbolInstances = new Matrix4x4[groups][];
            symbolParams = new RenderParams[groups];
            for (int c = 0; c < groups; c++)
            {
                symbolMeshes[c] = c < colors ? SymbolMesh(c) : FlatMesh(ColorSymbols.QuestionMark(), "Question mark");
                symbolInstances[c] = new Matrix4x4[counts[c]];
                symbolParams[c] = new RenderParams(InkFor(c < colors ? field.Palette[c] : MysteryLook.Cube))
                {
                    shadowCastingMode = ShadowCastingMode.Off,
                    receiveShadows = true,
                    layer = gameObject.layer,
                    lightProbeUsage = LightProbeUsage.Off,
                    reflectionProbeUsage = ReflectionProbeUsage.Off,
                };
            }
            // The ice (Task 43): per layer count a block (the cube's mesh), frost and ink; matrices sized when ice is first known.
            iceMeshes = new Mesh[IceCube.MaxLayers];
            iceFrostMeshes = new Mesh[IceCube.MaxLayers];
            iceInstances = new Matrix4x4[IceCube.MaxLayers][];
            iceFrostInstances = new Matrix4x4[IceCube.MaxLayers][];
            iceInkInstances = new Matrix4x4[IceCube.MaxLayers][];
            iceCounts = new int[IceCube.MaxLayers];
            iceShellParams = new RenderParams[IceCube.MaxLayers];
            iceFrostParams = new RenderParams[IceCube.MaxLayers];
            iceParams = new RenderParams[IceCube.MaxLayers];
            for (int k = 0; k < IceCube.MaxLayers; k++)
            {
                iceMeshes[k] = FlatMesh(IceLook.Marks(k + 1), "Ice ink " + (k + 1));
                var frost = new List<float>(IceLook.Halos(k + 1));
                frost.AddRange(IceLook.Glint());
                iceFrostMeshes[k] = FlatMesh(frost.ToArray(), "Ice frost " + (k + 1));
                iceInstances[k] = iceFrostInstances[k] = iceInkInstances[k] = new Matrix4x4[0];
                iceShellParams[k] = IceParams(iceMaterials[k]);
                iceFrostParams[k] = IceParams(iceFrostMaterial);
                iceParams[k] = IceParams(iceInkMaterial);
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
        static Mesh SymbolMesh(int color) => FlatMesh(ColorSymbols.Triangles(color), "Symbol " + color);

        /// <summary>Triangles (x, y per vertex) as a flat mesh in the cube's top plane, seen from both sides.</summary>
        static Mesh FlatMesh(float[] t, string name)
        {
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
            var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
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
            for (int c = 0; c < slabInstances.Length; c++)
                for (int start = 0; start < slabCounts[c]; start += InstanceChunk)
                {
                    Graphics.RenderMeshInstanced(slabParams[c], mesh, 0, slabInstances[c], Mathf.Min(InstanceChunk, slabCounts[c] - start), start);
                    InstancedDraws++;
                }
            SymbolDraws = 0;
            int mystery = field.Palette.Length;
            for (int c = 0; c < symbolInstances.Length; c++)
            {
                // Color symbols only when they are on; the question mark on hidden cubes always.
                if (!showSymbols && c != mystery) continue;
                for (int start = 0; start < instanceCounts[c]; start += InstanceChunk)
                {
                    Graphics.RenderMeshInstanced(symbolParams[c], symbolMeshes[c], 0, symbolInstances[c], Mathf.Min(InstanceChunk, instanceCounts[c] - start), start);
                    SymbolDraws++;
                }
            }
            for (int k = 0; k < iceCounts.Length; k++)
                for (int start = 0; start < iceCounts[k]; start += InstanceChunk)
                {
                    int count = Mathf.Min(InstanceChunk, iceCounts[k] - start);
                    Graphics.RenderMeshInstanced(iceShellParams[k], mesh, 0, iceInstances[k], count, start);
                    Graphics.RenderMeshInstanced(iceFrostParams[k], iceFrostMeshes[k], 0, iceFrostInstances[k], count, start);
                    Graphics.RenderMeshInstanced(iceParams[k], iceMeshes[k], 0, iceInkInstances[k], count, start);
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
            int mystery = field.Palette.Length;
            int hidden = 0;
            for (int i = 0; i < cubes.Length; i++)
                if (cubes[i] != null && shownHidden[i]) hidden++;
            if (instances[mystery].Length < hidden)
            {
                // The hidden cubes are first known when the board is bound; there are never more after that.
                instances[mystery] = new Matrix4x4[hidden];
                symbolInstances[mystery] = new Matrix4x4[hidden];
            }
            for (int k = 0; k < iceCounts.Length; k++) iceCounts[k] = 0;
            for (int i = 0; i < cubes.Length; i++)
                if (cubes[i] != null && shownIce[i] > 0) iceCounts[shownIce[i] - 1]++;
            for (int k = 0; k < iceCounts.Length; k++)
            {
                // Ice is first known when the board is bound; a layer count only ever loses cubes after that, but a
                // cube can move down to it, so it grows when needed.
                if (iceInstances[k].Length < iceCounts[k])
                {
                    iceInstances[k] = new Matrix4x4[Mathf.Max(iceCounts[k], 2 * iceInstances[k].Length)];
                    iceFrostInstances[k] = new Matrix4x4[iceInstances[k].Length];
                    iceInkInstances[k] = new Matrix4x4[iceInstances[k].Length];
                }
                iceCounts[k] = 0;
            }
            for (int i = 0; i < cubes.Length; i++)
            {
                GameObject go = cubes[i];
                if (go == null) continue;
                int c = GroupOf(i);
                Matrix4x4 m = go.transform.localToWorldMatrix;
                if (shownIce[i] > 0)
                {
                    int k = shownIce[i] - 1;
                    iceInkInstances[k][iceCounts[k]] = m * IceInkOnTop[k];
                    iceFrostInstances[k][iceCounts[k]] = m * IceFrostOnTop[k];
                    iceInstances[k][iceCounts[k]++] = m * IceShell[k];
                }
                if (showSymbols || c == mystery) symbolInstances[c][instanceCounts[c]] = m * SymbolOnTop;
                instances[c][instanceCounts[c]++] = m;
                InstancedCount++;
                Bounds b = go.GetComponent<MeshRenderer>().bounds;
                if (any) bounds.Encapsulate(b);
                else bounds = b;
                any = true;
            }
            // Stacked cubes (Task 46): the covered ones, slabs in their colors' shade, in groups of their own and with no
            // symbol (their tops are covered).
            int lowerDrawn = 0;
            for (int c = 0; c < slabCounts.Length; c++) slabCounts[c] = 0;
            for (int i = 0; i < lowerCubes.Length; i++)
            {
                GameObject go = lowerCubes[i];
                if (go == null) continue;
                int c = field.UnderOf(i);
                slabInstances[c][slabCounts[c]++] = go.transform.localToWorldMatrix;
                lowerDrawn++;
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
            for (int c = 0; c < slabParams.Length; c++)
            {
                RenderParams rp = slabParams[c];
                rp.worldBounds = bounds;
                slabParams[c] = rp;
            }
            for (int k = 0; k < iceParams.Length; k++)
            {
                iceParams[k].worldBounds = bounds;
                iceFrostParams[k].worldBounds = bounds;
                iceShellParams[k].worldBounds = bounds;
            }
            HiddenDrawn = instanceCounts[mystery];
            IceDrawn = 0;
            for (int k = 0; k < iceCounts.Length; k++) IceDrawn += iceCounts[k];
            SymbolCount = showSymbols ? InstancedCount - lowerDrawn : HiddenDrawn;
        }

        /// <summary>The beds again from scratch, for the cubes on the board now (after a mystery cube was hidden or revealed).</summary>
        void RebuildBeds()
        {
            DestroyBeds();
            BuildBeds();
        }

        void DestroyBeds()
        {
            foreach (GameObject go in bedObjects) DestroyNow(go);
            foreach (Mesh m in bedMeshes) DestroyNow(m);
            foreach (Material m in bedMaterials) DestroyNow(m);
            bedObjects = new GameObject[0];
            bedMeshes = new Mesh[0];
            bedVertices = new Vector3[0][];
            bedMaterials = new Material[0];
            bedDirty = new bool[0];
            bedQuad = new int[0];
            bedGroup = new int[0];
        }

        /// <summary>
        /// One mesh per palette color (and one for hidden mystery cubes, gray): a flat square over each of its cubes' cells,
        /// just above the board.
        /// </summary>
        void BuildBeds()
        {
            if (bedRoot == null)
            {
                var root = new GameObject("Beds") { hideFlags = HideFlags.DontSave };
                root.transform.SetParent(transform, false);
                bedRoot = root.transform;
            }
            int colors = field.Palette.Length;
            int groups = colors + 1;
            var counts = new int[groups];
            bedQuad = new int[field.CellCount];
            bedGroup = new int[field.CellCount];
            for (int i = 0; i < field.CellCount; i++)
            {
                // Only under a cube still in its cell (a cube taken by its truck has left its bed behind).
                if (!field.IsVisible(i) || cubes[i] == null)
                {
                    bedQuad[i] = bedGroup[i] = -1;
                    continue;
                }
                bedGroup[i] = BedGroupOf(i);
                bedQuad[i] = counts[bedGroup[i]]++;
            }
            bedObjects = new GameObject[groups];
            bedMeshes = new Mesh[groups];
            bedVertices = new Vector3[groups][];
            bedMaterials = new Material[groups];
            bedDirty = new bool[groups];
            for (int c = 0; c < groups; c++)
            {
                if (counts[c] == 0) continue;
                string label = c < colors ? field.Palette[c].ToString() : "mystery";
                var vertices = new Vector3[4 * counts[c]];
                var normals = new Vector3[vertices.Length];
                var triangles = new int[6 * counts[c]];
                for (int i = 0; i < field.CellCount; i++)
                {
                    if (bedQuad[i] < 0 || bedGroup[i] != c) continue;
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
                var m = new Mesh { name = "Beds " + label, hideFlags = HideFlags.DontSave };
                if (vertices.Length > 65535) m.indexFormat = IndexFormat.UInt32;
                m.MarkDynamic();
                m.vertices = vertices;
                m.normals = normals;
                m.triangles = triangles;
                m.RecalculateBounds();

                Material material = MaterialFor(c < colors ? field.BedColor(c) : MysteryLook.Bed);
                material.name = "Bed " + label;
                if (!unlit) material.SetFloat("_Smoothness", 0.2f); // a matte seam, no highlight of its own

                var go = new GameObject("Beds " + label, typeof(MeshFilter), typeof(MeshRenderer)) { hideFlags = HideFlags.DontSave };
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
            int c = bedGroup[cell], v = 4 * bedQuad[cell];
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

        /// <summary>
        /// The cell's key and lock as the field shows them now (Task 44): a key or padlock put on or taken off, a gate put
        /// on an empty cell or opened. A lock opening on a cube plays its pop; the rule is the board's.
        /// </summary>
        void ShowMarks(int cell)
        {
            int key = field.KeyOf(cell);
            if (key >= 0 && keyMarks[cell] == null && cubes[cell] != null)
                keyMarks[cell] = Glyph("Key " + cell, keyMesh, key, cell, BoardTop + CubeSize);
            else if (key < 0 && keyMarks[cell] != null) DropMark(keyMarks, cell);
            int lck = field.LockOf(cell);
            if (lck >= 0 && lockMarks[cell] == null)
            {
                if (field.IsGate(cell)) lockMarks[cell] = Gate(cell, lck);
                else if (cubes[cell] != null) lockMarks[cell] = Glyph("Padlock " + cell, padlockMesh, lck, cell, BoardTop + CubeSize);
            }
            else if (lck < 0 && lockMarks[cell] != null)
            {
                DropMark(lockMarks, cell);
                LocksOpenedShown++;
                StartPop(cell); // nothing for a gate: it has no cube
            }
        }

        static int CountMarks(GameObject[] marks)
        {
            int n = 0;
            foreach (GameObject go in marks)
                if (go != null) n++;
            return n;
        }

        static void DropMark(GameObject[] marks, int cell)
        {
            if (cell < 0 || cell >= marks.Length || marks[cell] == null) return;
            DestroyNow(marks[cell]);
            marks[cell] = null;
        }

        Transform MarkRoot()
        {
            if (markRoot == null)
            {
                var root = new GameObject("Keys and locks") { hideFlags = HideFlags.DontSave };
                root.transform.SetParent(transform, false);
                markRoot = root.transform;
            }
            return markRoot;
        }

        /// <summary>The material of a key's color, made when first needed.</summary>
        Material KeyMaterial(int key)
        {
            int k = key % keyMaterials.Length;
            if (keyMaterials[k] == null)
            {
                keyMaterials[k] = MaterialFor(KeyLook.ColorOf(k));
                keyMaterials[k].name = "Key " + k;
            }
            return keyMaterials[k];
        }

        /// <summary>A key or padlock badge lying on a top at <paramref name="height"/> design units over the cell.</summary>
        GameObject Glyph(string name, Mesh glyph, int key, int cell, float height)
        {
            (double x, double y) = field.DesignCenter(cell);
            GameObject go = GlyphObject(name, glyph, Layers(glyph, key), MarkRoot());
            go.transform.localPosition = WorldMapper.FromDesign(x, y, height + 0.012f * CubeSize);
            go.transform.localScale = Vector3.one * (CubeSize * WorldMapper.UnitsPerDesign);
            return go;
        }

        /// <summary>A badge's materials, layer by layer: dark, the key's color, dark again.</summary>
        Material[] Layers(Mesh glyph, int key)
        {
            var layers = new Material[glyph.subMeshCount];
            for (int k = 0; k < layers.Length; k++) layers[k] = k % 2 == 0 ? keyDarkMaterial : KeyMaterial(key);
            return layers;
        }

        GameObject GlyphObject(string name, Mesh glyph, Material[] layers, Transform parent)
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer)) { hideFlags = HideFlags.DontSave };
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = glyph;
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterials = layers;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = true;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return go;
        }

        /// <summary>
        /// A gate: a low dark slab on the empty cell, crossed on its top in the key's color (a frame and an X), a smaller
        /// padlock badge in the middle: a barrier, not a cube.
        /// </summary>
        GameObject Gate(int cell, int key)
        {
            (double x, double y) = field.DesignCenter(cell);
            float size = CubeSize, world = size * WorldMapper.UnitsPerDesign;
            var gate = new GameObject("Gate " + cell) { hideFlags = HideFlags.DontSave };
            gate.transform.SetParent(MarkRoot(), false);
            gate.transform.localPosition = WorldMapper.FromDesign(x, y, BoardTop);
            var slab = new GameObject("Slab", typeof(MeshFilter), typeof(MeshRenderer)) { hideFlags = HideFlags.DontSave };
            slab.transform.SetParent(gate.transform, false);
            slab.transform.localPosition = new Vector3(0, KeyLook.GateHeight * world / 2, 0);
            slab.transform.localScale = new Vector3(KeyLook.GateWidth * world, KeyLook.GateHeight * world, KeyLook.GateWidth * world);
            slab.GetComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = slab.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = keyDarkMaterial;
            renderer.shadowCastingMode = ShadowCastingMode.On;
            renderer.receiveShadows = true;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            GameObject cross = GlyphObject("Cross", gateTopMesh, new[] { KeyMaterial(key) }, gate.transform);
            cross.transform.localPosition = new Vector3(0, (KeyLook.GateHeight + 0.006f) * world, 0);
            cross.transform.localScale = Vector3.one * world * KeyLook.GateWidth;
            GameObject top = GlyphObject("Padlock", padlockMesh, Layers(padlockMesh, key), gate.transform);
            top.transform.localPosition = new Vector3(0, (KeyLook.GateHeight + 0.014f) * world, 0);
            top.transform.localScale = Vector3.one * world * KeyLook.GateBadgeScale;
            return gate;
        }

        /// <summary>Flat layers in the top plane as one mesh: submesh k is layer k, each 0.006 above the one before.</summary>
        static Mesh GlyphMesh(string name, params float[][] layers)
        {
            int total = 0;
            foreach (float[] layer in layers) total += layer.Length / 2;
            var vertices = new Vector3[total];
            var normals = new Vector3[total];
            var mesh = new Mesh { name = name, hideFlags = HideFlags.DontSave };
            int first = 0;
            for (int l = 0; l < layers.Length; l++)
                for (int k = 0; k < layers[l].Length / 2; k++, first++)
                    vertices[first] = new Vector3(layers[l][2 * k], 0.006f * l, layers[l][2 * k + 1]);
            for (int k = 0; k < normals.Length; k++) normals[k] = Vector3.up;
            mesh.vertices = vertices;
            mesh.normals = normals;
            mesh.subMeshCount = layers.Length;
            first = 0;
            for (int l = 0; l < layers.Length; l++)
            {
                int n = layers[l].Length / 2;
                mesh.SetTriangles(BothWindings(first, n), l);
                first += n;
            }
            mesh.RecalculateBounds();
            return mesh;
        }

        static float[] Join(float[] a, float[] b)
        {
            var all = new float[a.Length + b.Length];
            a.CopyTo(all, 0);
            b.CopyTo(all, a.Length);
            return all;
        }

        /// <summary>Triangles first..first+n, each in both windings (seen from above however it was wound).</summary>
        static int[] BothWindings(int first, int n)
        {
            var tris = new int[n * 2];
            for (int k = 0; k < n; k += 3)
            {
                tris[2 * k] = first + k;
                tris[2 * k + 1] = first + k + 1;
                tris[2 * k + 2] = first + k + 2;
                tris[2 * k + 3] = first + k;
                tris[2 * k + 4] = first + k + 2;
                tris[2 * k + 5] = first + k + 1;
            }
            return tris;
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

        /// <summary>
        /// Per layer count (1..3): the ice block's matrix against the cube's (<paramref name="top"/> 0), or a flat mesh's
        /// on the block's top, lifted by <paramref name="lift"/> (<paramref name="top"/> 1).
        /// </summary>
        static Matrix4x4[] IceMatrices(int top, float lift)
        {
            var m = new Matrix4x4[IceCube.MaxLayers];
            for (int k = 0; k < m.Length; k++)
            {
                float s = IceLook.ShellScale(k + 1);
                m[k] = top == 0
                    ? Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(s, s, s))
                    : Matrix4x4.TRS(new Vector3(0, 0.5f * s + lift, 0), Quaternion.identity, new Vector3(s, 1, s));
            }
            return m;
        }

        RenderParams IceParams(Material material) => new RenderParams(material)
        {
            shadowCastingMode = ShadowCastingMode.Off,
            receiveShadows = true,
            layer = gameObject.layer,
            lightProbeUsage = LightProbeUsage.Off,
            reflectionProbeUsage = ReflectionProbeUsage.Off,
        };

        /// <summary>The see-through, glossy ice block for this many layers left (alpha-blended, no depth writes).</summary>
        Material IceMaterial(int layers)
        {
            Material m = MaterialFor(IceLook.Ice);
            m.name = "Ice " + layers;
            Color32 ice = new Color32(IceLook.Ice.R, IceLook.Ice.G, IceLook.Ice.B, 255);
            Color color = ice;
            color.a = IceLook.ShellAlpha(layers);
            m.SetColor("_BaseColor", color);
            m.color = color;
            m.SetFloat("_Surface", 1);
            m.SetFloat("_Blend", 0);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0);
            m.SetOverrideTag("RenderType", "Transparent");
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Transparent;
            // Glassy: a sharp highlight rolls over the block.
            if (!unlit) m.SetFloat("_Smoothness", 0.9f);
            return m;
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
