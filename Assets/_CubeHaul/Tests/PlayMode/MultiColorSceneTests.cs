using System.Collections;
using System.IO;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Hud;
using CubeHaul.Gameplay.Session;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using CubeHaul.UI;
using CubeHaul.UI.Hud;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 45 in Play Mode (docs/MECHANICS.md): the multi-color sample in the game scene. A multi-color crate has a
    /// neutral gray body and one compartment per color, in its order, each in that color with the trucks it has left;
    /// the crate's own count is hidden. A classic crate shows no compartment. Docked, the numbers go down with the trucks
    /// sent, and a spent color fades in place. The view only shows the engine's quotas.
    /// </summary>
    public class MultiColorSceneTests
    {
        const string SamplePath = "LevelFormat/examples/mixed-cargo.level.json";
        const float Dt = 1 / 60f;

        GameSceneComposer.Composition scene;

        [TearDown]
        public void TearDown()
        {
            if (scene != null) Object.Destroy(scene.Root);
            scene = null;
        }

        static LevelDefinition Sample()
        {
            LevelReadResult r = LevelDefinitionReader.Read(File.ReadAllText(SamplePath));
            Assert.That(r.Ok, Is.True, string.Join("; ", r.Errors));
            return r.Level;
        }

        IEnumerator Launch()
        {
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.AutoPlay = false;
            driver.enabled = false;
            driver.Play(Sample());
            yield return null;
            yield return null;
        }

        static void AssertShows(CrateWidget w, Crate crate, PaletteColor[] palette, string where)
        {
            Assert.That((w.CompartmentsShown, w.Label.enabled), Is.EqualTo((crate.ColorCount, false)), where + ": a compartment a color, no crate count");
            for (int k = 0; k < crate.ColorCount; k++)
            {
                Color fill = w.CompartmentAt(k).color;
                PaletteColor c = palette[crate.ColorAt(k)];
                Assert.That((Mathf.RoundToInt(fill.r * 255), Mathf.RoundToInt(fill.g * 255), Mathf.RoundToInt(fill.b * 255)), Is.EqualTo(((int)c.R, (int)c.G, (int)c.B)), $"{where}: compartment {k} in its color");
                Assert.That(w.CompartmentLabel(k).text, Is.EqualTo(crate.CountAt(k).ToString()), $"{where}: compartment {k}'s trucks left");
                Assert.That(w.CompartmentAt(k).gameObject.activeSelf && w.CompartmentLabel(k).gameObject.activeSelf, Is.True);
            }
        }

        static PaletteColor[] Palette(LevelDefinition level)
        {
            var p = new PaletteColor[level.Picture.Palette.Length];
            for (int k = 0; k < p.Length; k++) p[k] = PaletteColor.Parse(level.Picture.Palette[k]);
            return p;
        }

        [UnityTest]
        public IEnumerator MultiColorCratesShowACompartmentPerColorAndClassicOnesNone()
        {
            yield return Launch();
            LevelDefinition level = Sample();
            PaletteColor[] palette = Palette(level);
            GameState state = scene.Session.Session.Game.State;

            CrateWidget multi = scene.PlayArea.TrayWidget(2, 0);
            Assert.That(multi.Visible, Is.True);
            AssertShows(multi, state.Front(2), palette, "tray 2,0");
            Assert.That(multi.FaceGradient.Evaluate(0.6), Is.EqualTo(Rgba.Of(MultiColorLook.Body)), "a gray body, no color of its own");

            CrateWidget classic = scene.PlayArea.TrayWidget(0, 0);
            Assert.That((classic.CompartmentsShown, classic.Label.enabled, classic.Label.text), Is.EqualTo((0, true, "4")), "a classic crate as before");
            Assert.That(classic.CompartmentAt(0) == null || !classic.CompartmentAt(0).gameObject.activeSelf, Is.True);
            CrateWidget behind = scene.PlayArea.TrayWidget(1, 2);
            if (behind.Visible) AssertShows(behind, state.CrateAt(1, 2), palette, "tray 1,2 (a row behind)");
        }

        [UnityTest]
        public IEnumerator DockedTheNumbersGoDownAndASpentColorFades()
        {
            yield return Launch();
            LevelDefinition level = Sample();
            PaletteColor[] palette = Palette(level);
            GameSession session = scene.Session.Session;
            GameState state = session.Game.State;
            // Played by the auto player, four game frames a rendered frame; the view follows each rendered frame.
            bool sawHalf = false;
            int checks = 0;
            for (int f = 0; f < 3000 && !session.IsOver; f++)
            {
                for (int step = 0; step < 4; step++)
                {
                    AutoPlayer.Act(session);
                    session.Advance(Dt);
                }
                yield return null;
                for (int k = 0; k < state.SlotCount; k++)
                {
                    Crate crate = state.SlotAt(k);
                    if (crate == null || !crate.IsMultiColor || session.Scheduler.IsFlying(k)) continue;
                    CrateWidget w = scene.PlayArea.SlotWidget(k);
                    AssertShows(w, crate, palette, $"slot {k} at frame {f}");
                    float blocked = state.SlotBlocked(k) ? 0.6f : 1f;
                    for (int j = 0; j < crate.ColorCount; j++)
                    {
                        float expected = (crate.CountAt(j) > 0 ? 1f : MultiColorLook.SpentAlpha) * blocked;
                        Assert.That(w.CompartmentAt(j).color.a, Is.EqualTo(expected).Within(1e-3), $"slot {k} compartment {j} at frame {f}");
                        if (crate.CountAt(j) == 0) sawHalf = true;
                    }
                    checks++;
                }
            }
            Assert.That(session.Game.Status, Is.EqualTo(GameStatus.Won));
            Assert.That(checks, Is.GreaterThan(0), "a multi-color crate was seen docked");
            Assert.That(sawHalf, Is.True, "one color spent while another still had trucks, faded in place");
            for (int k = 0; k < 60; k++) yield return null;
            for (int k = 0; k < state.SlotCount; k++)
            {
                CrateWidget w = scene.PlayArea.SlotWidget(k);
                Assert.That(!w.Visible || w.CompartmentsShown == 0, Is.True, $"slot {k}: no compartments once empty");
            }
        }
    }
}
