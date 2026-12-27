using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Themes;
using CubeHaul.Levels;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 20 (docs/THEMES.md): the game's four themes (the others on the shelf), their levels and what opens them, the look kept apart from the rules,
    /// and every bad id handled: a theme naming a missing level, a level in two themes, a level in no theme, a bad
    /// themes file, a save naming levels that are gone.
    /// </summary>
    public class ThemeTests
    {
        static string ThemesPath => ProjectPaths.Of("Assets/_CubeHaul/Levels/themes.json");
        static LevelRepository Repo() => TestLevels.Content;
        static ThemeSet Shipped() => ThemeSet.Read(File.ReadAllText(ThemesPath));

        static LevelCatalog Catalog(PlayerProgress progress = null) => LevelCatalog.For(Repo(), progress ?? new PlayerProgress(), Shipped());

        static int Index(LevelCatalog c, string id) => c.IndexOf(id);

        // ---- The shipped themes ----

        [Test]
        public void TheSixThemesInTheGamePlaceEveryLevelOnce()
        {
            ThemeSet themes = Shipped();
            Assert.That(themes.Problems, Is.Empty, string.Join("\n", themes.Problems));
            Assert.That(themes.Themes.Select(t => (t.ThemeId, t.Name)),
                Is.EqualTo(new[] { ("animals", "Animals"), ("nature", "Nature"), ("cars", "Cars"), ("letters", "Letters"), ("fruits", "Fruits"), ("food", "Food") }), "the others are on the shelf (docs/LEVEL_PACK.md §6)");
            LevelCatalog catalog = Catalog();
            ThemeLayout layout = catalog.Layout;
            Assert.That(layout.Problems, Is.Empty, string.Join("\n", layout.Problems));
            var seen = new HashSet<int>();
            for (int t = 0; t < layout.ThemeCount; t++)
            {
                ThemeDefinition theme = layout.Theme(t);
                Assert.That(layout.LevelsOf(t).Count, Is.GreaterThanOrEqualTo(3), theme.ThemeId + " has levels to play");
                foreach (int i in layout.LevelsOf(t)) Assert.That(seen.Add(i), Is.True, "in one theme only");
                Assert.That(theme.LevelIds, Does.Contain(theme.Visual.Cover), theme.ThemeId + ": the cover is one of its pictures");
                Assert.That(theme.UnlockAfter, Is.EqualTo(t == 0 ? 0 : 2));
                Assert.That(theme.Visual.TruckVariant, Is.EqualTo(ThemeVisual.StandardTruck));
            }
            // Every level is played in a theme, but the retired: cube-hunt's Strawberry, kept and never opened.
            Assert.That(themes.Retired, Is.EqualTo(new[] { "strawberry" }));
            Assert.That(seen.Count, Is.EqualTo(catalog.Count - themes.Retired.Count), "every level is played in a theme");
            foreach (string id in themes.Retired)
            {
                int r = catalog.IndexOf(id);
                Assert.That(r, Is.GreaterThanOrEqualTo(0), id + " is kept");
                Assert.That((layout.ThemeOf(r), catalog.IsUnlocked(r)), Is.EqualTo((-1, false)), id + " is not played");
            }
            // The first level of each theme is an easy one.
            LevelRepository repo = Repo();
            for (int t = 0; t < layout.ThemeCount; t++)
                Assert.That(repo.GetAt(layout.LevelsOf(t)[0]).DifficultyMetadata.Label.ToString(), Is.EqualTo("Easy"), layout.Theme(t).ThemeId);
            // CubeHaul's own levels name their theme; cube-hunt's ten say "default" and are placed by themes.json.
            Assert.That(repo.Get("letter-a").ThemeId, Is.EqualTo("letters"));
            Assert.That(repo.Get("strawberry").ThemeId, Is.EqualTo(ThemeLayout.UnassignedTheme));
            Assert.That(catalog[Index(catalog, "strawberry")].ThemeId, Is.EqualTo(ThemeLayout.UnassignedTheme), "retired: no theme plays it");
            Assert.That(catalog[Index(catalog, "fruit-strawberry")].ThemeId, Is.EqualTo("fruits"));
            Assert.That(catalog[Index(catalog, "watermelon")].ThemeId, Is.EqualTo("fruits"));
            Assert.That(catalog[Index(catalog, "ice-cream")].ThemeId, Is.EqualTo("food"));
        }

        [Test]
        public void EveryThemePlaysOnTheSameGameEngine()
        {
            // Themes change the look only: each theme's levels are ordinary level files played by GameEngine.
            LevelRepository repo = Repo();
            LevelCatalog catalog = Catalog();
            for (int t = 0; t < catalog.Layout.ThemeCount; t++)
                foreach (int i in catalog.Layout.LevelsOf(t))
                {
                    LevelDefinition level = repo.GetAt(i);
                    CubeHaul.Domain.GameEngine game = level.CreateGame();
                    Assert.That(game.Board.Remaining, Is.EqualTo(level.CubeCount), level.LevelId);
                }
        }

        // ---- Opening themes and levels ----

        [Test]
        public void ANewPlayerStartsWithTheFirstAnimalAndThemesOpenInTurn()
        {
            LevelCatalog c = Catalog();
            // Animals: Fish, Chick, ... Fox (Task 22's starter pack placed by difficulty); Nature: Leaf, Tulip, ...
            int fish = Index(c, "fish"), chick = Index(c, "chick"), fox = Index(c, "fox"), leaf = Index(c, "leaf");
            Assert.That(c.Layout.LevelsOf(0).First(), Is.EqualTo(fish));
            Assert.That(c.Layout.LevelsOf(0)[141], Is.EqualTo(fox), "the last classic one, before Task 60's twelve");
            Assert.That(c.Layout.LevelsOf(0).Last(), Is.EqualTo(Index(c, "mystery-peacock-fan")));
            Assert.That(Enumerable.Range(0, 5).Select(c.IsThemeUnlocked), Is.EqualTo(new[] { true, false, false, false, false }));
            Assert.That(c.ResumeIndex, Is.EqualTo(fish), "the game opens on Fish");
            Assert.That((c.IsUnlocked(fish), c.IsUnlocked(chick), c.IsUnlocked(leaf)), Is.EqualTo((true, false, false)));
            Assert.That(c.LevelsToUnlock(1), Is.EqualTo(2), "two Animals levels open Nature");

            Assert.That(c.Complete(fish), Is.EqualTo(chick), "the next level of the theme");
            Assert.That(c.Progress.SelectedLevelId, Is.EqualTo("chick"));
            Assert.That(c.IsUnlocked(chick), Is.True);
            Assert.That(c.LevelsToUnlock(1), Is.EqualTo(1));
            c.Complete(chick);
            Assert.That(c.IsThemeUnlocked(1), Is.True, "Nature opens");
            Assert.That(c.IsUnlocked(leaf), Is.True);
            Assert.That(c.IsUnlocked(Index(c, "tulip")), Is.False, "within Nature, one after another");
            Assert.That(c.IsThemeUnlocked(2), Is.False);

            // The last level of a theme: the player goes on with the first level still to play.
            foreach (int i in c.Layout.LevelsOf(0).Skip(2)) c.Complete(i);
            Assert.That(c.Progress.SelectedLevelId, Is.EqualTo("leaf"));
            Assert.That(c.ResumeIndexIn(0), Is.EqualTo(fish), "a finished theme reopens on its first level");
            Assert.That(c.ResumeIndexIn(1), Is.EqualTo(leaf));
            Assert.That(c.ResumeIndexIn(2), Is.EqualTo(-1), "a locked theme");
        }

        [Test]
        public void TheTopBarStaysWithinTheTheme()
        {
            LevelCatalog c = Catalog();
            int fish = Index(c, "fish"), chick = Index(c, "chick"), firefly = Index(c, "animal-firefly"), last = Index(c, "mystery-peacock-fan");
            c.Complete(fish);
            Assert.That(c.Browse(fish, +1), Is.EqualTo(chick));
            Assert.That(c.Browse(chick, +1), Is.EqualTo(fish), "the Firefly (from LevelsToBeAdded, after Chick) is locked: round to Fish");
            Assert.That(c.Browse(fish, -1), Is.EqualTo(chick));
            c.UnlockAll = true;
            Assert.That(c.Browse(chick, +1), Is.EqualTo(firefly));
            Assert.That(c.Browse(fish, -1), Is.EqualTo(last), "round to the theme's last");
            Assert.That(c.Browse(last, +1), Is.EqualTo(fish), "not into Nature");
            Assert.That(Enumerable.Range(0, c.Layout.ThemeCount).All(c.IsThemeUnlocked), Is.True);
            Assert.That(c[last].NextIndex, Is.EqualTo(-1), "the Peacock Fan is the last animal");
            Assert.That(c[fish].NextIndex, Is.EqualTo(chick));
        }

        [Test]
        public void AnOldSaveStillReadsWithThemes()
        {
            // A Task 19 save (one list of levels): Strawberry and Mushroom won, on Sunset.
            var old = new PlayerProgress { SelectedLevelId = "sunset" };
            old.MarkCompleted("strawberry");
            old.MarkCompleted("mushroom");
            LevelCatalog c = Catalog(ProgressCodec.Read(ProgressCodec.Write(old)).Progress);
            Assert.That(c.CompletedCount, Is.EqualTo(2), "nothing lost");
            Assert.That(c.IsThemeUnlocked(1), Is.True, "Nature stays open: levels of it were won");
            Assert.That(c.IsUnlocked(Index(c, "nature-acorn")), Is.True, "the next Nature level");
            Assert.That(c.IsUnlocked(Index(c, "cactus")), Is.False, "Cactus comes after the Acorn in Nature");
            Assert.That(c.IsUnlocked(Index(c, "sunset")), Is.False, "and Sunset after it");
            Assert.That(c.ResumeIndex, Is.EqualTo(Index(c, "fish")), "an unplayable selection: the first level still to play");
        }

        // ---- Bad ids and bad files ----

        static ThemeDefinition Theme(string id, int unlockAfter, params string[] levels) =>
            new ThemeDefinition { ThemeId = id, Name = id, UnlockAfter = unlockAfter, LevelIds = levels };

        [Test]
        public void ALayoutHandlesEveryBadIdWithoutThrowing()
        {
            ThemeSet set = ThemeSet.Of(Theme("a", 0, "one", "ghost", "two"), Theme("b", 1, "two", "three"), Theme("empty", 0));
            string[] ids = { "one", "two", "three", "stray", "lost" };
            string[] declared = { "a", "a", "a", "b", "nowhere" };
            var layout = new ThemeLayout(set, ids, declared);
            string problems = string.Join("\n", layout.Problems);
            StringAssert.Contains("\"ghost\", which does not exist", problems);
            StringAssert.Contains("level \"two\" is listed by \"a\" and \"b\"", problems);
            StringAssert.Contains("level \"three\" names theme \"a\" but is listed by \"b\"", problems);
            StringAssert.Contains("\"stray\" is not in its theme's list", problems);
            StringAssert.Contains("\"lost\" names theme \"nowhere\"", problems);
            StringAssert.Contains("theme \"empty\" has no levels", problems);
            Assert.That(layout.LevelsOf(0), Is.EqualTo(new[] { 0, 1 }), "ghost skipped, two stays in a");
            Assert.That(layout.LevelsOf(1), Is.EqualTo(new[] { 2, 3 }), "three by the list, stray at the end of b");
            Assert.That(layout.ThemeOf(4), Is.EqualTo(-1), "lost is left out");

            var catalog = new LevelCatalog(ids.Select(i => new LevelInfo(i, "x", i)).ToList(), new PlayerProgress(), layout);
            Assert.That(catalog.IsUnlocked(4), Is.False, "a level in no theme is never playable");
            catalog.UnlockAll = true;
            Assert.That(catalog.IsUnlocked(4), Is.False, "not even with Unlock All");
            Assert.That(catalog.IsThemeUnlocked(2), Is.True);
            Assert.That(catalog.ResumeIndexIn(2), Is.EqualTo(-1), "an empty theme has nothing to open");
            Assert.That(catalog.IsThemeUnlocked(7), Is.False, "an unknown theme");
            Assert.That(layout.IndexOfTheme("nope"), Is.EqualTo(-1));
            Assert.That(layout.IndexOfTheme(null), Is.EqualTo(-1));
        }

        [Test]
        public void ARetiredLevelIsKeptButNeverPlayedAndTheFileSaysSo()
        {
            string text = ThemeSet.Write(ThemeSet.Of(Theme("a", 0, "one", "two")).WithRetired(new[] { "old" }));
            StringAssert.EndsWith("\n  ],\n  \"retired\": [\"old\"]\n}\n", text);
            ThemeSet set = ThemeSet.Read(text);
            // Apart: Unity's NUnit compares a tuple's list by reference.
            Assert.That(set.Problems, Is.Empty);
            Assert.That(set.Retired, Is.EqualTo(new[] { "old" }));
            Assert.That(ThemeSet.Write(set), Is.EqualTo(text), "read then written: the same file");
            Assert.That(ThemeSet.Write(ThemeSet.Of(Theme("a", 0, "one"))), Does.Not.Contain("retired"), "no list when none is retired");
            // Its file names the theme, its difficulties are given: still not played, and not a problem.
            var tiers = DifficultyTiers.Of(new[] { new KeyValuePair<string, string[]>("old", DifficultyTiers.Keys.Select(k => "old-" + k).ToArray()) });
            string[] ids = new[] { "one", "two", "old" }.Concat(DifficultyTiers.Keys.Select(k => "old-" + k)).ToArray();
            var layout = new ThemeLayout(set, ids, ids.Select(_ => "a").ToArray(), tiers);
            Assert.That(layout.Problems, Is.Empty, string.Join("\n", layout.Problems));
            Assert.That(layout.LevelsOf(0), Is.EqualTo(new[] { 0, 1 }));
            Assert.That(Enumerable.Range(2, 6).Select(layout.ThemeOf), Is.All.EqualTo(-1), "nor its difficulties");
            var catalog = new LevelCatalog(ids.Select(i => new LevelInfo(i, "a", i)).ToList(), new PlayerProgress { SelectedLevelId = "old" }, layout);
            Assert.That(catalog.IsUnlocked(2), Is.False);
            Assert.That(catalog.ResumeIndex, Is.EqualTo(0), "a save on the retired level opens on the first level to play");
            // A theme that lists it plays it, and a retired id must exist: both reported.
            var listed = new ThemeLayout(ThemeSet.Of(Theme("a", 0, "one", "old")).WithRetired(new[] { "old", "gone" }), ids.Take(3).ToArray());
            string problems = string.Join("\n", listed.Problems);
            StringAssert.Contains("lists \"old\", a retired level; it is played there", problems);
            StringAssert.Contains("retired level \"gone\" does not exist", problems);
            Assert.That(listed.ThemeOf(2), Is.EqualTo(0));
            StringAssert.Contains("retired", string.Join("\n", ThemeSet.Read(text.Replace("[\"old\"]", "\"old\"")).Problems));
        }

        [TestCase("not json", "not JSON")]
        [TestCase("{ \"format\": \"other\" }", "not a themes file")]
        [TestCase("{ \"format\": \"cubehaul.themes\", \"schemaVersion\": 1 }", "no themes list")]
        public void AnUnreadableThemesFileGivesNoThemesAndSaysWhy(string text, string problem)
        {
            ThemeSet set = ThemeSet.Read(text);
            Assert.That(set.Count, Is.Zero);
            StringAssert.Contains(problem, string.Join("\n", set.Problems));
            // The catalog then has no themes: one list of levels, as before themes.
            LevelCatalog c = LevelCatalog.For(Repo(), new PlayerProgress(), set);
            Assert.That(c.Layout, Is.Null);
            Assert.That(c.ResumeIndex, Is.EqualTo(0));
        }

        [Test]
        public void BadThemeEntriesAreLeftOutOrDefaulted()
        {
            ThemeSet set = ThemeSet.Read(@"{ ""format"": ""cubehaul.themes"", ""schemaVersion"": 1, ""themes"": [
                { ""name"": ""No id"", ""levels"": [] },
                { ""themeId"": ""a"", ""levels"": [""x"", 3, """"], ""unlockAfter"": -1, ""visual"": { ""cardColor"": ""red"", ""boardColor"": ""#112233"" } },
                { ""themeId"": ""a"", ""name"": ""Again"", ""levels"": [] },
                { ""themeId"": ""b"", ""name"": ""B"" } ] }");
            string problems = string.Join("\n", set.Problems);
            Assert.That(set.Themes.Select(t => t.ThemeId), Is.EqualTo(new[] { "a", "b" }));
            StringAssert.Contains("theme 1 has no themeId", problems);
            StringAssert.Contains("theme \"a\" appears twice", problems);
            StringAssert.Contains("theme \"a\" has no name", problems);
            StringAssert.Contains("unlockAfter", problems);
            StringAssert.Contains("cardColor is not a #rrggbb color", problems);
            StringAssert.Contains("theme \"b\" has no levels list", problems);
            ThemeDefinition a = set.Find("a");
            Assert.That(a.Name, Is.EqualTo("a"), "its id is shown");
            Assert.That(a.LevelIds, Is.EqualTo(new[] { "x" }));
            Assert.That(a.UnlockAfter, Is.Zero);
            Assert.That(a.Visual.CardColor.ToString(), Is.EqualTo("#8a8f99"), "the default color");
            Assert.That(a.Visual.BoardColor.ToString(), Is.EqualTo("#112233"));
            Assert.That(set.Find("missing"), Is.Null);
            Assert.That(set.Find(null), Is.Null);
        }
    }
}
