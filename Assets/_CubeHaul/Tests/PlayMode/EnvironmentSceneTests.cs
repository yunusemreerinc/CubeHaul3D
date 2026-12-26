using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using CubeHaul.Gameplay.Environments;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Layout;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Gameplay.Trucks;
using CubeHaul.Gameplay.Visual;
using CubeHaul.Levels;
using CubeHaul.Presentation.Scenery;
using CubeHaul.Presentation.Session;
using CubeHaul.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 39 acceptance in the game scene (docs/ENVIRONMENTS.md): the first themes' environments at Low, Medium and
    /// High, and then every theme's; every prop built inside its box, with no collider; nothing built covers the board, the ramp, the slots or
    /// the tray on phones, tablets and wide windows, with or without a safe area; changing themes again and again keeps
    /// the same number of objects, meshes, materials and textures; and the same level with the same input plays exactly
    /// the same game in every environment and at every quality level (the classic routes included).
    /// </summary>
    public class EnvironmentSceneTests
    {
        const float Dt = 1 / 60f;

        static readonly (string theme, string environment)[] First =
        {
            ("animals", "wild"), ("nature", "garden"), ("cars", "town"), ("letters", "desk"), ("numbers", "workshop"),
            ("fruits", "orchard"), ("food", "picnic"),
        };

        GameSceneComposer.Composition scene;
        readonly List<UnityEngine.Object> extra = new List<UnityEngine.Object>();
        string dir;
        int qualityBefore;

        [SetUp]
        public void SetUp()
        {
            dir = Path.Combine(Path.GetTempPath(), "cubehaul-environments-" + Guid.NewGuid().ToString("N"));
            qualityBefore = QualitySettings.GetQualityLevel();
        }

        [TearDown]
        public void TearDown()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
            foreach (UnityEngine.Object o in extra) if (o != null) UnityEngine.Object.DestroyImmediate(o);
            extra.Clear();
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
            if (QualitySettings.GetQualityLevel() != qualityBefore) QualitySettings.SetQualityLevel(qualityBefore, true);
        }

        static LevelRepository Levels() => LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").ThrowIfErrors();
        static ThemeSet Themes() => ThemeSet.Read(File.ReadAllText("Assets/_CubeHaul/Levels/themes.json"));
        static ThemeSet ShelfThemes() => ThemeSet.Read(File.ReadAllText("LevelShelf/themes.json"));

        /// <summary>A theme that names no environment.</summary>
        static ThemeDefinition Plain()
        {
            var theme = new ThemeDefinition { ThemeId = "plain", Name = "Plain", LevelIds = new[] { "mushroom" } };
            theme.Visual.TableTint = CubeHaul.Gameplay.Grid.PaletteColor.Parse("#fbefe6");
            return theme;
        }

        /// <summary>The theme of this id, in the game or on the shelf (Numbers).</summary>
        static ThemeDefinition Theme(string id) => Themes().Find(id) ?? ShelfThemes().Find(id);

        /// <summary>Every theme with an environment: the played ones, then the shelf's.</summary>
        static IEnumerable<ThemeDefinition> Dressed() =>
            Themes().Themes.Concat(ShelfThemes().Themes).Where(t => t.Visual.Environment != null);

        GameSessionDriver Launch()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            driver.UseLevels(Levels());
            driver.UseThemes(Themes());
            driver.UseProgressFile(Path.Combine(dir, "progress.json"));
            driver.UnlockAllLevels = true;
            return driver;
        }

        static readonly VisualProfile[] Profiles = { VisualProfile.Low, VisualProfile.Medium, VisualProfile.High };

        void Dress(ThemeDefinition theme, VisualProfile profile)
        {
            scene.Quality.Apply(profile);
            scene.ThemeVisuals.Apply(theme);
            scene.Environment.Refresh();
        }

        // ---- The props ----

        [Test]
        public void EveryKindIsBuiltInsideItsBoxWithNoCollider()
        {
            var materials = new Dictionary<string, Material>();
            Material For(string color)
            {
                if (!materials.TryGetValue(color, out Material m))
                {
                    materials.Add(color, m = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard")));
                    extra.Add(m);
                }
                return m;
            }
            float u = Presentation.WorldMapper.UnitsPerDesign;
            foreach (PropShape shape in PropKinds.All)
            {
                GameObject prop = PropBuilder.Build(new PropPlacement(shape.Kind, 0, 0, "stone"), For);
                extra.Add(prop);
                Renderer[] parts = prop.GetComponentsInChildren<Renderer>();
                Assert.That(parts, Is.Not.Empty, shape.Kind);
                Assert.That(prop.GetComponentsInChildren<Collider>(true), Is.Empty, shape.Kind + ": never takes a tap");
                Bounds b = parts[0].bounds;
                foreach (Renderer r in parts) b.Encapsulate(r.bounds);
                Vector3 size = b.size / u;
                Assert.That(b.min.y / u, Is.EqualTo(0f).Within(0.05f), shape.Kind + ": stands on the ground");
                Assert.That(size.x, Is.LessThanOrEqualTo((float)shape.Width + 0.05f), shape.Kind + ": width");
                Assert.That(size.z, Is.LessThanOrEqualTo((float)shape.Depth + 0.05f), shape.Kind + ": depth");
                Assert.That(size.y, Is.LessThanOrEqualTo((float)shape.Height + 0.05f), shape.Kind + ": height");
                Assert.That(size.x * size.y * size.z, Is.GreaterThan(0.3f * shape.Width * shape.Depth * shape.Height), shape.Kind + ": fills its box");
                Assert.That(Mathf.Abs(b.center.x / u), Is.LessThan(0.6f), shape.Kind + ": centered across");
            }
        }

        // ---- The themes at every quality level ----

        [UnityTest]
        public IEnumerator TheFirstThemesAtLowMediumAndHigh()
        {
            Launch();
            yield return null;
            EnvironmentView view = scene.Environment;
            Assert.That(view, Is.Not.Null);
            Assert.That(scene.ThemeVisuals.Environment, Is.SameAs(view));
            foreach ((string themeId, string envId) in First)
            {
                ThemeDefinition theme = Theme(themeId);
                EnvironmentDefinition e = view.Catalog.Find(envId);
                var drawn = new List<int>();
                foreach (VisualProfile profile in Profiles)
                {
                    Dress(theme, profile);
                    yield return null;
                    string at = $"{themeId} on {profile.Tier}";
                    Assert.That(view.Current.Id, Is.EqualTo(envId), at);
                    Assert.That(view.BuiltTier, Is.EqualTo(profile.Tier), at);
                    Assert.That(view.Props.Count, Is.EqualTo(e.PropsFor(profile.Tier).Count()), at);
                    drawn.Add(view.Props.Count);
                    Assert.That(scene.Table.Ground, Is.EqualTo(e.Ground), at);
                    Assert.That(view.Root.GetComponentsInChildren<Collider>(true), Is.Empty, at);
                    // Merged: one renderer per color and shadow setting, every one of them on the props' materials.
                    Assert.That(view.Renderers.Count, Is.LessThanOrEqualTo(view.OwnedMaterials * 2), at + ": merged");
                    Assert.That(view.Renderers.Count, Is.GreaterThan(0), at);
                    int casters = view.Renderers.Count(r => r.shadowCastingMode != ShadowCastingMode.Off);
                    if (profile.Tier == QualityTier.Low)
                    {
                        Assert.That(casters, Is.Zero, at + ": no prop shadows");
                        Assert.That(scene.Sun.shadows, Is.EqualTo(LightShadows.None), at);
                    }
                    else
                    {
                        // Medium: only the large props cast (an environment may have none drawn); High: every one.
                        bool anyCasts = e.PropsFor(profile.Tier).Any(p => EnvironmentRules.CastsShadow(p, profile));
                        Assert.That(casters > 0, Is.EqualTo(anyCasts), at + ": prop shadows");
                        if (profile.Tier == QualityTier.High) Assert.That(casters, Is.GreaterThan(0), at);
                    }
                    Assert.That(view.AmbientParticles, Is.EqualTo(EnvironmentRules.AmbientParticles(e, profile)), at);
                    // The light is the environment's.
                    Assert.That((Color32)scene.Sun.color, Is.EqualTo(new Color32(e.Light.Sun.R, e.Light.Sun.G, e.Light.Sun.B, 255)), at);
                    Assert.That(scene.Sun.intensity, Is.EqualTo((float)e.Light.Intensity).Within(1e-5f), at);
                    Assert.That((Color32)RenderSettings.ambientSkyColor, Is.EqualTo(new Color32(e.Light.Sky.R, e.Light.Sky.G, e.Light.Sky.B, 255)), at);
                }
                Assert.That(drawn[0], Is.LessThan(drawn[1]), themeId);
                Assert.That(drawn[1], Is.LessThan(drawn[2]), themeId);
            }

            // A theme without an environment: the plain table, its light, nothing around.
            Dress(Plain(), VisualProfile.High);
            Assert.That(view.Current.Id, Is.EqualTo(EnvironmentCatalog.DefaultId));
            Assert.That(view.Props, Is.Empty);
            Assert.That(view.AmbientParticles, Is.Zero);
            Assert.That(scene.Table.Ground, Is.EqualTo(GroundKind.Wood));
            Color32 tint = scene.Table.Tint;
            Assert.That($"#{tint.r:x2}{tint.g:x2}{tint.b:x2}", Is.EqualTo(Plain().Visual.TableTint.ToString()), "the theme's own table tint");
        }

        [UnityTest]
        public IEnumerator EveryThemeShowsItsOwnEnvironment()
        {
            Launch();
            yield return null;
            EnvironmentView view = scene.Environment;
            var shown = new HashSet<string>();
            foreach (ThemeDefinition theme in Dressed())
            {
                foreach (VisualProfile profile in Profiles)
                {
                    Dress(theme, profile);
                    yield return null;
                    EnvironmentDefinition e = view.Current;
                    string at = $"{theme.ThemeId} on {profile.Tier}";
                    Assert.That(e.Id, Is.EqualTo(theme.Visual.Environment), at);
                    Assert.That(view.Props.Count, Is.EqualTo(e.PropsFor(profile.Tier).Count()), at);
                    Assert.That(scene.Table.Ground, Is.EqualTo(e.Ground), at);
                    Assert.That(view.AmbientParticles, Is.EqualTo(EnvironmentRules.AmbientParticles(e, profile)), at);
                    Assert.That(view.Renderers.Count, Is.InRange(1, view.OwnedMaterials * 2), at + ": merged");
                    Assert.That(view.Root.GetComponentsInChildren<Collider>(true), Is.Empty, at);
                    // Small things: a whole environment stays light enough for a phone.
                    long triangles = view.Renderers.Sum(r => (long)r.GetComponent<MeshFilter>().sharedMesh.GetIndexCount(0) / 3);
                    Assert.That(triangles, Is.LessThan(profile.Tier == QualityTier.Low ? 25000 : 100000), at + ": triangles");
                }
                Assert.That(shown.Add(view.Current.Id), Is.True, theme.ThemeId + ": its own");
            }
        }

        [UnityTest]
        public IEnumerator AThemesNextLevelBuildsNothingAndTheQualityLevelRebuilds()
        {
            GameSessionDriver driver = Launch();
            scene.Quality.Apply(VisualProfile.High);
            Assert.That(driver.OpenTheme("nature", showStart: false), Is.True);
            yield return null;
            EnvironmentView view = scene.Environment;
            Assert.That(view.Current.Id, Is.EqualTo("garden"));
            int builds = view.Builds;
            Texture2D ground = scene.Table.Texture;
            string next = Themes().Find("nature").LevelIds[1];
            Assert.That(driver.OpenLevel(next, false), Is.True);
            yield return null;
            Assert.That(view.Builds, Is.EqualTo(builds), "the same environment at the same quality: nothing built");
            Assert.That(scene.Table.Texture, Is.SameAs(ground), "nor the ground made again");

            scene.Quality.Apply(VisualProfile.Low);
            yield return null; // the view follows the quality level by itself
            Assert.That(view.Builds, Is.EqualTo(builds + 1));
            Assert.That(view.BuiltTier, Is.EqualTo(QualityTier.Low));
            // Effects off (Task 23): no ambient particles, even on High.
            scene.Quality.ParticlesOff = true;
            scene.Quality.Apply(VisualProfile.High);
            yield return null;
            Assert.That(view.BuiltTier, Is.EqualTo(QualityTier.High));
            Assert.That(view.AmbientParticles, Is.Zero);
            scene.Quality.ParticlesOff = false;
            scene.Quality.Apply(VisualProfile.High);
            yield return null;
            Assert.That(view.AmbientParticles, Is.GreaterThan(0));
        }

        // ---- The play area stays clear on every screen ----

        static IEnumerable<(int w, int h, Rect safe)> Screens()
        {
            yield return (1080, 1920, new Rect(0, 0, 1080, 1920));
            yield return (1080, 2400, new Rect(0, 0, 1080, 2400));
            yield return (1170, 2532, new Rect(0, 102, 1170, 2532 - 102 - 141));
            yield return (750, 1334, new Rect(0, 0, 750, 1334));
            yield return (1536, 2048, new Rect(0, 0, 1536, 2048));
            yield return (1668, 2388, new Rect(0, 40, 1668, 2388 - 88));
            yield return (1440, 1440, new Rect(0, 0, 1440, 1440));
            yield return (2048, 1536, new Rect(0, 0, 2048, 1536));
            yield return (1920, 1080, new Rect(0, 0, 1920, 1080));
            yield return (2560, 1080, new Rect(120, 0, 2560 - 240, 1080));
        }

        static RectD OnScreen(ScreenLayout l, Bounds b)
        {
            double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
            for (int k = 0; k < 8; k++)
            {
                Vector3 c = new Vector3((k & 1) == 0 ? b.min.x : b.max.x, (k & 2) == 0 ? b.min.y : b.max.y, (k & 4) == 0 ? b.min.z : b.max.z);
                (double x, double y) = l.WorldToScreen(c.x, c.y, c.z);
                x0 = Math.Min(x0, x);
                y0 = Math.Min(y0, y);
                x1 = Math.Max(x1, x);
                y1 = Math.Max(y1, y);
            }
            return RectD.FromMinMax(x0, y0, x1, y1);
        }

        [UnityTest]
        public IEnumerator NothingBuiltCoversThePlayAreaOnAnyScreen()
        {
            Launch();
            yield return null;
            scene.Rig.FollowScreen = false;
            const double TruckTop = 40;
            int checks = 0;
            foreach (ThemeDefinition theme in Dressed())
            {
                string themeId = theme.ThemeId;
                Dress(theme, VisualProfile.High);
                yield return null;
                foreach ((int w, int h, Rect safe) in Screens())
                {
                    ScreenLayout l = scene.Rig.Apply(w, h, safe);
                    (double _, double hudTop) = l.DesignToScreen(0, DesignLayout.HudTop);
                    (double __, double hudBottom) = l.HudToScreen(0, DesignLayout.TrayBottom);
                    RectD hud = RectD.FromMinMax(0, hudBottom, w, hudTop);
                    RectD ramp = l.DesignToScreen(RectD.FromMinMax(DesignLayout.Tunnel.XMin - 12, DesignLayout.Board.YMax, DesignLayout.Tunnel.XMax + 12, DesignLayout.HudTop), TruckTop);
                    foreach ((PropPlacement p, Bounds b) in scene.Environment.Props)
                    {
                        RectD shown = OnScreen(l, b);
                        // Beyond the board's far edge a prop is behind everything on the board: only its ground must stay clear.
                        bool behind = p.Y + EnvironmentRules.Footprint(p).Height / 2 <= DesignLayout.Board.YMin;
                        RectD board = l.DesignToScreen(DesignLayout.Board, behind ? 0 : TruckTop);
                        string at = $"{w}x{h}: {themeId} {p} ({shown})";
                        Assert.That(board.Overlaps(shown, 0.5), Is.False, at + " over the board");
                        Assert.That(ramp.Overlaps(shown, 0.5), Is.False, at + " over the ramp");
                        Assert.That(hud.Overlaps(shown, 0.5), Is.False, at + " over the slots and tray");
                        Assert.That(l.Header.Overlaps(shown, 0.5), Is.False, at + " behind the top bar");
                        Assert.That(l.Footer.Overlaps(shown, 0.5), Is.False, at + " behind the bottom bar");
                        checks++;
                    }
                }
            }
            Assert.That(checks, Is.GreaterThan(1000));
        }

        // ---- Memory ----

        static (int objects, int meshes, int materials, int textures) Census() => (
            Resources.FindObjectsOfTypeAll<GameObject>().Length, Resources.FindObjectsOfTypeAll<Mesh>().Length,
            Resources.FindObjectsOfTypeAll<Material>().Length, Resources.FindObjectsOfTypeAll<Texture2D>().Length);

        [UnityTest]
        public IEnumerator ChangingThemesAgainAndAgainDoesNotGrowMemory()
        {
            Launch();
            yield return null;
            ThemeDefinition[] themes = First.Select(f => Theme(f.theme)).Concat(new[] { Plain() }).ToArray();
            var censuses = new List<(int, int, int, int)>();
            for (int round = 0; round < 6; round++)
            {
                foreach (ThemeDefinition t in themes)
                    foreach (VisualProfile profile in Profiles)
                    {
                        Dress(t, profile);
                        yield return null;
                    }
                Dress(themes[0], VisualProfile.High);
                // Destroyed objects go at the end of the frame.
                yield return null;
                yield return null;
                censuses.Add(Census());
            }
            // After the first round (shared things made once: the particle material, Unity's own), nothing grows.
            for (int i = 2; i < censuses.Count; i++)
                Assert.That(censuses[i], Is.EqualTo(censuses[1]), $"round {i + 1}: objects, meshes, materials, textures");
            EnvironmentView view = scene.Environment;
            Assert.That(view.OwnedMeshes, Is.EqualTo(view.Renderers.Count), "one merged mesh a renderer");
            Assert.That(view.Root.childCount, Is.LessThanOrEqualTo(view.Renderers.Count + view.Ambient.Count), "the merged renderers (and the ambient particles)");
        }

        // ---- The game is the same ----

        /// <summary>
        /// Plays the open level with the careful player for <paramref name="frames"/> frames and writes down every step:
        /// each tap, the board, and every truck on the road (where it is, its heading, its state; its route when it first shows).
        /// </summary>
        static string Trace(GameSessionDriver driver, int frames, Action<int> each = null)
        {
            var sb = new StringBuilder();
            var seen = new HashSet<TruckMotion>();
            CultureInfo inv = CultureInfo.InvariantCulture;
            for (int f = 0; f < frames && driver.Screen == FlowScreen.Playing; f++)
            {
                each?.Invoke(f);
                int tapped = CarefulPlayer.Act(driver.Session, driver.Tap);
                driver.Frame(Dt);
                sb.Append(f).Append(':').Append(tapped).Append(' ').Append(driver.Session.Game.Board.Remaining).Append(' ').Append(driver.Session.Game.Status);
                foreach (TruckMotion m in driver.Session.Fleet.OnRoad)
                {
                    sb.Append(" [").Append(m.Cell).Append(' ').Append(m.State).Append(' ').Append(m.X.ToString("R", inv)).Append(',').Append(m.Y.ToString("R", inv))
                        .Append(' ').Append(m.Angle.ToString("R", inv));
                    if (seen.Add(m))
                    {
                        sb.Append(" route");
                        foreach (var p in m.Path) sb.Append(' ').Append(p.X.ToString("R", inv)).Append(',').Append(p.Y.ToString("R", inv));
                    }
                    sb.Append(']');
                }
                sb.Append('\n');
            }
            sb.Append("end ").Append(driver.Screen);
            return sb.ToString();
        }

        [UnityTest]
        public IEnumerator TheSameLevelAndInputPlayTheSameGameInEveryEnvironment()
        {
            // cube-hunt's Mushroom (a classic level: its routes are cube-hunt's, docs/PARITY.md), in no environment and in
            // each of the first themes', at each quality level, the quality changing in the middle of the game too: a minute of
            // play at speed 3, a few hundred cubes carried.
            string reference = null;
            var runs = new List<(string env, VisualProfile profile)> { (null, VisualProfile.Medium) };
            foreach ((string _, string env) in First)
                foreach (VisualProfile profile in Profiles) runs.Add((env, profile));
            foreach ((string env, VisualProfile profile) in runs)
            {
                GameSessionDriver driver = Launch();
                scene.Quality.Apply(profile);
                Assert.That(driver.OpenLevel("mushroom", showStart: false), Is.True);
                scene.Environment.Show(env, Color.white);
                scene.Environment.Refresh();
                yield return null;
                Assert.That(scene.Environment.Current.Id, Is.EqualTo(env ?? EnvironmentCatalog.DefaultId));
                driver.StartPlaying();
                driver.SetSpeed(3);
                int cubes = driver.Session.Game.Board.Remaining;
                string trace = Trace(driver, 1200, f =>
                {
                    if (f == 600) scene.Quality.Apply(profile.Tier == QualityTier.Low ? VisualProfile.High : VisualProfile.Low);
                    if (f == 601) scene.Environment.Refresh();
                });
                Assert.That(cubes - driver.Session.Game.Board.Remaining, Is.GreaterThan(20), $"{env ?? "table"} on {profile.Tier}: cubes carried");
                if (reference == null) reference = trace;
                else Assert.That(trace, Is.EqualTo(reference), $"{env} on {profile.Tier}: the very same game, frame by frame");
                yield return null;
            }
        }

        // ---- Data and prefabs ----

        [UnityTest]
        public IEnumerator ABrokenFileFallsBackToTheBuiltinEnvironmentsAndAPrefabReplacesTheProps()
        {
            Launch();
            yield return null;
            EnvironmentView view = scene.Environment;
            var broken = new TextAsset(EnvironmentCatalog.Write(EnvironmentCatalog.Builtin).Replace("\"kind\": \"tree\"", "\"kind\": \"castle\""));
            extra.Add(broken);
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("environments.json refused"));
            view.CatalogAsset = broken;
            Assert.That(view.Catalog, Is.SameAs(EnvironmentCatalog.Builtin));
            Assert.That(string.Join("\n", view.CatalogProblems), Does.Contain("unknown kind \"castle\""));

            var good = new TextAsset(EnvironmentCatalog.Write(EnvironmentCatalog.Builtin));
            extra.Add(good);
            view.CatalogAsset = good;
            Assert.That(view.Catalog.ContentEquals(EnvironmentCatalog.Builtin), Is.True);
            Assert.That(view.CatalogProblems, Is.Empty);

            // A prefab for the garden: drawn instead of the built props (the ground and light stay the environment's).
            var prefab = new GameObject("Garden Prefab");
            extra.Add(prefab);
            var statue = GameObject.CreatePrimitive(PrimitiveType.Cube);
            UnityEngine.Object.DestroyImmediate(statue.GetComponent<Collider>());
            statue.transform.SetParent(prefab.transform, false);
            statue.transform.position = Presentation.WorldMapper.FromDesign(-60, 20);
            prefab.SetActive(false);
            view.SetPrefab("garden", prefab);
            Dress(Theme("nature"), VisualProfile.High);
            Assert.That(view.Current.Id, Is.EqualTo("garden"));
            Assert.That(view.Props, Is.Empty, "no built props");
            Assert.That(view.Renderers.Count, Is.EqualTo(1));
            Assert.That(view.Root.GetComponentsInChildren<Transform>(true).Any(t => t.name.StartsWith("Garden Prefab")), Is.True);
            Assert.That(scene.Table.Ground, Is.EqualTo(GroundKind.Grass));
            view.SetPrefab("garden", null);
            view.Refresh();
            Assert.That(view.Props, Is.Not.Empty, "the built props again");
        }

        [UnityTest]
        public IEnumerator ASceneSavedBeforeEnvironmentsGetsThemToo()
        {
            Launch();
            yield return null;
            // As GameScene.unity saved before Task 39: no EnvironmentView on the table, none set on the theme applier.
            UnityEngine.Object.DestroyImmediate(scene.Environment);
            scene.ThemeVisuals.Configure(scene.Session, scene.Preview, scene.Table, scene.Trucks, scene.TruckSkins);
            yield return null;
            scene.ThemeVisuals.Apply(Theme("cars"));
            EnvironmentView made = scene.Table.GetComponent<EnvironmentView>();
            Assert.That(made, Is.Not.Null, "made on the table's object");
            Assert.That(made.Current.Id, Is.EqualTo("town"));
            Assert.That(scene.Table.Ground, Is.EqualTo(GroundKind.Tiles));
            Assert.That((Color32)scene.Sun.color, Is.EqualTo((Color32)new Color32(0xf7, 0xf8, 0xff, 0xff)), "the scene's sun found and lit");
        }
    }
}
