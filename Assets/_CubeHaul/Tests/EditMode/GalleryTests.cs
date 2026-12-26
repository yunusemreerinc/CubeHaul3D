using System;
using System.Collections.Generic;
using System.Linq;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Gallery;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Themes;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 57 (docs/GALLERY.md): the gallery reads which pictures are won from the progress and changes nothing, tells
    /// nothing of a picture not won, shows only the cards on screen however long the list, and keeps few pictures at a
    /// time. The page is in Play Mode (GallerySceneTests).
    /// </summary>
    public class GalleryTests
    {
        /// <summary>
        /// Theme a: a1, a2 (each in every difficulty: a1-0, a1-1, …), theme b (after 1 of a): b1, b2 (one file each), and
        /// "gone", which no theme plays.
        /// </summary>
        static LevelCatalog Levels(PlayerProgress progress)
        {
            var ids = new List<string> { "a1", "a2", "b1", "b2", "gone" };
            var tiers = new List<KeyValuePair<string, string[]>>();
            foreach (string level in new[] { "a1", "a2" })
            {
                string[] files = Enumerable.Range(0, DifficultyTiers.Count).Select(k => level + "-" + k).ToArray();
                ids.AddRange(files);
                tiers.Add(new KeyValuePair<string, string[]>(level, files));
            }
            var set = ThemeSet.Of(new ThemeDefinition { ThemeId = "a", Name = "A", LevelIds = new[] { "a1", "a2" } },
                new ThemeDefinition { ThemeId = "b", Name = "B", UnlockAfter = 1, LevelIds = new[] { "b1", "b2" } }).WithRetired(new[] { "gone" });
            var layout = new ThemeLayout(set, ids, null, DifficultyTiers.Of(tiers));
            Assert.That(layout.Problems, Is.Empty);
            return new LevelCatalog(ids.Select(i => new LevelInfo(i, "x", "Name of " + i)).ToList(), progress, layout);
        }

        static void Win(LevelCatalog levels, string levelId, int hints = 0) => levels.Complete(levels.IndexOf(levelId), new LevelResult(levelId, true, hints, 0));

        static List<GalleryEntry> List(GalleryModel model, int theme = -1, GalleryFilter filter = GalleryFilter.All)
        {
            var into = new List<GalleryEntry>();
            model.List(theme, filter, into);
            return into;
        }

        /// <summary>The shipped game's levels, themes and difficulties.</summary>
        static LevelCatalog Shipped(PlayerProgress progress) => LevelCatalog.For(TestLevels.WithTiers, progress, TestLevels.Themes, DifficultyTiers.Read(TestLevels.DifficultiesText));

        // ---- What is collected ----

        [Test]
        public void ANewPlayersCollectionIsEmptyAndTellsNothing()
        {
            GalleryModel m = GalleryModel.From(Levels(new PlayerProgress()));
            Assert.That((m.Total, m.Collected, m.Locked, m.Stars, m.MaxStars), Is.EqualTo((4, 0, 3, 0, 12)));
            List<GalleryEntry> all = List(m);
            Assert.That(all.Select(e => (e.Theme, e.Number, e.IsLocked)), Is.EqualTo(new[] { (0, 1, false), (0, 2, true), (1, 1, true), (1, 2, true) }));
            foreach (GalleryEntry e in all)
            {
                Assert.That((e.Name, e.LevelId, e.BestStars, e.IsCollected), Is.EqualTo(((string)null, (string)null, 0, false)), "nothing a screen could show early");
                Assert.That(GalleryTexts.CardTitle(e), Is.EqualTo("Level " + e.Number));
            }
            Assert.That(List(m, filter: GalleryFilter.Collected), Is.Empty);
            Assert.That(GalleryTexts.Empty(GalleryFilter.Collected, 0), Does.StartWith("No pictures yet"));
            Assert.That(GalleryTexts.Empty(GalleryFilter.All, 4), Is.EqualTo(""));
            Assert.That(GalleryModel.From(null).Total, Is.EqualTo(0));
        }

        [Test]
        public void AWonLevelIsCollectedWithItsBestStars()
        {
            LevelCatalog levels = Levels(new PlayerProgress());
            Win(levels, "a1-0", 5);
            GalleryModel m = GalleryModel.From(levels);
            GalleryEntry a1 = List(m)[0];
            Assert.That((a1.IsCollected, a1.LevelId, a1.Name, a1.BestStars), Is.EqualTo((true, "a1", "Name of a1", 1)));
            Assert.That(List(m).Select(e => (e.IsCollected, e.IsLocked)), Is.EqualTo(new[] { (true, false), (false, false), (false, false), (false, true) }), "the next level and theme B are open");
            Win(levels, "a1-1");
            m = GalleryModel.From(levels);
            Assert.That(List(m)[0].BestStars, Is.EqualTo(3), "the best of its difficulties");
            Assert.That((m.Collected, m.Themes[0].Collected, m.Themes[0].Total, m.Themes[0].Stars, m.Themes[0].MaxStars, m.Themes[1].Collected, m.Themes[1].Locked),
                Is.EqualTo((1, 1, 2, 3, 6, 0, 1)));
            Assert.That(GalleryTexts.Place(m, List(m)[0]), Is.EqualTo("A · 1/2"));
            Assert.That(GalleryTexts.StarsLine(List(m)[0]), Is.EqualTo("Best: 3 of 3 stars"));
            Assert.That(GalleryTexts.Summary(m.Collected, m.Total, m.Stars, m.MaxStars), Is.EqualTo("1/4 pictures · 3/12 stars"));
        }

        [Test]
        public void AnOldSavesWinsShowTheirStandInStar()
        {
            var progress = new PlayerProgress();
            progress.MarkCompleted("a1"); // before difficulties and stars
            GalleryEntry e = List(GalleryModel.From(Levels(progress)))[0];
            Assert.That((e.IsCollected, e.BestStars, e.IsLegacy), Is.EqualTo((true, 1, true)));
            Assert.That(GalleryTexts.StarsLine(e), Is.EqualTo("Won before stars were counted"));
        }

        [Test]
        public void IdsTheGameNoLongerHasAreLeftOutAndStayInTheSave()
        {
            var progress = new PlayerProgress();
            progress.MarkCompleted("a1-0");
            string without = ProgressCodec.Write(progress);
            GalleryModel before = GalleryModel.From(Levels(progress));
            progress.MarkCompleted("old-level");  // not in this version
            progress.MarkCompleted("gone");       // here, but no theme plays it
            Assert.That(ProgressCodec.Write(progress), Is.Not.EqualTo(without));
            string saved = ProgressCodec.Write(progress);
            GalleryModel m = GalleryModel.From(Levels(progress));
            Assert.That((m.Total, m.Collected, m.Stars), Is.EqualTo((before.Total, before.Collected, before.Stars)));
            Assert.That(List(m).Any(e => e.LevelId == "old-level" || e.LevelId == "gone"), Is.False);
            Assert.That(ProgressCodec.Write(progress), Is.EqualTo(saved), "still in the save, for a version that has them");
        }

        [Test]
        public void TheFiltersListAThemeAndWhatIsCollected()
        {
            LevelCatalog levels = Levels(new PlayerProgress());
            Win(levels, "a1-0");
            Win(levels, "b1");
            GalleryModel m = GalleryModel.From(levels);
            string[] Names(int theme, GalleryFilter filter) => List(m, theme, filter).Select(e => m.Themes[e.Theme].ThemeId + e.Number).ToArray();
            Assert.That(Names(-1, GalleryFilter.All), Is.EqualTo(new[] { "a1", "a2", "b1", "b2" }));
            Assert.That(Names(-1, GalleryFilter.Collected), Is.EqualTo(new[] { "a1", "b1" }));
            Assert.That(Names(-1, GalleryFilter.Missing), Is.EqualTo(new[] { "a2", "b2" }));
            Assert.That(Names(1, GalleryFilter.All), Is.EqualTo(new[] { "b1", "b2" }));
            Assert.That(Names(1, GalleryFilter.Collected), Is.EqualTo(new[] { "b1" }));
            Assert.That(Names(9, GalleryFilter.All), Is.Empty);
            var reused = List(m);
            m.List(0, GalleryFilter.Missing, reused);
            Assert.That(reused.Count, Is.EqualTo(1), "cleared first");
        }

        [Test]
        public void OneListOfLevelsIsOneNamelessTheme()
        {
            var levels = new LevelCatalog(Enumerable.Range(1, 60).Select(i => new LevelInfo("l" + i, "default", "L" + i)).ToList(), new PlayerProgress());
            levels.Complete(0);
            GalleryModel m = GalleryModel.From(levels);
            Assert.That((m.HasThemes, m.Themes.Count, m.Total, m.Collected, m.Locked), Is.EqualTo((false, 1, 60, 1, 58)));
            Assert.That(GalleryTexts.Place(m, List(m)[0]), Is.EqualTo("1/60"));
        }

        [Test]
        public void TheShippedGamesPicturesAreAllListedAndCountAsHomeDoes()
        {
            var progress = new PlayerProgress();
            LevelCatalog levels = Shipped(progress);
            // The first ten levels of each theme, as if won.
            foreach (int t in Enumerable.Range(0, levels.Layout.ThemeCount))
                foreach (int i in levels.Layout.LevelsOf(t).Take(10)) levels.Complete(levels.TierStart(i));
            string saved = ProgressCodec.Write(progress);
            GalleryModel m = GalleryModel.From(levels);
            HomeSummary home = HomeSummary.For(levels);
            Assert.That((m.Collected, m.Total), Is.EqualTo((home.CompletedLevels, home.TotalLevels)));
            Assert.That(m.Collected, Is.EqualTo(10 * m.Themes.Count));
            Assert.That(m.Total, Is.GreaterThan(400));
            Assert.That(m.Total, Is.EqualTo(TestLevels.Themes.Themes.Sum(t => t.LevelIds.Count)));
            foreach (GalleryEntry e in List(m))
            {
                Assert.That(e.IsCollected, Is.EqualTo(levels.IsDone(e.Level)));
                Assert.That(e.IsLocked, Is.EqualTo(!levels.IsDone(e.Level) && !levels.IsUnlocked(levels.TierStart(e.Level))));
                if (e.IsCollected) Assert.That(TestLevels.WithTiers.TryGet(e.LevelId, out _), Is.True, "its picture is there: " + e.LevelId);
            }
            Assert.That(ProgressCodec.Write(progress), Is.EqualTo(saved), "reading changes nothing");
        }

        // ---- Replay ----

        [Test]
        public void EveryCollectedPictureCanBeReplayedAndPaysNothingTwice()
        {
            var progress = new PlayerProgress();
            LevelCatalog levels = Levels(progress);
            var economy = new EconomyService(progress, EconomyConfig.Default, true);
            economy.Open();
            Win(levels, "a1-0");
            Assert.That(economy.Reward("a1-0").Paid, Is.True);
            GalleryEntry e = List(GalleryModel.From(levels), filter: GalleryFilter.Collected).Single();
            int start = levels.TierStart(e.Level);
            Assert.That((levels.IsUnlocked(start), levels[start].LevelId), Is.EqualTo((true, "a1-0")), "it opens where the theme menu starts it");
            foreach (GalleryEntry missing in List(GalleryModel.From(levels)).Where(x => x.IsLocked)) Assert.That(levels.IsUnlocked(levels.TierStart(missing.Level)), Is.False);
            int coins = economy.Balance;
            Win(levels, "a1-0", 5);
            Assert.That(economy.Reward("a1-0").Paid, Is.False, "the same level, no new star");
            GalleryModel after = GalleryModel.From(levels);
            Assert.That((economy.Balance, after.Collected, after.Stars), Is.EqualTo((coins, 1, 3)), "and a worse win takes nothing");
        }

        // ---- The cards on screen ----

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(44)]
        [TestCase(446)]
        [TestCase(10_000)]
        public void OnlyTheCardsOnScreenExistAndEachPictureHasItsOwn(int count)
        {
            const double view = 692;
            var grid = new GalleryGrid(count, 3, 168, 6);
            int pool = grid.PoolSize(view);
            Assert.That(pool, Is.LessThanOrEqualTo(24), "however long the list");
            var seen = new HashSet<int>();
            for (double offset = -50; offset <= grid.Height + 50; offset += 61)
            {
                grid.Window(offset, view, out int first, out int end);
                Assert.That(first >= 0 && end <= count && end - first <= pool, Is.True, $"{first}..{end} at {offset}");
                Assert.That(Enumerable.Range(first, end - first).Select(i => i % Math.Max(1, pool)).Distinct().Count(), Is.EqualTo(end - first), "no two in one card");
                double top = Math.Max(0, Math.Min(offset, grid.Height - view));
                for (int i = 0; i < count; i++)
                {
                    double y = 6 + i / 3 * 168;
                    if (y + 168 > top && y < top + view) Assert.That(i >= first && i < end, Is.True, $"card {i} is on screen at {offset}");
                    if (y > top + view) break;
                }
                for (int i = first; i < end; i++) seen.Add(i);
            }
            Assert.That(seen.Count, Is.EqualTo(count), "every picture can be scrolled to");
        }

        [Test]
        public void TheColumnsFollowTheWidth()
        {
            Assert.That(GalleryGrid.ColumnsFor(420, 128, 3, 5), Is.EqualTo(3));
            Assert.That(GalleryGrid.ColumnsFor(300, 128, 3, 5), Is.EqualTo(3));
            Assert.That(GalleryGrid.ColumnsFor(675, 128, 3, 5), Is.EqualTo(5));
            Assert.That(GalleryGrid.ColumnsFor(1600, 128, 3, 5), Is.EqualTo(5));
            // The most cards any screen needs still fit the page's cache of 48.
            Assert.That(new GalleryGrid(10_000, 5, 168, 6).PoolSize(900), Is.LessThan(48));
        }

        // ---- The pictures kept ----

        sealed class Drawn
        {
            public string Key;
            public bool Released;
        }

        static PictureCache<Drawn> Cache(int capacity, List<Drawn> made) => new PictureCache<Drawn>(capacity, key =>
        {
            if (key == "none") return null;
            var d = new Drawn { Key = key };
            made.Add(d);
            return d;
        }, d =>
        {
            Assert.That(d.Released, Is.False, d.Key + " released twice");
            d.Released = true;
        });

        [Test]
        public void TheCacheReleasesTheOneUnusedForLongestAndNeverOneShown()
        {
            var made = new List<Drawn>();
            PictureCache<Drawn> cache = Cache(2, made);
            Drawn a = cache.Take("a"), b = cache.Take("b");
            Assert.That(cache.Take("a"), Is.SameAs(a), "made once");
            Drawn c = cache.Take("c");
            Assert.That((cache.Count, a.Released, b.Released), Is.EqualTo((3, false, false)), "all three are shown");
            cache.Return("b");
            Assert.That((cache.Count, b.Released), Is.EqualTo((2, true)), "over its capacity only while shown");
            cache.Return("a");
            cache.Return("a");
            cache.Return("c");
            cache.Return("c"); // once too often: nothing
            Assert.That((cache.Count, a.Released, c.Released), Is.EqualTo((2, false, false)), "kept for the next time");
            Assert.That(cache.TryTake("a"), Is.SameAs(a));
            cache.Return("a");
            cache.Take("d");
            Assert.That((c.Released, a.Released), Is.EqualTo((true, false)), "c was unused for longest");
            Assert.That(cache.TryTake("c"), Is.Null, "asking makes nothing");
            Assert.That(cache.Take("none"), Is.Null);
            Assert.That(cache.Take(null), Is.Null);
            Assert.That((cache.Count, cache.Created), Is.EqualTo((2, 4)));
            cache.Clear();
            Assert.That((cache.Count, made.All(d => d.Released)), Is.EqualTo((0, true)), "closing frees the shown ones too");
            cache.Return("d");
            Assert.That(cache.Take("a"), Is.Not.SameAs(a), "made again after");
        }

        [Test]
        public void ScrollingThroughEveryPictureKeepsFewOfThem()
        {
            var made = new List<Drawn>();
            const int capacity = 48, count = 1000;
            PictureCache<Drawn> cache = Cache(capacity, made);
            var grid = new GalleryGrid(count, 3, 168, 6);
            var cards = new int[grid.PoolSize(692)];
            for (int i = 0; i < cards.Length; i++) cards[i] = -1;
            var latest = new Dictionary<string, Drawn>();
            int most = 0;
            // Down through all of it, then back up.
            int steps = (int)(grid.Height / 57) + 1;
            foreach (double offset in Enumerable.Range(0, steps).Concat(Enumerable.Range(0, steps).Reverse()).Select(k => k * 57.0))
            {
                grid.Window(offset, 692, out int first, out int end);
                for (int i = 0; i < cards.Length; i++)
                    if (cards[i] >= 0 && (cards[i] < first || cards[i] >= end))
                    {
                        cache.Return("p" + cards[i]);
                        cards[i] = -1;
                    }
                for (int i = first; i < end; i++)
                    if (cards[i % cards.Length] != i)
                    {
                        latest["p" + i] = cache.Take("p" + i);
                        cards[i % cards.Length] = i;
                    }
                most = Math.Max(most, cache.Count);
                foreach (int i in cards)
                    if (i >= 0) Assert.That(latest["p" + i].Released, Is.False, "no card shows a released picture");
            }
            Assert.That((most, latest.Count), Is.EqualTo((capacity, count)));
            Assert.That(made.Count(d => !d.Released), Is.LessThanOrEqualTo(capacity));
            cache.Clear();
            Assert.That(made.All(d => d.Released), Is.True);
        }
    }
}
