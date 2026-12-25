using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using CubeHaul.Gameplay.Achievements;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using CubeHaul.UI;
using CubeHaul.UI.Menu;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CubeHaul.Tests.PlayMode
{
    /// <summary>
    /// Task 53 (docs/ACHIEVEMENTS.md) in the game scene: a win unlocks its achievements once, saved with the win and the
    /// coins, and says so; a retry and a replay give nothing; Home opens the page and the back key closes it; an older
    /// save has its own at once without a note; without the file there is no button. The save is a temporary file.
    /// </summary>
    public class AchievementSceneTests
    {
        const float Dt = 1 / 60f;
        GameSceneComposer.Composition scene;
        string dir;

        [SetUp]
        public void SetUp() => dir = Path.Combine(Path.GetTempPath(), "cubehaul-achievements-" + Guid.NewGuid().ToString("N"));

        [TearDown]
        public void TearDown()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        string SavePath => Path.Combine(dir, "progress.json");
        PlayerProgress Saved => ProgressCodec.Read(File.ReadAllText(SavePath)).Progress;

        /// <summary>Two cubes, one slot: red (column 1) then blue wins.</summary>
        static string Small(string id) => @"{
  ""schemaVersion"": 1, ""levelId"": """ + id + @""", ""themeId"": ""default"", ""name"": ""Small"",
  ""picture"": { ""width"": 1, ""height"": 2, ""palette"": [""#e8424f"", ""#3fb6f2""], ""cells"": [1, 0] },
  ""edges"": ""bottom"", ""slotCount"": 1,
  ""tray"": { ""columns"": [ [ { ""id"": 0, ""color"": 1, ""count"": 1 } ], [ { ""id"": 1, ""color"": 0, ""count"": 1 } ] ] }
}";

        static AchievementCatalog Three() => new AchievementCatalog(new[]
        {
            new AchievementDefinition("one", 1, "First", "Win a level.", AchievementKind.Levels, 1, 10),
            new AchievementDefinition("clean", 1, "Clean", "Win with 3 stars.", AchievementKind.PerfectLevels, 1, 5),
            new AchievementDefinition("two", 1, "Second", "Win 2 levels.", AchievementKind.Levels, 2, 20),
        });

        GameSessionDriver Launch(bool achievements = true)
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            driver.UseLevels(LevelRepository.Load(new[]
            {
                new LevelSource("level-01-small-a.level.json", Small("small-a")),
                new LevelSource("level-02-small-b.level.json", Small("small-b")),
            }).ThrowIfErrors());
            driver.UseProgressFile(SavePath);
            driver.EconomyEnabled = true;
            if (achievements) driver.UseAchievements(Three());
            scene.Home.ShowOnStart = true;
            scene.Navigation.ReadBackKey = false;
            return driver;
        }

        void Win(GameSessionDriver driver)
        {
            Assert.That(scene.PlayArea.TapColumn(1, "test"), Is.GreaterThanOrEqualTo(0), "red");
            for (int f = 0; f < 3000 && !driver.Session.Game.State.CanTap(0); f++) driver.Frame(Dt);
            Assert.That(scene.PlayArea.TapColumn(0, "test"), Is.GreaterThanOrEqualTo(0), "blue");
            for (int f = 0; f < 5000 && driver.Screen != FlowScreen.Won; f++) driver.Frame(Dt);
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won));
        }

        static Button Pressed(RectTransform control)
        {
            Vector2 at = RectTransformUtility.WorldToScreenPoint(null, control.TransformPoint(control.rect.center));
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = at }, hits);
            return hits.Count > 0 ? hits[0].gameObject.GetComponentInParent<Button>() : null;
        }

        [UnityTest]
        public IEnumerator AWinUnlocksOnceSavesWithTheCoinsAndSaysSo()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            yield return null;
            AchievementsView view = scene.Home.Achievements;
            int coins = driver.Coins, unlocked = 0;
            driver.AchievementsUnlocked += list => unlocked += list.Count;
            scene.Home.Hide();
            Assert.That(driver.OpenLevel("small-a", false), Is.True);
            Assert.That(driver.Restart(), Is.True, "a try given up");
            Assert.That((unlocked, view.ToastShowing), Is.EqualTo((0, false)));

            Win(driver);
            Assert.That((unlocked, Saved.Achievements.IsUnlocked("one"), Saved.Achievements.IsUnlocked("clean"), Saved.Achievements.IsUnlocked("two")), Is.EqualTo((2, true, true, false)));
            Assert.That(driver.Coins, Is.EqualTo(coins + driver.LastReward.Coins + 15));
            Assert.That(Saved.Wallet.Balance, Is.EqualTo(driver.Coins), "one save has it all");
            Assert.That((view.ToastShowing, view.ToastLine.text), Is.EqualTo((true, "First · +10 coins")));
            Assert.That(view.ToastLine.raycastTarget, Is.False);
            yield return new WaitForSecondsRealtime(AchievementsView.ToastSeconds + 0.2f);
            Assert.That(view.ToastLine.text, Is.EqualTo("Clean · +5 coins"), "then the next");
            yield return new WaitForSecondsRealtime(AchievementsView.ToastSeconds + 0.2f);
            Assert.That(view.ToastShowing, Is.False);

            int after = driver.Coins;
            Assert.That(driver.OpenLevel("small-a", false), Is.True);
            Win(driver);
            Assert.That((unlocked, driver.Coins), Is.EqualTo((2, after)), "a replay gives nothing");
        }

        [UnityTest]
        public IEnumerator HomeOpensThePageAndTheBackKeyClosesIt()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            yield return null;
            scene.Home.Hide();
            driver.OpenLevel("small-a", false);
            Win(driver);
            scene.Home.Show();
            Button button = scene.Home.AchievementsButton;
            Assert.That(Pressed((RectTransform)button.transform), Is.SameAs(button), "a real tap reaches it");
            Assert.That(Pressed((RectTransform)scene.Home.GarageButton.transform), Is.SameAs(scene.Home.GarageButton), "and the garage beside it");
            button.onClick.Invoke();
            AchievementsView view = scene.Home.Achievements;
            yield return null;
            Assert.That((view.IsOpen, scene.Home.IsOpen, scene.Navigation.Current), Is.EqualTo((true, true, ScreenRoute.Achievements)));
            Assert.That(view.Summary.text, Is.EqualTo("2 of 3 unlocked"));
            Assert.That((view.Rows[0].State.text, view.Rows[2].State.text, view.Rows[2].Reward.text), Is.EqualTo(("Unlocked", "1 / 2", "+20 coins")));
            Assert.That(Pressed((RectTransform)view.BackButton.transform), Is.SameAs(view.BackButton));
            Assert.That(Pressed((RectTransform)scene.Home.PlayButton.transform), Is.Null, "Home under it takes no tap");
            Assert.That(scene.Navigation.HandleBack(), Is.EqualTo(BackAction.CloseAchievements));
            Assert.That((view.IsOpen, scene.Home.IsOpen), Is.EqualTo((false, true)));
        }

        [UnityTest]
        public IEnumerator AnOlderSaveHasItsOwnAtOnceWithoutANote()
        {
            var old = new PlayerProgress();
            old.MarkCompleted("small-a");
            old.MarkCompleted("small-b");
            Directory.CreateDirectory(dir);
            File.WriteAllText(SavePath, ProgressCodec.Write(old));
            yield return null;
            GameSessionDriver driver = Launch();
            yield return null;
            Assert.That((driver.Achievements.UnlockedCount, scene.Home.Achievements.ToastShowing), Is.EqualTo((2, false)), "both by levels, no stars were measured");
            Assert.That((Saved.Achievements.IsUnlocked("two"), Saved.Achievements.IsUnlocked("clean")), Is.EqualTo((true, false)));
            int coins = Saved.Wallet.Balance;
            driver = Launch();
            yield return null;
            Assert.That(driver.Coins, Is.EqualTo(coins), "opened again: nothing more");
        }

        [UnityTest]
        public IEnumerator WithoutTheFileThereIsNoButton()
        {
            yield return null;
            GameSessionDriver driver = Launch(achievements: false);
            yield return null;
            Assert.That((driver.Achievements, scene.Home.AchievementsButton.gameObject.activeSelf, scene.Home.OpenAchievements()), Is.EqualTo(((AchievementService)null, false, false)));
        }
    }
}
