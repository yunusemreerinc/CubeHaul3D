using System;
using System.Collections.Generic;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Roads;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Trucks;
using CubeHaul.Presentation.Fx;
using CubeHaul.Presentation.Grid;
using UnityEngine;

namespace CubeHaul.Presentation.Trucks
{
    /// <summary>
    /// The trucks on the board (Tasks 14–15, docs/TRUCKS.md, docs/SESSION.md): each truck is a pooled
    /// <see cref="TruckVisual"/> following a <see cref="TruckMotion"/>. The model shows the motion's lane pose on the
    /// board, its heading as a yaw, its size growing out of and shrinking back into the tunnel, the wheels turning.
    ///
    /// Bound to a <see cref="GameSession"/> (<see cref="Bind"/>), it shows the session's trucks: one appears for every
    /// truck sent, and when a truck reaches its cube it takes that cube from the <see cref="GridPresenter"/> and plays
    /// the load (main.ts drawLoading: the cube rocks loose, rises, arcs into the bed, shrinks to fit and turns square
    /// with the truck); from LAND_AT on the truck's own cargo cube shows and the cube goes back to the grid's pool. The
    /// session moves the trucks; the owner calls <see cref="Render"/> after its steps. Trucks sent by hand with
    /// <see cref="Send"/> are moved here instead (<see cref="AutoStep"/> or <see cref="Step"/>).
    /// </summary>
    public sealed class TruckFleetView : MonoBehaviour
    {
        [SerializeField, Tooltip("Truck model (with a TruckVisual on its root). Empty: the built-in placeholder.")]
        TruckVisual prefab;
        [SerializeField, Tooltip("Base material for the paint (URP Lit); one copy per crate color.")]
        Material paintMaterial;
        [SerializeField, Min(0f), Tooltip("Speed of trucks sent by hand (1x, 2x, 3x); a session has its own.")]
        float speed = 1f;
        [SerializeField, Tooltip("Move trucks sent by hand in Update. Off: the owner calls Step.")]
        bool autoStep = true;
        [SerializeField, Tooltip("Dust when a cube is lifted, a puff when it lands in the bed. Optional.")]
        ParticleFx fx;
        [SerializeField, Tooltip("A soft dark patch under each truck (the Low quality level, without shadow maps).")]
        bool blobShadows;

        sealed class Active
        {
            public TruckMotion Motion;
            public TruckVisual Visual;
            /// <summary>Moved here (sent by hand), not by a session.</summary>
            public bool Owned;
            /// <summary>The cube being loaded, taken from the grid, and where it started (world).</summary>
            public GameObject LoadCube;
            public Vector3 LoadFrom;
            public Vector3 LoadFromScale;
            /// <summary>Cubes landed in the bed this trip, each with its puff (a big truck's several, Task 48).</summary>
            public int Landed;
            /// <summary>It has rolled up out of the tunnel onto the road (its tyre dust was shown, Task 40).</summary>
            public bool Emerged;
            /// <summary>It carries the level's last cube (a harder landing and a gold sparkle, Task 40).</summary>
            public bool Final;
        }

        readonly List<Active> active = new List<Active>();
        readonly Dictionary<TruckMotion, Active> byMotion = new Dictionary<TruckMotion, Active>();
        readonly Dictionary<int, (Material paint, Material trim, Material accent)> materials = new Dictionary<int, (Material, Material, Material)>();
        TruckPool pool;
        GameSession session;
        GridPresenter grid;
        Action<TruckMotion> onSent, onCollected;

        /// <summary>A truck sent by hand reached its cube (collect it now).</summary>
        public event Action<TruckMotion> Arrived;
        /// <summary>A truck is back in the tunnel and its model in the pool.</summary>
        public event Action<TruckMotion> Returned;

        public TruckPool Pool => pool ?? (pool = new TruckPool(transform, prefab));
        public int ActiveCount => active.Count;
        /// <summary>Cubes in the air between their cell and a truck's bed right now.</summary>
        public int LoadingCount
        {
            get
            {
                int n = 0;
                foreach (Active a in active) if (a.LoadCube != null) n++;
                return n;
            }
        }

        public GameSession Session => session;

        public TruckVisual Prefab
        {
            get => prefab;
            set => prefab = value;
        }

        /// <summary>
        /// Drives this truck model from now on (a theme's truck variant, Task 20): every truck goes back, and the pool
        /// of the old model is emptied. Call between levels.
        /// </summary>
        public void UsePrefab(TruckVisual model)
        {
            if (model == prefab) return;
            Clear();
            pool?.DestroyAll();
            pool = null;
            prefab = model;
        }

        /// <summary>
        /// Reduced motion (Task 23, Task 40): the cube lands in the bed without the squash, the body sits still on its
        /// wheels, and no tyre dust or sparkle is made (the cube still lands, the truck still drives).
        /// </summary>
        public bool ReducedMotion { get; set; }

        /// <summary>
        /// The game's clock for the effects (Task 40): paused, everything holds still, the particles too; at 2x and 3x
        /// they play faster. The trucks' own motions need nothing: they are read off the trucks, which the game moves.
        /// </summary>
        public void SetClock(bool paused, float gameSpeed)
        {
            if (fx != null) fx.SetClock(paused, gameSpeed);
        }

        public ParticleFx Fx
        {
            get => fx;
            set => fx = value;
        }

        public bool BlobShadows
        {
            get => blobShadows;
            set => blobShadows = value;
        }

        /// <summary>Cubes that have landed in a bed so far (each with its puff).</summary>
        public int Landings { get; private set; }
        /// <summary>Cubes lifted off the board so far (each with its dust).</summary>
        public int Lifts { get; private set; }
        /// <summary>Trucks that have rolled up out of the tunnel so far (each once, Task 40).</summary>
        public int Emerges { get; private set; }
        /// <summary>Last cubes that have landed so far (each with its sparkle, Task 40).</summary>
        public int FinalLandings { get; private set; }

        public bool AutoStep
        {
            get => autoStep;
            set => autoStep = value;
        }

        public float Speed
        {
            get => speed;
            set => speed = Mathf.Max(0f, value);
        }

        /// <summary>The model of a truck in the fleet (for tests and effects), or null.</summary>
        public TruckVisual VisualOf(TruckMotion motion) => motion != null && byMotion.TryGetValue(motion, out Active a) ? a.Visual : null;

        /// <summary>The cube being loaded into this truck right now, or null.</summary>
        public GameObject LoadingCubeOf(TruckMotion motion) => motion != null && byMotion.TryGetValue(motion, out Active a) ? a.LoadCube : null;

        /// <summary>Cubes that have landed (each with its puff) in this truck's bed so far; 0 for a truck not shown.</summary>
        public int LandingsOf(TruckMotion motion) => motion != null && byMotion.TryGetValue(motion, out Active a) ? a.Landed : 0;

        /// <summary>
        /// Shows this session's trucks from now on, taking loaded cubes from <paramref name="cubes"/>. Whatever the fleet
        /// showed before goes back to the pools. Null unbinds.
        /// </summary>
        public void Bind(GameSession gameSession, GridPresenter cubes)
        {
            Clear(); // while the old grid is still known, so loading cubes go back to it
            Unbind();
            // Nothing of the old game stays on screen: no dust, no puffs, no confetti, no second wave waiting (Task 40).
            if (fx != null) fx.Clear();
            session = gameSession;
            grid = cubes;
            if (session == null) return;
            onSent = OnSent;
            onCollected = OnCollected;
            session.TruckSent += onSent;
            session.CubeCollected += onCollected;
        }

        void Unbind()
        {
            if (session != null)
            {
                session.TruckSent -= onSent;
                session.CubeCollected -= onCollected;
            }
            session = null;
            grid = null;
        }

        void OnSent(TruckMotion motion) => Track(motion, ColorOf(motion.Color), owned: false);

        /// <summary>
        /// Shows the trucks the bound session has already (a session put back by undo, Task 33): those waiting in the
        /// ramp, on the road, loading and driving home, each where it is. A truck part way through loading takes its cube
        /// from the grid again (call it after the grid shows the picture, before it binds the board); a cube already in a
        /// bed is not landed again (no second puff).
        /// </summary>
        public void Adopt()
        {
            if (session == null) return;
            TruckFleet fleet = session.Fleet;
            for (int lane = 0; lane < RoadLayout.LaneCount; lane++)
            {
                Queue<TruckMotion>.Enumerator queued = fleet.Queue(lane);
                while (queued.MoveNext()) Track(queued.Current, ColorOf(queued.Current.Color), owned: false);
            }
            foreach (TruckMotion motion in fleet.OnRoad)
            {
                if (byMotion.ContainsKey(motion)) continue;
                // What it has done already is not shown again: no second puff, no second tyre dust.
                Track(motion, ColorOf(motion.Color), owned: false, landed: motion.CargoShown,
                    emerged: motion.State != TruckState.Out || motion.Fade >= 1 || motion.Legs > 0);
                // A cube still on its way into the bed (a big truck's may have others in it already, Task 48).
                if (motion.State == TruckState.Load && motion.CargoShown < motion.Load && grid != null)
                {
                    Active a = byMotion[motion];
                    GameObject cube = grid.TakeCube(motion.Cell, motion.Color);
                    if (cube == null) continue;
                    a.LoadCube = cube;
                    a.LoadFrom = cube.transform.position;
                    a.LoadFromScale = cube.transform.lossyScale;
                }
            }
        }

        void OnCollected(TruckMotion motion)
        {
            if (grid == null || !byMotion.TryGetValue(motion, out Active a)) return;
            GameObject cube = grid.TakeCube(motion.Cell, motion.Color);
            if (cube == null) return;
            a.LoadCube = cube;
            a.LoadFrom = cube.transform.position;
            a.LoadFromScale = cube.transform.lossyScale;
            // The board's last cube: the game decided that (it is empty now), the view only marks it.
            a.Final = session != null && session.Game.Board.Remaining == 0;
            Lifts++;
            // A little dust where it comes loose (main.ts pickUp).
            if (fx != null) fx.Dust(a.LoadFrom, a.LoadFromScale.x);
        }

        Color CargoColor(TruckMotion m)
        {
            PaletteColor p = ColorOf(m.Color);
            return new Color32(p.R, p.G, p.B, 255);
        }

        PaletteColor ColorOf(int color)
        {
            CubeField field = grid != null ? grid.Field : null;
            if (field != null && color >= 0 && color < field.Palette.Length) return field.Palette[color];
            return new PaletteColor(200, 200, 200);
        }

        /// <summary>Sends a truck by hand on its planned trip, in the crate's color. It starts down in its tunnel lane.</summary>
        public TruckMotion Send(TruckRoute route, PointD cube, double cellSize, RoadRing ring, PaletteColor color)
        {
            var motion = new TruckMotion(route, cube, cellSize, ring);
            Track(motion, color, owned: true);
            return motion;
        }

        void Track(TruckMotion motion, PaletteColor color, bool owned, int landed = 0, bool emerged = false)
        {
            TruckVisual visual = Pool.Get();
            (Material paint, Material trim, Material accent) = MaterialsFor(color);
            visual.SetPaint(paint, trim, accent);
            // The cube in the bed is one of the board's cubes: same rounded mesh, same material.
            if (grid != null) visual.SetCargoLook(grid.CubeMeshShared, grid.MaterialOf(motion.Color));
            // A big truck (Task 48): high sides, its pips and a cargo stack; a truck of one cube hides them (pooled).
            visual.SetCapacity(motion.Capacity, PipMaterial);
            visual.SetCargoSettle(1);
            visual.SetBodyPose(0f, 0f);
            visual.SetBlobShadow(blobShadows);
            visual.SetWild(motion.Wild ? WildMaterial : null);
            visual.ResetWheels();
            var a = new Active { Motion = motion, Visual = visual, Owned = owned, Landed = landed, Emerged = emerged };
            active.Add(a);
            byMotion[motion] = a;
            Place(a, 1f);
        }

        void Update()
        {
            if (autoStep && Application.isPlaying) Step(Mathf.Min(Time.deltaTime, 0.05f) * speed);
        }

        /// <summary>Moves the trucks sent by hand on by <paramref name="simSeconds"/>, then draws every truck.</summary>
        public void Step(float simSeconds)
        {
            for (int i = 0; i < active.Count; i++)
            {
                Active a = active[i];
                if (!a.Owned) continue;
                TruckEvents e = a.Motion.Advance(simSeconds);
                if ((e & TruckEvents.Arrived) != 0) Arrived?.Invoke(a.Motion);
            }
            Render(1f);
        }

        /// <summary>
        /// Draws every truck <paramref name="alpha"/> (0..1) of the way from its last simulation step to its current
        /// one, and every cube being loaded; trucks back in the tunnel go back to the pool.
        /// </summary>
        public void Render(float alpha)
        {
            for (int i = 0; i < active.Count; i++)
            {
                Active a = active[i];
                if (a.Motion.State == TruckState.Gone)
                {
                    Release(a);
                    active.RemoveAt(i--);
                    Returned?.Invoke(a.Motion);
                    continue;
                }
                Place(a, alpha);
            }
        }

        void Place(Active a, float alpha)
        {
            TruckMotion m = a.Motion;
            TruckVisual v = a.Visual;
            m.Interpolate(alpha, out PointD pose, out double angle, out double fade);
            bool visible = fade > 0.02;
            if (v.gameObject.activeSelf != visible) v.gameObject.SetActive(visible);
            if (visible)
            {
                float scale = (float)(m.CarScale * CargoLook.BodyScale(m.Capacity) * (0.55 + 0.45 * fade) * WorldMapper.UnitsPerDesign);
                // Climbing out of the tunnel it rises to the board; rolling back down it sinks below it.
                float sink = (float)((1 - fade) * 8);
                Transform t = v.transform;
                t.localPosition = WorldMapper.FromDesign(pose.X, pose.Y, GridPresenter.BoardTop - sink);
                t.localRotation = Quaternion.Euler(0f, 90f + (float)(angle * Mathf.Rad2Deg), 0f);
                t.localScale = Vector3.one * scale;
                v.SetCargoCount(m.CargoShown);
                v.SetBlobShadow(blobShadows);
                // How the body sits on its wheels, read off the trip (TruckFeel, Task 40): squat pulling out, nose down
                // stopping, a dip as the cube lands, squat pulling away. Nothing with reduced motion.
                TruckBodyPose body = TruckFeel.Body(m, ReducedMotion);
                v.SetBodyPose((float)body.Pitch, (float)body.Lift);
                // The cube settles into the bed: it lands a little squashed and springs back with a small bounce while the
                // truck finishes loading (the last cube: harder).
                v.SetCargoSettle(m.CargoVisible && m.State == TruckState.Load ? (float)TruckFeel.CargoSettle(m.LoadProgress, a.Final, ReducedMotion) : 1f);
                float design = v.transform.lossyScale.x / WorldMapper.UnitsPerDesign;
                if (!a.Emerged && m.State == TruckState.Out && m.Fade >= 1)
                {
                    // Up out of the tunnel onto the road: a little tyre dust behind it, once.
                    a.Emerged = true;
                    Emerges++;
                    if (fx != null && !ReducedMotion) fx.Kick(t.position - t.forward * (float)(TruckMotion.Length * 0.4) * t.lossyScale.x, design);
                }
                if (m.HasCargo && m.CargoShown > a.Landed)
                {
                    // Each cube as it lands, where it sits (a big truck's own anchor, Task 48).
                    a.Landed = m.CargoShown;
                    Landings++;
                    Vector3 at = v.CargoAnchor(m.CargoShown - 1).position;
                    if (fx != null && v.Cargo != null) fx.Puff(at, design);
                    if (a.Final)
                    {
                        FinalLandings++;
                        if (fx != null && v.Cargo != null && !ReducedMotion) fx.Sparkle(at, CargoColor(m), design);
                    }
                }
                v.Roll(m.Odometer, (float)(1 / m.CarScale));
            }
            if (a.LoadCube != null) PlaceLoadingCube(a, angle);
        }

        /// <summary>main.ts drawLoading in 3D: from the cube's spot on the board into the truck's bed.</summary>
        void PlaceLoadingCube(Active a, double angle)
        {
            TruckMotion m = a.Motion;
            Renderer cargo = a.Visual.Cargo;
            CubeLoadFrame f = CubeLoad.At(m.LoadProgress, session != null ? session.Roads.CellSize : 10);
            if (!f.InFlight || cargo == null || m.State != TruckState.Load)
            {
                grid?.ReturnCube(a.LoadCube);
                a.LoadCube = null;
                return;
            }
            // Into the place of the cube it is (a big truck's k-th, Task 48).
            Transform bed = a.Visual.CargoAnchor(m.Load - 1);
            Transform cube = a.LoadCube.transform;
            float e = (float)f.Along;
            float worldPerDesign = WorldMapper.UnitsPerDesign * transform.lossyScale.y;
            Vector3 at = Vector3.Lerp(a.LoadFrom, bed.position, e) + Vector3.up * (float)(f.Height * worldPerDesign);
            cube.position = at;
            // It turns the short way round to sit square in the bed (a cube looks the same every quarter turn).
            float yaw = (float)((f.Rock + CubeLoad.AlignTurn(angle) * e) * Mathf.Rad2Deg);
            cube.rotation = Quaternion.Euler(0f, yaw, 0f);
            Vector3 size = Vector3.Lerp(a.LoadFromScale, bed.lossyScale, e);
            Vector3 parent = cube.parent != null ? cube.parent.lossyScale : Vector3.one;
            cube.localScale = new Vector3(size.x / parent.x, size.y / parent.y, size.z / parent.z);
        }

        /// <summary>The Wild Truck mark's gold (Task 34), shared by every wild truck.</summary>
        public static readonly Color WildGold = new Color32(0xff, 0xc8, 0x1e, 0xff);

        Material wildMaterial;

        Material WildMaterial
        {
            get
            {
                if (wildMaterial != null) return wildMaterial;
                Material m = paintMaterial != null ? new Material(paintMaterial) : new Material(Shader.Find("Universal Render Pipeline/Lit"));
                m.name = "Wild Truck Mark";
                m.hideFlags = HideFlags.DontSave;
                m.SetColor("_BaseColor", WildGold);
                m.color = WildGold;
                if (m.HasProperty("_EmissionColor"))
                {
                    m.EnableKeyword("_EMISSION");
                    m.SetColor("_EmissionColor", WildGold * 0.45f);
                }
                return wildMaterial = m;
            }
        }

        Material pipMaterial;

        /// <summary>An empty capacity pip's look (Task 48): pale, shared by every big truck.</summary>
        Material PipMaterial
        {
            get
            {
                if (pipMaterial != null) return pipMaterial;
                Material m = paintMaterial != null ? new Material(paintMaterial) : new Material(Shader.Find("Universal Render Pipeline/Lit"));
                m.name = "Capacity Pip (empty)";
                m.hideFlags = HideFlags.DontSave;
                m.SetColor("_BaseColor", PipEmpty);
                m.color = PipEmpty;
                return pipMaterial = m;
            }
        }

        /// <summary>An empty capacity pip's color (Task 48).</summary>
        public static readonly Color PipEmpty = new Color32(0xee, 0xee, 0xe8, 0xff);

        /// <summary>This truck shows the Wild Truck's mark (Task 34).</summary>
        public bool ShowsWildMark(TruckMotion motion) => VisualOf(motion) is TruckVisual v && v.WildMarkShown;

        void Release(Active a)
        {
            if (a.LoadCube != null) grid?.ReturnCube(a.LoadCube);
            a.LoadCube = null;
            pool?.Release(a.Visual);
            byMotion.Remove(a.Motion);
        }

        (Material, Material, Material) MaterialsFor(PaletteColor p)
        {
            int key = p.GetHashCode();
            if (materials.TryGetValue(key, out var set) && set.Item1 != null) return set;
            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            Material paint = paintMaterial != null ? new Material(paintMaterial) : new Material(lit);
            var color = new Color32(p.R, p.G, p.B, 255);
            paint.name = "Truck Paint " + p;
            paint.hideFlags = HideFlags.DontSave;
            paint.enableInstancing = true;
            paint.SetColor("_BaseColor", color);
            paint.color = color;
            Material trim = new Material(paint) { name = "Truck Trim " + p, hideFlags = HideFlags.DontSave };
            Color dark = (Color)color * 0.5f;
            dark.a = 1;
            trim.SetColor("_BaseColor", dark);
            trim.color = dark;
            // The roof and the bed's rim: a lighter tint (cube-hunt's truck: shade(color, 0.3) on the roof).
            Material accent = new Material(paint) { name = "Truck Accent " + p, hideFlags = HideFlags.DontSave };
            Color light = Color.Lerp(color, Color.white, 0.35f);
            accent.SetColor("_BaseColor", light);
            accent.color = light;
            materials[key] = (paint, trim, accent);
            return (paint, trim, accent);
        }

        /// <summary>Sends every truck back to the pool at once (a new level), and every cube being loaded to the grid.</summary>
        public void Clear()
        {
            foreach (Active a in active) Release(a);
            active.Clear();
            byMotion.Clear();
        }

        void OnDestroy()
        {
            Unbind();
            pool?.DestroyAll();
            foreach (var set in materials.Values)
            {
                DestroyNow(set.Item1);
                DestroyNow(set.Item2);
                DestroyNow(set.Item3);
            }
            materials.Clear();
            DestroyNow(pipMaterial);
            pipMaterial = null;
        }

        static void DestroyNow(UnityEngine.Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) Destroy(o);
            else DestroyImmediate(o);
        }
    }
}
