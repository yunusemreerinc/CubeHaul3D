using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Domain;
using CubeHaul.Levels;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 19 (docs/PROGRESS.md): the published levels are fixed. They ship baked (nothing is generated from a seed
    /// at run time), every launch reads the same levels, and <c>Levels/published-levels.json</c> pins each published
    /// level's place, theme and content. To publish new levels (added at the end), run
    /// <c>CUBEHAUL_UPDATE_LEVEL_LOCK=1 dotnet test --filter PublishedLevelsTests</c> in Tools/dotnet: it appends them and
    /// never rewrites a published entry.
    /// </summary>
    public class PublishedLevelsTests
    {
        static string LockPath => ProjectPaths.Of("Assets/_CubeHaul/Levels/published-levels.json");
        static LevelRepository Load() => LevelRepository.LoadDirectory(ProjectPaths.Of("Assets/_CubeHaul/Levels/Content")).ThrowIfErrors();

        [Test]
        public void EveryLevelShipsBakedSoNothingIsGeneratedAtRunTime()
        {
            LevelRepository first = Load(), second = Load();
            Assert.That(first.Count, Is.GreaterThanOrEqualTo(10));
            Assert.That(second.LevelIds, Is.EqualTo(first.LevelIds), "the same levels in the same order on every launch");
            for (int i = 0; i < first.Count; i++)
            {
                LevelDefinition a = first.GetAt(i), b = second.GetAt(i);
                Assert.That(a.HasStaticTray, Is.True, $"{a.LevelId}: the tray is baked into the file");
                Assert.That(a.ContentEquals(b), Is.True, $"{a.LevelId}: read twice, the same level");
                Assert.That(PublishedLevels.Fingerprint(a), Is.EqualTo(PublishedLevels.Fingerprint(b)));
                // Two games of it start from the very same tray: no seed, no randomness.
                GameEngine g1 = a.CreateGame(), g2 = b.CreateGame();
                for (int c = 0; c < g1.State.ColumnCount; c++)
                    for (int r = 0; r < g1.State.ColumnLength(c); r++)
                    {
                        Crate x = g1.State.CrateAt(c, r), y = g2.State.CrateAt(c, r);
                        Assert.That((x.Color, x.Count), Is.EqualTo((y.Color, y.Count)), $"{a.LevelId}: column {c} row {r}");
                    }
                // And a level without a baked tray cannot be played: the game never falls back to generating one.
                LevelDefinition unbaked = a.DeepCopy();
                unbaked.Tray = null;
                Assert.Throws<InvalidOperationException>(() => unbaked.CreateGame());
            }
        }

        [Test]
        public void ThePublishedLevelsKeepTheirPlaceThemeAndContent()
        {
            List<PublishedLevel> current = PublishedLevels.Of(Load());
            bool update = Environment.GetEnvironmentVariable("CUBEHAUL_UPDATE_LEVEL_LOCK") == "1";
            List<PublishedLevel> published = File.Exists(LockPath) ? PublishedLevels.Read(File.ReadAllText(LockPath)) : new List<PublishedLevel>();
            List<string> problems = PublishedLevels.Compare(published, current, out List<PublishedLevel> added);
            Assert.That(problems, Is.Empty, string.Join("\n", problems));
            if (update && added.Count > 0)
            {
                // Appends the new levels; the published entries are written back as they were.
                File.WriteAllText(LockPath, PublishedLevels.Write(published.Concat(added).ToList()));
                Assert.Pass($"published {added.Count} new level(s): {string.Join(", ", added.Select(a => a.LevelId))}");
            }
            Assert.That(added.Select(a => a.LevelId), Is.Empty,
                "new levels are not in published-levels.json yet; publish them with CUBEHAUL_UPDATE_LEVEL_LOCK=1 dotnet test --filter PublishedLevelsTests");
            Assert.That(published.Count, Is.EqualTo(current.Count));
        }

        [Test]
        public void TheLockCatchesAMovedAChangedAndAMissingLevel()
        {
            var published = new List<PublishedLevel> { new PublishedLevel("a", "default", "1"), new PublishedLevel("b", "default", "2"), new PublishedLevel("c", "default", "3") };
            List<PublishedLevel> added;
            Assert.That(PublishedLevels.Compare(published, published, out added), Is.Empty);
            Assert.That(added, Is.Empty);

            var appended = published.Concat(new[] { new PublishedLevel("d", "default", "4") }).ToList();
            Assert.That(PublishedLevels.Compare(published, appended, out added), Is.Empty, "a level added at the end is fine");
            Assert.That(added.Select(a => a.LevelId), Is.EqualTo(new[] { "d" }));

            var moved = new List<PublishedLevel> { published[1], published[0], published[2] };
            Assert.That(PublishedLevels.Compare(published, moved, out added), Has.Count.EqualTo(2));
            var inserted = new List<PublishedLevel> { published[0], new PublishedLevel("x", "default", "9"), published[1], published[2] };
            Assert.That(PublishedLevels.Compare(published, inserted, out added), Is.Not.Empty, "a new level in between shifts the published ones");
            var changed = new List<PublishedLevel> { published[0], new PublishedLevel("b", "default", "22"), published[2] };
            Assert.That(PublishedLevels.Compare(published, changed, out added).Single(), Does.Contain("changed"));
            var missing = new List<PublishedLevel> { published[0], published[1] };
            Assert.That(PublishedLevels.Compare(published, missing, out added).Single(), Does.Contain("missing"));
            var rethemed = new List<PublishedLevel> { published[0], new PublishedLevel("b", "space", "2"), published[2] };
            Assert.That(PublishedLevels.Compare(published, rethemed, out added).Single(), Does.Contain("theme"));

            // The file round-trips.
            List<PublishedLevel> back = PublishedLevels.Read(PublishedLevels.Write(appended));
            Assert.That(back.Select(p => (p.LevelId, p.ThemeId, p.Sha256)), Is.EqualTo(appended.Select(p => (p.LevelId, p.ThemeId, p.Sha256))));
        }
    }
}
