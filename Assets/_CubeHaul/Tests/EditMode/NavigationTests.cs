using System.Linq;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Themes;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 30 (docs/NAVIGATION.md): the screen routes, what the back key does on each screen (topmost first: the leave
    /// dialog, the settings, the menu page, the level), when leaving a level asks first, and what Home shows: the
    /// progress and the level Play / Continue opens.
    /// </summary>
    public class NavigationTests
    {
        static NavigationState At(ScreenRoute screen, FlowScreen flow = FlowScreen.Start, bool settings = false, bool dialog = false,
            bool home = true, bool game = true) => new NavigationState(screen, flow, settings, dialog, home, game);

        // ---- Routes ----

        [Test]
        public void OnlyTheBuiltRoutesAreAvailable()
        {
            var all = System.Enum.GetValues(typeof(ScreenRoute)).Cast<ScreenRoute>().ToArray();
            Assert.That(all.Where(ScreenNavigation.IsAvailable), Is.EqualTo(new[]
            {
                ScreenRoute.Home, ScreenRoute.Themes, ScreenRoute.Levels, ScreenRoute.Difficulties, ScreenRoute.Gameplay, ScreenRoute.Settings,
                ScreenRoute.Garage, ScreenRoute.Gallery, ScreenRoute.Achievements, ScreenRoute.Weekly, ScreenRoute.Endless,
            }));
            Assert.That(ScreenNavigation.IsAvailable(ScreenRoute.Garage), Is.True, "built in Task 41: Home leads there");
            Assert.That(ScreenNavigation.IsAvailable(ScreenRoute.Gallery), Is.True, "built in Task 57: Home leads there");
            Assert.That(ScreenNavigation.IsAvailable((ScreenRoute)99), Is.False);
        }

        [Test]
        public void TheBackKeyLeavesTheGarageForHome()
        {
            // Task 41: the purchase question closes first (nothing bought), then the garage goes back to Home.
            Assert.That(ScreenNavigation.OnBack(new NavigationState(ScreenRoute.Garage, FlowScreen.Start, garageConfirmOpen: true)), Is.EqualTo(BackAction.CloseGarageConfirm));
            Assert.That(ScreenNavigation.OnBack(At(ScreenRoute.Garage)), Is.EqualTo(BackAction.GarageToHome));
            Assert.That(ScreenNavigation.OnBack(At(ScreenRoute.Garage, FlowScreen.Playing, game: false)), Is.EqualTo(BackAction.GarageToHome), "the level under it does not matter");
            // Settings and the leave dialog over it still close first.
            Assert.That(ScreenNavigation.OnBack(new NavigationState(ScreenRoute.Garage, FlowScreen.Start, settingsOpen: true, garageConfirmOpen: true)), Is.EqualTo(BackAction.CloseSettings));
            Assert.That(ScreenNavigation.OnBack(At(ScreenRoute.Garage, dialog: true)), Is.EqualTo(BackAction.CloseLeaveDialog));
        }

        [Test]
        public void TheBackKeyClosesTheOpenedPictureThenTheGallery()
        {
            // Task 57.
            Assert.That(ScreenNavigation.OnBack(new NavigationState(ScreenRoute.Gallery, FlowScreen.Playing, galleryCardOpen: true)), Is.EqualTo(BackAction.CloseGalleryCard));
            Assert.That(ScreenNavigation.OnBack(At(ScreenRoute.Gallery, FlowScreen.Playing)), Is.EqualTo(BackAction.CloseGallery));
            Assert.That(ScreenNavigation.OnBack(new NavigationState(ScreenRoute.Gallery, FlowScreen.Start, settingsOpen: true, galleryCardOpen: true)), Is.EqualTo(BackAction.CloseSettings));
            Assert.That(ScreenNavigation.Parent(ScreenRoute.Gallery), Is.EqualTo(ScreenRoute.Home));
        }

        [Test]
        public void TheBackKeyClosesTheEndlessPageForHome()
        {
            // Task 55.
            Assert.That(ScreenNavigation.OnBack(At(ScreenRoute.Endless, FlowScreen.Playing)), Is.EqualTo(BackAction.CloseEndless));
            Assert.That(ScreenNavigation.Parent(ScreenRoute.Endless), Is.EqualTo(ScreenRoute.Home));
        }

        [Test]
        public void TheBackKeyClosesTheWeeklyTasksForHome()
        {
            // Task 54.
            Assert.That(ScreenNavigation.OnBack(At(ScreenRoute.Weekly, FlowScreen.Playing)), Is.EqualTo(BackAction.CloseWeekly));
            Assert.That(ScreenNavigation.Parent(ScreenRoute.Weekly), Is.EqualTo(ScreenRoute.Home));
        }

        [Test]
        public void TheBackKeyClosesTheAchievementsForHome()
        {
            // Task 53: Home is under them, whatever level is under Home.
            Assert.That(ScreenNavigation.OnBack(At(ScreenRoute.Achievements)), Is.EqualTo(BackAction.CloseAchievements));
            Assert.That(ScreenNavigation.OnBack(At(ScreenRoute.Achievements, FlowScreen.Playing)), Is.EqualTo(BackAction.CloseAchievements));
            Assert.That(ScreenNavigation.Parent(ScreenRoute.Achievements), Is.EqualTo(ScreenRoute.Home));
        }

        [Test]
        public void EveryRouteGoesBackTowardsHome()
        {
            Assert.That(ScreenNavigation.Parent(ScreenRoute.Difficulties), Is.EqualTo(ScreenRoute.Levels));
            Assert.That(ScreenNavigation.Parent(ScreenRoute.Gameplay), Is.EqualTo(ScreenRoute.Levels));
            Assert.That(ScreenNavigation.Parent(ScreenRoute.Levels), Is.EqualTo(ScreenRoute.Themes));
            Assert.That(ScreenNavigation.Parent(ScreenRoute.Themes), Is.EqualTo(ScreenRoute.Home));
            Assert.That(ScreenNavigation.Parent(ScreenRoute.Settings), Is.EqualTo(ScreenRoute.Home));
            Assert.That(ScreenNavigation.Parent(ScreenRoute.Garage), Is.EqualTo(ScreenRoute.Home));
            Assert.That(ScreenNavigation.Parent(ScreenRoute.Home), Is.EqualTo(ScreenRoute.Home));
            // From anywhere, Home within four steps: no route goes round in a circle.
            foreach (ScreenRoute r in System.Enum.GetValues(typeof(ScreenRoute)))
            {
                ScreenRoute at = r;
                for (int i = 0; i < 4; i++) at = ScreenNavigation.Parent(at);
                Assert.That(at, Is.EqualTo(ScreenRoute.Home), r.ToString());
            }
        }

        [Test]
        public void OnlyALevelBeingPlayedAsksBeforeLeaving()
        {
            Assert.That(ScreenNavigation.NeedsLeaveConfirm(FlowScreen.Playing), Is.True);
            Assert.That(ScreenNavigation.NeedsLeaveConfirm(FlowScreen.Start), Is.False, "nothing to lose yet");
            Assert.That(ScreenNavigation.NeedsLeaveConfirm(FlowScreen.Won), Is.False, "already saved");
            Assert.That(ScreenNavigation.NeedsLeaveConfirm(FlowScreen.Stuck), Is.False, "the try is over");
        }

        // ---- The back key ----

        [Test]
        public void TheBackKeyClosesTheTopmostThingFirst()
        {
            // The leave dialog over everything, then the settings, whatever is under them.
            Assert.That(ScreenNavigation.OnBack(At(ScreenRoute.Gameplay, FlowScreen.Playing, settings: true, dialog: true)), Is.EqualTo(BackAction.CloseLeaveDialog));
            foreach (ScreenRoute under in new[] { ScreenRoute.Home, ScreenRoute.Themes, ScreenRoute.Levels, ScreenRoute.Gameplay })
                Assert.That(ScreenNavigation.OnBack(At(under, FlowScreen.Playing, settings: true)), Is.EqualTo(BackAction.CloseSettings), under.ToString());
        }

        [Test]
        public void TheBackKeyWalksTheMenusBackToHome()
        {
            Assert.That(ScreenNavigation.OnBack(At(ScreenRoute.Difficulties)), Is.EqualTo(BackAction.MenuBack));
            Assert.That(ScreenNavigation.OnBack(At(ScreenRoute.Levels)), Is.EqualTo(BackAction.MenuBack));
            Assert.That(ScreenNavigation.OnBack(At(ScreenRoute.Themes)), Is.EqualTo(BackAction.MenuToHome));
            Assert.That(ScreenNavigation.OnBack(At(ScreenRoute.Home)), Is.EqualTo(BackAction.None), "Home is where it stops");
            Assert.That(ScreenNavigation.OnBack(At(ScreenRoute.Home, game: false)), Is.EqualTo(BackAction.None));
            // A scene without Home: the theme cards go back to the level under them, or nowhere.
            Assert.That(ScreenNavigation.OnBack(At(ScreenRoute.Themes, home: false)), Is.EqualTo(BackAction.MenuToGame));
            Assert.That(ScreenNavigation.OnBack(At(ScreenRoute.Themes, home: false, game: false)), Is.EqualTo(BackAction.None));
        }

        [Test]
        public void TheBackKeyInALevelAsksOnlyWhileItIsPlayed()
        {
            Assert.That(ScreenNavigation.OnBack(At(ScreenRoute.Gameplay, FlowScreen.Playing)), Is.EqualTo(BackAction.AskLeave));
            Assert.That(ScreenNavigation.OnBack(At(ScreenRoute.Gameplay, FlowScreen.Start)), Is.EqualTo(BackAction.LeaveLevel));
            Assert.That(ScreenNavigation.OnBack(At(ScreenRoute.Gameplay, FlowScreen.Won)), Is.EqualTo(BackAction.LeaveLevel));
            Assert.That(ScreenNavigation.OnBack(At(ScreenRoute.Gameplay, FlowScreen.Stuck)), Is.EqualTo(BackAction.LeaveLevel));
            Assert.That(ScreenNavigation.OnBack(At(ScreenRoute.Gameplay, FlowScreen.Playing, game: false)), Is.EqualTo(BackAction.None), "no level, nothing to leave");
        }

        // ---- Home ----

        static ThemeDefinition Theme(string id, string name, int unlockAfter, params string[] levels) =>
            new ThemeDefinition { ThemeId = id, Name = name, UnlockAfter = unlockAfter, LevelIds = levels };

        /// <summary>Two themes of three levels; the second opens after two of the first.</summary>
        static LevelCatalog Catalog(PlayerProgress progress)
        {
            string[] ids = { "a1", "a2", "a3", "b1", "b2", "b3" };
            var set = ThemeSet.Of(Theme("a", "Animals", 0, "a1", "a2", "a3"), Theme("b", "Boats", 2, "b1", "b2", "b3"));
            var layout = new ThemeLayout(set, ids);
            return new LevelCatalog(ids.Select(i => new LevelInfo(i, i[0].ToString(), "Level " + i.ToUpperInvariant())).ToList(), progress, layout);
        }

        [Test]
        public void ANewPlayerIsOfferedPlayOnTheFirstLevel()
        {
            HomeSummary s = HomeSummary.For(Catalog(new PlayerProgress()));
            Assert.That((s.CompletedLevels, s.TotalLevels, s.OpenThemes, s.ThemeCount), Is.EqualTo((0, 6, 1, 2)));
            Assert.That(s.IsNewPlayer, Is.True);
            Assert.That(s.PlayLabel, Is.EqualTo("Play"));
            Assert.That(s.ContinueIndex, Is.EqualTo(0));
            Assert.That(s.ContinueTitle, Is.EqualTo("Animals · 1/3 · Level A1"));
            Assert.That(s.ProgressLine, Is.EqualTo("0/6 levels · 1/2 themes open"));
        }

        [Test]
        public void APlayerWithProgressContinuesWhereTheyWere()
        {
            var progress = new PlayerProgress();
            LevelCatalog catalog = Catalog(progress);
            catalog.Complete(0);
            catalog.Complete(1); // opens Boats; the next level to play is A3
            HomeSummary s = HomeSummary.For(catalog);
            Assert.That((s.CompletedLevels, s.OpenThemes), Is.EqualTo((2, 2)));
            Assert.That(s.IsNewPlayer, Is.False);
            Assert.That(s.PlayLabel, Is.EqualTo("Continue"));
            Assert.That(s.ContinueIndex, Is.EqualTo(catalog.ResumeIndex));
            Assert.That(s.ContinueTitle, Is.EqualTo("Animals · 3/3 · Level A3"));
            Assert.That(s.ProgressLine, Is.EqualTo("2/6 levels · 2/2 themes open"));

            // The player chose Boats' first level: Continue opens it (the last open level they were on).
            Assert.That(catalog.Select(catalog.IndexOf("b1")), Is.True);
            s = HomeSummary.For(catalog);
            Assert.That(s.ContinueIndex, Is.EqualTo(catalog.IndexOf("b1")));
            Assert.That(s.ContinueTitle, Is.EqualTo("Boats · 1/3 · Level B1"));
        }

        [Test]
        public void ContinueNeverOpensALockedLevel()
        {
            // A save naming a locked level (edited, or from another version): Continue opens the first one to play.
            LevelCatalog catalog = Catalog(new PlayerProgress { SelectedLevelId = "b3" });
            HomeSummary s = HomeSummary.For(catalog);
            Assert.That(catalog.IsUnlocked(catalog.IndexOf("b3")), Is.False);
            Assert.That(s.ContinueIndex, Is.EqualTo(0));
            Assert.That(catalog.IsUnlocked(s.ContinueIndex), Is.True);
            Assert.That(s.IsNewPlayer, Is.False, "a choice was saved");
            Assert.That(s.PlayLabel, Is.EqualTo("Continue"));
        }

        [Test]
        public void HomeShowsTheShippedGameAndAnEmptyOne()
        {
            LevelCatalog game = LevelCatalog.For(TestLevels.Content, new PlayerProgress(), TestLevels.Themes);
            HomeSummary s = HomeSummary.For(game);
            Assert.That(s.ThemeCount, Is.EqualTo(game.Layout.ThemeCount));
            Assert.That(s.TotalLevels, Is.EqualTo(Enumerable.Range(0, game.Layout.ThemeCount).Sum(t => game.Layout.LevelsOf(t).Count)));
            Assert.That(s.OpenThemes, Is.EqualTo(1), "a new player has the first theme");
            Assert.That(s.ContinueIndex, Is.EqualTo(game.ResumeIndex));
            Assert.That(s.ContinueTitle, Does.StartWith(game.Layout.Theme(0).Name + " · 1/"));

            HomeSummary empty = HomeSummary.For(null);
            Assert.That((empty.TotalLevels, empty.ContinueIndex, empty.ContinueTitle), Is.EqualTo((0, -1, "")));
        }

        [Test]
        public void WithoutThemesHomeCountsTheOneListOfLevels()
        {
            var catalog = new LevelCatalog(new[] { "x", "y", "z" }.Select(i => new LevelInfo(i, "", i.ToUpperInvariant())).ToList(), new PlayerProgress());
            catalog.Complete(0);
            HomeSummary s = HomeSummary.For(catalog);
            Assert.That((s.CompletedLevels, s.TotalLevels, s.ThemeCount), Is.EqualTo((1, 3, 0)));
            Assert.That(s.ProgressLine, Is.EqualTo("1/3 levels"));
            Assert.That(s.ContinueTitle, Is.EqualTo("Y"));
        }
    }
}
