using System;
using System.Collections.Generic;
using CubeHaul.Gameplay.Progress;

namespace CubeHaul.Gameplay.Flow
{
    /// <summary>
    /// The game's screens (Task 30, docs/NAVIGATION.md): Home → Themes → Levels (→ a level's Difficulties) → Gameplay,
    /// whose result is the won or stuck panel (<see cref="FlowScreen"/>). Settings opens over any of them. Home also leads
    /// to the Garage (Task 41, docs/GARAGE.md), the Achievements (Task 53, docs/ACHIEVEMENTS.md), the weekly tasks (Task 54, docs/WEEKLY.md), the Endless page (Task 55, docs/ENDLESS.md) and the Gallery of finished
    /// pictures (Task 57, docs/GALLERY.md).
    /// </summary>
    public enum ScreenRoute
    {
        Home,
        Themes,
        Levels,
        Difficulties,
        Gameplay,
        Settings,
        Garage,
        Gallery,
        Achievements,
        Weekly,
        Endless,
    }

    /// <summary>What the back key (Escape, Android's back) does, decided by <see cref="ScreenNavigation.OnBack"/>.</summary>
    public enum BackAction
    {
        /// <summary>Nothing (Home has nowhere to go back to).</summary>
        None,
        /// <summary>The leave dialog closes: the player stays in the level.</summary>
        CloseLeaveDialog,
        /// <summary>The settings close.</summary>
        CloseSettings,
        /// <summary>The menu goes one page back: a level's difficulties → its theme's levels → the themes.</summary>
        MenuBack,
        /// <summary>From the theme cards to Home.</summary>
        MenuToHome,
        /// <summary>From the theme cards back to the level under them (a scene without Home).</summary>
        MenuToGame,
        /// <summary>Leaving a level being played: ask first ("Leave this level?").</summary>
        AskLeave,
        /// <summary>Leaving a level not being played (its start screen, a result panel): to its theme's levels, or Home.</summary>
        LeaveLevel,
        /// <summary>The garage's purchase question closes: nothing is bought (Task 41).</summary>
        CloseGarageConfirm,
        /// <summary>From the garage to Home (Task 41).</summary>
        GarageToHome,
        /// <summary>The achievements close: Home is under them (Task 53).</summary>
        CloseAchievements,
        /// <summary>The weekly tasks close: Home is under them (Task 54).</summary>
        CloseWeekly,
        /// <summary>The Endless page closes: Home is under it (Task 55).</summary>
        CloseEndless,
        /// <summary>The gallery's opened picture closes: the list is under it (Task 57).</summary>
        CloseGalleryCard,
        /// <summary>The gallery closes: Home is under it (Task 57).</summary>
        CloseGallery,
    }

    /// <summary>What is showing, for <see cref="ScreenNavigation.OnBack"/>.</summary>
    public readonly struct NavigationState
    {
        public NavigationState(ScreenRoute screen, FlowScreen flow, bool settingsOpen = false, bool leaveDialogOpen = false,
            bool hasHome = true, bool hasGame = true, bool garageConfirmOpen = false, bool galleryCardOpen = false)
        {
            GalleryCardOpen = galleryCardOpen;
            GarageConfirmOpen = garageConfirmOpen;
            Screen = screen;
            Flow = flow;
            SettingsOpen = settingsOpen;
            LeaveDialogOpen = leaveDialogOpen;
            HasHome = hasHome;
            HasGame = hasGame;
        }

        /// <summary>The page showing (Home, Themes, Levels, Difficulties) or Gameplay when no menu is over the game.</summary>
        public ScreenRoute Screen { get; }
        /// <summary>The level's own screen under the menus: start, playing, won, stuck.</summary>
        public FlowScreen Flow { get; }
        public bool SettingsOpen { get; }
        public bool LeaveDialogOpen { get; }
        /// <summary>The scene has a Home screen (the game scene; tests compose scenes without one).</summary>
        public bool HasHome { get; }
        /// <summary>A level is loaded under the menus.</summary>
        public bool HasGame { get; }
        /// <summary>The garage's purchase question is open (Task 41).</summary>
        public bool GarageConfirmOpen { get; }
        /// <summary>A picture is opened in the gallery (Task 57).</summary>
        public bool GalleryCardOpen { get; }
    }

    /// <summary>
    /// The navigation rules (Task 30, docs/NAVIGATION.md), engine-free: where each screen goes back to, which routes
    /// exist yet, and when leaving a level needs the player's yes. The UI (ScreenFlowController) does what these say.
    /// </summary>
    public static class ScreenNavigation
    {
        /// <summary>Whether a route is built; nothing may lead to one that is not. Since the Gallery (Task 57) all are.</summary>
        public static bool IsAvailable(ScreenRoute route) => Enum.IsDefined(typeof(ScreenRoute), route);

        /// <summary>The screen a route goes back to; Home for Home, the Garage, the Achievements, the weekly tasks, the Endless page and the Gallery.</summary>
        public static ScreenRoute Parent(ScreenRoute route)
        {
            switch (route)
            {
                case ScreenRoute.Levels: return ScreenRoute.Themes;
                case ScreenRoute.Difficulties: return ScreenRoute.Levels;
                case ScreenRoute.Gameplay: return ScreenRoute.Levels;
                default: return ScreenRoute.Home;
            }
        }

        /// <summary>
        /// Leaving needs a yes only in a level being played: the start screen has nothing to lose and a result panel is
        /// already saved. A boss between two stages (Task 50) is still being played: leaving loses the stages cleared.
        /// </summary>
        public static bool NeedsLeaveConfirm(FlowScreen flow) => flow == FlowScreen.Playing || flow == FlowScreen.StageCleared;

        /// <summary>
        /// The back key, topmost first: the leave dialog, then the settings, then the garage's purchase question, then
        /// the menu page, the garage, the achievements, the weekly tasks, the Endless page or the gallery (its opened picture first), then the level. Home does nothing (the game does not close itself).
        /// </summary>
        public static BackAction OnBack(NavigationState s)
        {
            if (s.LeaveDialogOpen) return BackAction.CloseLeaveDialog;
            if (s.SettingsOpen) return BackAction.CloseSettings;
            switch (s.Screen)
            {
                case ScreenRoute.Difficulties:
                case ScreenRoute.Levels:
                    return BackAction.MenuBack;
                case ScreenRoute.Garage:
                    return s.GarageConfirmOpen ? BackAction.CloseGarageConfirm : BackAction.GarageToHome;
                case ScreenRoute.Achievements:
                    return BackAction.CloseAchievements;
                case ScreenRoute.Weekly:
                    return BackAction.CloseWeekly;
                case ScreenRoute.Endless:
                    return BackAction.CloseEndless;
                case ScreenRoute.Gallery:
                    return s.GalleryCardOpen ? BackAction.CloseGalleryCard : BackAction.CloseGallery;
                case ScreenRoute.Themes:
                    return s.HasHome ? BackAction.MenuToHome : s.HasGame ? BackAction.MenuToGame : BackAction.None;
                case ScreenRoute.Gameplay:
                    if (!s.HasGame) return BackAction.None;
                    return NeedsLeaveConfirm(s.Flow) ? BackAction.AskLeave : BackAction.LeaveLevel;
                default:
                    return BackAction.None;
            }
        }
    }

    /// <summary>
    /// What Home shows (Task 30): the progress (levels won, themes open) and what Play / Continue opens: the level the
    /// game would resume on (<see cref="LevelCatalog.ResumeIndex"/>, the last open level the player was on). Engine-free.
    /// </summary>
    public sealed class HomeSummary
    {
        HomeSummary() { }

        public int CompletedLevels { get; private set; }
        public int TotalLevels { get; private set; }
        /// <summary>Themes open and themes with levels; 0 and 0 without themes.</summary>
        public int OpenThemes { get; private set; }
        public int ThemeCount { get; private set; }
        /// <summary>The level Play / Continue opens, or -1 with no levels.</summary>
        public int ContinueIndex { get; private set; } = -1;
        /// <summary>No level won and none chosen yet: the button says Play.</summary>
        public bool IsNewPlayer { get; private set; }
        /// <summary>"Animals · 3/24 · Frog" (theme, place in it, name), or the level's name without themes.</summary>
        public string ContinueTitle { get; private set; } = "";

        public string PlayLabel => IsNewPlayer ? "Play" : "Continue";

        /// <summary>"12/146 levels · 3/6 themes open", or "12/146 levels" without themes.</summary>
        public string ProgressLine =>
            ThemeCount > 0 ? $"{CompletedLevels}/{TotalLevels} levels · {OpenThemes}/{ThemeCount} themes open" : $"{CompletedLevels}/{TotalLevels} levels";

        public static HomeSummary For(LevelCatalog catalog)
        {
            var s = new HomeSummary();
            if (catalog == null || catalog.Count == 0) return s;
            var layout = catalog.Layout;
            if (layout != null)
            {
                for (int t = 0; t < layout.ThemeCount; t++)
                {
                    IReadOnlyList<int> levels = layout.LevelsOf(t);
                    if (levels.Count == 0) continue;
                    s.ThemeCount++;
                    s.TotalLevels += levels.Count;
                    s.CompletedLevels += catalog.CompletedIn(t);
                    if (catalog.IsThemeUnlocked(t)) s.OpenThemes++;
                }
            }
            else
            {
                s.TotalLevels = catalog.Count;
                s.CompletedLevels = catalog.CompletedCount;
            }
            s.ContinueIndex = catalog.ResumeIndex;
            s.IsNewPlayer = s.CompletedLevels == 0 && string.IsNullOrEmpty(catalog.Progress.SelectedLevelId);
            if (s.ContinueIndex >= 0)
            {
                LevelCatalogEntry entry = catalog[s.ContinueIndex];
                int theme = catalog.ThemeOf(s.ContinueIndex);
                s.ContinueTitle = theme >= 0
                    ? $"{layout.Theme(theme).Name} · {layout.PositionOf(s.ContinueIndex) + 1}/{layout.LevelsOf(theme).Count} · {entry.Name}"
                    : entry.Name;
            }
            return s;
        }
    }
}
