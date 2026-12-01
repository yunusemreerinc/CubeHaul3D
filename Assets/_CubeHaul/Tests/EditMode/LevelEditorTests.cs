using System;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
using CubeHaul.Levels.Editing;
using CubeHaul.Levels.Generation;
using CubeHaul.Levels.Images;
using CubeHaul.Levels.Json;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 21 (docs/LEVEL_EDITOR.md): what the Unity level editor does, without Unity. The image quantizer gives what
    /// cube-hunt's gives (golden quantize.json); the scaler shrinks pictures in proportion; a picture becomes a playable
    /// level file through the game's own generator, solvers, writer and reader; edits drop a stale tray; the themes file
    /// is written back unchanged and takes a new level; new files are numbered after the last.
    /// </summary>
    public class LevelEditorTests
    {
        const string Golden = "Assets/_CubeHaul/Tests/Fixtures/Golden";

        // ---- Image import ----

        [Test]
        public void TheQuantizerGivesWhatCubeHuntsGives()
        {
            JsonValue fixture = JsonParser.Parse(File.ReadAllText(ProjectPaths.Of(Golden + "/quantize.json")));
            Assert.That(fixture.Get("format").String, Is.EqualTo("cubehaul.golden.quantize"));
            int cases = 0;
            foreach (JsonValue c in fixture.Get("cases").Items)
            {
                string name = c.Get("name").String;
                int w = (int)c.Get("width").Number, h = (int)c.Get("height").Number, k = (int)c.Get("k").Number;
                byte[] rgba = c.Get("rgba").Items.Select(v => (byte)v.Number).ToArray();
                PictureDefinition p = ImageQuantizer.Quantize(rgba, w, h, k);
                Assert.That(p.Palette, Is.EqualTo(c.Get("palette").Items.Select(v => v.String).ToArray()), name + ": palette");
                Assert.That(p.Cells, Is.EqualTo(c.Get("cells").Items.Select(v => (int)v.Number).ToArray()), name + ": cells");
                cases++;
            }
            Assert.That(cases, Is.EqualTo(25));
        }

        [Test]
        public void TheScalerKeepsTheProportionsAndTheColorsUnderSeeThroughPixels()
        {
            Assert.That(ImageScaler.GridSize(400, 300, 32), Is.EqualTo((32, 24)));
            Assert.That(ImageScaler.GridSize(300, 400, 32), Is.EqualTo((24, 32)));
            Assert.That(ImageScaler.GridSize(10, 500, 32), Is.EqualTo((4, 32)), "never below 4 cells");
            Assert.Throws<ArgumentOutOfRangeException>(() => ImageScaler.GridSize(10, 10, 3));

            // 2 x 2 to 1 x 1: the average, a see-through pixel adding no color, only its share of the alpha.
            byte[] four = { 255, 0, 0, 255, 255, 0, 0, 255, 0, 0, 255, 255, 0, 0, 0, 0 };
            byte[] one = ImageScaler.Resize(four, 2, 2, 1, 1);
            Assert.That(one, Is.EqualTo(new byte[] { 170, 0, 85, 191 }));
            // Bottom-up sources (Unity's Texture2D) come out top row first.
            byte[] column = { 1, 1, 1, 255, 2, 2, 2, 255 }; // row 0 = bottom
            Assert.That(ImageScaler.Resize(column, 1, 2, 1, 2, bottomUp: true), Is.EqualTo(new byte[] { 2, 2, 2, 255, 1, 1, 1, 255 }));
            Assert.That(ImageScaler.Resize(column, 1, 2, 1, 2), Is.EqualTo(column), "same size: unchanged");
        }

        /// <summary>A 60 x 40 picture: a red heart-ish blob with a dark outline and a yellow dot, on a sky, the corners see-through.</summary>
        static byte[] Picture(out int w, out int h)
        {
            w = 60;
            h = 40;
            var rgba = new byte[w * h * 4];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int i = (y * w + x) * 4;
                    double d = Math.Sqrt((x - 30) * (x - 30) + (y - 20) * (y - 20) * 1.6);
                    byte[] c = d < 11 ? (Math.Abs(x - 33) < 3 && Math.Abs(y - 17) < 3 ? new byte[] { 250, 210, 40 } : new byte[] { 230, 60, 70 })
                        : d < 14 ? new byte[] { 40, 30, 50 } : new byte[] { (byte)(120 + x), 190, (byte)(240 - y) };
                    bool corner = (x < 6 || x >= w - 6) && (y < 6 || y >= h - 6);
                    rgba[i] = c[0];
                    rgba[i + 1] = c[1];
                    rgba[i + 2] = c[2];
                    rgba[i + 3] = corner ? (byte)0 : (byte)255;
                }
            return rgba;
        }

        // ---- From a picture to a playable level ----

        [Test]
        public void APictureBecomesAPlayableLevelFileWithoutWritingCode()
        {
            byte[] rgba = Picture(out int w, out int h);
            LevelDraft draft = LevelDraft.FromImage(rgba, w, h, bottomUp: false, name: "Red Blob", maxSide: 24, maxColors: 4);
            Assert.That((draft.Width, draft.Height), Is.EqualTo((24, 16)));
            Assert.That(draft.Palette.Count, Is.InRange(3, 4));
            Assert.That(draft.CellAt(0, 0), Is.EqualTo(Cells.Empty), "a see-through corner is an empty cell");
            Assert.That(draft.LevelId, Is.EqualTo("red-blob"));
            Assert.That(draft.Problems(), Has.Some.Matches<string>(p => p.Contains("no tray yet")));
            Assert.That(draft.CheckGreedy(), Is.Null);
            Assert.That(draft.RandomWinRate(), Is.Null);

            draft.ThemeId = "animals";
            draft.Edges = OpenEdges.Bottom;
            draft.Seed = 7;
            BakeResult baked = draft.Generate();
            Assert.That(draft.IsGenerated, Is.True);
            Assert.That(baked.Verified, Is.True, "the generator found a tray it could verify");
            Assert.That(draft.Problems(), Is.Empty, string.Join("\n", draft.Problems()));
            Assert.That(draft.Difficulty, Is.Not.Null);
            Assert.That(draft.Tray.BlockCount, Is.GreaterThan(0));

            // solveGreedy and randomWinRate: the same functions the game's level checks use.
            SolveResult greedy = draft.CheckGreedy().Value;
            Assert.That(greedy.Solved, Is.True);
            Assert.That(greedy, Is.EqualTo(GreedySolver.Solve(draft.ToDefinition())));
            double rate = draft.RandomWinRate(games: 12).Value;
            Assert.That(rate, Is.InRange(0.0, 1.0));
            Assert.That(rate, Is.EqualTo(RandomPlayer.WinRate(draft.ToDefinition(), 12)));

            // The file: what the game reads and plays.
            string json = draft.ToJson();
            LevelRepository repo = LevelRepository.Load(new[] { new LevelSource("level-20-red-blob.level.json", json) });
            Assert.That(repo.HasErrors, Is.False, string.Join("\n", repo.Errors));
            LevelDefinition level = repo.Get("red-blob");
            Assert.That(level.HasStaticTray, Is.True);
            Assert.That(level.ThemeId, Is.EqualTo("animals"));
            GameEngine game = level.CreateGame();
            Assert.That(game.Board.Remaining, Is.EqualTo(draft.CubeCount));
            Assert.That(GreedySolver.Solve(game).Solved, Is.True, "and it can be won");
            // Read back, the same level (tray and difficulty kept while nothing changes).
            LevelDraft again = LevelDraft.FromJson(json, out var errors);
            Assert.That(errors, Is.Empty);
            Assert.That(again.IsGenerated, Is.True);
            Assert.That(again.ToDefinition().ContentEquals(draft.ToDefinition()), Is.True);
            Assert.That(again.ToJson(), Is.EqualTo(json));
            // The same settings generate the same tray: nothing random between runs.
            again.Seed = 8;
            again.Seed = 7;
            again.Generate();
            Assert.That(again.ToJson(), Is.EqualTo(json));
        }

        [Test]
        public void ADraftReadBackFromJsonCanTakeItsPictureAgain()
        {
            // What the editor window does through Play Mode's script reload: keep the draft as JSON, then attach the image.
            byte[] rgba = Picture(out int w, out int h);
            LevelDraft draft = LevelDraft.FromImage(rgba, w, h, false, "Blob", 20, 4);
            draft.SetCell(3, 3, Cells.Empty);
            LevelDraft kept = LevelDraft.FromJson(draft.ToJson(), out var errors);
            Assert.That(errors, Is.Empty);
            Assert.That(kept.HasSource, Is.False);
            Assert.That(kept.CellAt(3, 3), Is.EqualTo(Cells.Empty), "the edits are kept");

            kept.AttachSource(rgba, w, h, bottomUp: false);
            Assert.That(kept.HasSource, Is.True);
            Assert.That(kept.CellAt(3, 3), Is.EqualTo(Cells.Empty), "attaching does not read the image again");
            Assert.That(() => kept.AttachSource(new byte[4], w, h, false), Throws.ArgumentException);

            kept.Requantize(20, 4);
            LevelDraft fresh = LevelDraft.FromImage(rgba, w, h, false, "Blob", 20, 4);
            Assert.That(kept.Width, Is.EqualTo(fresh.Width));
            Assert.That(kept.Height, Is.EqualTo(fresh.Height));
            Assert.That(kept.Palette, Is.EqualTo(fresh.Palette));
            for (int y = 0; y < kept.Height; y++)
                for (int x = 0; x < kept.Width; x++)
                    Assert.That(kept.CellAt(x, y), Is.EqualTo(fresh.CellAt(x, y)), $"cell {x},{y}");
        }

        [Test]
        public void EditingDropsTheStaleTrayAndKeepsThePaletteConsistent()
        {
            byte[] rgba = Picture(out int w, out int h);
            LevelDraft draft = LevelDraft.FromImage(rgba, w, h, false, "Blob", 20, 4);
            draft.Generate();
            Assert.That(draft.IsGenerated, Is.True);
            int v = draft.Version;
            Assert.That(draft.SetCell(5, 5, draft.CellAt(5, 5)), Is.False, "the same color: no change");
            Assert.That(draft.IsGenerated, Is.True);
            Assert.That(draft.SetCell(5, 5, Cells.Empty), Is.True);
            Assert.That(draft.IsGenerated, Is.False, "a changed picture needs a new tray");
            Assert.That(draft.Version, Is.GreaterThan(v));
            Assert.That(draft.SetCell(99, 0, 0), Is.False, "outside");
            Assert.That(draft.SetCell(0, 0, 42), Is.False, "not a palette color");

            draft.Generate();
            draft.SlotCount = 4;
            Assert.That(draft.IsGenerated, Is.False, "a changed setting too");
            draft.SlotCount = 99;
            Assert.That(draft.SlotCount, Is.EqualTo(6), "kept within the format's limits");

            int colors = draft.Palette.Count;
            Assert.That(draft.SetPaletteColor(0, "red"), Is.False);
            Assert.That(draft.SetPaletteColor(0, "#ABCDEF"), Is.True);
            Assert.That(draft.Palette[0], Is.EqualTo("#abcdef"));
            int added = draft.AddColor("#123456");
            Assert.That(added, Is.EqualTo(colors));
            Assert.That(draft.RemoveUnusedColors(), Is.EqualTo(1), "the new color is not used yet");
            Assert.That(draft.MergeColor(1, 0), Is.True);
            Assert.That(draft.Palette.Count, Is.EqualTo(colors - 1));
            Assert.That(Enumerable.Range(0, draft.Width * draft.Height).All(i => draft.CellAt(i % draft.Width, i / draft.Width) < draft.Palette.Count), Is.True, "cells renumbered");
        }

        [Test]
        public void WhatKeepsALevelFromBeingPlayedIsSaid()
        {
            var clear = new byte[8 * 8 * 4];
            LevelDraft empty = LevelDraft.FromImage(clear, 8, 8, false, "Glass");
            Assert.That(empty.CubeCount, Is.Zero);
            Assert.That(empty.Problems(), Has.Some.Matches<string>(p => p.Contains("no cubes")));
            byte[] rgba = Picture(out int w, out int h);
            LevelDraft draft = LevelDraft.FromImage(rgba, w, h, false, "Ok", 16, 3);
            draft.LevelId = "Not An Id";
            Assert.That(draft.Problems(), Has.Some.Matches<string>(p => p.Contains("level id")));
            Assert.That(LevelDraft.IdFrom("My Cat!  2"), Is.EqualTo("my-cat-2"));
            Assert.That(LevelDraft.IdFrom("!!!"), Is.EqualTo("my-level"));
            Assert.That(LevelDraft.FromJson("{ not json", out var errors), Is.Null);
            Assert.That(errors, Is.Not.Empty);
            Assert.Throws<InvalidOperationException>(() => new LevelDraft().ToDefinition());
            Assert.That(new LevelDraft().Problems(), Has.Some.Matches<string>(p => p.Contains("no picture")));
        }

        // ---- Adding to the catalog ----

        [Test]
        public void TheThemesFileIsWrittenBackUnchangedAndTakesANewLevel()
        {
            string text = File.ReadAllText(ProjectPaths.Of("Assets/_CubeHaul/Levels/themes.json"));
            ThemeSet set = ThemeSet.Read(text);
            Assert.That(ThemeSet.Write(set), Is.EqualTo(text.Replace("\r\n", "\n")), "read then written: the same file");
            ThemeSet more = set.WithLevel("animals", "red-blob");
            Assert.That(more.Find("animals").LevelIds.Last(), Is.EqualTo("red-blob"));
            Assert.That(set.Find("animals").LevelIds, Does.Not.Contain("red-blob"), "the original is unchanged");
            ThemeSet moved = more.WithLevel("cars", "red-blob");
            Assert.That(moved.Find("animals").LevelIds, Does.Not.Contain("red-blob"), "a level is in one theme");
            Assert.That(moved.Find("cars").LevelIds.Last(), Is.EqualTo("red-blob"));
            Assert.That(set.WithLevel("space", "red-blob"), Is.SameAs(set), "no such theme: unchanged");
            Assert.That(ThemeSet.Read(ThemeSet.Write(more)).Find("animals").LevelIds.Count, Is.EqualTo(set.Find("animals").LevelIds.Count + 1));
        }

        [Test]
        public void ANewLevelFileIsNumberedAfterTheLast()
        {
            // The shipped files, in the game and on the shelf (docs/LEVEL_PACK.md §6), are numbered 01 to N without gaps.
            string[] files = Directory.GetFiles(ProjectPaths.Of("Assets/_CubeHaul/Levels/Content"), "*.level.json")
                .Concat(Directory.Exists(TestLevels.ShelfContentDir) ? Directory.GetFiles(TestLevels.ShelfContentDir, "*.level.json") : new string[0]).ToArray();
            Assert.That(LevelFiles.NextFileName(files, "red-blob"), Is.EqualTo($"level-{files.Length + 1:00}-red-blob.level.json"));
            Assert.That(LevelFiles.NextFileName(new string[0], "a"), Is.EqualTo("level-01-a.level.json"));
            Assert.That(LevelFiles.NextFileName(new[] { "level-99-x.level.json", "notes.txt" }, "b"), Is.EqualTo("level-100-b.level.json"));
            Assert.Throws<ArgumentException>(() => LevelFiles.NextFileName(files, "Bad Id"));
        }
    }
}
