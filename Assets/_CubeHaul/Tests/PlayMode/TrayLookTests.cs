using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Hud;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using CubeHaul.UI;
using CubeHaul.UI.Hud;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// The tray and the slots look like cube-hunt's (docs/TRAY_UI.md, view/draw.ts pod, countLabel, dock, well, shelf):
    /// Nunito Black lettering with a round outline and a drop, crate faces fading from a light tint, a gloss band that
    /// fades out, soft shadows, the slate dock's gradient, and empty bays with an inner shadow and a faint dashed outline.
    /// The effects are checked on the meshes they make, not only on their settings.
    /// </summary>
    public class TrayLookTests
    {
        GameSceneComposer.Composition scene;

        [TearDown]
        public void TearDown()
        {
            if (scene != null) Object.Destroy(scene.Root);
            scene = null;
        }

        IEnumerator Compose()
        {
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.AutoPlay = false;
            driver.enabled = false;
            driver.Play(LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").ThrowIfErrors().Get("strawberry"));
            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator CratesAreGlossyPodsWithCubeHuntsLettering()
        {
            yield return Compose();
            Assert.That(UiFonts.HasLabelFont, Is.True, "Nunito Black is in Art/Fonts/Resources");
            CrateWidget crate = scene.PlayArea.TrayWidget(0, 0);
            Assert.That(crate.Visible, Is.True);
            Assert.That(crate.Label.font, Is.SameAs(UiFonts.Label));
            Assert.That(crate.Label.fontStyle, Is.EqualTo(FontStyle.Normal), "no synthetic bold on a Black face");
            Assert.That(crate.Label.GetComponent<Outline>(), Is.Null);
            Assert.That(crate.Label.GetComponent<Shadow>(), Is.Null);

            // The face: shade(color, 0.22) at the top, the color at 0.6, shade(color, -0.05) at the bottom.
            PaletteColor color = PaletteColor.Parse(scene.Session.Level.Picture.Palette[scene.Session.Session.Game.State.Front(0).Color]);
            VerticalGradient face = crate.FaceGradient;
            Assert.That(face.Count, Is.EqualTo(3));
            Assert.That(face.Evaluate(0), Is.EqualTo(Rgba.Of(color.Shade(0.22))));
            Assert.That(face.Evaluate(0.6), Is.EqualTo(Rgba.Of(color)));
            Assert.That(face.Evaluate(1), Is.EqualTo(Rgba.Of(color.Shade(-0.05))));
            Assert.That(crate.GlossGradient.Evaluate(0).A, Is.EqualTo(0.4).Within(1e-9), "the gloss starts at 0.4 white");
            Assert.That(crate.GlossGradient.Evaluate(1).A, Is.EqualTo(0).Within(1e-9), "and fades out");

            // A soft shadow reaching past the crate on every side, lower than it.
            Rect body = crate.Body.rect, shadow = crate.ShadowRect.rect;
            Vector2 shadowCenter = crate.ShadowRect.anchoredPosition + shadow.size / 2;
            Assert.That(shadow.width, Is.GreaterThan(body.width));
            Assert.That(shadowCenter.y, Is.LessThan(body.height / 2), "the shadow falls below the crate");

            // The label: the outline and the drop in deep shades of the color, a white face.
            CountLabelEffect label = crate.LabelEffect;
            Assert.That(label.Flat, Is.False, "the front crate's label has its drop");
            PaletteColor edge = color.IsLight ? new PaletteColor(255, 255, 255) : color.Shade(-0.62);
            Assert.That((label.Edge.r, label.Edge.g, label.Edge.b), Is.EqualTo((edge.R, edge.G, edge.B)));
            Assert.That(label.OutlineWidth, Is.GreaterThan(0));
            Assert.That(scene.PlayArea.TrayWidget(0, 1).LabelEffect.Flat, Is.True, "a crate behind: flat label");
        }

        [UnityTest]
        public IEnumerator TheGradientEffectColorsTheMeshAtItsStops()
        {
            yield return Compose();
            // A plain quad from y = 0 (bottom) to y = 100 (top), through the face's gradient.
            var go = new GameObject("Gradient Probe", typeof(RectTransform));
            go.transform.SetParent(scene.PlayArea.Area, false);
            var rt = (RectTransform)go.transform;
            rt.pivot = Vector2.zero;
            rt.sizeDelta = new Vector2(100, 100);
            go.AddComponent<Image>().color = Color.white;
            UiGradient gradient = go.AddComponent<UiGradient>();
            gradient.Set(0, new Rgba(1, 0, 0, 1), 0.6, new Rgba(0, 1, 0, 1), 1, new Rgba(0, 0, 1, 1));
            var vh = new VertexHelper();
            Color32 white = Color.white;
            vh.AddVert(new Vector3(0, 0), white, Vector4.zero);
            vh.AddVert(new Vector3(0, 100), white, Vector4.zero);
            vh.AddVert(new Vector3(100, 100), white, Vector4.zero);
            vh.AddVert(new Vector3(100, 0), white, Vector4.zero);
            vh.AddTriangle(0, 1, 2);
            vh.AddTriangle(2, 3, 0);
            gradient.ModifyMesh(vh);
            var verts = new List<UIVertex>();
            vh.GetUIVertexStream(verts);
            vh.Dispose();
            Object.Destroy(go);
            Assert.That(verts.Count, Is.GreaterThan(6), "cut at the stop");
            foreach (UIVertex v in verts)
            {
                Color32 c = v.color;
                if (Mathf.Approximately(v.position.y, 100)) Assert.That((c.r, c.g, c.b), Is.EqualTo(((byte)255, (byte)0, (byte)0)), "red at the top");
                else if (Mathf.Approximately(v.position.y, 40)) Assert.That((c.r, c.g, c.b), Is.EqualTo(((byte)0, (byte)255, (byte)0)), "green at the stop, 60% down");
                else if (Mathf.Approximately(v.position.y, 0)) Assert.That((c.r, c.g, c.b), Is.EqualTo(((byte)0, (byte)0, (byte)255)), "blue at the bottom");
                else Assert.Fail("a vertex off the stops at " + v.position.y);
            }
        }

        [UnityTest]
        public IEnumerator TheLabelEffectDrawsDropOutlineAndFace()
        {
            yield return Compose();
            CrateWidget crate = scene.PlayArea.TrayWidget(0, 0);
            var vh = new VertexHelper();
            Color32 white = Color.white;
            // One glyph quad around the label's middle.
            vh.AddVert(new Vector3(-5, -6), white, Vector4.zero);
            vh.AddVert(new Vector3(-5, 6), white, Vector4.zero);
            vh.AddVert(new Vector3(5, 6), white, Vector4.zero);
            vh.AddVert(new Vector3(5, -6), white, Vector4.zero);
            vh.AddTriangle(0, 1, 2);
            vh.AddTriangle(2, 3, 0);
            crate.LabelEffect.ModifyMesh(vh);
            var verts = new List<UIVertex>();
            vh.GetUIVertexStream(verts);
            vh.Dispose();
            // The drop's ring and its fill, the outline's ring, then the face (cut at its gradient's stop).
            int copies = 2 * CountLabelEffect.Ring + 1;
            Assert.That(verts.Count, Is.GreaterThan(copies * 6 + 6));
            Color32 edge = crate.LabelEffect.Edge, drop = crate.LabelEffect.Drop;
            Assert.That(verts.Take(6 * (CountLabelEffect.Ring + 1)).All(v => v.color.r == drop.r && v.color.g == drop.g && v.color.b == drop.b), Is.True, "the drop first");
            Assert.That(verts.Skip(6 * (CountLabelEffect.Ring + 1)).Take(6 * CountLabelEffect.Ring).All(v => v.color.r == edge.r && v.color.g == edge.g && v.color.b == edge.b), Is.True, "then the outline");
            Assert.That(verts.Take(6 * (CountLabelEffect.Ring + 1)).Average(v => v.position.y), Is.LessThan(0), "the drop lies lower");
            UIVertex top = verts.Skip(copies * 6).OrderByDescending(v => v.position.y).First();
            Assert.That(top.color.r, Is.EqualTo(255), "the face is white at the top");
        }

        [UnityTest]
        public IEnumerator TheDockIsSlateAndItsBaysAreRecessedWithDashedOutlines()
        {
            yield return Compose();
            PlayAreaView area = scene.PlayArea;
            VerticalGradient dock = area.DockGradient.Gradient;
            Assert.That(dock.Evaluate(0), Is.EqualTo(Rgba.Of(PaletteColor.Parse("#666d7a"))));
            Assert.That(dock.Evaluate(1), Is.EqualTo(Rgba.Of(PaletteColor.Parse("#4a505b"))));
            int slots = scene.Session.Session.Game.State.SlotCount;
            for (int i = 0; i < slots; i++)
            {
                UiDashedOutline dashes = area.WellEdge(i);
                Assert.That(dashes.gameObject.activeSelf, Is.True, "bay " + i);
                Assert.That(dashes.Dash, Is.EqualTo(dashes.Gap), "4 on, 4 off");
                Assert.That(dashes.Dash, Is.GreaterThan(0));
                Assert.That(dashes.color.a, Is.EqualTo(0.16f).Within(1e-4f), "faint");
                Assert.That(dashes.raycastTarget, Is.False, "taps go to the tray");
                VerticalGradient shade = area.WellShade(i).GetComponent<UiGradient>().Gradient;
                Assert.That(shade.Evaluate(0).A, Is.EqualTo(0.35).Within(1e-9), "an inner shadow at the top");
                Assert.That(shade.Evaluate(0.5).A, Is.EqualTo(0).Within(1e-9), "gone below a third");
            }
            Assert.That(area.WellEdge(slots), Is.Not.Null);
            Assert.That(area.WellEdge(slots).gameObject.activeSelf, Is.False, "no bay past the slot count");
        }
    }
}
