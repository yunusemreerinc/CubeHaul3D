using CubeHaul.Gameplay.Garage;
using CubeHaul.Gameplay.Visual;
using UnityEngine;

namespace CubeHaul.Presentation.Trucks
{
    /// <summary>
    /// The garage's 3D truck (Task 41, docs/GARAGE.md): one copy of a skin's model on a stage of its own, far from the
    /// board, on its own layer ("TruckPreview"), seen by its own camera into a picture (a RenderTexture) that the garage
    /// screen shows. It takes nothing from the game: no truck from the pool, no session, no level; the model comes from
    /// the <see cref="TruckSkinLibrary"/> like the pool's, painted with materials of its own. Every other camera leaves
    /// its layer out, and its camera sees only that layer. The truck turns slowly (still with reduced motion); the
    /// picture is smaller on Low quality. Hidden, the truck, the picture and its materials are gone and the camera is off.
    /// </summary>
    public sealed class TruckPreview : MonoBehaviour
    {
        /// <summary>The layer the preview lives on (ProjectSettings ▸ Tags and Layers, user layer 8).</summary>
        public const string LayerName = "TruckPreview";
        /// <summary>The layer used when the project has no layer of that name (the last user layer, otherwise unused).</summary>
        public const int FallbackLayer = 31;
        /// <summary>Where the stage is: far below the table, out of every view of the game.</summary>
        public static readonly Vector3 StageAt = new Vector3(0, -2000, 0);
        /// <summary>The paint of the preview truck (the menus' orange).</summary>
        public static readonly Color32 PaintColor = new Color32(0xf2, 0x9a, 0x3a, 0xff);
        static readonly Color Background = new Color(0.16f, 0.24f, 0.34f, 1);
        const float FieldOfView = 28f;

        [SerializeField, Tooltip("The skins' truck models (the trucks' library).")]
        TruckSkinLibrary library;
        [SerializeField, Tooltip("The classic truck (the scene's own). None: the library's classic prefab, else a built one.")]
        TruckVisual standard;

        Transform stage, turntable;
        Camera previewCamera;
        RenderTexture texture;
        TruckVisual shown;
        TruckVisual builtStandard;
        Material paint, trim, accent;
        GaragePreviewLook look = GaragePreviewLook.For(QualityTier.Medium, false);
        float yaw;

        /// <summary>The layer the stage is on.</summary>
        public static int Layer
        {
            get
            {
                int l = LayerMask.NameToLayer(LayerName);
                return l >= 0 ? l : FallbackLayer;
            }
        }

        public bool IsShowing => shown != null;
        /// <summary>The model shown (TruckModels), or null.</summary>
        public string ShownModel { get; private set; }
        /// <summary>The copy shown, or null (tests).</summary>
        public TruckVisual Truck => shown;
        /// <summary>The picture the garage shows, or null while hidden.</summary>
        public RenderTexture Texture => texture;
        public Camera Camera => previewCamera;
        public GaragePreviewLook Look => look;
        /// <summary>The truck's turn now, degrees.</summary>
        public float Yaw => yaw;
        /// <summary>Models shown so far (each skin chosen in the garage makes one copy).</summary>
        public int Copies { get; private set; }

        public void Configure(TruckSkinLibrary skinModels, TruckVisual standardTruck)
        {
            library = skinModels;
            standard = standardTruck;
        }

        /// <summary>The look for this quality and motion setting (from the next <see cref="Show"/>; the turn at once).</summary>
        public void SetLook(GaragePreviewLook value)
        {
            bool resize = texture != null && (texture.width != value.TextureSize || texture.antiAliasing != value.Antialiasing);
            look = value;
            if (!look.Turns) SetYaw((float)GaragePreviewLook.RestYaw);
            if (resize) MakeTexture();
        }

        /// <summary>
        /// Shows a skin's truck (its model; an unknown model is the classic one), and returns the picture. The same model
        /// again keeps the copy that is there.
        /// </summary>
        public RenderTexture Show(TruckSkinDefinition skin)
        {
            string model = skin != null && TruckModels.IsKnown(skin.Model) ? skin.Model : TruckModels.Classic;
            EnsureStage();
            if (texture == null) MakeTexture();
            if (shown == null || ShownModel != model)
            {
                RemoveTruck();
                TruckVisual template = Template(model);
                if (template != null)
                {
                    shown = Instantiate(template, turntable, false);
                    shown.name = "Preview Truck (" + model + ")";
                    shown.gameObject.hideFlags = HideFlags.DontSave;
                    shown.transform.localPosition = Vector3.zero;
                    shown.transform.localRotation = Quaternion.identity;
                    shown.transform.localScale = Vector3.one;
                    shown.gameObject.SetActive(true);
                    EnsureMaterials();
                    shown.SetPaint(paint, trim, accent);
                    shown.SetCargo(false);
                    shown.SetBlobShadow(false);
                    SetLayer(shown.transform, Layer);
                    ShownModel = model;
                    Copies++;
                    Frame();
                }
            }
            if (!look.Turns) SetYaw((float)GaragePreviewLook.RestYaw);
            KeepOutOfOtherCameras();
            previewCamera.enabled = true;
            return texture;
        }

        /// <summary>Takes the truck, the picture and the materials away and stops the camera (the garage closed).</summary>
        public void Hide()
        {
            RemoveTruck();
            if (previewCamera != null)
            {
                previewCamera.enabled = false;
                previewCamera.targetTexture = null;
            }
            if (texture != null)
            {
                texture.Release();
                Destroy(texture);
                texture = null;
            }
            DestroyMaterials();
        }

        void Update()
        {
            if (shown == null || !look.Turns) return;
            SetYaw(yaw + (float)(look.SpinDegreesPerSecond * Time.unscaledDeltaTime));
        }

        void SetYaw(float degrees)
        {
            yaw = Mathf.Repeat(degrees, 360f);
            if (turntable != null) turntable.localRotation = Quaternion.Euler(0, yaw, 0);
        }

        TruckVisual Template(string model)
        {
            if (model == TruckModels.Classic && standard != null) return standard;
            if (library != null)
            {
                TruckVisual t = library.ModelFor(model, standard);
                if (t != null) return t;
            }
            // No library and no scene truck (a bare scene): a classic truck built once for the preview.
            if (builtStandard == null)
            {
                builtStandard = TruckModelBuilder.Build(TruckModelBuilder.SharedMaterials(), TruckModels.Classic);
                builtStandard.gameObject.hideFlags = HideFlags.DontSave;
                builtStandard.gameObject.SetActive(false);
                builtStandard.transform.SetParent(transform, false);
            }
            return builtStandard;
        }

        void EnsureStage()
        {
            int layer = Layer;
            if (stage == null)
            {
                var go = new GameObject("Truck Preview Stage") { hideFlags = HideFlags.DontSave, layer = layer };
                stage = go.transform;
                stage.SetParent(transform, false);
                stage.position = StageAt;
                stage.rotation = Quaternion.identity;
                var tt = new GameObject("Turntable") { hideFlags = HideFlags.DontSave, layer = layer };
                turntable = tt.transform;
                turntable.SetParent(stage, false);
                SetYaw((float)GaragePreviewLook.RestYaw);
            }
            if (previewCamera == null)
            {
                var cam = new GameObject("Truck Preview Camera") { hideFlags = HideFlags.DontSave, layer = layer };
                cam.transform.SetParent(stage, false);
                previewCamera = cam.AddComponent<Camera>();
                previewCamera.cullingMask = 1 << layer;
                previewCamera.clearFlags = CameraClearFlags.SolidColor;
                previewCamera.backgroundColor = Background;
                previewCamera.fieldOfView = FieldOfView;
                previewCamera.nearClipPlane = 0.5f;
                previewCamera.farClipPlane = 400f;
                previewCamera.depth = -10; // before the game's camera; it draws only into its picture
                previewCamera.allowHDR = false;
                previewCamera.useOcclusionCulling = false;
                previewCamera.enabled = false;
            }
        }

        void MakeTexture()
        {
            if (texture != null)
            {
                if (previewCamera != null) previewCamera.targetTexture = null;
                texture.Release();
                Destroy(texture);
            }
            texture = new RenderTexture(look.TextureSize, look.TextureSize, 24, RenderTextureFormat.ARGB32)
            {
                name = "Truck Preview",
                antiAliasing = Mathf.Max(1, look.Antialiasing),
                hideFlags = HideFlags.DontSave,
            };
            texture.Create();
            if (previewCamera != null) previewCamera.targetTexture = texture;
        }

        // The camera looks at the truck a little from above and from its front, far enough that the whole truck fits
        // whichever way it turns (its bounds' sphere).
        void Frame()
        {
            if (shown == null || previewCamera == null) return;
            Quaternion keep = turntable.localRotation;
            turntable.localRotation = Quaternion.identity;
            Bounds b = new Bounds(turntable.position, Vector3.zero);
            bool any = false;
            foreach (Renderer r in shown.GetComponentsInChildren<Renderer>())
            {
                if (!r.enabled || !r.gameObject.activeInHierarchy) continue;
                if (any) b.Encapsulate(r.bounds);
                else b = r.bounds;
                any = true;
            }
            turntable.localRotation = keep;
            Vector3 center = any ? new Vector3(turntable.position.x, b.center.y, turntable.position.z) : turntable.position + Vector3.up * 6;
            float radius = any ? Mathf.Max(b.extents.magnitude, 1f) : 14f;
            float distance = radius / Mathf.Sin(FieldOfView * 0.5f * Mathf.Deg2Rad) * 1.04f;
            Vector3 from = new Vector3(0, 0.42f, 1).normalized;
            previewCamera.transform.position = center + from * distance;
            previewCamera.transform.LookAt(center);
            previewCamera.targetTexture = texture;
        }

        void KeepOutOfOtherCameras()
        {
            int bit = 1 << Layer;
            foreach (Camera c in Camera.allCameras)
                if (c != previewCamera) c.cullingMask &= ~bit;
            if (Camera.main != null && Camera.main != previewCamera) Camera.main.cullingMask &= ~bit;
        }

        void EnsureMaterials()
        {
            if (paint != null) return;
            Shader lit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            paint = Paint("Preview Paint", lit, PaintColor);
            Color dark = (Color)PaintColor * 0.5f;
            dark.a = 1;
            trim = Paint("Preview Trim", lit, dark);
            accent = Paint("Preview Accent", lit, Color.Lerp(PaintColor, Color.white, 0.35f));
        }

        static Material Paint(string name, Shader shader, Color color)
        {
            var m = new Material(shader) { name = name, hideFlags = HideFlags.DontSave };
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
            m.color = color;
            return m;
        }

        static void SetLayer(Transform t, int layer)
        {
            t.gameObject.layer = layer;
            foreach (Transform child in t) SetLayer(child, layer);
        }

        void RemoveTruck()
        {
            if (shown != null)
            {
                Destroy(shown.gameObject);
                shown = null;
            }
            ShownModel = null;
        }

        void DestroyMaterials()
        {
            if (paint != null) Destroy(paint);
            if (trim != null) Destroy(trim);
            if (accent != null) Destroy(accent);
            paint = trim = accent = null;
        }

        void OnDestroy()
        {
            Hide();
            if (builtStandard != null) Destroy(builtStandard.gameObject);
        }
    }
}
