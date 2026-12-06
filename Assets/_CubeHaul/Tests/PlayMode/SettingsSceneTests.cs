using System;
using System.Collections;
using System.IO;
using System.Linq;
using CubeHaul.Gameplay.Feedback;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Settings;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
using CubeHaul.Presentation.Feedback;
using CubeHaul.Presentation.Session;
using CubeHaul.UI;
using CubeHaul.UI.Hud;
using CubeHaul.UI.Menu;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 23 acceptance (docs/FEEDBACK.md), in the game scene: the settings panel changes every setting and the
    /// settings are kept when the game is closed and opened again; the sounds follow the game and stop when switched
    /// off, the music too; vibration follows taps and wins and stops when switched off; color symbols show on the cubes
    /// and the crates; reduced motion and the effects levels turn the flourishes and the particles off (for older
    /// devices), and the quality level comes back afterwards.
    /// </summary>
    public class SettingsSceneTests
    {
        const float Dt = 1 / 60f;
        GameSceneComposer.Composition scene;
        string dir;
        int qualityBefore;

        [SetUp]
        public void SetUp()
        {
            dir = Path.Combine(Path.GetTempPath(), "cubehaul-settings-" + Guid.NewGuid().ToString("N"));
            qualityBefore = QualitySettings.GetQualityLevel();
        }

        [TearDown]
        public void TearDown()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
            if (QualitySettings.GetQualityLevel() != qualityBefore) QualitySettings.SetQualityLevel(qualityBefore, true);
        }

        string SettingsPath => Path.Combine(dir, "settings.json");

        static LevelRepository Levels() => LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").ThrowIfErrors();
        static ThemeSet Themes() => ThemeSet.Read(File.ReadAllText("Assets/_CubeHaul/Levels/themes.json"));

        GameSessionDriver Launch(RecordingHaptics haptics = null)
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            Directory.CreateDirectory(dir);
            scene = GameSceneComposer.Compose();
            scene.Settings.UseFile(SettingsPath);
            // The settings as the file has them, put to work again (as when the game opens).
            scene.Feedback.Configure(scene.Session, scene.Settings);
            scene.SettingsApplier.Configure(scene.Settings, scene.Grid, scene.PlayArea, scene.Trucks, scene.Quality);
            scene.Feedback.Haptics = haptics ?? new RecordingHaptics();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            driver.UseLevels(Levels());
            driver.UseThemes(Themes());
            driver.UnlockAllLevels = true;
            return driver;
        }

        IEnumerator PlayFrames(GameSessionDriver driver, int frames)
        {
            for (int f = 1; f <= frames && driver.Screen == FlowScreen.Playing; f++)
            {
                CarefulPlayer.Act(driver.Session, driver.Tap);
                driver.Frame(Dt);
                if (f % 30 == 0) yield return null;
            }
            yield return null;
        }

        [UnityTest]
        public IEnumerator ThePanelChangesEverySettingAndTheyAreKept()
        {
            GameSessionDriver driver = Launch();
            Assert.That(driver.OpenLevel("fruit-strawberry", showStart: false), Is.True);
            yield return null;
            SettingsView panel = scene.SettingsPanel;
            Assert.That(panel.IsOpen, Is.False);
            // The bottom bar's Settings button opens it over the game, which waits.
            scene.Footer.Find("Settings").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            Assert.That(panel.IsOpen, Is.True);
            Assert.That(driver.Paused, Is.True);
            Assert.That(panel.Rows.Select(r => r.Name.text), Is.EqualTo(new[] { "Sound effects", "Music", "Vibration", "Color symbols", "Reduce motion", "Effects" }));
            Assert.That(panel.Rows.Select(r => r.State.text), Is.EqualTo(new[] { "On", "On", "On", "Off", "Off", "Full" }));

            foreach (string key in new[] { SettingsView.SoundKey, SettingsView.MusicKey, SettingsView.VibrationKey, SettingsView.SymbolsKey, SettingsView.MotionKey })
                panel.RowOf(key).Button.onClick.Invoke();
            panel.RowOf(SettingsView.EffectsKey).Button.onClick.Invoke();
            panel.RowOf(SettingsView.EffectsKey).Button.onClick.Invoke();
            Assert.That(panel.Rows.Select(r => r.State.text), Is.EqualTo(new[] { "Off", "Off", "Off", "On", "On", "Off" }));
            PlayerSettings s = scene.Settings.Current;
            Assert.That((s.Sound, s.Music, s.Vibration, s.ColorSymbols, s.ReducedMotion, s.Effects), Is.EqualTo((false, false, false, true, true, EffectsLevel.Off)));
            Assert.That(File.Exists(SettingsPath), Is.True, "saved at once");
            Assert.That(SettingsCodec.Read(File.ReadAllText(SettingsPath)).Settings.ContentEquals(s), Is.True);
            panel.CloseButton.onClick.Invoke();
            Assert.That(panel.IsOpen, Is.False);
            Assert.That(driver.Paused, Is.False, "the game goes on");

            // Closed and opened again: the same settings, at work at once.
            driver = Launch();
            yield return null;
            Assert.That(scene.Settings.Store.LastOutcome, Is.EqualTo(ProgressLoadOutcome.Loaded));
            Assert.That(scene.Settings.Current.ContentEquals(s), Is.True);
            Assert.That(scene.SettingsApplier.Applied.ContentEquals(s), Is.True);
            Assert.That(scene.Grid.ShowSymbols && scene.PlayArea.ShowSymbols && scene.PlayArea.ReducedMotion && scene.Trucks.ReducedMotion, Is.True);
            Assert.That(scene.Feedback.MusicPlaying, Is.False, "music stays off");

            // The theme menu has the settings too; the panel opens over it.
            Assert.That(scene.Menu.ShowThemes(), Is.True);
            yield return null;
            Assert.That(scene.Menu.SettingsButton.gameObject.activeInHierarchy, Is.True);
            scene.Menu.SettingsButton.onClick.Invoke();
            Assert.That(panel = scene.SettingsPanel, Is.Not.Null);
            Assert.That(panel.IsOpen, Is.True);
            Assert.That(panel.transform.GetSiblingIndex(), Is.GreaterThan(scene.Menu.transform.GetSiblingIndex()), "over the menu");
            panel.Close();
            Assert.That(driver.Paused, Is.True, "back to the menu, which keeps the game waiting");
        }

        [UnityTest]
        public IEnumerator SoundsMusicAndVibrationFollowTheGameAndStopWhenSwitchedOff()
        {
            var haptics = new RecordingHaptics();
            GameSessionDriver driver = Launch(haptics);
            Assert.That(driver.OpenLevel("fruit-strawberry", showStart: false), Is.True);
            yield return null;
            GameFeedback feedback = scene.Feedback;
            Assert.That(feedback.MusicPlaying, Is.True, "music on by default");
            Assert.That(feedback.MusicSource.loop, Is.True);
            Assert.That(feedback.MusicSource.clip.length, Is.EqualTo((float)SoundSynth.MusicSeconds).Within(0.01f));
            driver.SetSpeed(3);
            yield return PlayFrames(driver, 240);
            Assert.That(feedback.SoundsStarted, Is.GreaterThan(0), "the game is heard");
            Assert.That(feedback.Router.Played(SoundCue.Tap) + feedback.Router.Played(SoundCue.TruckOut) + feedback.Router.Played(SoundCue.CubePickup), Is.GreaterThan(2));
            Assert.That(haptics.Played, Does.Contain(HapticCue.Light), "a tick on taps");

            // Everything off: not a sound, not a vibration, no music.
            scene.Settings.Change(s =>
            {
                s.Sound = false;
                s.Music = false;
                s.Vibration = false;
            });
            Assert.That(feedback.MusicPlaying, Is.False);
            int sounds = feedback.SoundsStarted, ticks = haptics.Played.Count;
            yield return PlayFrames(driver, 20_000);
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won));
            yield return null;
            Assert.That(feedback.SoundsStarted, Is.EqualTo(sounds), "silent");
            Assert.That(haptics.Played.Count, Is.EqualTo(ticks), "still");
            Assert.That(feedback.Router.Muted(SoundCue.Win), Is.EqualTo(1), "the win came and was not played");

            // On again: the next level is heard, and its win felt.
            scene.Settings.Change(s =>
            {
                s.Sound = true;
                s.Music = true;
                s.Vibration = true;
            });
            Assert.That(feedback.MusicPlaying, Is.True);
            Assert.That(driver.OpenLevel("leaf", showStart: false), Is.True);
            yield return null;
            yield return PlayFrames(driver, 20_000);
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won));
            yield return null;
            Assert.That(feedback.SoundsStarted, Is.GreaterThan(sounds));
            Assert.That(feedback.Router.Played(SoundCue.Win), Is.EqualTo(1));
            Assert.That(haptics.Played.Last(), Is.EqualTo(HapticCue.Success));
        }

        [UnityTest]
        public IEnumerator ColorSymbolsShowOnTheCubesAndTheCrates()
        {
            GameSessionDriver driver = Launch();
            Assert.That(driver.OpenLevel("fish", showStart: false), Is.True);
            yield return null;
            yield return null;
            Assert.That(scene.Grid.SymbolCount, Is.Zero, "off by default");
            Assert.That(scene.PlayArea.TrayWidget(0, 0).SymbolShown, Is.False);

            scene.Settings.Change(s => s.ColorSymbols = true);
            yield return null;
            yield return null;
            LevelDefinition level = driver.Level;
            Assert.That(scene.Grid.SymbolCount, Is.EqualTo(level.Picture.CubeCount), "one on every cube");
            Assert.That(scene.Grid.SymbolDraws, Is.GreaterThanOrEqualTo(level.Picture.Palette.Length), "drawn instanced, per color");
            for (int c = 0; c < level.Picture.Palette.Length; c++)
                Assert.That(scene.Grid.SymbolMeshOf(c).vertexCount, Is.GreaterThan(0));
            var state = driver.Session.Game.State;
            for (int col = 0; col < state.ColumnCount; col++)
            {
                CrateWidget w = scene.PlayArea.TrayWidget(col, 0);
                if (!w.Visible) continue;
                Assert.That(w.SymbolShown, Is.True, "the tray's crates carry their color's symbol");
                Assert.That(w.Symbol.ColorIndex, Is.EqualTo(state.Front(col).Color));
                Assert.That(w.Symbol.TriangleCount, Is.GreaterThan(0));
                // In the face's top left corner, clear of its rounded edge, and the count moved right of it.
                RectTransform sym = w.SymbolRect;
                Vector2 box = w.Root.sizeDelta;
                float size = sym.sizeDelta.x;
                Assert.That(size, Is.GreaterThanOrEqualTo(box.y * 0.3f), "big enough to read");
                Assert.That(sym.anchoredPosition.x, Is.GreaterThanOrEqualTo(size * 0.3f), "in from the left edge");
                Assert.That(box.y - (sym.anchoredPosition.y + size), Is.GreaterThanOrEqualTo(size * 0.3f), "in from the top edge");
                Assert.That(w.LabelShift, Is.GreaterThan(0));
                float labelLeft = box.x / 2 + w.LabelShift - w.Label.preferredWidth / 2;
                Assert.That(sym.anchoredPosition.x + size, Is.LessThanOrEqualTo(labelLeft + 1), $"column {col}: the symbol clear of the count");
            }
            // A crate in a slot too.
            driver.Tap(0);
            for (int k = 0; k < 30; k++)
            {
                driver.Frame(Dt);
                yield return null;
            }
            Assert.That(scene.PlayArea.SlotCrate(0).GetComponentsInChildren<UiSymbol>(true).Any(x => x.isActiveAndEnabled), Is.True, "the slot's crate");

            scene.Settings.Change(s => s.ColorSymbols = false);
            yield return null;
            yield return null;
            Assert.That(scene.Grid.SymbolCount, Is.Zero);
            Assert.That(scene.Grid.SymbolDraws, Is.Zero);
            Assert.That(scene.PlayArea.TrayWidget(1, 0).SymbolShown, Is.False);
            Assert.That(scene.PlayArea.TrayWidget(1, 0).LabelShift, Is.Zero, "the count back in the middle");
        }

        [UnityTest]
        public IEnumerator ReducedMotionAndEffectsOffCalmTheSceneForOlderDevices()
        {
            GameSessionDriver driver = Launch();
            int start = QualitySettings.GetQualityLevel();
            int low = Array.FindIndex(QualitySettings.names, n => string.Equals(n, "Low", StringComparison.OrdinalIgnoreCase));
            Assert.That(driver.OpenLevel("fruit-strawberry", showStart: false), Is.True);
            yield return null;

            scene.Settings.Change(s =>
            {
                s.ReducedMotion = true;
                s.Effects = EffectsLevel.Off;
            });
            yield return null;
            Assert.That(scene.PlayArea.Model.ReducedMotion, Is.True);
            Assert.That(scene.Trucks.ReducedMotion, Is.True);
            if (low >= 0) Assert.That(QualitySettings.GetQualityLevel(), Is.EqualTo(low), "the Low quality level: no shadow maps");
            Assert.That(scene.Quality.Profile.HasParticles, Is.False);
            Assert.That(scene.Quality.Profile.RealtimeShadows, Is.False);
            Assert.That(scene.Sun.shadows, Is.EqualTo(LightShadows.None));
            int emitted = scene.Fx.Emitted, confetti = scene.Quality.ConfettiBursts;
            driver.SetSpeed(3);
            yield return PlayFrames(driver, 20_000);
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won));
            yield return null;
            Assert.That(scene.Fx.Emitted, Is.EqualTo(emitted), "not one particle");
            Assert.That(scene.Quality.ConfettiBursts, Is.EqualTo(confetti), "no confetti");

            // Low: particles again, still the Low level; Full: the level the game started with.
            scene.Settings.Change(s => s.Effects = EffectsLevel.Low);
            yield return null;
            Assert.That(scene.Quality.Profile.HasParticles, Is.True);
            if (low >= 0) Assert.That(QualitySettings.GetQualityLevel(), Is.EqualTo(low));
            scene.Settings.Change(s =>
            {
                s.Effects = EffectsLevel.Full;
                s.ReducedMotion = false;
            });
            yield return null;
            Assert.That(QualitySettings.GetQualityLevel(), Is.EqualTo(start), "back to the device's level");
            Assert.That(scene.PlayArea.Model.ReducedMotion, Is.False);
            Assert.That(scene.Quality.ConfettiOn, Is.True);

            // Left on Low, the scene gone: the level is the game's again.
            scene.Settings.Change(s => s.Effects = EffectsLevel.Low);
            UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
            Assert.That(QualitySettings.GetQualityLevel(), Is.EqualTo(start));
        }
    }
}
