using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Gameplay;
using CubeHaul.Gameplay.Environments;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Layout;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Gameplay.Visual;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 39 acceptance, engine-free (docs/ENVIRONMENTS.md): the first themes (and Fruits and Food after them) get
    /// environments told apart even on Low; no decoration, nor anything the camera shows of it, covers the board, the
    /// ramp, the slots or the tray on any
    /// screen shape or safe area; Low draws fewer props, no prop shadows and no ambient particles; every environment
    /// keeps to the shared palette and light; the file is the built-in catalog and anything wrong or unknown in it is
    /// refused; themes.json names the environments in a versioned, backward compatible field. The shelf's themes have
    /// environments of their own, held to the same rules, each with something only it has beside the ramp even on Low.
    /// </summary>
    public class EnvironmentTests
    {
        static string FilePath => ProjectPaths.Of("Assets/_CubeHaul/Gameplay/Environments/environments.json");
        static EnvironmentCatalog Builtin => EnvironmentCatalog.Builtin;
        static IEnumerable<EnvironmentDefinition> Themed => Builtin.Environments.Where(e => e.Id != EnvironmentCatalog.DefaultId);

        /// <summary>The task's five themes, then Fruits and Food, and the environment each wears.</summary>
        static readonly (string theme, string environment)[] First =
        {
            ("animals", "wild"), ("nature", "garden"), ("cars", "town"), ("letters", "desk"), ("numbers", "workshop"),
            ("fruits", "orchard"), ("food", "picnic"),
        };

        // ---- The file and the themes ----

        [Test]
        public void TheFileIsTheBuiltinCatalogByteForByte()
        {
            string text = File.ReadAllText(FilePath).Replace("\r\n", "\n");
            EnvironmentCatalog read = EnvironmentCatalog.Read(text, out IReadOnlyList<string> problems);
            Assert.That(problems, Is.Empty, string.Join("\n", problems));
            Assert.That(read.ContentEquals(Builtin), Is.True, "the file holds exactly the built-in environments");
            Assert.That(EnvironmentCatalog.Write(Builtin), Is.EqualTo(text), "written from the built-in catalog: the file");
            Assert.That(Builtin.Default.Id, Is.EqualTo("table"));
            Assert.That(Builtin.Default.Ground, Is.EqualTo(GroundKind.Wood));
            Assert.That(Builtin.Default.Props, Is.Empty, "the default is the plain table the game always had");
            Assert.That(Builtin.Default.Ambient, Is.EqualTo(AmbientKind.None));
        }

        [Test]
        public void TheFirstThemesWearTheirEnvironments()
        {
            ThemeSet all = TestLevels.AllThemes;
            foreach ((string theme, string environment) in First)
            {
                ThemeDefinition t = all.Find(theme);
                Assert.That(t, Is.Not.Null, theme);
                Assert.That(t.Visual.Environment, Is.EqualTo(environment), theme);
                Assert.That(Builtin.Find(environment), Is.Not.Null, environment);
            }
            Assert.That(First.Select(f => f.environment).Distinct().Count(), Is.EqualTo(First.Length));
            // Numbers is on the shelf (its levels are not in the game yet); the others are played.
            Assert.That(TestLevels.Themes.Find("numbers"), Is.Null);
            Assert.That(TestLevels.ShelfThemes.Find("numbers"), Is.Not.Null);
            // Every environment a theme names exists; a theme naming none shows the table.
            foreach (ThemeDefinition t in all.Themes)
            {
                string id = t.Visual.Environment;
                if (id != null) Assert.That(Builtin.Find(id), Is.Not.Null, $"{t.ThemeId}: \"{id}\"");
                else Assert.That(Builtin.Resolve(id), Is.SameAs(Builtin.Default), t.ThemeId);
            }
            Assert.That(Builtin.Resolve(null), Is.SameAs(Builtin.Default), "a theme naming none: the table");
            Assert.That(Builtin.Resolve("castle"), Is.SameAs(Builtin.Default), "an unknown environment: the table");
        }

        [Test]
        public void EveryEnvironmentIsToldApartEvenOnLow()
        {
            var first = First.Select(f => Builtin.Find(f.environment)).ToArray();
            foreach (EnvironmentDefinition e in first)
                Assert.That(e.PropsFor(QualityTier.Low).Count(), Is.GreaterThanOrEqualTo(5), e.Id + ": enough to see on Low");
            for (int i = 0; i < first.Length; i++)
                for (int j = i + 1; j < first.Length; j++)
                {
                    EnvironmentDefinition a = first[i], b = first[j];
                    var kindsA = new HashSet<string>(a.PropsFor(QualityTier.Low).Select(p => p.Kind));
                    var kindsB = new HashSet<string>(b.PropsFor(QualityTier.Low).Select(p => p.Kind));
                    Assert.That(kindsA.Overlaps(kindsB), Is.False, $"{a.Id} and {b.Id}: different things around the ramp");
                    Assert.That(a.Ground == b.Ground && a.GroundTint.Equals(b.GroundTint), Is.False, $"{a.Id} and {b.Id}: different ground");
                    Assert.That(a.Light.ContentEquals(b.Light), Is.False, $"{a.Id} and {b.Id}: their own light");
                }
            Assert.That(first.Select(e => e.Ground).Distinct().Count(), Is.EqualTo(5), "grass, tiles, wood, clover and gingham");
        }

        // ---- The shelf's themes ----

        [Test]
        public void EveryEnvironmentIsOneThemesOwn()
        {
            // In the game or on the shelf. A new theme may still name none: it shows the table until it gets one.
            string[] named = TestLevels.AllThemes.Themes.Select(t => t.Visual.Environment).Where(id => id != null).ToArray();
            Assert.That(named.Length, Is.GreaterThanOrEqualTo(86), "the six played and the shelf's eighty");
            Assert.That(named, Is.Unique, "no two themes share one");
            Assert.That(Themed.Select(e => e.Id), Is.EquivalentTo(named), "every environment is some theme's, and there is one for every name");
        }

        [Test]
        public void EveryEnvironmentHasItsOwnGroundAndThingsBesideTheRamp()
        {
            EnvironmentDefinition[] all = Themed.ToArray();
            for (int i = 0; i < all.Length; i++)
                for (int j = i + 1; j < all.Length; j++)
                {
                    EnvironmentDefinition a = all[i], b = all[j];
                    Assert.That(a.Ground == b.Ground && a.GroundTint.Equals(b.GroundTint), Is.False, $"{a.Id} and {b.Id}: different ground");
                }
            // What a phone on Low shows of it is seen in no other environment.
            var users = all.SelectMany(e => e.PropsFor(QualityTier.Low).Select(p => p.Kind).Distinct()).GroupBy(k => k).ToDictionary(g => g.Key, g => g.Count());
            foreach (EnvironmentDefinition e in all)
                Assert.That(e.PropsFor(QualityTier.Low).Any(p => users[p.Kind] == 1), Is.True, e.Id + ": something only it has, on Low");
        }

        [Test]
        public void EveryPropModelFitsItsBoxAndStandsOnTheGround()
        {
            Assert.That(PropKinds.All.Select(s => s.Kind), Is.Unique);
            var used = new HashSet<string>(Builtin.Environments.SelectMany(e => e.Props).Select(p => p.Kind));
            foreach (PropShape shape in PropModels.Shapes)
            {
                Assert.That(used, Does.Contain(shape.Kind), "a model no environment uses");
                Assert.That(PropModels.TryGet(shape.Kind, out IReadOnlyList<PropPart> parts), Is.True, shape.Kind);
                Assert.That(parts, Is.Not.Empty, shape.Kind);
                double x0 = double.MaxValue, x1 = double.MinValue, z0 = double.MaxValue, z1 = double.MinValue, y0 = double.MaxValue, y1 = double.MinValue;
                foreach (PropPart p in parts)
                {
                    if (p.Color != null) Assert.That(EnvironmentPalette.IsKnown(p.Color), Is.True, $"{shape.Kind}: {p.Color}");
                    Assert.That(Math.Min(p.W, Math.Min(p.H, p.D)), Is.GreaterThan(0), shape.Kind + ": a flat or inside-out part");
                    (double x, double y, double z) = p.Reach();
                    x0 = Math.Min(x0, p.X - x);
                    x1 = Math.Max(x1, p.X + x);
                    y0 = Math.Min(y0, p.Y - y);
                    y1 = Math.Max(y1, p.Y + y);
                    z0 = Math.Min(z0, p.Z - z);
                    z1 = Math.Max(z1, p.Z + z);
                }
                const double near = 1e-3;
                Assert.That(y0, Is.EqualTo(0).Within(near), shape.Kind + ": stands on the ground");
                Assert.That(y1, Is.LessThanOrEqualTo(shape.Height + near), shape.Kind + ": height");
                Assert.That(Math.Max(-x0, x1) * 2, Is.LessThanOrEqualTo(shape.Width + near), shape.Kind + ": width");
                Assert.That(Math.Max(-z0, z1) * 2, Is.LessThanOrEqualTo(shape.Depth + near), shape.Kind + ": depth");
            }
            Assert.That(PropModels.TryGet("castle", out _), Is.False);
        }

        /// <summary>
        /// Two colors on one plane have the same depth: which one is drawn changes from pixel to pixel and flickers. So
        /// where faces of two colors lie on each other and the camera sees them, in any of the turns the environments give
        /// the model, one has to stand clear of the other.
        /// </summary>
        [Test]
        public void NoTwoColorsOfAPropModelShareAPlaneTheCameraSees()
        {
            // The game's camera looks down at 55°, without perspective.
            const double clear = 0.02, step = 0.25, Rad = Math.PI / 180, CameraPitch = 55;
            ILookup<string, double> turns = Builtin.Environments.SelectMany(e => e.Props).ToLookup(p => p.Kind, p => p.Yaw);
            var problems = new List<string>();
            foreach (PropShape shape in PropModels.Shapes)
            {
                PropModels.TryGet(shape.Kind, out IReadOnlyList<PropPart> parts);
                Solid[] solids = parts.Select(p => new Solid(p)).ToArray();
                // Towards the camera, from a model turned by each of its yaws.
                Vec[] views = turns[shape.Kind].Distinct().Select(yaw => new Vec(
                    Math.Sin(yaw * Rad) * Math.Cos(CameraPitch * Rad), Math.Sin(CameraPitch * Rad), -Math.Cos(yaw * Rad) * Math.Cos(CameraPitch * Rad))).ToArray();
                double far = shape.Width + shape.Depth + shape.Height;
                bool Seen(Vec p, Vec normal) => views.Any(view =>
                {
                    if (Vec.Dot(normal, view) < 0.05) return false;
                    for (double d = clear * 4; d < far; d += step)
                        if (solids.Any(s => s.Has(p + normal * clear + view * d))) return false;
                    return true;
                });
                for (int a = 0; a < solids.Length; a++)
                    for (int b = a + 1; b < solids.Length; b++)
                    {
                        if (parts[a].Color == parts[b].Color) continue;
                        double area = 0;
                        foreach (Face f in solids[a].Faces)
                            foreach (Face g in solids[b].Faces)
                            {
                                if (Vec.Dot(f.Normal, g.Normal) < 0.9999 || Math.Abs(Vec.Dot(f.Normal, g.Center - f.Center)) > clear - 1e-6) continue;
                                for (double u = -f.Across + step / 2; u < f.Across; u += step)
                                    for (double v = -f.Along + step / 2; v < f.Along; v += step)
                                    {
                                        Vec p = f.Center + f.U * u + f.V * v;
                                        if (f.Has(p) && g.Has(p) && Seen(p, f.Normal)) area += step * step;
                                    }
                            }
                        if (area > 0.2) problems.Add($"{shape.Kind}: parts {a} and {b} ({parts[a].Color ?? "own color"}, {parts[b].Color ?? "own color"}) share {area:0.0}");
                    }
            }
            Assert.That(problems, Is.Empty, string.Join("\n", problems));
        }

        readonly struct Vec
        {
            public Vec(double x, double y, double z)
            {
                X = x;
                Y = y;
                Z = z;
            }

            public double X { get; }
            public double Y { get; }
            public double Z { get; }
            public static Vec operator +(Vec a, Vec b) => new Vec(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
            public static Vec operator -(Vec a, Vec b) => new Vec(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
            public static Vec operator *(Vec a, double k) => new Vec(a.X * k, a.Y * k, a.Z * k);
            public static double Dot(Vec a, Vec b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;
        }

        /// <summary>A flat side of a solid: a rectangle, or the ellipse in it.</summary>
        sealed class Face
        {
            public Vec Center, Normal, U, V;
            public double Across, Along;
            public bool Round;

            public bool Has(Vec p)
            {
                double u = Vec.Dot(p - Center, U) / Across, v = Vec.Dot(p - Center, V) / Along;
                return Round ? u * u + v * v < 1 : Math.Abs(u) < 1 && Math.Abs(v) < 1;
            }
        }

        /// <summary>A model's part with its own axes (Unity's Ry * Rx * Rz).</summary>
        sealed class Solid
        {
            readonly PropPart part;
            readonly Vec center, right, up, far;

            public Solid(PropPart p)
            {
                part = p;
                center = new Vec(p.X, p.Y, p.Z);
                right = Turn(1, 0, 0);
                up = Turn(0, 1, 0);
                far = Turn(0, 0, 1);
                bool box = p.Shape == PartShape.Box;
                if (box || p.Shape == PartShape.Cylinder) Side(up, p.H, right, p.W, far, p.D, !box);
                if (!box) return;
                Side(right, p.W, up, p.H, far, p.D, false);
                Side(far, p.D, right, p.W, up, p.H, false);
            }

            public List<Face> Faces { get; } = new List<Face>();

            public bool Has(Vec p)
            {
                double x = Vec.Dot(p - center, right) / part.W * 2, y = Vec.Dot(p - center, up) / part.H * 2, z = Vec.Dot(p - center, far) / part.D * 2;
                if (Math.Abs(y) >= 1) return false;
                double round = Math.Sqrt(x * x + z * z), low = (y + 1) / 2;
                switch (part.Shape)
                {
                    case PartShape.Box: return Math.Abs(x) < 1 && Math.Abs(z) < 1;
                    case PartShape.Cylinder: return round < 1;
                    case PartShape.Ball: return round * round + y * y < 1;
                    case PartShape.Dome: return round * round + low * low < 1;
                    case PartShape.Cone: return round < 1 - low;
                    default: return Math.Max(Math.Abs(x), Math.Abs(z)) < 1 - low;
                }
            }

            void Side(Vec normal, double thick, Vec u, double across, Vec v, double along, bool round)
            {
                foreach (int way in new[] { -1, 1 })
                    Faces.Add(new Face { Center = center + normal * (way * thick / 2), Normal = normal * way, U = u, V = v, Across = across / 2, Along = along / 2, Round = round });
            }

            Vec Turn(double x, double y, double z)
            {
                const double Rad = Math.PI / 180;
                double c = Math.Cos(part.Roll * Rad), s = Math.Sin(part.Roll * Rad);
                (x, y) = (c * x - s * y, s * x + c * y);
                c = Math.Cos(part.Pitch * Rad);
                s = Math.Sin(part.Pitch * Rad);
                (y, z) = (c * y - s * z, s * y + c * z);
                c = Math.Cos(part.Yaw * Rad);
                s = Math.Sin(part.Yaw * Rad);
                return new Vec(c * x + s * z, y, c * z - s * x);
            }
        }

        // ---- The play area stays clear ----

        [Test]
        public void EveryPropStandsOutsideThePlayArea()
        {
            int props = 0;
            foreach (EnvironmentDefinition e in Builtin.Environments)
                foreach (PropPlacement p in e.Props)
                {
                    props++;
                    RectD s = EnvironmentRules.Silhouette(p);
                    foreach (RectD k in EnvironmentRules.KeepOut)
                        Assert.That(k.Overlaps(s, 0), Is.False, $"{e.Id}: {p} ({s}) in {k}");
                    Assert.That(EnvironmentRules.IsClear(p), Is.True, $"{e.Id}: {p}");
                }
            Assert.That(props, Is.GreaterThan(100));
            // The keep-out covers the board, the ramp, the whole HUD column under the tray, and the top bar.
            Assert.That(EnvironmentRules.Board.Contains(DesignLayout.Board), Is.True);
            Assert.That(EnvironmentRules.Ramp.Contains(DesignLayout.Tunnel), Is.True);
            Assert.That(EnvironmentRules.Hud.Contains(RectD.FromMinMax(0, DesignLayout.HudTop, DesignLayout.Width, DesignLayout.TrayBottom)), Is.True);
            // A prop's height counts: a tree beside the ramp would show over the board's edge.
            Assert.That(EnvironmentRules.IsClear(new PropPlacement(PropKinds.Tree, 60, 480, "leaf")), Is.False);
            Assert.That(EnvironmentRules.IsClear(new PropPlacement(PropKinds.Rock, 60, 480, "stone")), Is.True);
            Assert.That(EnvironmentRules.IsClear(new PropPlacement(PropKinds.Stone, 60, 40, "stone")), Is.False, "beyond the far edge: behind the top bar");
            Assert.That(EnvironmentRules.IsClear(new PropPlacement(PropKinds.Stone, -60, 30, "stone")), Is.False, "the top bar is as wide as the screen");
            Assert.That(EnvironmentRules.Header.Contains(RectD.FromMinMax(-1000, -1000, 1420, DesignLayout.WorldContent.YMin)), Is.True);
        }

        static IEnumerable<(int w, int h, RectD? safe)> Screens()
        {
            // Phones (16:9 to 21:9), a notch and a home bar, tablets, a square foldable, landscape windows.
            yield return (1080, 1920, null);
            yield return (1080, 2400, null);
            yield return (1170, 2532, RectD.FromMinMax(0, 102, 1170, 2532 - 141));
            yield return (1440, 3200, RectD.FromMinMax(0, 60, 1440, 3200 - 120));
            yield return (750, 1334, null);
            yield return (1536, 2048, null);
            yield return (1668, 2388, RectD.FromMinMax(0, 40, 1668, 2388 - 48));
            yield return (1440, 1440, null);
            yield return (2048, 1536, null);
            yield return (1920, 1080, null);
            yield return (2560, 1080, RectD.FromMinMax(120, 0, 2560 - 120, 1080));
        }

        /// <summary>
        /// The screen rectangles the player needs clear: the board and the ramp with everything standing on them (up to
        /// the camera's 40-unit object height), the HUD band. A prop wholly beyond the board's far edge is farther from
        /// the camera than anything on the board, which is drawn over it: it only needs the board's ground clear.
        /// </summary>
        static IEnumerable<(string name, RectD rect)> PlayArea(ScreenLayout l, bool behindTheBoard)
        {
            const double TruckTop = 40;
            yield return ("board", l.DesignToScreen(DesignLayout.Board, behindTheBoard ? 0 : TruckTop));
            yield return ("ramp", l.DesignToScreen(RectD.FromMinMax(DesignLayout.Tunnel.XMin - 12, DesignLayout.Board.YMax, DesignLayout.Tunnel.XMax + 12, DesignLayout.HudTop), TruckTop));
            (double _, double hudTop) = l.DesignToScreen(0, DesignLayout.HudTop);
            (double __, double hudBottom) = l.HudToScreen(0, DesignLayout.TrayBottom);
            yield return ("slots and tray", RectD.FromMinMax(0, hudBottom, l.ScreenWidth, hudTop));
            // The bars: the top one (title, restart, previous, next, speed) and the bottom one (themes, boosters, settings).
            yield return ("top bar", l.Header);
            yield return ("bottom bar", l.Footer);
        }

        [Test]
        public void NothingTheCameraShowsOfAPropCoversThePlayAreaOnAnyScreen()
        {
            int checks = 0;
            foreach ((int w, int h, RectD? safe) in Screens())
                foreach (double pitch in new[] { 45.0, 55, 70, 90 })
                {
                    ScreenLayout l = ScreenLayout.Compute(new ScreenLayoutInput { ScreenWidth = w, ScreenHeight = h, SafeArea = safe, PitchDegrees = pitch, ObjectHeight = 40 });
                    var near = PlayArea(l, false).ToArray();
                    var far = PlayArea(l, true).ToArray();
                    foreach (EnvironmentDefinition e in Themed)
                        foreach (PropPlacement p in e.Props)
                        {
                            RectD foot = EnvironmentRules.Footprint(p);
                            RectD shown = l.DesignToScreen(foot, EnvironmentRules.Height(p));
                            foreach ((string name, RectD rect) in foot.YMax <= DesignLayout.Board.YMin ? far : near)
                            {
                                checks++;
                                Assert.That(rect.Overlaps(shown, 0.5), Is.False, $"{w}x{h} at {pitch}°: {e.Id} {p} ({shown}) over the {name} ({rect})");
                            }
                        }
                }
            Assert.That(checks, Is.GreaterThan(10000));
        }

        [Test]
        public void OnAPhoneEveryEnvironmentShowsItsLowProps()
        {
            foreach ((int w, int h) in new[] { (1080, 1920), (1080, 2400), (750, 1334) })
            {
                ScreenLayout l = ScreenLayout.Compute(new ScreenLayoutInput { ScreenWidth = w, ScreenHeight = h, PitchDegrees = 55, ObjectHeight = 40 });
                foreach (EnvironmentDefinition e in Themed)
                {
                    int seen = e.PropsFor(QualityTier.Low).Count(p => l.WorldRegion.Overlaps(l.DesignToScreen(EnvironmentRules.Footprint(p), EnvironmentRules.Height(p)), 1));
                    Assert.That(seen, Is.GreaterThanOrEqualTo(5), $"{w}x{h}: {e.Id} shows {seen} props on Low");
                }
            }
        }

        [Test]
        public void TheAmbientParticlesStayBeyondThePlayArea()
        {
            double d = EnvironmentRules.AmbientDrift;
            // At their highest (born at the top and drifting up) the camera shows them that much further up the ground.
            double lift = (EnvironmentRules.AmbientMaxHeight + d) / Math.Tan(EnvironmentRules.MinPitch * Math.PI / 180);
            Assert.That(EnvironmentRules.AmbientAreas, Is.Not.Empty);
            foreach (RectD a in EnvironmentRules.AmbientAreas)
            {
                RectD reach = RectD.FromMinMax(a.XMin - d, a.YMin - d - lift, a.XMax + d, a.YMax + d);
                foreach (RectD k in EnvironmentRules.KeepOut) Assert.That(k.Overlaps(reach, 0), Is.False, $"{a}: {k}");
                Assert.That(a.XMax + d < DesignLayout.Board.XMin || a.XMin - d > DesignLayout.Board.XMax, Is.True, a + ": beside the board");
            }
            Assert.That(EnvironmentRules.AmbientMinHeight, Is.GreaterThan(0), "above the ground");
        }

        // ---- Quality levels ----

        [Test]
        public void LowDrawsFewerPropsNoPropShadowsAndNoAmbientParticles()
        {
            foreach (EnvironmentDefinition e in Themed)
            {
                int low = e.PropsFor(QualityTier.Low).Count(), medium = e.PropsFor(QualityTier.Medium).Count(), high = e.PropsFor(QualityTier.High).Count();
                Assert.That(low, Is.LessThan(medium), e.Id);
                Assert.That(medium, Is.LessThan(high), e.Id);
                Assert.That(high, Is.EqualTo(e.Props.Count), e.Id);
                Assert.That(low * 2, Is.LessThanOrEqualTo(high), e.Id + ": Low draws at most half");
                Assert.That(e.PropsFor(QualityTier.Low).All(p => e.PropsFor(QualityTier.Medium).Contains(p)), Is.True, e.Id + ": Medium adds to Low");

                Assert.That(e.Props.Any(p => EnvironmentRules.CastsShadow(p, VisualProfile.Low)), Is.False, e.Id + ": no shadow maps on Low");
                Assert.That(e.Props.All(p => EnvironmentRules.CastsShadow(p, VisualProfile.High)), Is.True, e.Id + ": every prop on High");
                foreach (PropPlacement p in e.Props)
                    Assert.That(EnvironmentRules.CastsShadow(p, VisualProfile.Medium), Is.EqualTo(EnvironmentRules.Height(p) >= EnvironmentRules.LargeProp), $"{e.Id} {p}");

                Assert.That(EnvironmentRules.AmbientParticles(e, VisualProfile.Low), Is.Zero, e.Id);
                Assert.That(EnvironmentRules.AmbientParticles(e, VisualProfile.High.WithoutParticles()), Is.Zero, e.Id + ": effects off");
                if (e.Ambient == AmbientKind.None) Assert.That(EnvironmentRules.AmbientParticles(e, VisualProfile.High), Is.Zero, e.Id);
                else
                {
                    Assert.That(EnvironmentRules.AmbientParticles(e, VisualProfile.High), Is.EqualTo(e.AmbientCount), e.Id);
                    Assert.That(EnvironmentRules.AmbientParticles(e, VisualProfile.Medium), Is.LessThan(e.AmbientCount), e.Id);
                }
                Assert.That(e.AmbientCount, Is.LessThanOrEqualTo(EnvironmentRules.MaxAmbient), e.Id);
            }
            Assert.That(EnvironmentRules.AmbientParticles(Builtin.Default, VisualProfile.High), Is.Zero);
        }

        // ---- Palette and light ----

        [Test]
        public void EveryColorIsFromTheSharedMutedPalette()
        {
            foreach (string name in EnvironmentPalette.Names)
            {
                PaletteColor c = EnvironmentPalette.Of(name);
                Assert.That(EnvironmentPalette.Saturation(c), Is.LessThanOrEqualTo(EnvironmentPalette.MaxSaturation), name + ": muted, never as vivid as a cube");
                Assert.That(EnvironmentPalette.Value(c), Is.GreaterThanOrEqualTo(EnvironmentPalette.MinValue), name + ": never near black");
            }
            foreach (EnvironmentDefinition e in Builtin.Environments)
            {
                foreach (PropPlacement p in e.Props) Assert.That(EnvironmentPalette.IsKnown(p.Color), Is.True, $"{e.Id} {p}");
                Assert.That(e.GroundTint.Luminance, Is.GreaterThan(0.85), e.Id + ": a light ground, the board stays readable");
            }
            Assert.Throws<ArgumentException>(() => new PropPlacement(PropKinds.Rock, -50, 0, "#ff0000"));
        }

        [Test]
        public void TheLightKeepsToTheSharedLanguage()
        {
            EnvironmentLight table = Builtin.Default.Light;
            double Strength(EnvironmentLight l) => l.Sun.Luminance * l.Intensity;
            foreach (EnvironmentDefinition e in Builtin.Environments)
            {
                Assert.That(EnvironmentRules.LightProblems(e.Light), Is.Empty, e.Id);
                Assert.That(Strength(e.Light) / Strength(table), Is.InRange(0.94, 1.06), e.Id + ": as strong as the table's light");
                Assert.That(Math.Abs(e.Light.Sky.Luminance - table.Sky.Luminance), Is.LessThan(0.06), e.Id + ": as bright an ambient");
            }
            Assert.That(EnvironmentRules.LightProblems(new EnvironmentLight(PaletteColor.Parse("#ff8040"), 1.1, table.Sky, table.Equator, table.Ground)), Is.Not.Empty, "an orange sun");
            Assert.That(EnvironmentRules.LightProblems(new EnvironmentLight(table.Sun, 2, table.Sky, table.Equator, table.Ground)), Is.Not.Empty, "too strong");
            Assert.That(EnvironmentRules.LightProblems(new EnvironmentLight(table.Sun, 1.1, PaletteColor.Parse("#202840"), table.Equator, table.Ground)), Is.Not.Empty, "a dark sky");
        }

        // ---- Ground textures ----

        [Test]
        public void EveryGroundIsALightSeamlessDeterministicTexture([Values] GroundKind kind)
        {
            const int n = 256;
            byte[] px = GroundPattern.Pixels(kind, n);
            Assert.That(px.Length, Is.EqualTo(n * n * 4));
            Assert.That(GroundPattern.Pixels(kind, n), Is.EqualTo(px), "the same bytes every time");
            double Lum(int x, int y)
            {
                int i = (y * n + x) * 4;
                return (0.299 * px[i] + 0.587 * px[i + 1] + 0.114 * px[i + 2]) / 255;
            }
            double sum = 0, across = 0, up = 0, seamAcross = 0, seamUp = 0;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    sum += Lum(x, y);
                    if (x > 0) across = Math.Max(across, Math.Abs(Lum(x, y) - Lum(x - 1, y)));
                    if (y > 0) up = Math.Max(up, Math.Abs(Lum(x, y) - Lum(x, y - 1)));
                }
            for (int y = 0; y < n; y++) seamAcross = Math.Max(seamAcross, Math.Abs(Lum(0, y) - Lum(n - 1, y)));
            for (int x = 0; x < n; x++) seamUp = Math.Max(seamUp, Math.Abs(Lum(x, 0) - Lum(x, n - 1)));
            Assert.That(sum / (n * n), Is.GreaterThan(0.7), kind + ": light, so the board stands out");
            // Each way against its own steps: a pattern of rows (furrows, waves) changes faster upwards than across.
            Assert.That(seamAcross, Is.LessThanOrEqualTo(across + 1e-9), kind + ": no seam where it repeats across");
            Assert.That(seamUp, Is.LessThanOrEqualTo(up + 1e-9), kind + ": no seam where it repeats upwards");
            if (kind == GroundKind.Wood) Assert.That(px, Is.EqualTo(WoodPattern.Pixels(n)), "the table's own planks");
            Assert.Throws<ArgumentOutOfRangeException>(() => GroundPattern.Pixels(kind, 30));
        }

        // ---- A broken file is refused ----

        static string Swap(string from, string to)
        {
            string text = EnvironmentCatalog.Write(EnvironmentCatalog.Builtin);
            Assert.That(text, Does.Contain(from), "the case's text is in the file");
            int at = text.IndexOf(from, StringComparison.Ordinal);
            return text.Substring(0, at) + to + text.Substring(at + from.Length);
        }

        const string WildTree = "{ \"kind\": \"tree\", \"x\": 40, \"y\": 506, \"color\": \"leaf\", \"detail\": \"low\" }";

        static IEnumerable<TestCaseData> BrokenFiles()
        {
            yield return new TestCaseData("not json", "not JSON").SetName("ABrokenFileIsRefused(not JSON)");
            yield return new TestCaseData(Swap("\"schemaVersion\": 1", "\"schemaVersion\": 2"), "schemaVersion").SetName("ABrokenFileIsRefused(newer schema)");
            yield return new TestCaseData(Swap("\"default\": \"table\"", "\"default\": \"wild\""), "default must be").SetName("ABrokenFileIsRefused(another default)");
            yield return new TestCaseData(Swap("\"id\": \"table\"", "\"id\": \"plain\""), "no \"table\" environment").SetName("ABrokenFileIsRefused(no table)");
            yield return new TestCaseData(Swap("\"id\": \"garden\"", "\"id\": \"wild\""), "listed twice").SetName("ABrokenFileIsRefused(an id twice)");
            yield return new TestCaseData(Swap("\"id\": \"garden\"", "\"id\": \"Garden!\""), "not an environment id").SetName("ABrokenFileIsRefused(a bad id)");
            yield return new TestCaseData(Swap("\"name\": \"Wild\",", "\"name\": \"Wild\", \"speed\": 2,"), "unknown field \"speed\"").SetName("ABrokenFileIsRefused(an environment speed)");
            yield return new TestCaseData(Swap(WildTree, WildTree.Replace("\"detail\": \"low\"", "\"detail\": \"low\", \"hitbox\": 4")), "unknown field \"hitbox\"").SetName("ABrokenFileIsRefused(a prop hitbox)");
            yield return new TestCaseData(Swap(WildTree, WildTree.Replace("tree", "castle")), "unknown kind").SetName("ABrokenFileIsRefused(an unknown kind)");
            yield return new TestCaseData(Swap(WildTree, WildTree.Replace("\"leaf\"", "\"#ff0000\"")), "shared palette").SetName("ABrokenFileIsRefused(a color off the palette)");
            yield return new TestCaseData(Swap(WildTree, WildTree.Replace("\"low\"", "\"ultra\"")), "detail must be").SetName("ABrokenFileIsRefused(an unknown detail)");
            yield return new TestCaseData(Swap(WildTree, WildTree.Replace("\"x\": 40, \"y\": 506", "\"x\": 200, \"y\": 260")), "stands in the play area").SetName("ABrokenFileIsRefused(a prop on the board)");
            yield return new TestCaseData(Swap(WildTree, WildTree.Replace("\"y\": 506", "\"y\": 480")), "stands in the play area").SetName("ABrokenFileIsRefused(a tree over the board's edge)");
            yield return new TestCaseData(Swap(WildTree, WildTree.Replace("\"x\": 40, \"y\": 506", "\"x\": 200, \"y\": 700")), "stands in the play area").SetName("ABrokenFileIsRefused(a prop under the tray)");
            yield return new TestCaseData(Swap(WildTree, WildTree.Replace("\"detail\": \"low\"", "\"detail\": \"low\", \"scale\": 5")), "scale must be").SetName("ABrokenFileIsRefused(a giant prop)");
            yield return new TestCaseData(Swap("\"ground\": \"grass\"", "\"ground\": \"lava\""), "ground must be").SetName("ABrokenFileIsRefused(an unknown ground)");
            yield return new TestCaseData(Swap("\"sun\": \"#fff3e2\"", "\"sun\": \"#ff8040\""), "not a near-white").SetName("ABrokenFileIsRefused(an orange sun)");
            yield return new TestCaseData(Swap("\"intensity\": 1.18", "\"intensity\": 2"), "intensity").SetName("ABrokenFileIsRefused(a blinding sun)");
            yield return new TestCaseData(Swap("{ \"kind\": \"leaves\", \"count\": 14 }", "{ \"kind\": \"none\", \"count\": 14 }"), "count 0").SetName("ABrokenFileIsRefused(none with particles)");
            yield return new TestCaseData(Swap("{ \"kind\": \"leaves\", \"count\": 14 }", "{ \"kind\": \"leaves\", \"count\": 500 }"), "ambient count").SetName("ABrokenFileIsRefused(too many particles)");
            yield return new TestCaseData(Swap("\"props\": []", "\"props\": [ " + WildTree.Replace("\"x\": 40", "\"x\": -60") + " ]"), "plain table: no props").SetName("ABrokenFileIsRefused(a table with props)");
        }

        [TestCaseSource(nameof(BrokenFiles))]
        public void ABrokenFileIsRefused(string text, string problem)
        {
            Assert.That(EnvironmentCatalog.Read(text, out IReadOnlyList<string> problems), Is.Null, "refused as a whole");
            StringAssert.Contains(problem, string.Join("\n", problems));
        }

        // ---- themes.json ----

        [Test]
        public void ThemesNameTheirEnvironmentInAVersionedBackwardCompatibleField()
        {
            var theme = new ThemeDefinition { ThemeId = "a", Name = "A", LevelIds = new[] { "one" } };
            theme.Visual.Environment = "garden";
            string text = ThemeSet.Write(ThemeSet.Of(theme));
            StringAssert.Contains("\"schemaVersion\": 2", text);
            StringAssert.Contains("\"truckVariant\": \"standard\", \"environment\": \"garden\" }", text);
            ThemeSet back = ThemeSet.Read(text);
            Assert.That(back.Problems, Is.Empty);
            Assert.That(back.Find("a").Visual.Environment, Is.EqualTo("garden"));
            Assert.That(ThemeSet.Write(back), Is.EqualTo(text));

            // No environment: no field (the table); a version 1 file reads as before.
            theme.Visual.Environment = null;
            string plain = ThemeSet.Write(ThemeSet.Of(theme));
            Assert.That(plain, Does.Not.Contain("environment"));
            ThemeSet old = ThemeSet.Read(plain.Replace("\"schemaVersion\": 2", "\"schemaVersion\": 1"));
            Assert.That(old.Problems, Is.Empty);
            Assert.That(old.Find("a").Visual.Environment, Is.Null);
            // A newer file, or a bad id, is reported (the id: the table is used).
            StringAssert.Contains("schemaVersion", string.Join("\n", ThemeSet.Read(text.Replace("\"schemaVersion\": 2", "\"schemaVersion\": 3")).Problems));
            ThemeSet bad = ThemeSet.Read(text.Replace("\"garden\"", "\"Garden Path\""));
            StringAssert.Contains("environment is not an environment id", string.Join("\n", bad.Problems));
            Assert.That(bad.Find("a").Visual.Environment, Is.Null);
        }

        [Test]
        public void AnEnvironmentIsOnlyALook()
        {
            // Nothing in the catalog can reach the game: an environment has no field the session, the routes or the taps
            // read (and the file refuses any it does not know), and the game's rules never see it.
            string[] lookOnly = { "Id", "Name", "Ground", "GroundTint", "Light", "Ambient", "AmbientCount", "Props" };
            Assert.That(typeof(EnvironmentDefinition).GetProperties().Select(p => p.Name).OrderBy(n => n), Is.EqualTo(lookOnly.OrderBy(n => n)));
            foreach (Type t in typeof(SimConstants).Assembly.GetTypes().Where(t => t.Namespace != null && t.Namespace.StartsWith("CubeHaul.Gameplay.Session")))
                foreach (var f in t.GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic))
                    Assert.That(f.FieldType.Namespace, Is.Not.EqualTo("CubeHaul.Gameplay.Environments"), $"{t.Name}.{f.Name}");
        }
    }
}
