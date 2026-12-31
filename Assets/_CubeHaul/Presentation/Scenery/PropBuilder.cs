using System;
using System.Collections.Generic;
using CubeHaul.Gameplay.Environments;
using UnityEngine;

namespace CubeHaul.Presentation.Scenery
{
    /// <summary>
    /// Builds the theme environments' decoration (Task 39, docs/ENVIRONMENTS.md): original low-poly props made in code
    /// from Unity's built-in cube and cylinder and a few low-poly solids made here (no imported model, no texture,
    /// nothing to license): the first environments' props below, the shelf themes' from <see cref="PropModels"/>. Each is
    /// inside its kind's box (<see cref="PropKinds"/>, a PlayMode test measures it), standing on the ground at its design point, facing the
    /// camera. No colliders: decoration never takes a tap. Parts are in design units under a root scaled to the world.
    /// </summary>
    public static class PropBuilder
    {
        /// <summary>
        /// One prop: a root at the prop's place (turned by its yaw, scaled) holding its parts, painted with
        /// <paramref name="materialFor"/> (a material for a color name of <see cref="EnvironmentPalette"/>).
        /// </summary>
        public static GameObject Build(PropPlacement p, Func<string, Material> materialFor, Transform parent = null)
        {
            if (p == null) throw new ArgumentNullException(nameof(p));
            if (materialFor == null) throw new ArgumentNullException(nameof(materialFor));
            var root = new GameObject("Prop " + p.Kind);
            root.transform.SetParent(parent, false);
            root.transform.localPosition = WorldMapper.FromDesign(p.X, p.Y);
            root.transform.localRotation = Quaternion.Euler(0, (float)p.Yaw, 0);
            root.transform.localScale = Vector3.one * (float)(WorldMapper.UnitsPerDesign * p.Scale);
            var b = new Parts(root.transform, materialFor, p.Color);
            switch (p.Kind)
            {
                case PropKinds.Tree: Tree(b); break;
                case PropKinds.Pine: Pine(b); break;
                case PropKinds.Bush: Bush(b); break;
                case PropKinds.Rock: Rock(b); break;
                case PropKinds.Log: Log(b); break;
                case PropKinds.Grass: Grass(b); break;
                case PropKinds.Flower: Flower(b); break;
                case PropKinds.Flowerbed: Flowerbed(b); break;
                case PropKinds.Hedge: Hedge(b); break;
                case PropKinds.Fence: Fence(b); break;
                case PropKinds.Stone: b.Cyl("Stone", 0, 0.75f, 0, 9, 1.5f, 8, b.Main); break;
                case PropKinds.Pond: Pond(b); break;
                case PropKinds.House: House(b); break;
                case PropKinds.Garage: Garage(b); break;
                case PropKinds.Cone: Cone(b); break;
                case PropKinds.Lamp: Lamp(b); break;
                case PropKinds.Bench: Bench(b); break;
                case PropKinds.Hydrant: Hydrant(b); break;
                case PropKinds.Pencil: Pencil(b); break;
                case PropKinds.Eraser: Eraser(b); break;
                case PropKinds.Notebook: Notebook(b); break;
                case PropKinds.Block: Block(b); break;
                case PropKinds.Mug: Mug(b); break;
                case PropKinds.Ruler: Ruler(b); break;
                case PropKinds.Crayon: Crayon(b); break;
                case PropKinds.Can: Can(b); break;
                case PropKinds.Toolbox: Toolbox(b); break;
                case PropKinds.Jar: Jar(b); break;
                case PropKinds.Brush: Brush(b); break;
                default:
                    if (!PropModels.TryGet(p.Kind, out IReadOnlyList<PropPart> parts)) throw new ArgumentException($"unknown prop kind \"{p.Kind}\"");
                    foreach (PropPart part in parts) b.Add(part);
                    break;
            }
            return root;
        }

        /// <summary>What a builder works with: the root, the prop's own color and the shared palette.</summary>
        sealed class Parts
        {
            readonly Transform root;
            readonly Func<string, Material> materialFor;

            public Parts(Transform root, Func<string, Material> materialFor, string color)
            {
                this.root = root;
                this.materialFor = materialFor;
                Main = materialFor(color);
            }

            public Material Main { get; }
            public Material Of(string color) => materialFor(color);

            /// <summary>A part of a <see cref="PropModels"/> model.</summary>
            public void Add(PropPart p)
            {
                bool cylinder = p.Shape == PartShape.Cylinder;
                GameObject go = Primitive(cylinder ? PrimitiveType.Cylinder : PrimitiveType.Cube, p.Shape.ToString(), root);
                if (!cylinder && p.Shape != PartShape.Box) go.GetComponent<MeshFilter>().sharedMesh = Solid(p.Shape);
                go.transform.localPosition = new Vector3((float)p.X, (float)p.Y, (float)p.Z);
                go.transform.localRotation = Quaternion.Euler((float)p.Pitch, (float)p.Yaw, (float)p.Roll);
                // Unity's cylinder is two units high.
                go.transform.localScale = new Vector3((float)p.W, (float)(cylinder ? p.H / 2 : p.H), (float)p.D);
                go.GetComponent<MeshRenderer>().sharedMaterial = p.Color == null ? Main : Of(p.Color);
            }

            /// <summary>A box centered at (x, y, z), local design units: x across, y up, z = -design y (towards the far side).</summary>
            public void Box(string name, float x, float y, float z, float w, float h, float d, Material m, float yaw = 0)
            {
                GameObject go = Primitive(PrimitiveType.Cube, name, root);
                go.transform.localPosition = new Vector3(x, y, z);
                go.transform.localRotation = Quaternion.Euler(0, yaw, 0);
                go.transform.localScale = new Vector3(w, h, d);
                go.GetComponent<MeshRenderer>().sharedMaterial = m;
            }

            /// <summary>An upright cylinder (or an elliptic one: <paramref name="w"/> across, <paramref name="d"/> deep).</summary>
            public void Cyl(string name, float x, float y, float z, float w, float h, float d, Material m)
            {
                GameObject go = Primitive(PrimitiveType.Cylinder, name, root);
                go.transform.localPosition = new Vector3(x, y, z);
                go.transform.localScale = new Vector3(w, h / 2, d);
                go.GetComponent<MeshRenderer>().sharedMaterial = m;
            }

            /// <summary>A cylinder lying along x: <paramref name="length"/> long, <paramref name="diameter"/> thick.</summary>
            public void Rod(string name, float x, float y, float z, float length, float diameter, Material m)
            {
                GameObject go = Primitive(PrimitiveType.Cylinder, name, root);
                go.transform.localPosition = new Vector3(x, y, z);
                go.transform.localRotation = Quaternion.Euler(0, 0, 90);
                go.transform.localScale = new Vector3(diameter, length / 2, diameter);
                go.GetComponent<MeshRenderer>().sharedMaterial = m;
            }
        }

        /// <summary>
        /// The models' round and pointed solids, a unit across like Unity's cube, centered (Unity has no cone, pyramid or
        /// dome, and its sphere is 768 triangles: too many for a prop the size of a fingertip). Made once and shared by
        /// every prop: the environment merges copies of them, so they are never drawn or destroyed themselves.
        /// </summary>
        static readonly Dictionary<PartShape, Mesh> Solids = new Dictionary<PartShape, Mesh>();

        static Mesh Solid(PartShape shape)
        {
            if (Solids.TryGetValue(shape, out Mesh made) && made != null) return made;
            const int Sides = 16;
            var points = new List<Vector3>();
            var normals = new List<Vector3>();
            var triangles = new List<int>();
            int Corner(Vector3 p, Vector3 n)
            {
                points.Add(p);
                normals.Add(n.normalized);
                return points.Count - 1;
            }
            // Unity's winding: clockwise seen from outside, the side the corners' normals are on.
            void Face(int a, int b, int c)
            {
                bool outward = Vector3.Dot(Vector3.Cross(points[b] - points[a], points[c] - points[a]), normals[a] + normals[b] + normals[c]) >= 0;
                triangles.Add(a);
                triangles.Add(outward ? b : c);
                triangles.Add(outward ? c : b);
            }
            Vector3 Rim(int side, float radius, float y)
            {
                float turn = side * 2 * Mathf.PI / Sides;
                return new Vector3(radius * Mathf.Cos(turn), y, radius * Mathf.Sin(turn));
            }
            void Base()
            {
                int middle = Corner(new Vector3(0, -0.5f, 0), Vector3.down), first = points.Count;
                for (int i = 0; i < Sides; i++) Corner(Rim(i, 0.5f, -0.5f), Vector3.down);
                for (int i = 0; i < Sides; i++) Face(middle, first + i, first + (i + 1) % Sides);
            }
            // The rounded side from angle "from" to the top: circles of corners, the last one all at the top.
            void Round(float from, int rings, Func<float, float> height, float lean)
            {
                int first = points.Count;
                for (int j = 0; j <= rings; j++)
                {
                    float up = Mathf.Lerp(from, Mathf.PI / 2, j / (float)rings);
                    for (int i = 0; i < Sides; i++) Corner(Rim(i, 0.5f * Mathf.Cos(up), height(up)), Rim(i, Mathf.Cos(up), Mathf.Sin(up) * lean));
                }
                for (int j = 0; j < rings; j++)
                    for (int i = 0; i < Sides; i++)
                    {
                        int a = first + j * Sides + i, b = first + j * Sides + (i + 1) % Sides;
                        if (j > 0 || from > -1) Face(a, b, b + Sides);
                        if (j < rings - 1) Face(a, b + Sides, a + Sides);
                    }
            }
            switch (shape)
            {
                case PartShape.Ball:
                    Round(-Mathf.PI / 2, 10, up => 0.5f * Mathf.Sin(up), 1);
                    break;
                case PartShape.Dome:
                    // As high as its box: the half ball stretched to twice its height, its normals to match.
                    Base();
                    Round(0, 5, up => Mathf.Sin(up) - 0.5f, 0.5f);
                    break;
                case PartShape.Cone:
                    Base();
                    for (int i = 0; i < Sides; i++)
                    {
                        // The side leans out by its radius over its height, a half.
                        Vector3 n = Rim(i, 1, 0.5f), next = Rim(i + 1, 1, 0.5f);
                        Face(Corner(Rim(i, 0.5f, -0.5f), n), Corner(Rim(i + 1, 0.5f, -0.5f), next), Corner(new Vector3(0, 0.5f, 0), n + next));
                    }
                    break;
                case PartShape.Pyramid:
                    var corners = new[] { new Vector3(-0.5f, -0.5f, -0.5f), new Vector3(0.5f, -0.5f, -0.5f), new Vector3(0.5f, -0.5f, 0.5f), new Vector3(-0.5f, -0.5f, 0.5f) };
                    for (int i = 0; i < 4; i++)
                    {
                        Vector3 a = corners[i], b = corners[(i + 1) % 4], n = new Vector3(a.x + b.x, 0.5f, a.z + b.z);
                        Face(Corner(a, n), Corner(b, n), Corner(new Vector3(0, 0.5f, 0), n));
                        Face(Corner(a, Vector3.down), Corner(b, Vector3.down), Corner(new Vector3(0, -0.5f, 0), Vector3.down));
                    }
                    break;
                default: throw new ArgumentOutOfRangeException(nameof(shape));
            }
            var mesh = new Mesh { name = "Prop " + shape, hideFlags = HideFlags.HideAndDontSave };
            mesh.SetVertices(points);
            mesh.SetNormals(normals);
            // The built-in solids have them, and one merged mesh wants the same channels from every part.
            mesh.SetUVs(0, new Vector2[points.Count]);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            Solids[shape] = mesh;
            return mesh;
        }

        static GameObject Primitive(PrimitiveType type, string name, Transform parent)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            // Immediately, also in Play mode: decoration must never take a tap or a raycast, not even for a frame.
            UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());
            go.name = name;
            go.transform.SetParent(parent, false);
            return go;
        }

        // ---- Natural life and the garden ----

        static void Tree(Parts b)
        {
            b.Cyl("Trunk", 0, 7, 0, 4, 14, 4, b.Of("bark"));
            b.Box("Crown", 0, 20, 0, 18, 12, 18, b.Main);
            b.Box("Crown Top", 0, 30, 0, 12, 10, 12, b.Main, 45);
            b.Box("Crown Tip", 0, 35.5f, 0, 5, 1, 5, b.Main);
        }

        static void Pine(Parts b)
        {
            b.Cyl("Trunk", 0, 4, 0, 3, 8, 3, b.Of("bark"));
            b.Box("Tier 1", 0, 13, 0, 9.8f, 12, 9.8f, b.Main, 45);
            b.Box("Tier 2", 0, 23, 0, 7.5f, 11, 7.5f, b.Main, 45);
            b.Box("Tier 3", 0, 33.5f, 0, 5, 11, 5, b.Main, 45);
            b.Box("Tip", 0, 39.5f, 0, 1.6f, 1, 1.6f, b.Main);
        }

        static void Bush(Parts b)
        {
            b.Box("Body", 0, 3.5f, 0, 11, 7, 9, b.Main);
            b.Box("Side", -4, 3, 1, 6, 6, 6, b.Main);
            b.Box("Top", 3, 7.5f, -1, 7, 3, 6, b.Main);
        }

        static void Rock(Parts b)
        {
            b.Box("Rock", 0, 2.5f, 0, 9, 5, 7, b.Main, 20);
            b.Box("Top", 1.5f, 5.5f, 0.5f, 5, 3, 4, b.Main, -15);
        }

        static void Log(Parts b)
        {
            b.Rod("Log", 0, 3, 0, 22, 6, b.Main);
            b.Rod("End L", -10.8f, 3, 0, 0.3f, 5, b.Of("soil"));
            b.Rod("End R", 10.8f, 3, 0, 0.3f, 5, b.Of("soil"));
        }

        static void Grass(Parts b)
        {
            b.Box("Blade 1", -2, 2, 0.5f, 1.4f, 4, 1.4f, b.Main);
            b.Box("Blade 2", 0, 2.5f, -0.8f, 1.4f, 5, 1.4f, b.Main);
            b.Box("Blade 3", 2, 1.75f, 0.6f, 1.4f, 3.5f, 1.4f, b.Main);
            b.Box("Blade 4", 1, 1.5f, 2, 1.2f, 3, 1.2f, b.Main);
            b.Box("Blade 5", -1.2f, 1.25f, -2.2f, 1.2f, 2.5f, 1.2f, b.Main);
        }

        static void Flower(Parts b)
        {
            b.Box("Stem", 0, 2.5f, 0, 0.8f, 5, 0.8f, b.Of("leafDark"));
            b.Box("Leaf", 1.2f, 2, 0, 2, 0.6f, 1.2f, b.Of("leaf"));
            b.Box("Head", 0, 5.75f, 0, 4, 2.5f, 4, b.Main, 45);
        }

        static void Flowerbed(Parts b)
        {
            b.Box("Soil", 0, 1.5f, 0, 22, 3, 10, b.Of("soil"));
            b.Box("Leaves", 0, 3.5f, 0, 20, 1, 8, b.Of("leafDark"));
            for (int k = 0; k < 5; k++) b.Box("Flower " + (k + 1), -8 + 4 * k, 4.75f, k % 2 == 0 ? 1.5f : -1.5f, 3, 2.5f, 3, b.Main);
        }

        static void Hedge(Parts b)
        {
            b.Box("Hedge", 0, 4, 0, 30, 8, 8, b.Main);
            b.Box("Top", 0, 8.5f, 0, 28, 1, 6, b.Of("leaf"));
        }

        static void Fence(Parts b)
        {
            for (int k = 0; k < 5; k++) b.Box("Post " + (k + 1), -14.2f + 7.1f * k, 4, 0, 1.6f, 8, 1.6f, b.Main);
            b.Box("Rail Low", 0, 3, 0, 30, 1, 1, b.Main);
            b.Box("Rail High", 0, 6, 0, 30, 1, 1, b.Main);
        }

        static void Pond(Parts b)
        {
            b.Cyl("Rim", 0, 0.3f, 0, 46, 0.6f, 28, b.Of("stone"));
            b.Cyl("Water", 0, 0.5f, 0, 41, 1, 23, b.Main);
        }

        // ---- The miniature town ----

        static void House(Parts b)
        {
            b.Box("Walls", 0, 10, 0, 26, 20, 22, b.Of("wallCream"));
            b.Box("Roof", 0, 22.5f, 0, 30, 5, 26, b.Main);
            b.Box("Roof Middle", 0, 27, 0, 23, 4, 19, b.Main);
            b.Box("Roof Top", 0, 30.5f, 0, 15, 3, 12, b.Main);
            b.Box("Chimney", 8, 31, 4, 3, 6, 3, b.Of("stoneDark"));
            b.Box("Door", -5, 4.5f, -11.1f, 5, 9, 0.2f, b.Of("woodDark"));
            b.Box("Window", 6, 12, -11.1f, 5, 4, 0.2f, b.Of("lampLight"));
            b.Box("Window Up", -5, 15, -11.1f, 4, 3, 0.2f, b.Of("lampLight"));
        }

        static void Garage(Parts b)
        {
            // The door stands clear of the wall: two colors on one plane would flicker.
            b.Box("Walls", 0, 9, 0.1f, 36, 18, 27.8f, b.Of("concrete"));
            b.Box("Roof", 0, 19, 0, 34, 2, 26, b.Of("stoneDark"));
            b.Box("Door", 0, 6.5f, -13.9f, 20, 13, 0.2f, b.Main);
            b.Box("Sign", 0, 22, -12, 14, 4, 1, b.Of("lampLight"));
        }

        static void Cone(Parts b)
        {
            b.Box("Base", 0, 0.4f, 0, 5, 0.8f, 5, b.Main);
            b.Box("Body", 0, 1.8f, 0, 3.6f, 2, 3.6f, b.Main);
            b.Box("Stripe", 0, 3.8f, 0, 2.6f, 2, 2.6f, b.Of("fenceWhite"));
            b.Box("Tip", 0, 5.9f, 0, 1.6f, 2.2f, 1.6f, b.Main);
        }

        static void Lamp(Parts b)
        {
            b.Cyl("Base", 0, 0.75f, 0, 4, 1.5f, 4, b.Main);
            b.Cyl("Pole", 0, 15, 0, 1.2f, 28, 1.2f, b.Main);
            b.Box("Glow", 0, 29.3f, 0, 3, 0.4f, 3, b.Of("lampLight"));
            b.Box("Head", 0, 30.75f, 0, 4, 2.5f, 4, b.Of("graphite"));
        }

        static void Bench(Parts b)
        {
            b.Box("Seat", 0, 4, 0, 18, 1, 5, b.Main);
            b.Box("Back", 0, 5.75f, 2.3f, 18, 2.5f, 1, b.Main);
            b.Box("Leg L", -8, 1.75f, 0, 1, 3.5f, 5, b.Of("metal"));
            b.Box("Leg R", 8, 1.75f, 0, 1, 3.5f, 5, b.Of("metal"));
        }

        static void Hydrant(Parts b)
        {
            b.Cyl("Body", 0, 3, 0, 3.4f, 6, 3.4f, b.Main);
            b.Cyl("Cap", 0, 6.5f, 0, 2.4f, 1, 2.4f, b.Main);
            b.Box("Nozzles", 0, 3.5f, 0, 5, 1, 1.2f, b.Of("metal"));
        }

        // ---- The desk and the workshop ----

        static void Pencil(Parts b)
        {
            b.Rod("Body", -1, 2, 0, 26, 4, b.Main);
            b.Rod("Ferrule", -15, 2, 0, 2, 4, b.Of("metal"));
            b.Rod("Eraser", -16.5f, 2, 0, 1, 3.8f, b.Of("eraserPink"));
            b.Rod("Wood", 13.5f, 2, 0, 3, 2.8f, b.Of("woodLight"));
            b.Rod("Lead", 16, 2, 0, 2, 1.2f, b.Of("graphite"));
        }

        static void Eraser(Parts b)
        {
            b.Box("Eraser", 0, 1.8f, 0, 12, 3.6f, 6.6f, b.Main);
            b.Box("Sleeve", -2, 2, 0, 6, 4, 7, b.Of("paintBlue"));
        }

        static void Notebook(Parts b)
        {
            b.Box("Back Cover", 0, 0.2f, 0, 28, 0.4f, 36, b.Main);
            b.Box("Pages", 0.5f, 1.4f, 0, 27, 2, 35, b.Of("paper"));
            b.Box("Cover", 0, 2.65f, 0, 28, 0.5f, 36, b.Main);
            b.Box("Band", 10, 1.5f, 0, 1, 3, 35.8f, b.Of("graphite"));
        }

        static void Block(Parts b)
        {
            // The mark stands clear of the front: two colors on one plane would flicker.
            b.Box("Block", 0, 4.75f, 0.05f, 10, 9.5f, 9.9f, b.Main);
            b.Box("Top Mark", 0, 9.75f, 0, 6, 0.5f, 6, b.Of("petalWhite"));
            b.Box("Front Mark", 0, 4.75f, -4.95f, 6, 6, 0.1f, b.Of("petalWhite"));
        }

        static void Mug(Parts b)
        {
            // Body and handle centered together across the box; the tea stands clear of the rim (one plane would flicker).
            b.Cyl("Body", -0.6f, 5.25f, 0, 7.6f, 10.5f, 7.6f, b.Main);
            b.Cyl("Tea", -0.6f, 10.4f, 0, 6.4f, 0.4f, 6.4f, b.Of("bark"));
            b.Box("Handle", 3.8f, 5.5f, 0, 1.2f, 5, 1.4f, b.Main);
        }

        static void Ruler(Parts b)
        {
            b.Box("Ruler", 0, 0.4f, 0, 48, 0.8f, 7, b.Main);
            for (int k = 0; k <= 11; k++) b.Box("Tick " + k, -22 + 4 * k, 0.9f, 2.6f, 0.4f, 0.2f, k % 2 == 0 ? 1.8f : 1, b.Of("graphite"));
        }

        static void Crayon(Parts b)
        {
            b.Rod("Body", -1.5f, 1.5f, 0, 15, 3, b.Main);
            b.Rod("Tip", 7, 1.5f, 0, 2, 2, b.Main);
            b.Rod("Point", 8.5f, 1.5f, 0, 1, 1, b.Main);
        }

        static void Can(Parts b)
        {
            b.Cyl("Can", 0, 5, 0, 10, 10, 10, b.Main);
            b.Cyl("Rim", 0, 10.5f, 0, 10.6f, 1, 10.6f, b.Of("metal"));
            b.Box("Handle", 0, 11.5f, 0, 8, 1, 0.6f, b.Of("metal"));
        }

        static void Toolbox(Parts b)
        {
            b.Box("Box", 0, 4, 0, 26, 8, 12, b.Main);
            b.Box("Lid", 0, 8.75f, 0, 26, 1.5f, 12, b.Of("graphite"));
            b.Box("Post L", -6, 10.5f, 0, 1, 2, 1, b.Of("metal"));
            b.Box("Post R", 6, 10.5f, 0, 1, 2, 1, b.Of("metal"));
            b.Box("Handle", 0, 11.6f, 0, 13, 0.8f, 1, b.Of("metal"));
        }

        static void Jar(Parts b)
        {
            b.Cyl("Jar", 0, 3.5f, 0, 8, 7, 8, b.Of("paper"));
            b.Cyl("Lid", 0, 8, 0, 8, 2, 8, b.Main);
        }

        static void Brush(Parts b)
        {
            b.Box("Handle", -4, 1, 0, 18, 2, 2, b.Main);
            b.Box("Ferrule", 6.5f, 1.3f, 0, 3, 2.6f, 2.8f, b.Of("metal"));
            b.Box("Bristles", 10.5f, 1.5f, 0, 5, 3, 3.2f, b.Of("graphite"));
        }
    }
}
