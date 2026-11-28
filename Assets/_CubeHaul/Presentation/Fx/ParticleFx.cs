using CubeHaul.Gameplay.Visual;
using UnityEngine;

namespace CubeHaul.Presentation.Fx
{
    /// <summary>
    /// The game's light particles (Task 18, docs/VISUALS.md), one ParticleSystem emitting on demand, so a whole level's
    /// effects cost one draw call: a little dust where a truck lifts a cube off the board (main.ts pickUp), a puff where
    /// the cube lands in the bed (landPuff), confetti over the board when a picture is complete. How many particles each
    /// effect gets is the quality level's (<see cref="VisualProfile.Particles"/>); every effect keeps at least one.
    /// World units; speeds and sizes are main.ts's design units times the world scale.
    /// </summary>
    public sealed class ParticleFx : MonoBehaviour
    {
        [SerializeField, Tooltip("Particle material (URP Particles/Unlit, transparent). Empty: made at run time.")]
        Material material;

        static readonly Color DustColor = new Color32(0xe8, 0xd6, 0xb8, 0xff);
        static readonly Color PuffColor = new Color32(0xef, 0xe2, 0xcc, 0xff);

        ParticleSystem system;
        VisualProfile profile = VisualProfile.Medium;

        /// <summary>Particles emitted so far (tests, profiling).</summary>
        public int Emitted { get; private set; }
        public ParticleSystem System => Ensure();

        public Material Material
        {
            get => material;
            set => material = value;
        }

        public VisualProfile Profile
        {
            get => profile;
            set => profile = value;
        }

        ParticleSystem Ensure()
        {
            if (system != null) return system;
            var go = new GameObject("Particles") { hideFlags = HideFlags.DontSave };
            go.transform.SetParent(transform, false);
            system = go.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = false;
            main.loop = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startSpeed = 0;
            main.maxParticles = 600;
            // main.ts pulls particles down at 500 design px/s², 12.5 world units/s² here.
            main.gravityModifier = 12.5f / 9.81f;
            ParticleSystem.EmissionModule emission = system.emission;
            emission.enabled = false;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.enabled = false;
            // Fade and shrink as they die.
            ParticleSystem.SizeOverLifetimeModule size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, 1, 1, 0.4f));
            ParticleSystem.ColorOverLifetimeModule color = system.colorOverLifetime;
            color.enabled = true;
            var fade = new Gradient();
            fade.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 0.6f), new GradientAlphaKey(0, 1) });
            color.color = fade;
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.sharedMaterial = material != null ? material : RuntimeMaterial();
            system.Play();
            return system;
        }

        static Material runtimeMaterial;

        static Material RuntimeMaterial()
        {
            if (runtimeMaterial != null) return runtimeMaterial;
            Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Sprites/Default");
            runtimeMaterial = new Material(shader) { name = "CubeHaul Particles", hideFlags = HideFlags.DontSave };
            Trucks.TruckModelBuilder.MakeTransparent(runtimeMaterial, Color.white);
            return runtimeMaterial;
        }

        /// <summary>
        /// Emits <paramref name="count"/> particles (scaled by the quality level) at <paramref name="at"/>: random
        /// directions at up to <paramref name="speed"/>, plus <paramref name="up"/>, for <paramref name="life"/> seconds.
        /// Returns how many were emitted.
        /// </summary>
        public int Burst(Vector3 at, Color color, int count, float speed, float up, float size, float life, float spread = 0)
        {
            int n = profile.Particles(count);
            if (n <= 0) return 0;
            ParticleSystem ps = Ensure();
            for (int k = 0; k < n; k++)
            {
                Vector2 flat = Random.insideUnitCircle * speed;
                var p = new ParticleSystem.EmitParams
                {
                    position = at + new Vector3(Random.Range(-spread, spread), 0, Random.Range(-spread, spread)),
                    velocity = new Vector3(flat.x, up * Random.Range(0.6f, 1f), flat.y),
                    startColor = color,
                    startSize = size * Random.Range(0.8f, 1.2f),
                    startLifetime = life * Random.Range(0.8f, 1.2f),
                    rotation = Random.Range(0f, 360f),
                };
                ps.Emit(p, 1);
            }
            Emitted += n;
            return n;
        }

        /// <summary>A truck lifts a cube off the board (main.ts pickUp: 3 flecks, 0.25–0.4 s).</summary>
        public int Dust(Vector3 at, float cubeSize) =>
            Burst(at, DustColor, 3, 0.9f, 1.2f, Mathf.Max(0.05f, cubeSize * 0.25f), 0.32f, cubeSize * 0.5f);

        /// <summary>The cube lands in the bed (main.ts landPuff: 4 small puffs).</summary>
        public int Puff(Vector3 at, float scale) =>
            Burst(at, PuffColor, 4, 1.1f * scale, 0.5f * scale, 0.05f * scale + 0.02f, 0.24f);

        /// <summary>A picture is complete: confetti in the picture's colors over the board.</summary>
        public int Confetti(Vector3 center, Color[] colors, float width)
        {
            if (colors == null || colors.Length == 0) colors = new[] { Color.white };
            int n = profile.Confetti, emitted = 0;
            for (int k = 0; k < n; k++)
                emitted += Burst(center + new Vector3(Random.Range(-width, width) * 0.5f, 0, Random.Range(-width, width) * 0.3f),
                    colors[k % colors.Length], 1, 1.6f, 6f, 0.1f, 1.1f);
            return emitted;
        }

        void OnDestroy()
        {
            if (system != null) Destroy(system.gameObject);
        }
    }
}
