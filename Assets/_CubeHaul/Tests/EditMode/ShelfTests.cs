using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// The shelf (docs/LEVEL_PACK.md §6): themes kept out of the game while it is being developed, in LevelShelf/,
    /// outside Assets (Unity neither imports nor tests them), whole and ready to come back with the pack tool's
    /// unshelve: every shelved level's file, its five difficulties, its entries in the shelf's publish locks and its
    /// pictures; nothing in both the game and the shelf. Their content is checked when they are back in the game.
    /// </summary>
    public class ShelfTests
    {
        static string Shelf(string path) => Path.Combine(TestLevels.ShelfDir, path);

        [Test]
        public void TheGameAndTheShelfShareNothing()
        {
            ThemeSet game = TestLevels.Themes, shelf = TestLevels.ShelfThemes;
            Assert.That(shelf.Problems, Is.Empty, string.Join("\n", shelf.Problems));
            Assert.That(game.Themes.Select(t => t.ThemeId).Intersect(shelf.Themes.Select(t => t.ThemeId)), Is.Empty, "a theme is in one or the other");
            Assert.That(TestLevels.Content.LevelIds.Intersect(TestLevels.Shelf.LevelIds), Is.Empty, "a level is in one or the other");
            Assert.That(shelf.Themes.SelectMany(t => t.LevelIds), Is.EquivalentTo(TestLevels.Shelf.LevelIds), "the shelf holds its themes' levels, and only those");
            var names = new HashSet<string>(Directory.GetFiles(TestLevels.ContentDir, "*.level.json").Select(Path.GetFileName));
            if (Directory.Exists(TestLevels.ShelfContentDir))
                foreach (string f in Directory.GetFiles(TestLevels.ShelfContentDir, "*.level.json").Select(Path.GetFileName))
                    Assert.That(names.Add(f), Is.True, f + ": a file name in one place only (a level brought back keeps its name)");
        }

        [Test]
        public void EveryShelvedLevelIs48x48WithEveryCellFilled()
        {
            string[] other = TestLevels.Shelf.LevelIds
                .Where(id => { var p = TestLevels.Shelf.Get(id).Picture; return p.Width != 48 || p.Height != 48 || p.CubeCount != 48 * 48; })
                .ToArray();
            Assert.That(other, Is.Empty, "grow its picture with Tools/level-art/grow_shelf_to_48x48.py (docs/LEVEL_PACK.md §1.2)");
        }

        [Test]
        public void EveryShelvedLevelHasItsDifficultiesItsLocksAndItsPictures()
        {
            if (TestLevels.ShelfThemes.Themes.Count == 0) Assert.Pass("nothing on the shelf");
            DifficultyTiers tiers = DifficultyTiers.Read(File.ReadAllText(Shelf("difficulties.json")));
            Assert.That(tiers.Problems, Is.Empty, string.Join("\n", tiers.Problems));
            Assert.That(tiers.Levels, Is.EquivalentTo(TestLevels.Shelf.LevelIds));
            var tierFiles = new HashSet<string>(Directory.GetFiles(Path.Combine(TestLevels.ShelfContentDir, "Tiers"), "*.level.json")
                .Select(f => Path.GetFileName(f).Replace(".level.json", "")));
            var tierIds = tiers.Levels.SelectMany(tiers.TiersOf).ToList();
            Assert.That(tierIds, Is.EquivalentTo(tierFiles), "the five difficulties of every shelved level, and nothing else");

            // The locks: the levels' in file order, as the game's (compared place by place); the difficulties' by id.
            List<PublishedLevel> levels = PublishedLevels.Read(File.ReadAllText(Shelf("published-levels.json")));
            List<string> problems = PublishedLevels.Compare(levels, PublishedLevels.Of(TestLevels.Shelf), out List<PublishedLevel> added);
            Assert.That(problems, Is.Empty, string.Join("\n", problems));
            Assert.That(added, Is.Empty, "every shelved level is in the shelf's lock");
            List<PublishedLevel> tierLock = PublishedLevels.Read(File.ReadAllText(Shelf("published-tiers.json")));
            Assert.That(tierLock.Select(p => p.LevelId), Is.EquivalentTo(tierFiles), "every shelved difficulty is in the shelf's lock");

            foreach (string id in TestLevels.Shelf.LevelIds)
                Assert.That(File.Exists(Shelf("docs/levels/" + id + ".png")), Is.True, id + ": its picture of the five difficulties");
        }
    }
}
