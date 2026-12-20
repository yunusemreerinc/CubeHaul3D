using System.Collections.Generic;
using CubeHaul.Domain;
using CubeHaul.Gameplay;
using CubeHaul.Gameplay.Layout;
using CubeHaul.Gameplay.Roads;
using CubeHaul.Levels;
using CubeHaul.Presentation.Grid;
using CubeHaul.Presentation.Session;
using UnityEngine;
using UnityEngine.Rendering;

namespace CubeHaul.Presentation.Roads
{
    /// <summary>
    /// The road around the field in 3D (Task 18, docs/VISUALS.md): <see cref="RoadGeometry"/>'s pieces as low boxes on
    /// the board (curbs, asphalt, white edge lines, the dashed yellow center line, the driveway with its lane lines),
    /// brick walls with a mortar cap on the closed sides, and the ramp: a metal portal round a dark tunnel mouth with a
    /// row of warm lamps. One mesh per material, so the whole road is a handful of draw calls. It follows the level the
    /// <see cref="GameSessionDriver"/> plays (in the Editor, the library's first level). Scenery only: the trucks' routes
    /// and every rule stay where they were.
    ///
    /// Road openings (Task 47, docs/ROADS.md): each opening's stretch of wall is a door of its own (<see cref="DoorOf"/>).
    /// It follows the game's board: when the board opens it, it sinks into the ground (<see cref="RoadOpeningLook"/>; at
    /// once with reduced motion); a board that has it closed (a fresh level, or an undo back to before it opened) has it
    /// standing, without animating. The road's meshes are rebuilt only when the level's layout changes (size, edges,
    /// openings), never as the network grows.
    /// </summary>
    [ExecuteAlways]
    public sealed class RoadView : MonoBehaviour
    {
        /// <summary>Heights above the board top, design units: flat paint layers stacked, walls and the portal standing up.</summary>
        public const float CurbHeight = 0.5f, AsphaltHeight = 0.7f, LineHeight = 0.8f, WallHeight = 7f, PortalHeight = 4f;
        /// <summary>How far the bricks stand out of the mortar on top of a wall.</summary>
        public const float BrickRelief = 0.9f;

        [SerializeField] GameSessionDriver driver;
        [SerializeField] LevelLibrary library;
        [SerializeField, Tooltip("Base material (URP Lit); one copy per road color.")]
        Material baseMaterial;

        static readonly Color Asphalt = new Color32(0x56, 0x5c, 0x68, 0xff);
        static readonly Color Curb = new Color32(0xf6, 0xef, 0xe4, 0xff);
        static readonly Color EdgeLine = new Color32(0xe6, 0xe8, 0xec, 0xff);
        static readonly Color CenterLine = new Color32(0xff, 0xd3, 0x6b, 0xff);
        static readonly Color LaneLine = new Color32(0xf4, 0xf4, 0xf4, 0xff);
        static readonly Color Brick = new Color32(0xc2, 0x55, 0x3a, 0xff);
        /// <summary>
        /// cube-hunt's brick wall from above (draw.ts brickWall): mortar, with bricks set in two staggered courses. The
        /// wall's body is a deeper brick, so its sides read as brickwork too.
        /// </summary>
        static readonly Color Mortar = new Color32(0xe9, 0xd3, 0xb8, 0xff);
        static readonly Color WallSide = new Color32(0xa8, 0x47, 0x30, 0xff);
        static readonly Color Metal = new Color32(0xd3, 0xcc, 0xc1, 0xff);
        static readonly Color Tunnel = new Color32(0x14, 0x17, 0x1d, 0xff);
        static readonly Color Lamp = new Color32(0xff, 0xd3, 0x6b, 0xff);

        readonly Dictionary<string, (MeshFilter filter, Mesh mesh, Material material)> parts = new Dictionary<string, (MeshFilter, Mesh, Material)>();
        LevelDefinition shown;
        string shownKey;

        /// <summary>A road opening's stretch of wall (Task 47): its own object, so it can sink on its own.</summary>
        sealed class Door
        {
            public GameObject Root;
            public readonly List<(Mesh mesh, Material material)> Owned = new List<(Mesh, Material)>();
            /// <summary>-1 standing; 0..1 sinking (of RoadOpeningLook.OpenSeconds); 1 gone.</summary>
            public float Progress = -1;
            public float Height;
        }

        readonly List<Door> doors = new List<Door>();
        Board doorBoard;
        int doorVersion;
        GridPresenter grid;
        bool gridSought;

        /// <summary>
        /// The board view whose game board the doors follow and whose reduced-motion setting they take (found in the scene
        /// when not set); without one, the driver's session board.
        /// </summary>
        public GridPresenter Grid
        {
            get
            {
                if (grid == null && !gridSought)
                {
                    gridSought = true;
                    grid = FindFirstObjectByType<GridPresenter>();
                }
                return grid;
            }
            set
            {
                grid = value;
                gridSought = value != null;
            }
        }

        /// <summary>The doors sink at once (also when <see cref="Grid"/>'s ReducedMotion is on).</summary>
        public bool ReducedMotion { get; set; }

        /// <summary>The road openings of the level shown, as many as it has doors (0 for a level without any).</summary>
        public int DoorCount => doors.Count;

        /// <summary>The object of road opening <paramref name="k"/>'s stretch of wall, or null.</summary>
        public GameObject DoorOf(int k) => k >= 0 && k < doors.Count ? doors[k].Root : null;

        /// <summary>Is road opening <paramref name="k"/>'s wall still standing (not sinking, not gone)?</summary>
        public bool DoorStanding(int k) => k >= 0 && k < doors.Count && doors[k].Progress < 0;

        /// <summary>Has road opening <paramref name="k"/>'s wall sunk all the way (it is hidden)?</summary>
        public bool DoorGone(int k) => k >= 0 && k < doors.Count && doors[k].Progress >= 1;

        public void Configure(GameSessionDriver gameDriver, LevelLibrary levels, Material material)
        {
            driver = gameDriver;
            library = levels;
            baseMaterial = material;
        }

        /// <summary>The meshes by part name (Asphalt, Curb, EdgeLine, CenterDash, LaneDash, Wall, Mortar, Brick, Portal, Tunnel, Lamp).</summary>
        public Mesh MeshOf(string part) => parts.TryGetValue(part, out var p) ? p.mesh : null;
        public IReadOnlyList<RoadPiece> Pieces { get; private set; } = new RoadPiece[0];

        void OnEnable()
        {
            // The library's first level until the driver plays one (the scene view in the Editor shows the road too).
            if (library != null)
            {
                LevelRepository repo = library.Load();
                if (!repo.HasErrors && repo.Count > 0) Show(repo.GetAt(0));
            }
        }

        void LateUpdate()
        {
            LevelDefinition level = driver != null ? driver.Level : null;
            if (level != null && level != shown) Show(level);
            FollowBoard(Time.unscaledDeltaTime);
        }

        /// <summary>
        /// The doors as the game's board has its openings: one it opened since the last look starts sinking; on another
        /// board (a new game, an undo) each is put standing or gone as that board has it, at once. Then the sinking ones
        /// move on by <paramref name="seconds"/> (real time).
        /// </summary>
        public void FollowBoard(float seconds)
        {
            if (doors.Count == 0) return;
            GridPresenter view = Grid;
            Board board = (view != null ? view.BoundBoard : null) ?? (driver != null ? driver.Session?.Game.Board : null);
            bool reduced = ReducedMotion || (view != null && view.ReducedMotion);
            bool same = board != null && board == doorBoard;
            for (int k = 0; k < doors.Count; k++)
            {
                Door d = doors[k];
                bool open = board != null && k < board.RoadOpeningCount && board.IsRoadOpen(k);
                if (!open) SetDoor(d, -1);
                else if (d.Progress < 0) SetDoor(d, same && board.RoadVersion > doorVersion && !reduced ? 0 : 1);
            }
            doorBoard = board;
            doorVersion = board?.RoadVersion ?? 0;
            foreach (Door d in doors)
            {
                if (d.Progress < 0 || d.Progress >= 1) continue;
                SetDoor(d, reduced ? 1 : Mathf.Min(1, d.Progress + seconds / (float)RoadOpeningLook.OpenSeconds));
            }
        }

        static void SetDoor(Door d, float progress)
        {
            d.Progress = progress;
            if (d.Root == null) return;
            double sink = progress < 0 ? 0 : RoadOpeningLook.Sink(progress, false);
            d.Root.transform.localPosition = new Vector3(0, -(float)(d.Height - RoadOpeningLook.HeightLeft(d.Height, sink)), 0);
            d.Root.SetActive(progress < 1);
        }

        void OnDisable()
        {
            foreach (var p in parts.Values)
            {
                DestroyNow(p.mesh);
                DestroyNow(p.material);
                if (p.filter != null) DestroyNow(p.filter.gameObject);
            }
            parts.Clear();
            ClearDoors();
            shown = null;
            shownKey = null;
        }

        void ClearDoors()
        {
            foreach (Door d in doors)
            {
                foreach (var (mesh, material) in d.Owned)
                {
                    DestroyNow(mesh);
                    DestroyNow(material);
                }
                if (d.Root != null) DestroyNow(d.Root);
            }
            doors.Clear();
            doorBoard = null;
            doorVersion = 0;
        }

        /// <summary>The level's road openings (Task 47) when it turns them on, for the walls; null otherwise.</summary>
        static List<RoadOpening> OpeningsOf(LevelDefinition level)
        {
            RoadOpeningDefinition[] list = level.Rules != null && level.Rules.Has(Mechanics.RoadsName) ? level.Rules.Roads?.Openings : null;
            if (list == null || list.Length == 0) return null;
            var openings = new List<RoadOpening>(list.Length);
            foreach (RoadOpeningDefinition o in list)
                openings.Add(o == null ? new RoadOpening(-1, Side.Top, -1) : new RoadOpening(o.Cell, o.Side, o.Collect ?? -1));
            return openings;
        }

        /// <summary>Builds the road of this level now.</summary>
        public void Show(LevelDefinition level)
        {
            shown = level;
            if (level?.Picture == null) return;
            List<RoadOpening> openings = OpeningsOf(level);
            string key = $"{level.Picture.Width}x{level.Picture.Height}/{level.Edges}";
            if (openings != null)
                foreach (RoadOpening o in openings) key += $"/{o.Cell}{o.Side}";
            if (key == shownKey) return;
            shownKey = key;
            List<RoadPiece> pieces = RoadGeometry.Build(level.Picture.Width, level.Picture.Height, level.Edges, openings);
            Pieces = pieces;

            var boxes = new Dictionary<string, List<Prism>>();
            void Add(string part, RectD r, float h0, float h1) => AddPrism(part, new Prism(r, null, h0, h1));
            void AddPiece(string part, RoadPiece piece, float h0, float h1) => AddPrism(part, new Prism(piece.Rect, piece.Corners, h0, h1));
            void AddPrism(string part, Prism prism)
            {
                if (!boxes.TryGetValue(part, out var list)) boxes[part] = list = new List<Prism>();
                list.Add(prism);
            }
            float top = GridPresenter.BoardTop;
            // Walls stand a little above the cubes, whatever the cell size (cubes are 0.9 cells high).
            double cellSize = DesignLayout.CellSize(level.Picture.Width, level.Picture.Height);
            float wall = WallHeightFor(cellSize);
            foreach (RoadPiece p in pieces)
            {
                switch (p.Kind)
                {
                    case RoadPieceKind.Curb: AddPiece("Curb", p, top, top + CurbHeight); break;
                    case RoadPieceKind.Asphalt: AddPiece("Asphalt", p, top, top + AsphaltHeight); break;
                    case RoadPieceKind.EdgeLine: AddPiece("EdgeLine", p, top, top + LineHeight); break;
                    case RoadPieceKind.CenterDash: AddPiece("CenterDash", p, top, top + LineHeight); break;
                    case RoadPieceKind.LaneDash: AddPiece("LaneDash", p, top, top + LineHeight); break;
                    case RoadPieceKind.Wall when p.Opening >= 0:
                        // A road opening's stretch (Task 47): the same wall, as a door of its own.
                        AddPrism($"Door{p.Opening}/Wall", new Prism(p.Rect, null, top, top + wall));
                        AddPrism($"Door{p.Opening}/Mortar", new Prism(p.Rect, null, top + wall, top + wall + 0.2f));
                        foreach (RectD brick in RoadGeometry.Bricks(p.Rect))
                            AddPrism($"Door{p.Opening}/Brick", new Prism(brick, null, top + wall, top + wall + BrickRelief));
                        break;
                    case RoadPieceKind.Wall:
                        // The body, a layer of mortar on top, and the bricks set in it, standing out a little.
                        Add("Wall", p.Rect, top, top + wall);
                        Add("Mortar", p.Rect, top + wall, top + wall + 0.2f);
                        foreach (RectD brick in RoadGeometry.Bricks(p.Rect)) Add("Brick", brick, top + wall, top + wall + BrickRelief);
                        break;
                }
            }
            // The ramp portal: a metal frame round the tunnel mouth, the dark opening, a row of lamps along its top.
            RectD t = DesignLayout.Tunnel;
            const double frame = 6;
            Add("Portal", RectD.FromMinMax(t.XMin - frame, t.YMin - frame, t.XMax + frame, t.YMin), top, top + PortalHeight);
            Add("Portal", RectD.FromMinMax(t.XMin - frame, t.YMax, t.XMax + frame, t.YMax + frame), top, top + PortalHeight * 0.6f);
            Add("Portal", RectD.FromMinMax(t.XMin - frame, t.YMin, t.XMin, t.YMax), top, top + PortalHeight);
            Add("Portal", RectD.FromMinMax(t.XMax, t.YMin, t.XMax + frame, t.YMax), top, top + PortalHeight);
            Add("Tunnel", t, top - 0.5f, top + 0.2f);
            for (double lx = t.XMin + 10; lx <= t.XMax - 9; lx += 11)
                Add("Lamp", new RectD(lx - 1.3, t.YMin - 4.3, 2.6, 2.6), top + PortalHeight, top + PortalHeight + 0.8f);

            ClearDoors();
            for (int k = 0; openings != null && k < openings.Count; k++) doors.Add(MakeDoor(k, boxes, wall + BrickRelief));
            foreach (var kv in boxes)
                if (!kv.Key.StartsWith("Door")) SetPart(kv.Key, kv.Value);
            foreach (string part in new List<string>(parts.Keys))
                if (!boxes.ContainsKey(part)) SetPart(part, new List<Prism>());
            FollowBoard(0);
        }

        /// <summary>Road opening <paramref name="k"/>'s stretch of wall as an object of its own: wall, mortar and bricks.</summary>
        Door MakeDoor(int k, Dictionary<string, List<Prism>> boxes, float height)
        {
            var d = new Door { Height = height };
            d.Root = new GameObject($"Door {k}") { hideFlags = HideFlags.DontSave };
            d.Root.transform.SetParent(transform, false);
            foreach (string part in new[] { "Wall", "Mortar", "Brick" })
            {
                if (!boxes.TryGetValue($"Door{k}/{part}", out List<Prism> list)) continue;
                var go = new GameObject(part, typeof(MeshFilter), typeof(MeshRenderer)) { hideFlags = HideFlags.DontSave };
                go.transform.SetParent(d.Root.transform, false);
                var mesh = new Mesh { name = $"Road Door {k} {part}", hideFlags = HideFlags.DontSave };
                Fill(mesh, list);
                Material material = MaterialFor(part);
                go.GetComponent<MeshFilter>().sharedMesh = mesh;
                var renderer = go.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = material;
                renderer.shadowCastingMode = part == "Mortar" ? ShadowCastingMode.Off : ShadowCastingMode.On;
                renderer.lightProbeUsage = LightProbeUsage.Off;
                renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
                d.Owned.Add((mesh, material));
            }
            return d;
        }

        /// <summary>A wall's height for this cell size: at least <see cref="WallHeight"/>, and 1.5 above the cubes.</summary>
        public static float WallHeightFor(double cellSize) => Mathf.Max(WallHeight, (float)(cellSize * 0.9 + 1.5));

        static RectD Grow(RectD r, double by) => RectD.FromMinMax(r.XMin - by, r.YMin - by, r.XMax + by, r.YMax + by);

        /// <summary>A piece standing from h0 to h1: a box over <c>Rect</c>, or a prism over <c>Corners</c> (a corner slice).</summary>
        readonly struct Prism
        {
            public Prism(RectD rect, PointD[] corners, float h0, float h1)
            {
                Rect = rect;
                Corners = corners;
                H0 = h0;
                H1 = h1;
            }

            public RectD Rect { get; }
            public PointD[] Corners { get; }
            public float H0 { get; }
            public float H1 { get; }
        }

        void SetPart(string part, List<Prism> boxes)
        {
            if (!parts.TryGetValue(part, out var p) || p.filter == null)
            {
                var go = new GameObject(part, typeof(MeshFilter), typeof(MeshRenderer)) { hideFlags = HideFlags.DontSave };
                go.transform.SetParent(transform, false);
                var mesh = new Mesh { name = "Road " + part, hideFlags = HideFlags.DontSave };
                Material material = MaterialFor(part);
                var renderer = go.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = material;
                // The flat road layers receive shadows but cast none (they would only shadow each other).
                bool stands = part == "Wall" || part == "Brick" || part == "Portal" || part == "Lamp";
                renderer.shadowCastingMode = stands ? ShadowCastingMode.On : ShadowCastingMode.Off;
                renderer.receiveShadows = part != "Lamp";
                renderer.lightProbeUsage = LightProbeUsage.Off;
                renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
                go.GetComponent<MeshFilter>().sharedMesh = mesh;
                p = (go.GetComponent<MeshFilter>(), mesh, material);
                parts[part] = p;
            }
            Fill(p.mesh, boxes);
            p.filter.gameObject.SetActive(boxes.Count > 0);
        }

        /// <summary>Boxes and prisms on the board as one mesh: no bottom faces, flat shaded.</summary>
        static void Fill(Mesh mesh, List<Prism> boxes)
        {
            var v = new List<Vector3>(boxes.Count * 20);
            var n = new List<Vector3>(boxes.Count * 20);
            var tri = new List<int>(boxes.Count * 30);
            foreach (Prism prism in boxes)
            {
                if (prism.Corners != null)
                {
                    AddPrism(v, n, tri, prism.Corners, prism.H0, prism.H1);
                    continue;
                }
                RectD r = prism.Rect;
                float h0 = prism.H0, h1 = prism.H1;
                Vector3 a = WorldMapper.FromDesign(r.XMin, r.YMax, h0); // near-left, bottom (design y down → world −z)
                Vector3 b = WorldMapper.FromDesign(r.XMax, r.YMin, h1); // far-right, top
                float x0 = a.x, x1 = b.x, y0 = a.y, y1 = b.y, z0 = a.z, z1 = b.z; // z0 near (smaller design y → larger z)
                if (z0 > z1) (z0, z1) = (z1, z0);
                Quad(v, n, tri, new Vector3(x0, y1, z0), new Vector3(x0, y1, z1), new Vector3(x1, y1, z1), new Vector3(x1, y1, z0), Vector3.up);
                Quad(v, n, tri, new Vector3(x0, y0, z0), new Vector3(x0, y1, z0), new Vector3(x1, y1, z0), new Vector3(x1, y0, z0), Vector3.back);
                Quad(v, n, tri, new Vector3(x1, y0, z1), new Vector3(x1, y1, z1), new Vector3(x0, y1, z1), new Vector3(x0, y0, z1), Vector3.forward);
                Quad(v, n, tri, new Vector3(x0, y0, z1), new Vector3(x0, y1, z1), new Vector3(x0, y1, z0), new Vector3(x0, y0, z0), Vector3.left);
                Quad(v, n, tri, new Vector3(x1, y0, z0), new Vector3(x1, y1, z0), new Vector3(x1, y1, z1), new Vector3(x1, y0, z1), Vector3.right);
            }
            mesh.Clear();
            mesh.indexFormat = v.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16;
            mesh.SetVertices(v);
            mesh.SetNormals(n);
            mesh.SetTriangles(tri, 0);
            mesh.RecalculateBounds();
        }

        /// <summary>A convex outline (design units) extruded from h0 to h1: its top, and a side for every edge, facing out.</summary>
        static void AddPrism(List<Vector3> v, List<Vector3> n, List<int> tri, PointD[] outline, float h0, float h1)
        {
            int count = outline.Length;
            var top = new Vector3[count];
            var bottom = new Vector3[count];
            Vector3 center = Vector3.zero;
            for (int k = 0; k < count; k++)
            {
                top[k] = WorldMapper.FromDesign(outline[k].X, outline[k].Y, h1);
                bottom[k] = WorldMapper.FromDesign(outline[k].X, outline[k].Y, h0);
                center += top[k];
            }
            center /= count;
            // Top: a fan from the first corner (degenerate triangles of a pie slice's tip have no area and draw nothing).
            for (int k = 1; k + 1 < count; k++) Triangle(v, n, tri, top[0], top[k], top[k + 1], Vector3.up);
            for (int k = 0; k < count; k++)
            {
                Vector3 a = top[k], b = top[(k + 1) % count];
                Vector3 edge = b - a;
                if (edge.sqrMagnitude < 1e-12f) continue;
                Vector3 normal = new Vector3(edge.z, 0, -edge.x).normalized;
                if (Vector3.Dot(normal, (a + b) / 2 - center) < 0) normal = -normal;
                Quad(v, n, tri, bottom[k], a, b, bottom[(k + 1) % count], normal);
            }
        }

        static void Triangle(List<Vector3> v, List<Vector3> n, List<int> tri, Vector3 a, Vector3 b, Vector3 c, Vector3 normal)
        {
            if (Vector3.Cross(b - a, c - a).sqrMagnitude < 1e-14f) return;
            int s = v.Count;
            v.Add(a);
            v.Add(b);
            v.Add(c);
            for (int k = 0; k < 3; k++) n.Add(normal);
            bool forward = Vector3.Dot(Vector3.Cross(b - a, c - a), normal) > 0;
            tri.Add(s);
            tri.Add(forward ? s + 1 : s + 2);
            tri.Add(forward ? s + 2 : s + 1);
        }

        /// <summary>A quad a-b-c-d facing <paramref name="normal"/> (wound so cross(b − a, c − a) points along it).</summary>
        static void Quad(List<Vector3> v, List<Vector3> n, List<int> tri, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal)
        {
            int s = v.Count;
            v.Add(a);
            v.Add(b);
            v.Add(c);
            v.Add(d);
            for (int k = 0; k < 4; k++) n.Add(normal);
            bool forward = Vector3.Dot(Vector3.Cross(b - a, c - a), normal) > 0;
            if (forward)
            {
                tri.Add(s); tri.Add(s + 1); tri.Add(s + 2);
                tri.Add(s); tri.Add(s + 2); tri.Add(s + 3);
            }
            else
            {
                tri.Add(s); tri.Add(s + 2); tri.Add(s + 1);
                tri.Add(s); tri.Add(s + 3); tri.Add(s + 2);
            }
        }

        Material MaterialFor(string part)
        {
            Color color;
            float smooth = 0.15f;
            switch (part)
            {
                case "Asphalt": color = Asphalt; smooth = 0.05f; break;
                case "Curb": color = Curb; break;
                case "EdgeLine": color = EdgeLine; break;
                case "CenterDash": color = CenterLine; break;
                case "LaneDash": color = LaneLine; break;
                case "Wall": color = WallSide; smooth = 0.05f; break;
                case "Mortar": color = Mortar; smooth = 0.05f; break;
                case "Brick": color = Brick; smooth = 0.1f; break;
                case "Portal": color = Metal; smooth = 0.5f; break;
                case "Tunnel": color = Tunnel; smooth = 0; break;
                default: color = Lamp; smooth = 0.6f; break;
            }
            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            Material m = baseMaterial != null ? new Material(baseMaterial) : new Material(lit != null ? lit : Shader.Find("Standard"));
            m.name = "Road " + part;
            m.hideFlags = HideFlags.DontSave;
            m.enableInstancing = true;
            m.SetColor("_BaseColor", color);
            m.color = color;
            m.SetFloat("_Smoothness", smooth);
            if (part == "Lamp")
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", color * 0.8f);
            }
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
