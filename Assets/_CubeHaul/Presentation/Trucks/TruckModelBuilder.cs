using System.Collections.Generic;
using CubeHaul.Gameplay.Garage;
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
    ///
    /// Task 38 (docs/TRUCK_SKINS.md): the same frame carries six models (<see cref="TruckModels"/>): the classic pickup,
    /// a cab-over mini, a retro pickup, an off-roader, an electric pickup and a stake-bed hauler. All original, made
    /// of primitives here, so they need no license.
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
            /// <summary>Bright metal (the retro grille and bumper, the hauler's grille; Task 38).</summary>
            public Material Chrome;
        }

        /// <summary>The classic pickup (the standard truck).</summary>
        public static TruckVisual Build(Materials m = null) => Build(m, TruckModels.Classic);

        /// <summary>
        /// Builds a truck model (Task 38, docs/TRUCK_SKINS.md). Every model shares the frame: the pivot on the ground
        /// between the wheels, facing +Z, the chassis, the bed floor and its sides at the same place, the cargo cube at
        /// <see cref="CargoAnchor"/> (where a loaded cube sits), four wheel hubs at the same places and the blob shadow;
        /// only the cab, the bed's trimmings and the wheels' size differ. An unknown model id builds the classic one.
        /// </summary>
        public static TruckVisual Build(Materials m, string model)
        {
            if (!TruckModels.IsKnown(model)) model = TruckModels.Classic;
            var b = new Parts(m ?? new Materials());
            Shape shape = ShapeOf(model);
            var root = new GameObject("Truck");
            var body = Group("Body", root.transform);

            // Body: the chassis everything sits on, its underside clear of the ground.
            b.Trims.Add(Box("Chassis", body, new Vector3(0, 2.7f, 0), new Vector3(10.2f, 1.6f, 20.6f), b.Trim));

            Transform cabin = Group("Cabin", root.transform);
            Transform bed = Group("Bed", root.transform);
            // The bed floor and sides are the same on every model: the cargo cube sits on the floor.
            b.Trims.Add(Box("Floor", bed, new Vector3(0, 3.9f, -4.9f), new Vector3(10.2f, 0.7f, 11.4f), b.Trim));
            b.Trims.Add(Box("Side L", bed, new Vector3(-4.75f, 5.6f, -4.9f), new Vector3(0.7f, 2.8f, 11.4f), b.Trim));
            b.Trims.Add(Box("Side R", bed, new Vector3(4.75f, 5.6f, -4.9f), new Vector3(0.7f, 2.8f, 11.4f), b.Trim));
            b.Trims.Add(Box("Tailgate", bed, new Vector3(0, 5.6f, -10.25f), new Vector3(10.2f, 2.8f, 0.7f), b.Trim));

            switch (model)
            {
                case TruckModels.Mini: Mini(b, cabin, bed); break;
                case TruckModels.Retro: Retro(b, cabin, bed); break;
                case TruckModels.OffRoad: OffRoad(b, cabin, bed); break;
                case TruckModels.Electric: Electric(b, cabin, bed); break;
                case TruckModels.Hauler: Hauler(b, cabin, bed); break;
                default: Classic(b, cabin, bed); break;
            }

            Renderer cargo = Box("Cargo", bed, CargoAnchor, new Vector3(CargoSize, CargoSize, CargoSize), b.Paint);
            cargo.gameObject.SetActive(false);

            // Four wheels, axles along X so they roll about it.
            Transform wheelRoot = Group("Wheels", root.transform);
            var wheels = new List<Transform>();
            // Wheel centers 4.75 out, tires 1.2 to 1.5 wide: they stick out of the 10.2-wide body by a little, and the
            // truck stays 11 wide at most, within cube-hunt's 11.4 (a truck must fit beside a cube).
            foreach (float z in WheelZ)
                foreach (float x in new[] { -WheelOffset, WheelOffset })
                    wheels.Add(Wheel(x < 0 ? (z < 0 ? "Wheel RL" : "Wheel FL") : (z < 0 ? "Wheel RR" : "Wheel FR"), wheelRoot, new Vector3(x, shape.WheelRadius, z), shape, b.Tire));

            // The blob shadow: a dark patch on the ground under the body, off unless the quality level asks for it.
            GameObject blob = Primitive(PrimitiveType.Quad, "Blob Shadow", root.transform);
            blob.transform.localPosition = new Vector3(0, 0.05f, 0);
            blob.transform.localRotation = Quaternion.Euler(90, 0, 0); // the quad faces up
            blob.transform.localScale = new Vector3(10.6f, 20.4f, 1);
            var blobRenderer = blob.GetComponent<MeshRenderer>();
            blobRenderer.sharedMaterial = b.Shadow;
            blobRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            blobRenderer.receiveShadows = false;
            blob.SetActive(false);

            var visual = root.AddComponent<TruckVisual>();
            visual.Configure(b.Paints.ToArray(), b.Trims.ToArray(), cargo, wheels.ToArray(), shape.WheelRadius);
            visual.ConfigureLook(b.Accents.ToArray(), blobRenderer, ModelVersion);
            visual.ConfigureModel(model);
            return visual;
        }

        /// <summary>Where the cargo cube sits on every model (its center, model units): on the bed floor, 7 wide.</summary>
        public static readonly Vector3 CargoAnchor = new Vector3(0, 7.75f, -4.9f);
        public const float CargoSize = 7f;
        /// <summary>The axles (rear, front), model units along Z; the same on every model.</summary>
        static readonly float[] WheelZ = { -6.6f, 5.6f };

        /// <summary>A model's wheels: the hubs stay where they are, the tires differ in size (the wheels roll by their radius).</summary>
        public readonly struct Shape
        {
            public Shape(float wheelRadius, float tireWidth)
            {
                WheelRadius = wheelRadius;
                TireWidth = tireWidth;
            }

            public float WheelRadius { get; }
            public float TireWidth { get; }
        }

        public static Shape ShapeOf(string model)
        {
            switch (model)
            {
                case TruckModels.Mini: return new Shape(1.9f, 1.2f);
                case TruckModels.OffRoad: return new Shape(2.5f, 1.5f);
                case TruckModels.Electric: return new Shape(2.1f, 1.3f);
                case TruckModels.Hauler: return new Shape(2.3f, 1.4f);
                default: return new Shape(WheelRadius, TireWidth);
            }
        }

        /// <summary>The materials of one build and the renderers of each paint role.</summary>
        sealed class Parts
        {
            public readonly Material Paint, Trim, Tire, Glass, Light, Accent, Tail, Shadow, Chrome;
            public readonly List<Renderer> Paints = new List<Renderer>(), Trims = new List<Renderer>(), Accents = new List<Renderer>();

            public Parts(Materials m)
            {
                Paint = m.Paint ?? Plain("Truck Paint", new Color(0.92f, 0.92f, 0.92f));
                Trim = m.Trim ?? Plain("Truck Trim", new Color(0.35f, 0.35f, 0.38f));
                Tire = m.Tire ?? Plain("Truck Tire", new Color(0.12f, 0.1f, 0.09f));
                Glass = m.Glass ?? Plain("Truck Glass", new Color(0.16f, 0.24f, 0.32f));
                Light = m.Light ?? Plain("Truck Light", new Color(1f, 0.97f, 0.78f));
                Accent = m.Accent ?? Plain("Truck Accent", new Color(1f, 1f, 1f));
                Tail = m.Tail ?? Plain("Truck Tail", new Color(1f, 0.3f, 0.3f));
                Shadow = m.Shadow ?? ShadowMaterial("Truck Shadow");
                Chrome = m.Chrome ?? Plain("Truck Chrome", ChromeColor);
            }
        }

        public static readonly Color ChromeColor = new Color(0.82f, 0.84f, 0.86f);

        /// <summary>The cab and bed trimmings of the classic pickup (Tasks 14, 18).</summary>
        static void Classic(Parts b, Transform cabin, Transform bed)
        {
            // Cabin: the cab with a lighter roof, windows all round, the hood in front with a grille, headlights, bumper.
            b.Paints.Add(Box("Cab", cabin, new Vector3(0, 6.1f, 3.4f), new Vector3(10f, 5.2f, 5.2f), b.Paint));
            b.Accents.Add(Box("Roof", cabin, new Vector3(0, 8.95f, 3.2f), new Vector3(9.2f, 0.5f, 4.4f), b.Accent));
            b.Paints.Add(Box("Hood", cabin, new Vector3(0, 4.9f, 8.3f), new Vector3(10f, 2.8f, 4.6f), b.Paint));
            Box("Windshield", cabin, new Vector3(0, 7.3f, 6.05f), new Vector3(8.4f, 2.4f, 0.25f), b.Glass);
            Box("Window L", cabin, new Vector3(-5.02f, 7.3f, 3.6f), new Vector3(0.12f, 2f, 3.4f), b.Glass);
            Box("Window R", cabin, new Vector3(5.02f, 7.3f, 3.6f), new Vector3(0.12f, 2f, 3.4f), b.Glass);
            Box("Rear Window", cabin, new Vector3(0, 7.4f, 0.75f), new Vector3(7.6f, 1.6f, 0.15f), b.Glass);
            Box("Grille", cabin, new Vector3(0, 4.6f, 10.62f), new Vector3(5.2f, 1.4f, 0.15f), b.Tire);
            Box("Headlight L", cabin, new Vector3(-3.4f, 5.1f, 10.62f), new Vector3(1.6f, 1.1f, 0.2f), b.Light);
            Box("Headlight R", cabin, new Vector3(3.4f, 5.1f, 10.62f), new Vector3(1.6f, 1.1f, 0.2f), b.Light);
            b.Trims.Add(Box("Bumper", cabin, new Vector3(0, 3.3f, 10.75f), new Vector3(10f, 0.9f, 0.5f), b.Trim));
            BedRims(b, bed);
            TailLights(b, bed);
        }

        /// <summary>A light rim along the top of the bed sides and tailgate.</summary>
        static void BedRims(Parts b, Transform bed)
        {
            b.Accents.Add(Box("Rim L", bed, new Vector3(-4.75f, 7.15f, -4.9f), new Vector3(0.9f, 0.3f, 11.4f), b.Accent));
            b.Accents.Add(Box("Rim R", bed, new Vector3(4.75f, 7.15f, -4.9f), new Vector3(0.9f, 0.3f, 11.4f), b.Accent));
            b.Accents.Add(Box("Rim Back", bed, new Vector3(0, 7.15f, -10.25f), new Vector3(10.2f, 0.3f, 0.9f), b.Accent));
        }

        static void TailLights(Parts b, Transform bed)
        {
            Box("Tail Light L", bed, new Vector3(-3.9f, 5.2f, -10.65f), new Vector3(1.4f, 0.9f, 0.15f), b.Tail);
            Box("Tail Light R", bed, new Vector3(3.9f, 5.2f, -10.65f), new Vector3(1.4f, 0.9f, 0.15f), b.Tail);
        }

        /// <summary>A small cab-over city truck: no hood, a tall flat-fronted cab with a wide windshield and mirrors.</summary>
        static void Mini(Parts b, Transform cabin, Transform bed)
        {
            b.Paints.Add(Box("Cab", cabin, new Vector3(0, 6.2f, 5.3f), new Vector3(9.8f, 6.2f, 9.2f), b.Paint));
            b.Accents.Add(Box("Roof", cabin, new Vector3(0, 9.5f, 5.1f), new Vector3(9f, 0.4f, 8f), b.Accent));
            Box("Windshield", cabin, new Vector3(0, 7.6f, 9.92f), new Vector3(8.4f, 2.6f, 0.2f), b.Glass);
            Box("Window L", cabin, new Vector3(-4.92f, 7.6f, 7.2f), new Vector3(0.12f, 2.2f, 3.6f), b.Glass);
            Box("Window R", cabin, new Vector3(4.92f, 7.6f, 7.2f), new Vector3(0.12f, 2.2f, 3.6f), b.Glass);
            Box("Rear Window", cabin, new Vector3(0, 7.8f, 0.65f), new Vector3(7.2f, 1.6f, 0.15f), b.Glass);
            Box("Grille", cabin, new Vector3(0, 4.7f, 9.95f), new Vector3(5.2f, 0.8f, 0.15f), b.Tire);
            Box("Headlight L", cabin, new Vector3(-3.6f, 4.7f, 9.98f), new Vector3(1.4f, 1f, 0.2f), b.Light);
            Box("Headlight R", cabin, new Vector3(3.6f, 4.7f, 9.98f), new Vector3(1.4f, 1f, 0.2f), b.Light);
            b.Trims.Add(Box("Bumper", cabin, new Vector3(0, 3.3f, 10.2f), new Vector3(9.8f, 0.9f, 0.6f), b.Trim));
            b.Trims.Add(Box("Mirror L", cabin, new Vector3(-5.25f, 7.4f, 8.8f), new Vector3(0.5f, 0.9f, 0.3f), b.Trim));
            b.Trims.Add(Box("Mirror R", cabin, new Vector3(5.25f, 7.4f, 8.8f), new Vector3(0.5f, 0.9f, 0.3f), b.Trim));
            BedRims(b, bed);
            TailLights(b, bed);
        }

        /// <summary>A fifties-style pickup: a narrow tall hood between round-lit fenders, a chrome grille and bumper.</summary>
        static void Retro(Parts b, Transform cabin, Transform bed)
        {
            b.Paints.Add(Box("Cab", cabin, new Vector3(0, 6.2f, 3.4f), new Vector3(9.4f, 5.4f, 5.2f), b.Paint));
            b.Accents.Add(Box("Roof", cabin, new Vector3(0, 9.15f, 3.4f), new Vector3(8.4f, 0.7f, 4f), b.Accent));
            b.Paints.Add(Box("Hood", cabin, new Vector3(0, 5.4f, 8.2f), new Vector3(7.4f, 3.4f, 4.8f), b.Paint));
            b.Paints.Add(Box("Fender L", cabin, new Vector3(-4.45f, 4.3f, 7f), new Vector3(2.1f, 1.4f, 6.4f), b.Paint));
            b.Paints.Add(Box("Fender R", cabin, new Vector3(4.45f, 4.3f, 7f), new Vector3(2.1f, 1.4f, 6.4f), b.Paint));
            Box("Windshield", cabin, new Vector3(0, 7.5f, 6.05f), new Vector3(8f, 2.4f, 0.25f), b.Glass);
            Box("Window L", cabin, new Vector3(-4.72f, 7.4f, 3.6f), new Vector3(0.12f, 2f, 3.4f), b.Glass);
            Box("Window R", cabin, new Vector3(4.72f, 7.4f, 3.6f), new Vector3(0.12f, 2f, 3.4f), b.Glass);
            Box("Rear Window", cabin, new Vector3(0, 7.5f, 0.75f), new Vector3(6.8f, 1.5f, 0.15f), b.Glass);
            Box("Grille", cabin, new Vector3(0, 5.3f, 10.65f), new Vector3(4.6f, 2.8f, 0.2f), b.Chrome);
            Cylinder("Headlight L", cabin, new Vector3(-4.45f, 5.4f, 9.6f), 1.4f, 0.3f, Quaternion.Euler(90, 0, 0), b.Light);
            Cylinder("Headlight R", cabin, new Vector3(4.45f, 5.4f, 9.6f), 1.4f, 0.3f, Quaternion.Euler(90, 0, 0), b.Light);
            Box("Bumper", cabin, new Vector3(0, 3.2f, 10.75f), new Vector3(10.4f, 0.8f, 0.5f), b.Chrome);
            b.Trims.Add(Box("Running Board L", cabin, new Vector3(-4.9f, 3.1f, 1.6f), new Vector3(1f, 0.3f, 6f), b.Trim));
            b.Trims.Add(Box("Running Board R", cabin, new Vector3(4.9f, 3.1f, 1.6f), new Vector3(1f, 0.3f, 6f), b.Trim));
            b.Paints.Add(Box("Rear Fender L", bed, new Vector3(-4.95f, 4.7f, -6.6f), new Vector3(1f, 1f, 5.4f), b.Paint));
            b.Paints.Add(Box("Rear Fender R", bed, new Vector3(4.95f, 4.7f, -6.6f), new Vector3(1f, 1f, 5.4f), b.Paint));
            BedRims(b, bed);
            TailLights(b, bed);
        }

        /// <summary>An off-roader: big tires under flares, a bull bar, a roll bar behind the cab and a roof light bar.</summary>
        static void OffRoad(Parts b, Transform cabin, Transform bed)
        {
            b.Paints.Add(Box("Cab", cabin, new Vector3(0, 6.4f, 3.2f), new Vector3(10f, 5.4f, 5.2f), b.Paint));
            b.Accents.Add(Box("Roof", cabin, new Vector3(0, 9.35f, 3f), new Vector3(9.4f, 0.5f, 4.6f), b.Accent));
            Box("Light Bar", cabin, new Vector3(0, 9.85f, 4.4f), new Vector3(7.4f, 0.5f, 0.6f), b.Light);
            b.Paints.Add(Box("Hood", cabin, new Vector3(0, 5.2f, 8.3f), new Vector3(10f, 3f, 4.6f), b.Paint));
            b.Trims.Add(Box("Hood Scoop", cabin, new Vector3(0, 6.9f, 8f), new Vector3(3f, 0.5f, 2.4f), b.Trim));
            Box("Windshield", cabin, new Vector3(0, 7.6f, 5.85f), new Vector3(8.4f, 2.4f, 0.25f), b.Glass);
            Box("Window L", cabin, new Vector3(-5.02f, 7.6f, 3.4f), new Vector3(0.12f, 2f, 3.4f), b.Glass);
            Box("Window R", cabin, new Vector3(5.02f, 7.6f, 3.4f), new Vector3(0.12f, 2f, 3.4f), b.Glass);
            Box("Rear Window", cabin, new Vector3(0, 7.7f, 0.55f), new Vector3(7.6f, 1.6f, 0.15f), b.Glass);
            Box("Grille", cabin, new Vector3(0, 4.9f, 10.62f), new Vector3(6f, 1.8f, 0.15f), b.Tire);
            Box("Headlight L", cabin, new Vector3(-3.8f, 5.4f, 10.62f), new Vector3(1.4f, 1f, 0.2f), b.Light);
            Box("Headlight R", cabin, new Vector3(3.8f, 5.4f, 10.62f), new Vector3(1.4f, 1f, 0.2f), b.Light);
            b.Trims.Add(Box("Bull Bar", cabin, new Vector3(0, 3.6f, 10.8f), new Vector3(10f, 1.2f, 0.4f), b.Trim));
            b.Trims.Add(Box("Bull Bar Post L", cabin, new Vector3(-2.4f, 5f, 10.85f), new Vector3(0.4f, 2.6f, 0.3f), b.Trim));
            b.Trims.Add(Box("Bull Bar Post R", cabin, new Vector3(2.4f, 5f, 10.85f), new Vector3(0.4f, 2.6f, 0.3f), b.Trim));
            foreach (float z in WheelZ)
                foreach (float x in new[] { -5f, 5f })
                    b.Trims.Add(Box((z < 0 ? "Flare R" : "Flare F") + (x < 0 ? "L" : "R"), z < 0 ? bed : cabin, new Vector3(x, 5.2f, z), new Vector3(1f, 0.5f, 5.8f), b.Trim));
            b.Trims.Add(Box("Roll Bar Post L", bed, new Vector3(-4.4f, 8.4f, -0.4f), new Vector3(0.5f, 2.8f, 0.5f), b.Trim));
            b.Trims.Add(Box("Roll Bar Post R", bed, new Vector3(4.4f, 8.4f, -0.4f), new Vector3(0.5f, 2.8f, 0.5f), b.Trim));
            b.Accents.Add(Box("Roll Bar", bed, new Vector3(0, 9.8f, -0.4f), new Vector3(9.3f, 0.5f, 0.5f), b.Accent));
            BedRims(b, bed);
            TailLights(b, bed);
        }

        /// <summary>A sleek electric pickup: a sloped windshield, a low hood with a light strip instead of a grille.</summary>
        static void Electric(Parts b, Transform cabin, Transform bed)
        {
            b.Paints.Add(Box("Cab", cabin, new Vector3(0, 5.9f, 2.9f), new Vector3(10f, 4.6f, 4.6f), b.Paint));
            b.Accents.Add(Box("Roof", cabin, new Vector3(0, 8.4f, 2.9f), new Vector3(9.4f, 0.4f, 4.2f), b.Accent));
            b.Paints.Add(Box("Cowl", cabin, new Vector3(0, 5.6f, 6f), new Vector3(10f, 1.6f, 1.6f), b.Paint));
            Box("Windshield", cabin, new Vector3(0, 7f, 6.4f), new Vector3(8.8f, 0.25f, 3.4f), b.Glass, Quaternion.Euler(45, 0, 0));
            b.Paints.Add(Box("Hood", cabin, new Vector3(0, 4.7f, 8.4f), new Vector3(10f, 2.2f, 4.4f), b.Paint));
            Box("Window L", cabin, new Vector3(-5.02f, 7f, 3f), new Vector3(0.12f, 1.8f, 3.6f), b.Glass);
            Box("Window R", cabin, new Vector3(5.02f, 7f, 3f), new Vector3(0.12f, 1.8f, 3.6f), b.Glass);
            Box("Rear Window", cabin, new Vector3(0, 7.2f, 0.55f), new Vector3(7.6f, 1.4f, 0.15f), b.Glass);
            Box("Light Strip", cabin, new Vector3(0, 5.3f, 10.62f), new Vector3(9f, 0.35f, 0.15f), b.Light);
            Box("Front Panel", cabin, new Vector3(0, 4.1f, 10.62f), new Vector3(7f, 0.9f, 0.15f), b.Glass);
            b.Trims.Add(Box("Bumper", cabin, new Vector3(0, 3.3f, 10.7f), new Vector3(10f, 0.7f, 0.4f), b.Trim));
            Box("Charge Port", cabin, new Vector3(-5.05f, 5.2f, 8.6f), new Vector3(0.1f, 0.6f, 0.8f), b.Light);
            BedRims(b, bed);
            Box("Tail Strip", bed, new Vector3(0, 5.6f, -10.65f), new Vector3(9.2f, 0.4f, 0.15f), b.Tail);
        }

        /// <summary>A stake-bed hauler: the classic cab with an exhaust stack, a headboard rack and slatted rails on the bed.</summary>
        static void Hauler(Parts b, Transform cabin, Transform bed)
        {
            b.Paints.Add(Box("Cab", cabin, new Vector3(0, 6.3f, 3.4f), new Vector3(10f, 5.6f, 5.2f), b.Paint));
            b.Accents.Add(Box("Roof", cabin, new Vector3(0, 9.35f, 3.2f), new Vector3(9.2f, 0.5f, 4.4f), b.Accent));
            b.Paints.Add(Box("Hood", cabin, new Vector3(0, 5f, 8.3f), new Vector3(10f, 3f, 4.6f), b.Paint));
            Box("Windshield", cabin, new Vector3(0, 7.6f, 6.05f), new Vector3(8.4f, 2.4f, 0.25f), b.Glass);
            Box("Window L", cabin, new Vector3(-5.02f, 7.6f, 3.6f), new Vector3(0.12f, 2f, 3.4f), b.Glass);
            Box("Window R", cabin, new Vector3(5.02f, 7.6f, 3.6f), new Vector3(0.12f, 2f, 3.4f), b.Glass);
            Box("Grille", cabin, new Vector3(0, 4.8f, 10.62f), new Vector3(7f, 1.8f, 0.15f), b.Chrome);
            Box("Headlight L", cabin, new Vector3(-4.1f, 5.2f, 10.62f), new Vector3(1.2f, 1.2f, 0.2f), b.Light);
            Box("Headlight R", cabin, new Vector3(4.1f, 5.2f, 10.62f), new Vector3(1.2f, 1.2f, 0.2f), b.Light);
            b.Trims.Add(Box("Bumper", cabin, new Vector3(0, 3.3f, 10.75f), new Vector3(10f, 0.9f, 0.5f), b.Trim));
            b.Trims.Add(Cylinder("Exhaust", bed, new Vector3(4.3f, 9.4f, 0.3f), 0.6f, 5f, Quaternion.identity, b.Trim));
            b.Trims.Add(Box("Headboard", bed, new Vector3(0, 8.4f, 0.4f), new Vector3(9.6f, 2.2f, 0.4f), b.Trim));
            foreach (float z in new[] { -10f, -6.6f, -3.2f, 0.2f })
                foreach (float x in new[] { -4.75f, 4.75f })
                    b.Trims.Add(Box("Stake " + (x < 0 ? "L" : "R") + " " + z.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture), bed, new Vector3(x, 8.2f, z), new Vector3(0.6f, 2.4f, 0.6f), b.Trim));
            BedRims(b, bed);
            b.Accents.Add(Box("Rail L", bed, new Vector3(-4.75f, 9.2f, -4.9f), new Vector3(0.6f, 0.35f, 11.4f), b.Accent));
            b.Accents.Add(Box("Rail R", bed, new Vector3(4.75f, 9.2f, -4.9f), new Vector3(0.6f, 0.35f, 11.4f), b.Accent));
            b.Accents.Add(Box("Rail Mid L", bed, new Vector3(-4.75f, 8.2f, -4.9f), new Vector3(0.45f, 0.25f, 11.4f), b.Accent));
            b.Accents.Add(Box("Rail Mid R", bed, new Vector3(4.75f, 8.2f, -4.9f), new Vector3(0.45f, 0.25f, 11.4f), b.Accent));
            TailLights(b, bed);
        }

        static Materials shared;

        /// <summary>
        /// One set of materials for every truck built at run time without a prefab (all models), so they share their
        /// fixed materials (tires, glass, lights) and batch together. Made once.
        /// </summary>
        public static Materials SharedMaterials()
        {
            if (shared != null && shared.Paint != null && shared.Glass != null && shared.Shadow != null && shared.Chrome != null) return shared;
            shared = new Materials
            {
                Paint = Plain("Truck Paint", new Color(0.92f, 0.92f, 0.92f)),
                Trim = Plain("Truck Trim", new Color(0.35f, 0.35f, 0.38f)),
                Tire = Plain("Truck Tire", new Color(0.12f, 0.1f, 0.09f)),
                Glass = Plain("Truck Glass", new Color(0.16f, 0.24f, 0.32f)),
                Light = Plain("Truck Light", new Color(1f, 0.97f, 0.78f)),
                Accent = Plain("Truck Accent", new Color(1f, 1f, 1f)),
                Tail = Plain("Truck Tail", new Color(1f, 0.3f, 0.3f)),
                Shadow = ShadowMaterial("Truck Shadow"),
                Chrome = Plain("Truck Chrome", ChromeColor),
            };
            foreach (Material mat in new[] { shared.Paint, shared.Trim, shared.Tire, shared.Glass, shared.Light, shared.Accent, shared.Tail, shared.Shadow, shared.Chrome })
                mat.hideFlags = HideFlags.DontSave;
            return shared;
        }

        static Transform Group(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        static Renderer Box(string name, Transform parent, Vector3 center, Vector3 size, Material material) =>
            Box(name, parent, center, size, material, Quaternion.identity);

        static Renderer Box(string name, Transform parent, Vector3 center, Vector3 size, Material material, Quaternion rotation)
        {
            GameObject go = Primitive(PrimitiveType.Cube, name, parent);
            go.transform.localPosition = center;
            go.transform.localRotation = rotation;
            go.transform.localScale = size;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = material;
            return r;
        }

        /// <summary>A cylinder <paramref name="diameter"/> across and <paramref name="height"/> tall (along Y before the rotation).</summary>
        static Renderer Cylinder(string name, Transform parent, Vector3 center, float diameter, float height, Quaternion rotation, Material material)
        {
            GameObject go = Primitive(PrimitiveType.Cylinder, name, parent);
            go.transform.localPosition = center;
            go.transform.localRotation = rotation;
            go.transform.localScale = new Vector3(diameter, height / 2, diameter);
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = material;
            return r;
        }

        static Transform Wheel(string name, Transform parent, Vector3 center, Shape shape, Material material)
        {
            // The hub turns; the cylinder inside it lies on its side (Unity's cylinder stands along Y, 2 tall, radius 0.5).
            var hub = new GameObject(name).transform;
            hub.SetParent(parent, false);
            hub.localPosition = center;
            GameObject tire = Primitive(PrimitiveType.Cylinder, "Tire", hub);
            tire.transform.localRotation = Quaternion.Euler(0, 0, 90);
            tire.transform.localScale = new Vector3(shape.WheelRadius * 2, shape.TireWidth / 2, shape.WheelRadius * 2);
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
