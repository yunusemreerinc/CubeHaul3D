using System;
using System.Collections.Generic;
using CubeHaul.Gameplay.Visual;
using UnityEngine;

namespace CubeHaul.Presentation.Fx
{
    /// <summary>
    /// The game's light particles (Task 18, docs/VISUALS.md; Task 40, docs/FEEL.md), one ParticleSystem emitting on
    /// demand, so a whole level's effects cost one draw call: a little dust where a truck lifts a cube off the board
    /// (main.ts pickUp), a puff of tyre dust as a truck rolls up out of the tunnel, a puff where the cube lands in the
    /// bed (landPuff), a gold sparkle on the level's last cube, confetti over the board when a picture is complete.
    ///
    /// It is a pool with a ceiling: at most the quality level's <see cref="VisualProfile.MaxParticles"/> are alive at
    /// once and a burst past it is cut short, so a busy level at 3x never floods the screen; how many particles each
    /// effect gets is the quality level's too (<see cref="VisualProfile.Particles"/>). Its random numbers are its own,
    /// seeded (<see cref="Seed"/>), so the same events make the same effects (side-by-side captures), and nothing in
    /// the game ever reads them. <see cref="Clear"/> takes every live particle and every waiting burst away (a restart,
    /// an undo, a new theme); <see cref="SetClock"/> pauses it with the game and plays it at the game's speed.
    /// World units; speeds and sizes are main.ts's design units times the world scale.
    /// </summary>
    public sealed class ParticleFx : MonoBehaviour
    {
        [SerializeField, Tooltip("Particle material (URP Particles/Unlit, transparent). Empty: made at run time.")]
        Material material;

        static readonly Color DustColor = new Color32(0xe8, 0xd6, 0xb8, 0xff);
        static readonly Color PuffColor = new Color32(0xef, 0xe2, 0xcc, 0xff);
        /// <summary>The level's last cube: the Wild Truck's gold (one gold in the game).</summary>
        public static readonly Color SparkleGold = new Color32(0xff, 0xc8, 0x1e, 0xff);

        /// <summary>The seed the effects start from (and go back to on <see cref="Clear"/>), unless one is given.</summary>
        public const int DefaultSeed = 40;

        struct Pending
        {
            public float Due;
            public Func<int> Burst;
        }

        ParticleSystem system;
        VisualProfile profile = VisualProfile.Medium;
        global::System.Random random = new global::System.Random(DefaultSeed);
        int seed = DefaultSeed;
        readonly List<Pending> pending = new List<Pending>();
        float clock;
        bool paused;
        float speed = 1f;

        /// <summary>Particles emitted so far (tests, profiling).</summary>
        public int Emitted { get; private set; }
        /// <summary>Particles a burst wanted but the pool had no room for.</summary>
        public int Dropped { get; private set; }
        /// <summary>Times everything was taken away (<see cref="Clear"/>).</summary>
        public int Clears { get; private set; }
        public ParticleSystem System => Ensure();
        /// <summary>Particles alive right now.</summary>
        public int LiveParticles => system != null ? system.particleCount : 0;
        /// <summary>Bursts waiting for their moment (the win's second wave).</summary>
        public int PendingBursts => pending.Count;
        /// <summary>The most particles alive at once (the profile's).</summary>
        public int Capacity => profile.MaxParticles;
        public bool Paused => paused;
        public float Speed => speed;

        public Material Material
        {
            get => material;
            set => material = value;
        }

        public VisualProfile Profile
        {
            get => profile;
            set
            {
                profile = value;
                if (system == null) return;
                ParticleSystem.MainModule main = system.main;
                main.maxParticles = Mathf.Max(1, profile.MaxParticles);
            }
        }

        /// <summary>Starts the effects' random numbers again from <paramref name="value"/>.</summary>
        public void Seed(int value)
        {
            seed = value;
            random = new global::System.Random(value);
        }

        /// <summary>The game's clock: paused (everything holds still, waiting bursts wait) and its speed (1x, 2x, 3x).</summary>
        public void SetClock(bool gamePaused, float gameSpeed)
        {
            gameSpeed = Mathf.Max(0.01f, gameSpeed);
            if (system != null)
            {
                if (!Mathf.Approximately(speed, gameSpeed))
                {
                    ParticleSystem.MainModule main = system.main;
                    main.simulationSpeed = gameSpeed;
                }
                if (gamePaused && !system.isPaused) system.Pause(true);
                else if (!gamePaused && system.isPaused) system.Play(true);
            }
            paused = gamePaused;
            speed = gameSpeed;
        }

        /// <summary>
        /// Takes every live particle and every waiting burst away, and starts the random numbers again from the seed (a
        /// restart, an undo, a new theme): nothing of the old game stays on screen and the new one plays the same.
        /// </summary>
        public void Clear()
        {
            if (system != null) system.Clear(true);
            pending.Clear();
            clock = 0;
            random = new global::System.Random(seed);
            Clears++;
        }

        /// <summary>Runs <paramref name="burst"/> after <paramref name="delay"/> seconds of game time (unless cleared first).</summary>
        public void Schedule(float delay, Func<int> burst)
        {
            if (burst == null) return;
            pending.Add(new Pending { Due = clock + Mathf.Max(0f, delay), Burst = burst });
        }

        void Update()
        {
            if (paused || pending.Count == 0) return;
            clock += Time.deltaTime * speed;
            for (int k = 0; k < pending.Count; k++)
            {
                if (pending[k].Due > clock) continue;
                Func<int> burst = pending[k].Burst;
                pending.RemoveAt(k--);
                burst();
            }
            if (pending.Count == 0) clock = 0;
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
            main.maxParticles = Mathf.Max(1, profile.MaxParticles);
            main.simulationSpeed = speed;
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
            if (paused) system.Pause(true);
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

        float Range(float min, float max) => min + (float)random.NextDouble() * (max - min);

        Vector2 InsideUnitCircle()
        {
            double a = random.NextDouble() * Math.PI * 2, r = Math.Sqrt(random.NextDouble());
            return new Vector2((float)(Math.Cos(a) * r), (float)(Math.Sin(a) * r));
        }

        /// <summary>
        /// Emits <paramref name="count"/> particles (scaled by the quality level, cut to the room left in the pool) at
        /// <paramref name="at"/>: random directions at up to <paramref name="speed"/>, plus <paramref name="up"/>, for
        /// <paramref name="life"/> seconds. Returns how many were emitted.
        /// </summary>
        public int Burst(Vector3 at, Color color, int count, float speed, float up, float size, float life, float spread = 0)
        {
            int wanted = profile.Particles(count);
            if (wanted <= 0) return 0;
            ParticleSystem ps = Ensure();
            int n = Mathf.Min(wanted, Mathf.Max(0, ps.main.maxParticles - ps.particleCount));
            Dropped += wanted - n;
            for (int k = 0; k < n; k++)
            {
                Vector2 flat = InsideUnitCircle() * speed;
                var p = new ParticleSystem.EmitParams
                {
                    position = at + new Vector3(Range(-spread, spread), 0, Range(-spread, spread)),
                    velocity = new Vector3(flat.x, up * Range(0.6f, 1f), flat.y),
                    startColor = color,
                    startSize = size * Range(0.8f, 1.2f),
                    startLifetime = life * Range(0.8f, 1.2f),
                    rotation = Range(0f, 360f),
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

        /// <summary>A truck rolls up out of the tunnel onto the road (Task 40): 2 flecks of tyre dust behind it.</summary>
        public int Kick(Vector3 at, float scale) =>
            Burst(at, DustColor, 2, 0.6f * scale, 0.4f * scale, 0.045f * scale + 0.02f, 0.3f, 0.08f * scale);

        /// <summary>
        /// The level's last cube lands in its bed (Task 40): gold and its own color flecks, rising; the cube's color
        /// stays the cube's (the sparkle is around it, never over its symbol).
        /// </summary>
        public int Sparkle(Vector3 at, Color cubeColor, float scale) =>
            Burst(at, SparkleGold, 6, 0.9f * scale, 2.2f * scale, 0.06f * scale + 0.02f, 0.55f, 0.1f * scale) +
            Burst(at, cubeColor, 3, 0.7f * scale, 1.8f * scale, 0.05f * scale + 0.02f, 0.5f, 0.1f * scale);

        /// <summary>A picture is complete: confetti in the picture's colors over the board.</summary>
        public int Confetti(Vector3 center, Color[] colors, float width) => Confetti(center, colors, width, profile.Confetti);

        /// <summary><paramref name="pieces"/> pieces of confetti (scaled by nothing: the caller chose them from the profile).</summary>
        public int Confetti(Vector3 center, Color[] colors, float width, int pieces)
        {
            if (colors == null || colors.Length == 0) colors = new[] { Color.white };
            int emitted = 0;
            for (int k = 0; k < pieces; k++)
                emitted += Burst(center + new Vector3(Range(-width, width) * 0.5f, 0, Range(-width, width) * 0.3f),
                    colors[k % colors.Length], 1, 1.6f, 6f, 0.1f, 1.1f);
            return emitted;
        }

        void OnDestroy()
        {
            pending.Clear();
            if (system != null) Destroy(system.gameObject);
        }
    }
}
