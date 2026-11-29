using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Feedback;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Hud;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Session;
using CubeHaul.Gameplay.Settings;
using CubeHaul.Gameplay.Visual;
using CubeHaul.Levels;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 23 (docs/FEEDBACK.md): the settings are kept (versioned file, checksum, backup, defaults for older devices);
    /// sounds and vibrations follow the session without changing it, at most so often, and not at all when switched
    /// off; the sounds are made in code and never click; every palette color has its own symbol in ink that stands out;
    /// reduced motion takes the flourishes out of the tray and the slots and leaves the rules alone.
    /// </summary>
    public class FeedbackTests
    {
        const double Dt = 1.0 / 60;

        static LevelRepository Repo() => LevelRepository.LoadDirectory(ProjectPaths.Of("Assets/_CubeHaul/Levels/Content")).ThrowIfErrors();

        // ---- Settings ----

        static IEnumerable<PlayerSettings> SomeSettings()
        {
            yield return new PlayerSettings();
            yield return new PlayerSettings { Sound = false, Music = false, Vibration = false, ColorSymbols = true, ReducedMotion = true, Effects = EffectsLevel.Off };
            yield return new PlayerSettings { Music = false, Effects = EffectsLevel.Low };
            yield return new PlayerSettings { ColorSymbols = true };
        }

        [Test]
        public void TheSettingsAreWrittenAndReadBack()
        {
            var defaults = new PlayerSettings();
            Assert.That((defaults.Sound, defaults.Music, defaults.Vibration, defaults.ColorSymbols, defaults.ReducedMotion, defaults.Effects),
                Is.EqualTo((true, true, true, false, false, EffectsLevel.Full)), "the defaults");
            foreach (PlayerSettings s in SomeSettings())
            {
                string text = SettingsCodec.Write(s);
                SettingsReadResult r = SettingsCodec.Read(text);
                Assert.That(r.Ok, Is.True, r.Problem);
                Assert.That(r.Settings.ContentEquals(s), Is.True, s.ToString());
                Assert.That(SettingsCodec.Write(r.Settings), Is.EqualTo(text));
            }
            StringAssert.Contains("\"format\": \"cubehaul.settings\"", SettingsCodec.Write(defaults));
            StringAssert.Contains("\"effects\": \"full\"", SettingsCodec.Write(defaults));
        }

        [Test]
        public void ADamagedOrForeignSettingsFileIsNeverHalfUsed()
        {
            string good = SettingsCodec.Write(new PlayerSettings { Music = false });
            Assert.That(SettingsCodec.Read(good.Replace("\"music\": false", "\"music\": true")).Status, Is.EqualTo(ProgressReadStatus.Corrupt), "edited: the checksum no longer matches");
            Assert.That(SettingsCodec.Read(good.Substring(0, good.Length / 2)).Status, Is.EqualTo(ProgressReadStatus.Corrupt), "cut short");
            Assert.That(SettingsCodec.Read("").Status, Is.EqualTo(ProgressReadStatus.Corrupt));
            Assert.That(SettingsCodec.Read("{\"format\": \"cubehaul.progress\", \"schemaVersion\": 1}").Status, Is.EqualTo(ProgressReadStatus.Corrupt), "a progress save is not settings");
            Assert.That(SettingsCodec.Read(good.Replace("\"schemaVersion\": 1", "\"schemaVersion\": 9")).Status, Is.EqualTo(ProgressReadStatus.NewerVersion));
            Assert.That(SettingsCodec.Read(good.Replace("\"effects\": \"full\"", "\"effects\": \"max\"")).Status, Is.EqualTo(ProgressReadStatus.Corrupt));
            Assert.That(SettingsCodec.Read(good.Replace("\"sound\": true", "\"sound\": 1")).Status, Is.EqualTo(ProgressReadStatus.Corrupt));
        }

        [Test]
        public void TheSettingsSurviveARelaunchAndADamagedFileFallsBack()
        {
            string dir = Path.Combine(Path.GetTempPath(), "cubehaul-settings-" + Guid.NewGuid().ToString("N"));
            try
            {
                string path = Path.Combine(dir, "settings.json");
                var first = new SettingsStore(new FileProgressStorage(path));
                PlayerSettings s = first.Load();
                Assert.That(first.LastOutcome, Is.EqualTo(ProgressLoadOutcome.New));
                s.Sound = false;
                s.ColorSymbols = true;
                Assert.That(first.Save(s), Is.True);
                s.Effects = EffectsLevel.Low;
                Assert.That(first.Save(s), Is.True);

                // The game closed and opened again.
                var second = new SettingsStore(new FileProgressStorage(path));
                PlayerSettings back = second.Load();
                Assert.That(second.LastOutcome, Is.EqualTo(ProgressLoadOutcome.Loaded));
                Assert.That(back.ContentEquals(s), Is.True, "kept: " + back);

                // The file damaged: the backup (the save before) is used, the damaged text kept aside.
                File.WriteAllText(path, "{ \"format\": \"cubehaul.settings\", \"sch");
                var third = new SettingsStore(new FileProgressStorage(path));
                PlayerSettings fallback = third.Load();
                Assert.That(third.LastOutcome, Is.EqualTo(ProgressLoadOutcome.FromBackup));
                Assert.That((fallback.Sound, fallback.ColorSymbols, fallback.Effects), Is.EqualTo((false, true, EffectsLevel.Full)), "the save before the last");
                Assert.That(File.Exists(path + ".unreadable"), Is.True);

                // Both damaged: the defaults given (a weak device's).
                File.WriteAllText(path, "nope");
                File.WriteAllText(path + ".bak", "nope");
                var fourth = new SettingsStore(new FileProgressStorage(path));
                PlayerSettings reset = fourth.Load(PlayerSettings.SuggestedFor(1024, 2));
                Assert.That(fourth.LastOutcome, Is.EqualTo(ProgressLoadOutcome.Reset));
                Assert.That(reset.Effects, Is.EqualTo(EffectsLevel.Off));
            }
            finally
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
        }

        [Test]
        public void AnOlderDeviceStartsWithTheEffectsTurnedDown()
        {
            Assert.That(PlayerSettings.SuggestedFor(1024, 8).Effects, Is.EqualTo(EffectsLevel.Off), "little memory");
            Assert.That(PlayerSettings.SuggestedFor(8192, 2).Effects, Is.EqualTo(EffectsLevel.Off), "two cores");
            Assert.That(PlayerSettings.SuggestedFor(2560, 8).Effects, Is.EqualTo(EffectsLevel.Low));
            Assert.That(PlayerSettings.SuggestedFor(6144, 4).Effects, Is.EqualTo(EffectsLevel.Low));
            Assert.That(PlayerSettings.SuggestedFor(6144, 8).Effects, Is.EqualTo(EffectsLevel.Full));
            Assert.That(PlayerSettings.SuggestedFor(0, 0).Effects, Is.EqualTo(EffectsLevel.Full), "unknown: as the quality level gives it");
            PlayerSettings old = PlayerSettings.SuggestedFor(1024, 2);
            Assert.That((old.Sound, old.Music, old.Vibration), Is.EqualTo((true, true, true)), "only the effects change");
            Assert.That(PlayerSettings.Next(EffectsLevel.Full), Is.EqualTo(EffectsLevel.Low));
            Assert.That(PlayerSettings.Next(EffectsLevel.Low), Is.EqualTo(EffectsLevel.Off));
            Assert.That(PlayerSettings.Next(EffectsLevel.Off), Is.EqualTo(EffectsLevel.Full));
        }

        // ---- Sounds and vibrations from the session ----

        sealed class Heard
        {
            public readonly List<(SoundCue cue, double at, float pitch)> Sounds = new List<(SoundCue, double, float)>();
            public readonly List<HapticCue> Haptics = new List<HapticCue>();
        }

        /// <summary>Plays the level to the end with the careful player; the router listening when given.</summary>
        static (GameSession session, string end) Play(string levelId, FeedbackRouter router, Heard heard, int speed = 3)
        {
            var s = GameSession.For(Repo().Get(levelId));
            s.SetSpeed(speed);
            if (router != null)
            {
                router.Attach(s);
                router.Sound += (cue, pitch, volume) => heard.Sounds.Add((cue, s.RealTime, pitch));
                router.Haptic += cue => heard.Haptics.Add(cue);
            }
            for (int f = 0; f < 400_000 && !(s.Game.Status == GameStatus.Won && s.TrucksOut == 0) && s.Game.Status != GameStatus.Stuck; f++)
            {
                CarefulPlayer.Act(s);
                s.Advance(Dt);
            }
            if (router != null && s.Game.Status == GameStatus.Won) router.LevelWon(s.RealTime);
            return (s, $"{s.Game.Status} {s.Frames} {s.Game.Board.Remaining} {s.SimTime:0.000}");
        }

        [Test]
        public void EveryEventMakesItsSoundAtMostSoOften()
        {
            var router = new FeedbackRouter();
            var heard = new Heard();
            (GameSession s, _) = Play("watermelon", router, heard);
            Assert.That(s.Game.Status, Is.EqualTo(GameStatus.Won));
            foreach (SoundCue cue in new[] { SoundCue.Tap, SoundCue.SlotLand, SoundCue.TruckOut, SoundCue.CubePickup, SoundCue.Win })
                Assert.That(router.Played(cue), Is.GreaterThan(0), cue + " was heard");
            // 1610 cubes at speed 3: far more trucks than sounds; none of a cue closer than its interval.
            Assert.That(router.Skipped(SoundCue.CubePickup) + router.Skipped(SoundCue.TruckOut), Is.GreaterThan(0), "a stream is thinned");
            foreach (IGrouping<SoundCue, (SoundCue cue, double at, float pitch)> g in heard.Sounds.GroupBy(x => x.cue))
            {
                double[] at = g.Select(x => x.at).ToArray();
                for (int i = 1; i < at.Length; i++)
                    Assert.That(at[i] - at[i - 1], Is.GreaterThanOrEqualTo(FeedbackRouter.MinInterval[(int)g.Key] - 1e-9), g.Key + " too soon");
            }
            Assert.That(heard.Sounds.Where(x => x.cue == SoundCue.CubePickup).Select(x => x.pitch).Distinct().Count(), Is.GreaterThan(3), "the pickups step round a scale");
            Assert.That(heard.Haptics, Does.Contain(HapticCue.Light));
            Assert.That(heard.Haptics.Last(), Is.EqualTo(HapticCue.Success));
            Assert.That(router.Played(SoundCue.Win), Is.EqualTo(1));
        }

        [Test]
        public void SoundAndVibrationOffMeanNoneAtAll()
        {
            var router = new FeedbackRouter(new PlayerSettings { Sound = false, Vibration = false });
            var heard = new Heard();
            Play("strawberry", router, heard);
            Assert.That(heard.Sounds, Is.Empty);
            Assert.That(heard.Haptics, Is.Empty);
            Assert.That(router.Muted(SoundCue.TruckOut), Is.GreaterThan(0), "the events came, nothing was played");
            Assert.That(router.Muted(SoundCue.Win), Is.EqualTo(1));

            // Switched on mid-game: from then on.
            var later = new FeedbackRouter(new PlayerSettings { Sound = false });
            var s = GameSession.For(Repo().Get("strawberry"));
            later.Attach(s);
            int sounds = 0;
            later.Sound += (c, p, v) => sounds++;
            for (int f = 0; f < 120; f++)
            {
                CarefulPlayer.Act(s);
                s.Advance(Dt);
            }
            Assert.That(sounds, Is.Zero);
            later.Settings = new PlayerSettings();
            for (int f = 0; f < 240; f++)
            {
                CarefulPlayer.Act(s);
                s.Advance(Dt);
            }
            Assert.That(sounds, Is.GreaterThan(0));
        }

        [Test]
        public void ListeningChangesNothingInTheGame()
        {
            // The same level with and without sound, vibration and all: the very same game, frame for frame.
            (_, string quiet) = Play("rocket", null, null);
            (_, string loud) = Play("rocket", new FeedbackRouter(), new Heard());
            Assert.That(loud, Is.EqualTo(quiet));
            var router = new FeedbackRouter();
            var s = GameSession.For(Repo().Get("strawberry"));
            router.Attach(s);
            router.Attach(GameSession.For(Repo().Get("mushroom")));
            int heard = 0;
            router.Sound += (c, p, v) => heard++;
            s.Tap(0);
            Assert.That(heard, Is.Zero, "a session no longer listened to is not heard");
            router.Detach();
            Assert.That(router.Session, Is.Null);
        }

        // ---- Sounds ----

        [Test]
        public void EverySoundIsMadeInCodeAndStartsAndEndsInSilence()
        {
            foreach (SoundCue cue in Enum.GetValues(typeof(SoundCue)))
            {
                float[] a = SoundSynth.Cue(cue), b = SoundSynth.Cue(cue);
                Assert.That(a, Is.EqualTo(b), cue + ": the same every time");
                double seconds = a.Length / (double)SoundSynth.SampleRate;
                Assert.That(seconds, Is.InRange(0.02, 1.5), cue + " is short");
                Assert.That(a.All(x => !float.IsNaN(x) && !float.IsInfinity(x)), Is.True);
                double peak = a.Max(x => Math.Abs(x));
                Assert.That(peak, Is.InRange(0.2, 0.95), cue + ": loud enough, never clipping");
                Assert.That(Math.Abs(a[0]), Is.LessThan(0.01), cue + " starts silent");
                Assert.That(Math.Abs(a[a.Length - 1]), Is.LessThan(0.01), cue + " ends silent");
            }
            float[] music = SoundSynth.Music();
            Assert.That(music.Length, Is.EqualTo((int)Math.Round(SoundSynth.MusicSeconds * SoundSynth.SampleRate)));
            Assert.That(SoundSynth.MusicSeconds, Is.EqualTo(20).Within(1e-9));
            Assert.That(music.Max(x => Math.Abs(x)), Is.LessThanOrEqualTo(0.51));
            double rms = Math.Sqrt(music.Average(x => (double)x * x));
            Assert.That(rms, Is.GreaterThan(0.02), "there is music");
            Assert.That(Math.Abs(music[0]) + Math.Abs(music[music.Length - 1]), Is.LessThan(0.01), "the loop's end runs into its start");
            Assert.That(SoundSynth.Music(), Is.EqualTo(music));
        }

        // ---- Color symbols ----

        static bool[] Raster(float[] t, int n)
        {
            var mask = new bool[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    double px = (x + 0.5) / n - 0.5, py = (y + 0.5) / n - 0.5;
                    for (int i = 0; i + 5 < t.Length && !mask[y * n + x]; i += 6)
                        mask[y * n + x] = Inside(px, py, t[i], t[i + 1], t[i + 2], t[i + 3], t[i + 4], t[i + 5]);
                }
            return mask;
        }

        static bool Inside(double px, double py, double ax, double ay, double bx, double by, double cx, double cy)
        {
            double d1 = (px - bx) * (ay - by) - (ax - bx) * (py - by);
            double d2 = (px - cx) * (by - cy) - (bx - cx) * (py - cy);
            double d3 = (px - ax) * (cy - ay) - (cx - ax) * (py - ay);
            bool neg = d1 < 0 || d2 < 0 || d3 < 0, pos = d1 > 0 || d2 > 0 || d3 > 0;
            return !(neg && pos);
        }

        [Test]
        public void EveryColorHasItsOwnShape()
        {
            const int n = 24;
            var masks = new List<bool[]>();
            for (int k = 0; k < ColorSymbols.ShapeCount; k++)
            {
                float[] t = ColorSymbols.Triangles(k);
                Assert.That(t.Length % 6, Is.Zero);
                Assert.That(t.All(v => v >= -0.5f && v <= 0.5f), Is.True, ColorSymbols.ShapeOf(k) + " stays in its square");
                for (int i = 0; i + 5 < t.Length; i += 6)
                    Assert.That((t[i + 2] - t[i]) * (t[i + 5] - t[i + 1]) - (t[i + 3] - t[i + 1]) * (t[i + 4] - t[i]), Is.GreaterThanOrEqualTo(0), "counter-clockwise");
                bool[] mask = Raster(t, n);
                double cover = mask.Count(b => b) / (double)(n * n);
                Assert.That(cover, Is.InRange(0.12, 0.8), ColorSymbols.ShapeOf(k) + " is a clear mark");
                masks.Add(mask);
            }
            Assert.That(Enumerable.Range(0, ColorSymbols.ShapeCount).Select(k => ColorSymbols.ShapeOf(k)).Distinct().Count(), Is.EqualTo(ColorSymbols.ShapeCount));
            for (int a = 0; a < masks.Count; a++)
                for (int b = a + 1; b < masks.Count; b++)
                    Assert.That(Enumerable.Range(0, n * n).Count(i => masks[a][i] != masks[b][i]), Is.GreaterThan(30),
                        $"{ColorSymbols.ShapeOf(a)} and {ColorSymbols.ShapeOf(b)} look different");
            // Past twelve colors: the shape again, with dots.
            Assert.That((ColorSymbols.ShapeOf(12), ColorSymbols.DotsOf(12), ColorSymbols.DotsOf(25)), Is.EqualTo((SymbolShape.Circle, 1, 2)));
            Assert.That(Raster(ColorSymbols.Triangles(12), n), Is.Not.EqualTo(masks[0]));
        }

        [Test]
        public void TheInkStandsOutOnEveryShippedColor()
        {
            foreach (string id in Repo().LevelIds)
                foreach (string hex in Repo().Get(id).Picture.Palette)
                {
                    PaletteColor color = PaletteColor.Parse(hex);
                    PaletteColor ink = ColorSymbols.InkFor(color);
                    Assert.That(Math.Abs(ink.Luminance - color.Luminance), Is.GreaterThan(0.35), $"{id} {hex}");
                }
        }

        // ---- Reduced motion ----

        [Test]
        public void ReducedMotionTakesTheFlourishesOutButNotTheRules()
        {
            var s = GameSession.For(Repo().Get("strawberry"));
            var hud = new HudModel(s) { ReducedMotion = true };
            Assert.That(s.Tap(2), Is.EqualTo(0));
            var path = new List<(double x, double y)>();
            while (s.Scheduler.IsFlying(0))
            {
                Assert.That(hud.Flyer(0, out FlyerLook f), Is.True);
                path.Add((f.CenterX, f.CenterY));
                Assert.That(f.LabelSize, Is.EqualTo(25).Within(1e-9), "no swelling");
                s.Advance(Dt);
                hud.Advance(Dt);
            }
            // Every point on the line from the first to the last: the crate goes straight to its slot, without the arc.
            (double x0, double y0) = path[0];
            (double x1, double y1) = path[path.Count - 1];
            double len = Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0));
            Assert.That(len, Is.GreaterThan(10));
            foreach ((double x, double y) in path)
                Assert.That(Math.Abs((x - x0) * (y1 - y0) - (y - y0) * (x1 - x0)) / len, Is.LessThan(1e-6), "off the straight line");
            var arc = new HudModel(GameSession.For(Repo().Get("strawberry")));
            arc.Session.Tap(2);
            arc.Session.Advance(0.1);
            Assert.That(arc.Flyer(0, out FlyerLook lifted), Is.True);
            Assert.That(lifted.LabelSize, Is.GreaterThan(25), "with motion it swells on the way");
            Assert.That(hud.LandWobble(0.7), Is.Zero);
            Assert.That(hud.CountPop(1), Is.EqualTo(1));
            Assert.That(hud.LandRing, Is.False);
            (double scale, double alpha, double turn, double ring) = hud.LeavingLook(0.5);
            Assert.That((scale, turn, ring), Is.EqualTo((1.0, 0.0, 0.0)));
            Assert.That(alpha, Is.EqualTo(0.5).Within(1e-9), "it still fades away");
            // A refused tap: no shaking (the dock's rim still flashes: Shake runs).
            while (s.Game.State.HasFreeSlot()) s.Tap(Enumerable.Range(0, s.Game.State.ColumnCount).First(c => s.Game.State.Front(c) != null));
            s.Tap(0);
            Assert.That(hud.Shake, Is.GreaterThan(0));
            Assert.That(hud.ShakeOffset, Is.Zero);
            for (int c = 0; c < s.Game.State.ColumnCount; c++) Assert.That(hud.TrayCrate(c, 0).Dip, Is.Zero);
            hud.ReducedMotion = false;
            Assert.That(hud.LandWobble(0.7), Is.Not.Zero, "the same model with motion");
            Assert.That(hud.CountPop(1), Is.GreaterThan(1));
        }
    }
}
