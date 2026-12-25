using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using CubeHaul.Gameplay.Daily;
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
    /// Task 52 (docs/DAILY_GIFT.md) in the game scene: Home's gift card collects today's gift once and saves it with its
    /// coins, a second tap and a reopened game give nothing, the next day waits at midnight UTC, and with the economy off
    /// there is no card. The clock is the test's, the save a temporary file.
    /// </summary>
    public class DailyGiftSceneTests
    {
        GameSceneComposer.Composition scene;
        string dir;
        DateTime now;

        [SetUp]
        public void SetUp()
        {
            dir = Path.Combine(Path.GetTempPath(), "cubehaul-gift-" + Guid.NewGuid().ToString("N"));
            now = new DateTime(2026, 12, 31, 20, 0, 0, DateTimeKind.Utc);
        }

        [TearDown]
        public void TearDown()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        string SavePath => Path.Combine(dir, "progress.json");
        PlayerProgress Saved => ProgressCodec.Read(File.ReadAllText(SavePath)).Progress;

        GameSessionDriver Launch(bool economy = true)
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            driver.UseLevels(LevelRepository.LoadDirectory("Assets/_CubeHaul/Levels/Content").ThrowIfErrors());
            driver.UseProgressFile(SavePath);
            driver.EconomyEnabled = economy;
            driver.UseDaily(null, () => now);
            scene.Home.ShowOnStart = true;
            scene.Navigation.ReadBackKey = false;
            return driver;
        }

        static Button Pressed(RectTransform control)
        {
            Vector2 at = RectTransformUtility.WorldToScreenPoint(null, control.TransformPoint(control.rect.center));
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = at }, hits);
            return hits.Count > 0 ? hits[0].gameObject.GetComponentInParent<Button>() : null;
        }

        [UnityTest]
        public IEnumerator TheCardCollectsTodaysGiftOnceAndSavesIt()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            yield return null;
            DailyGiftCard card = scene.Home.GiftCard;
            int coins = driver.Coins, collected = 0;
            driver.GiftCollected += _ => collected++;
            Assert.That(card.gameObject.activeInHierarchy, Is.True);
            Assert.That((card.Title.text, card.Line.text, card.CollectLabel.text), Is.EqualTo(("Daily gift · 1 of 7", "Today: 10 coins", "Collect")));
            Assert.That(Pressed((RectTransform)card.CollectButton.transform), Is.SameAs(card.CollectButton), "a real tap reaches it");
            Assert.That(Saved.Gift.LastDay, Is.Null, "nothing is collected by itself");

            card.CollectButton.onClick.Invoke();
            card.CollectButton.onClick.Invoke(); // a double tap
            Assert.That((collected, driver.Coins), Is.EqualTo((1, coins + 10)));
            Assert.That((card.CollectButton.interactable, card.CollectLabel.text, card.Line.text), Is.EqualTo((false, "Collected", "Next: Jan 1, 00:00 UTC")));
            Assert.That((Saved.Gift.LastGrantId, Saved.Wallet.Balance), Is.EqualTo(("gift-2026-12-31", coins + 10)));

            // Closed and opened again the same day, then the clock turned back, then the new year.
            driver = Launch();
            yield return null;
            Assert.That((scene.Home.CollectGift(), driver.Coins), Is.EqualTo((false, coins + 10)));
            now = now.AddDays(-3);
            Assert.That((scene.Home.CollectGift(), driver.Coins), Is.EqualTo((false, coins + 10)));
            now = now.AddDays(3).AddHours(4);
            scene.Home.Refresh();
            Assert.That(scene.Home.GiftCard.Line.text, Is.EqualTo("Today: 15 coins"));
            Assert.That((scene.Home.CollectGift(), Saved.Wallet.Balance), Is.EqualTo((true, coins + 25)));

            scene.Home.Hide();
            now = now.AddDays(1);
            Assert.That(scene.Home.CollectGift(), Is.False, "only from Home");
        }

        [UnityTest]
        public IEnumerator WithTheEconomyOffThereIsNoCard()
        {
            GameSessionDriver driver = Launch(economy: false);
            yield return null;
            Assert.That(scene.Home.IsOpen, Is.True);
            Assert.That(scene.Home.GiftCard.gameObject.activeSelf, Is.False);
            Assert.That((scene.Home.CollectGift(), driver.Coins), Is.EqualTo((false, 0)));
        }
    }
}
