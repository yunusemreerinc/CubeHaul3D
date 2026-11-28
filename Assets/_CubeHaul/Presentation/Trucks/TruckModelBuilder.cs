using System.Collections.Generic;
using UnityEngine;

namespace CubeHaul.Presentation.Trucks
{
    /// <summary>
    /// The low-poly truck (Tasks 14, 18): body (chassis), cabin with a hood and windshield, four wheels and an open
    /// cargo bed, from Unity's built-in cube and cylinder meshes, no colliders, no external assets. One model unit is one
    /// design unit: 21.4 long and 11.4 wide like cube-hunt's truck sprite, facing +Z, origin on the ground. The Editor
    /// saves it as Art/Prefabs/Truck.prefab; at runtime it is built when no prefab is given.
    ///
    /// The cab and the bed read apart (cube-hunt's truck sprite): the cab and hood in the crate's color with a lighter
    /// roof, tinted windows all round, a dark grille, headlights and a bumper; the bed dark (a deep shade of the color)
    /// with a light rim along its top and red tail lights. A soft dark patch underneath stands in for its shadow on
    /// the Low quality level.
    /// </summary>
    public static class TruckModelBuilder
    {
        /// <summary>The design's version: a saved prefab of an older one is rebuilt by the scene builder.</summary>
        public const int ModelVersion = 2;

        public const float WheelRadius = 2.2f;
        /// <summary>Wheel centers from the middle, and tire width, model units.</summary>
        public const float WheelOffset = 4.75f, TireWidth = 1.3f;

        /// <summary>The model's materials. Null ones fall back to a URP Lit material of a fixed color.</summary>
        public sealed class Materials
        {
            public Material Paint, Trim, Tire, Glass, Light, Accent, Tail, Shadow;
        }

        public static TruckVisual Build(Materials m = null)
        {
            m = m ?? new Materials();
            Material paint = m.Paint ?? Plain("Truck Paint", new Color(0.92f, 0.92f, 0.92f));
            Material trim = m.Trim ?? Plain("Truck Trim", new Color(0.35f, 0.35f, 0.38f));
            Material tire = m.Tire ?? Plain("Truck Tire", new Color(0.12f, 0.1f, 0.09f));
            Material glass = m.Glass ?? Plain("Truck Glass", new Color(0.16f, 0.24f, 0.32f));
            Material light = m.Light ?? Plain("Truck Light", new Color(1f, 0.97f, 0.78f));
            Material accent = m.Accent ?? Plain("Truck Accent", new Color(1f, 1f, 1f));
            Material tail = m.Tail ?? Plain("Truck Tail", new Color(1f, 0.3f, 0.3f));
            Material shadow = m.Shadow ?? ShadowMaterial("Truck Shadow");

            var root = new GameObject("Truck");
            var body = Group("Body", root.transform);
            var paints = new List<Renderer>();
            var trims = new List<Renderer>();

            // Body: the chassis everything sits on, its underside clear of the ground.
            trims.Add(Box("Chassis", body, new Vector3(0, 2.7f, 0), new Vector3(10.2f, 1.6f, 20.6f), trim));

            var accents = new List<Renderer>();

            // Cabin: the cab with a lighter roof, windows all round, the hood in front with a grille, headlights, bumper.
            Transform cabin = Group("Cabin", root.transform);
            paints.Add(Box("Cab", cabin, new Vector3(0, 6.1f, 3.4f), new Vector3(10f, 5.2f, 5.2f), paint));
            accents.Add(Box("Roof", cabin, new Vector3(0, 8.95f, 3.2f), new Vector3(9.2f, 0.5f, 4.4f), accent));
            paints.Add(Box("Hood", cabin, new Vector3(0, 4.9f, 8.3f), new Vector3(10f, 2.8f, 4.6f), paint));
            Box("Windshield", cabin, new Vector3(0, 7.3f, 6.05f), new Vector3(8.4f, 2.4f, 0.25f), glass);
            Box("Window L", cabin, new Vector3(-5.02f, 7.3f, 3.6f), new Vector3(0.12f, 2f, 3.4f), glass);
            Box("Window R", cabin, new Vector3(5.02f, 7.3f, 3.6f), new Vector3(0.12f, 2f, 3.4f), glass);
            Box("Rear Window", cabin, new Vector3(0, 7.4f, 0.75f), new Vector3(7.6f, 1.6f, 0.15f), glass);
            Box("Grille", cabin, new Vector3(0, 4.6f, 10.62f), new Vector3(5.2f, 1.4f, 0.15f), tire);
            Box("Headlight L", cabin, new Vector3(-3.4f, 5.1f, 10.62f), new Vector3(1.6f, 1.1f, 0.2f), light);
            Box("Headlight R", cabin, new Vector3(3.4f, 5.1f, 10.62f), new Vector3(1.6f, 1.1f, 0.2f), light);
            trims.Add(Box("Bumper", cabin, new Vector3(0, 3.3f, 10.75f), new Vector3(10f, 0.9f, 0.5f), trim));

            // Cargo bed: an open box behind the cab, dark, with a light rim and tail lights.
            Transform bed = Group("Bed", root.transform);
            trims.Add(Box("Floor", bed, new Vector3(0, 3.9f, -4.9f), new Vector3(10.2f, 0.7f, 11.4f), trim));
            trims.Add(Box("Side L", bed, new Vector3(-4.75f, 5.6f, -4.9f), new Vector3(0.7f, 2.8f, 11.4f), trim));
            trims.Add(Box("Side R", bed, new Vector3(4.75f, 5.6f, -4.9f), new Vector3(0.7f, 2.8f, 11.4f), trim));
            trims.Add(Box("Tailgate", bed, new Vector3(0, 5.6f, -10.25f), new Vector3(10.2f, 2.8f, 0.7f), trim));
            accents.Add(Box("Rim L", bed, new Vector3(-4.75f, 7.15f, -4.9f), new Vector3(0.9f, 0.3f, 11.4f), accent));
            accents.Add(Box("Rim R", bed, new Vector3(4.75f, 7.15f, -4.9f), new Vector3(0.9f, 0.3f, 11.4f), accent));
            accents.Add(Box("Rim Back", bed, new Vector3(0, 7.15f, -10.25f), new Vector3(10.2f, 0.3f, 0.9f), accent));
            Box("Tail Light L", bed, new Vector3(-3.9f, 5.2f, -10.65f), new Vector3(1.4f, 0.9f, 0.15f), tail);
            Box("Tail Light R", bed, new Vector3(3.9f, 5.2f, -10.65f), new Vector3(1.4f, 0.9f, 0.15f), tail);
            Renderer cargo = Box("Cargo", bed, new Vector3(0, 7.75f, -4.9f), new Vector3(7f, 7f, 7f), paint);
            cargo.gameObject.SetActive(false);

            // Four wheels, axles along X so they roll about it.
            Transform wheelRoot = Group("Wheels", root.transform);
            var wheels = new List<Transform>();
            // Wheel centers 4.75 out, tires 1.3 wide: they stick out of the 10.2-wide body by a little, and the truck
            // stays 10.8 wide, within cube-hunt's 11.4 (a truck must fit beside a cube).
            foreach (float z in new[] { -6.6f, 5.6f })
                foreach (float x in new[] { -WheelOffset, WheelOffset })
                    wheels.Add(Wheel(x < 0 ? (z < 0 ? "Wheel RL" : "Wheel FL") : (z < 0 ? "Wheel RR" : "Wheel FR"), wheelRoot, new Vector3(x, WheelRadius, z), tire));

            // The blob shadow: a dark patch on the ground under the body, off unless the quality level asks for it.
            GameObject blob = Primitive(PrimitiveType.Quad, "Blob Shadow", root.transform);
            blob.transform.localPosition = new Vector3(0, 0.05f, 0);
            blob.transform.localRotation = Quaternion.Euler(90, 0, 0); // the quad faces up
            blob.transform.localScale = new Vector3(10.6f, 20.4f, 1);
            var blobRenderer = blob.GetComponent<MeshRenderer>();
            blobRenderer.sharedMaterial = shadow;
            blobRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            blobRenderer.receiveShadows = false;
            blob.SetActive(false);

            var visual = root.AddComponent<TruckVisual>();
            visual.Configure(paints.ToArray(), trims.ToArray(), cargo, wheels.ToArray(), WheelRadius);
            visual.ConfigureLook(accents.ToArray(), blobRenderer, ModelVersion);
            return visual;
        }

        static Transform Group(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        static Renderer Box(string name, Transform parent, Vector3 center, Vector3 size, Material material)
        {
            GameObject go = Primitive(PrimitiveType.Cube, name, parent);
            go.transform.localPosition = center;
            go.transform.localScale = size;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = material;
            return r;
        }

        static Transform Wheel(string name, Transform parent, Vector3 center, Material material)
        {
            // The hub turns; the cylinder inside it lies on its side (Unity's cylinder stands along Y, 2 tall, radius 0.5).
            var hub = new GameObject(name).transform;
            hub.SetParent(parent, false);
            hub.localPosition = center;
            GameObject tire = Primitive(PrimitiveType.Cylinder, "Tire", hub);
            tire.transform.localRotation = Quaternion.Euler(0, 0, 90);
            tire.transform.localScale = new Vector3(WheelRadius * 2, TireWidth / 2, WheelRadius * 2);
            tire.GetComponent<MeshRenderer>().sharedMaterial = material;
            return hub;
        }

        static GameObject Primitive(PrimitiveType type, string name, Transform parent)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            // Immediately, also in Play mode: Destroy would leave the collider until the end of the frame.
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.name = name;
            go.transform.SetParent(parent, false);
            return go;
        }

        /// <summary>A see-through dark material for the blob shadow (URP Unlit, transparent, no depth writes).</summary>
        public static Material ShadowMaterial(string name)
        {
            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
            var m = new Material(unlit) { name = name };
            MakeTransparent(m, new Color(0.24f, 0.14f, 0.05f, 0.28f));
            return m;
        }

        /// <summary>Switches a URP Unlit/Lit material to alpha-blended transparency with this color.</summary>
        public static void MakeTransparent(Material m, Color color)
        {
            m.SetColor("_BaseColor", color);
            m.color = color;
            m.SetFloat("_Surface", 1);
            m.SetFloat("_Blend", 0);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
            m.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0);
            m.SetOverrideTag("RenderType", "Transparent");
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        }

        static Material Plain(string name, Color color)
        {
            Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var m = new Material(lit) { name = name, enableInstancing = true };
            m.SetColor("_BaseColor", color);
            m.color = color;
            return m;
        }
    }
}
