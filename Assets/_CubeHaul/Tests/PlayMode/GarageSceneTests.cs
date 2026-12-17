using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Flow;
using CubeHaul.Gameplay.Garage;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Trucks;
using CubeHaul.Levels;
using CubeHaul.Presentation.Session;
using CubeHaul.Presentation.Trucks;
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
    /// Task 41 acceptance (docs/GARAGE.md), in the game scene: the garage from Home on first use (the default truck in
    /// use, the rest locked with their condition and price), too few coins, a purchase asked first and paid once (a
    /// double tap pays nothing more), Use as a separate step, the choice kept when the game opens again, the back key and
    /// Back to Home, a save that fails (coins and skin stay together and are saved later), the 3D preview on a layer and
    /// camera of its own that takes nothing from the game, the player's skin over a theme's truck at a safe boundary, and
    /// a skin that changes no rule. The save is a temporary file (or a storage that can fail).
    /// </summary>
    public class GarageSceneTests
    {
        const float Dt = 1 / 60f;

        GameSceneComposer.Composition scene;
        readonly List<GameObject> extra = new List<GameObject>();
        string dir;

        [SetUp]
        public void SetUp() => dir = Path.Combine(Path.GetTempPath(), "cubehaul-garage-" + Guid.NewGuid().ToString("N"));

        [TearDown]
        public void TearDown()
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = null;
            foreach (GameObject go in extra) if (go != null) UnityEngine.Object.DestroyImmediate(go);
            extra.Clear();
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        string SavePath => Path.Combine(dir, "progress.json");
        string SavedText => File.Exists(SavePath) ? File.ReadAllText(SavePath) : "";

        static string OneSlot(string id) => @"{
  ""schemaVersion"": 1, ""levelId"": """ + id + @""", ""themeId"": ""default"", ""name"": ""One slot"",
  ""picture"": { ""width"": 1, ""height"": 2, ""palette"": [""#e8424f"", ""#3fb6f2""], ""cells"": [1, 0] },
  ""edges"": ""bottom"", ""slotCount"": 1,
  ""tray"": { ""columns"": [ [ { ""id"": 0, ""color"": 1, ""count"": 1 } ], [ { ""id"": 1, ""color"": 0, ""count"": 1 } ] ] }
}";

        /// <summary>The game scene as it opens (on Home), its save in a file, or in <paramref name="storage"/>.</summary>
        GameSessionDriver Launch(bool economy = true, IProgressStorage storage = null)
        {
            if (scene != null) UnityEngine.Object.DestroyImmediate(scene.Root);
            scene = GameSceneComposer.Compose();
            GameSessionDriver driver = scene.Session;
            driver.PlayOnStart = false;
            driver.enabled = false;
            scene.Trucks.AutoStep = false;
            driver.UseLevels(LevelRepository.Load(new[]
            {
                new LevelSource("level-01-garage-a.level.json", OneSlot("garage-a")),
                new LevelSource("level-02-garage-b.level.json", OneSlot("garage-b")),
            }).ThrowIfErrors());
            if (storage != null) driver.UseProgressStorage(storage);
            else driver.UseProgressFile(SavePath);
            driver.EconomyEnabled = economy;
            scene.Home.ShowOnStart = true;
            scene.Navigation.ReadBackKey = false;
            return driver;
        }

        /// <summary>The player has exactly these coins (the economy opened for them first).</summary>
        static void SetCoins(GameSessionDriver driver, int coins)
        {
            Assert.That(driver.Economy, Is.Not.Null, "opened first");
            driver.Progress.Wallet = Wallet.Restore(coins, 0, true, null);
        }

        /// <summary>Home's Garage button, tapped.</summary>
        GarageView OpenGarage()
        {
            HomeView home = scene.Home;
            Assert.That(home.IsOpen, Is.True, "on Home");
            Assert.That(home.GarageButton.gameObject.activeInHierarchy, Is.True);
            home.GarageButton.onClick.Invoke();
            GarageView garage = scene.Garage;
            Assert.That(garage.IsOpen, Is.True);
            Assert.That(home.IsOpen, Is.False);
            return garage;
        }

        static Button Pressed(RectTransform control)
        {
            Vector2 at = RectTransformUtility.WorldToScreenPoint(null, control.TransformPoint(control.rect.center));
            var hits = new List<RaycastResult>();
            EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = at }, hits);
            return hits.Count > 0 ? hits[0].gameObject.GetComponentInParent<Button>() : null;
        }

        static Rect Bounds(RectTransform r)
        {
            var c = new Vector3[4];
            r.GetWorldCorners(c);
            return new Rect(c[0].x, c[0].y, c[2].x - c[0].x, c[2].y - c[0].y);
        }

        static int Charges(GameSessionDriver driver, string skinId) =>
            driver.Economy.Journal.Count(t => t.Subject == GarageService.SubjectOf(driver.SkinCatalog.Find(skinId)));

        int Tap(int col) => scene.PlayArea.TapColumn(col, "test");

        // ---- First use ----

        [UnityTest]
        public IEnumerator OnFirstUseTheGarageOpensFromHomeOnTheDefaultTruck()
        {
            yield return null; // the scene of the test before is gone, with its EventSystem
            GameSessionDriver driver = Launch();
            SetCoins(driver, 0);
            yield return null;
            Assert.That(Pressed((RectTransform)scene.Home.GarageButton.transform), Is.SameAs(scene.Home.GarageButton), "Home's Garage button takes a real tap");
            string before = SavedText;
            GarageView garage = OpenGarage();
            yield return null;

            Assert.That(scene.Navigation.Current, Is.EqualTo(ScreenRoute.Garage));
            Assert.That(driver.Paused, Is.True, "the game waits under the garage");
            Assert.That(garage.Title.text, Is.EqualTo("Garage"));
            Assert.That(garage.Balance.text, Is.EqualTo("0 coins"));
            Assert.That(garage.SelectedId, Is.EqualTo("classic"), "opens on the truck in use");
            Assert.That(garage.CardViews.Select(c => c.Id), Is.EqualTo(new[] { "classic", "mini", "retro", "offroad", "electric", "hauler" }));
            Assert.That(garage.CardOf("classic").Badge.text, Is.EqualTo("In use"));
            foreach (string id in new[] { "mini", "retro", "offroad", "electric", "hauler" })
                Assert.That(garage.CardOf(id).Badge.text, Is.EqualTo("Locked"), id);
            Assert.That(garage.CardOf("mini").Line.text, Is.EqualTo("150 coins"), "its price");
            Assert.That(garage.CardOf("retro").Line.text, Is.EqualTo("Complete 10 levels\n0/10"), "its condition");
            Assert.That(garage.SkinName.text, Is.EqualTo("Classic Pickup"));
            Assert.That(garage.ActionLabel.text, Is.EqualTo("In use"));
            Assert.That(garage.ActionButton.interactable, Is.False);
            Assert.That(garage.StatusLine.text, Is.EqualTo("Your trucks drive this one."), "not \"In use\" twice");
            // The layout: the cards along the bottom, the preview block above them and under the title, never over them.
            Assert.That(garage.PreviewSize, Is.InRange(150f, 300f));
            float cardsTop = garage.CardViews.Max(c => Bounds((RectTransform)c.Button.transform).yMax);
            Assert.That(Bounds(garage.Message.rectTransform).yMin, Is.GreaterThanOrEqualTo(cardsTop - 0.01f), "the message above the cards");
            Assert.That(Bounds((RectTransform)garage.PreviewImage.transform.parent).yMax, Is.LessThanOrEqualTo(Bounds(garage.Title.rectTransform).yMin + 0.01f), "the preview under the title");
            Assert.That(Pressed((RectTransform)garage.BackButton.transform), Is.SameAs(garage.BackButton), "Back takes a real tap");
            Assert.That(SavedText, Is.EqualTo(before), "opening the garage writes nothing");

            // The preview: its own camera, layer and picture, a truck of its own, nothing from the game.
            TruckPreview preview = scene.TruckPreview;
            int layer = TruckPreview.Layer;
            Assert.That(LayerMask.LayerToName(layer), Is.EqualTo(TruckPreview.LayerName), "the project has the layer (Tags and Layers)");
            Assert.That(preview.IsShowing, Is.True);
            Assert.That(preview.ShownModel, Is.EqualTo(TruckModels.Classic));
            Assert.That(preview.Camera.enabled, Is.True);
            Assert.That(preview.Camera.cullingMask, Is.EqualTo(1 << layer), "it sees only its stage");
            Assert.That(preview.Camera.targetTexture, Is.SameAs(preview.Texture));
            Assert.That(garage.PreviewImage.texture, Is.SameAs(preview.Texture));
            Assert.That(scene.Camera.cullingMask & (1 << layer), Is.EqualTo(0), "the game's camera never draws the preview");
            Assert.That(preview.Truck.GetComponentsInChildren<Transform>(true).All(t => t.gameObject.layer == layer), Is.True, "every part on the preview's layer");
            Assert.That(preview.Truck.transform.position.y, Is.LessThan(-1000), "far from the board");
            Assert.That(driver.Session, Is.Null, "no level was loaded for it");
            Assert.That(scene.Trucks.ActiveCount, Is.EqualTo(0), "no truck from the pool");
            Assert.That(scene.Trucks.Prefab, Is.Null, "the game's truck is untouched");
        }

        [UnityTest]
        public IEnumerator TooFewCoinsBuyNothing()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            SetCoins(driver, 100);
            yield return null;
            GarageView garage = OpenGarage();
            string before = SavedText;

            Assert.That(garage.Select("mini"), Is.True);
            Assert.That(scene.TruckPreview.ShownModel, Is.EqualTo(TruckModels.Mini), "a locked truck can be looked at");
            Assert.That(garage.ActionLabel.text, Is.EqualTo("Not enough coins"));
            Assert.That(garage.ActionButton.interactable, Is.False);
            Assert.That(garage.StatusLine.text, Is.EqualTo("150 coins · you have 100"));
            Assert.That(garage.Act(), Is.False);
            Assert.That(garage.ConfirmOpen, Is.False, "nothing to ask");
            Assert.That((driver.Coins, Charges(driver, "mini"), driver.Garage.IsOwned("mini"), SavedText), Is.EqualTo((100, 0, false, before)));

            // The economy off (classic play): a coin skin is not on sale at all.
            driver = Launch(economy: false);
            yield return null;
            garage = OpenGarage();
            Assert.That(garage.Balance.gameObject.activeSelf, Is.False, "no coins shown");
            garage.Select("mini");
            Assert.That(garage.ActionLabel.text, Is.EqualTo("Not on sale"));
            Assert.That(garage.Act(), Is.False);
        }

        // ---- Unlocking and choosing ----

        [UnityTest]
        public IEnumerator APurchaseIsAskedFirstAndADoubleTapPaysOnce()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            SetCoins(driver, 400);
            yield return null;
            GarageView garage = OpenGarage();
            garage.Select("mini");
            Assert.That(garage.ActionLabel.text, Is.EqualTo("Unlock · 150"));
            string before = SavedText;

            // The question first: nothing paid yet. A second tap on the button opens nothing more.
            garage.ActionButton.onClick.Invoke();
            Assert.That(garage.ConfirmOpen, Is.True);
            Assert.That(garage.DialogTitle.text, Is.EqualTo("Unlock City Mini?"));
            Assert.That(garage.DialogBody.text, Is.EqualTo("This spends 150 of your 400 coins."));
            Assert.That(garage.Act(), Is.False, "the question is open");
            Assert.That(scene.Navigation.Current, Is.EqualTo(ScreenRoute.Garage));
            Assert.That((driver.Coins, SavedText), Is.EqualTo((400, before)), "asking pays nothing");
            // A finger reaches the question once it is drawn: the UI raycast skips graphics the canvas has not drawn yet.
            yield return null;
            Assert.That(Pressed((RectTransform)garage.ConfirmButton.transform), Is.SameAs(garage.ConfirmButton), "the question takes the taps");
            Assert.That(Pressed((RectTransform)garage.CardOf("electric").Button.transform), Is.Not.SameAs(garage.CardOf("electric").Button), "nothing under it does");

            // Yes, twice (a double tap): paid once, unlocked, saved with the coins; not chosen.
            garage.ConfirmButton.onClick.Invoke();
            garage.ConfirmButton.onClick.Invoke();
            Assert.That(garage.ConfirmPurchase(), Is.Null, "nothing left to confirm");
            Assert.That(driver.Coins, Is.EqualTo(250));
            Assert.That(Charges(driver, "mini"), Is.EqualTo(1), "one charge");
            Assert.That(garage.Checkout.Purchases, Is.EqualTo(1));
            Assert.That(driver.Garage.IsOwned("mini"), Is.True);
            Assert.That(driver.EquippedSkin.Id, Is.EqualTo("classic"), "unlocking does not choose it");
            StringAssert.Contains("\"ownedSkinIds\": [\"mini\"]", SavedText);
            StringAssert.Contains("\"balance\": 250", SavedText);
            Assert.That(garage.Message.text, Is.EqualTo("City Mini unlocked. Saved on this device."));
            Assert.That(garage.CardOf("mini").Badge.text, Is.EqualTo("Owned"));
            Assert.That(garage.ActionLabel.text, Is.EqualTo("Use"));
            Assert.That(garage.Balance.text, Is.EqualTo("250 coins"));

            // No: nothing paid.
            SetCoins(driver, 500);
            garage.Select("electric");
            Assert.That(garage.Act(), Is.True);
            garage.CancelButton.onClick.Invoke();
            Assert.That(garage.ConfirmOpen, Is.False);
            Assert.That((driver.Coins, driver.Garage.IsOwned("electric"), Charges(driver, "electric")), Is.EqualTo((500, false, 0)));
        }

        [UnityTest]
        public IEnumerator UseIsItsOwnStepAndTheChoiceIsThereWhenTheGameOpensAgain()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            SetCoins(driver, 400);
            yield return null;
            GarageView garage = OpenGarage();
            int changed = 0;
            driver.SkinChanged += _ => changed++;

            // A skin not owned cannot be used.
            garage.Select("electric");
            Assert.That(driver.TryEquipSkin("electric"), Is.EqualTo(SkinRefusal.NotOwned));
            Assert.That(driver.EquippedSkin.Id, Is.EqualTo("classic"));

            garage.Select("mini");
            garage.Act();
            garage.ConfirmPurchase();
            Assert.That(changed, Is.EqualTo(1), "unlocked");
            Assert.That(garage.Act(), Is.True, "Use");
            Assert.That(driver.EquippedSkin.Id, Is.EqualTo("mini"));
            Assert.That(changed, Is.EqualTo(2));
            StringAssert.Contains("\"selectedSkinId\": \"mini\"", SavedText);
            Assert.That(garage.CardOf("mini").Badge.text, Is.EqualTo("In use"));
            Assert.That(garage.CardOf("classic").Badge.text, Is.EqualTo("Owned"));
            Assert.That(garage.ActionLabel.text, Is.EqualTo("In use"));
            Assert.That(garage.Act(), Is.False, "the truck in use: nothing to do");
            Assert.That(changed, Is.EqualTo(2));

            // Back to Home; the game closed and opened again: the same truck.
            garage.BackButton.onClick.Invoke();
            Assert.That(scene.Home.IsOpen, Is.True);
            driver = Launch();
            yield return null;
            Assert.That(driver.EquippedSkin.Id, Is.EqualTo("mini"));
            garage = OpenGarage();
            Assert.That(garage.SelectedId, Is.EqualTo("mini"));
            Assert.That(garage.CardOf("mini").Badge.text, Is.EqualTo("In use"));
            Assert.That(scene.TruckPreview.ShownModel, Is.EqualTo(TruckModels.Mini));
            Assert.That(driver.Coins, Is.EqualTo(250), "paid once, kept");

            // The default truck can always be chosen again.
            garage.Select("classic");
            Assert.That(garage.Act(), Is.True);
            Assert.That(driver.EquippedSkin.Id, Is.EqualTo("classic"));
        }

        [UnityTest]
        public IEnumerator BackGoesHomeAndTheBackKeyClosesTheQuestionFirst()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            SetCoins(driver, 400);
            yield return null;
            GarageView garage = OpenGarage();
            garage.Select("mini");
            garage.Act();
            Assert.That(garage.ConfirmOpen, Is.True);

            Assert.That(scene.Navigation.HandleBack(), Is.EqualTo(BackAction.CloseGarageConfirm));
            Assert.That(garage.ConfirmOpen, Is.False);
            Assert.That(garage.IsOpen, Is.True, "still in the garage");
            Assert.That((driver.Coins, driver.Garage.IsOwned("mini")), Is.EqualTo((400, false)), "nothing bought");
            Assert.That(garage.ConfirmPurchase(), Is.Null);

            Assert.That(scene.Navigation.HandleBack(), Is.EqualTo(BackAction.GarageToHome));
            Assert.That(garage.IsOpen, Is.False);
            Assert.That(scene.Home.IsOpen, Is.True);
            Assert.That(scene.Navigation.Current, Is.EqualTo(ScreenRoute.Home));
            Assert.That(driver.Paused, Is.True, "Home: the game still waits");
            TruckPreview preview = scene.TruckPreview;
            Assert.That((preview.IsShowing, preview.Texture == null, preview.Camera.enabled), Is.EqualTo((false, true, false)), "the preview is gone");
            yield return null;
            Assert.That(preview.Truck == null, Is.True, "its truck destroyed");

            // Back again from Home: nothing (Home stays). The garage opens again as before.
            Assert.That(scene.Navigation.HandleBack(), Is.EqualTo(BackAction.None));
            garage = OpenGarage();
            Assert.That(scene.TruckPreview.IsShowing, Is.True);
            garage.BackButton.onClick.Invoke();
            Assert.That(scene.Home.IsOpen, Is.True);
        }

        // ---- A save that fails ----

        /// <summary>A save in memory whose writes can be made to fail like a full disk.</summary>
        sealed class FailingStorage : IProgressStorage
        {
            readonly MemoryProgressStorage inner = new MemoryProgressStorage();
            public bool Fail;
            public int Failures;
            public string Main => inner.Main;
            public string ReadMain() => inner.ReadMain();
            public string ReadBackup() => inner.ReadBackup();
            public string ReadTemp() => inner.ReadTemp();
            public void KeepAside(string text) => inner.KeepAside(text);

            public void Write(string text, Func<string, bool> isUsable)
            {
                if (Fail)
                {
                    Failures++;
                    throw new IOException("Disk full (test)");
                }
                inner.Write(text, isUsable);
            }
        }

        [UnityTest]
        public IEnumerator AFailedSaveKeepsTheCoinsAndTheSkinTogetherAndSavesThemLater()
        {
            yield return null;
            var storage = new FailingStorage();
            GameSessionDriver driver = Launch(storage: storage);
            SetCoins(driver, 400);
            yield return null;
            GarageView garage = OpenGarage();
            string before = storage.Main;
            storage.Fail = true;

            garage.Select("mini");
            garage.Act();
            garage.ConfirmButton.onClick.Invoke();
            garage.ConfirmButton.onClick.Invoke(); // a second tap while the save failed
            Assert.That(storage.Failures, Is.GreaterThan(0), "the save was tried");
            Assert.That(driver.LastSaveOk, Is.False);
            Assert.That(garage.Message.text, Is.EqualTo("City Mini unlocked. Not saved yet: the game will try again."));
            // In memory the coins and the skin go together: paid once, owned.
            Assert.That((driver.Coins, Charges(driver, "mini"), driver.Garage.IsOwned("mini")), Is.EqualTo((250, 1, true)));
            Assert.That(storage.Main, Is.EqualTo(before), "the last good save is untouched");
            // Used while the disk is still full: chosen in memory, said to be unsaved; no second charge.
            Assert.That(garage.Act(), Is.True, "Use");
            Assert.That(driver.EquippedSkin.Id, Is.EqualTo("mini"), "chosen in memory");
            Assert.That(garage.Message.text, Is.EqualTo("City Mini is your truck now. Not saved yet: the game will try again."));
            Assert.That((driver.Coins, Charges(driver, "mini")), Is.EqualTo((250, 1)));

            // The disk works again: leaving the garage saves both.
            storage.Fail = false;
            garage.BackButton.onClick.Invoke();
            Assert.That(driver.LastSaveOk, Is.True);
            StringAssert.Contains("\"ownedSkinIds\": [\"mini\"]", storage.Main);
            StringAssert.Contains("\"balance\": 250", storage.Main);
            StringAssert.Contains("\"selectedSkinId\": \"mini\"", storage.Main);
            PlayerProgress read = ProgressCodec.Read(storage.Main).Progress;
            Assert.That(read.Wallet.Balance, Is.EqualTo(250));
            Assert.That(read.Garage.Owns("mini"), Is.True);
        }

        // ---- The look and the game ----

        [UnityTest]
        public IEnumerator ThePreviewKeepsStillWithReducedMotionAndTurnsOtherwise()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            yield return null;
            scene.Settings.Change(s => s.ReducedMotion = true);
            GarageView garage = OpenGarage();
            TruckPreview preview = scene.TruckPreview;
            Assert.That(preview.Look.Turns, Is.False);
            float still = preview.Yaw;
            for (int i = 0; i < 10; i++) yield return null;
            Assert.That(preview.Yaw, Is.EqualTo(still), "reduced motion: the truck stands still");
            Assert.That(still, Is.EqualTo(Mathf.Repeat((float)GaragePreviewLook.RestYaw, 360)).Within(1e-3f));
            Assert.That(preview.Texture.width, Is.EqualTo(preview.Look.TextureSize), "the picture for this quality level");

            scene.Settings.Change(s => s.ReducedMotion = false);
            Assert.That(preview.Look.Turns, Is.True);
            for (int i = 0; i < 10; i++) yield return null;
            Assert.That(preview.Yaw, Is.Not.EqualTo(still), "it turns");
            garage.Close();
        }

        [UnityTest]
        public IEnumerator ThePlayersSkinWinsOverAThemesTruckFromTheNextLevel()
        {
            yield return null;
            GameSessionDriver driver = Launch(economy: false);
            // A theme with a truck model of its own (all the levels here are in "default").
            TruckVisual toy = TruckModelBuilder.Build();
            toy.gameObject.SetActive(false);
            extra.Add(toy.gameObject);
            scene.ThemeVisuals.SetTruckVariant("toy", toy);
            // Retro: 10 levels completed (free with the economy off).
            PlayerProgress p = driver.Progress;
            for (int i = 0; i < 10; i++) p.RecordStars("done-" + i, 1);
            p.ResultSequence = 10;
            yield return null;

            var theme = new Gameplay.Themes.ThemeDefinition { ThemeId = "default" };
            theme.Visual.TruckVariant = "toy";
            scene.ThemeVisuals.Apply(theme);
            Assert.That(scene.Trucks.Prefab, Is.SameAs(toy), "the default skin: the theme's truck");

            // A level with trucks out, then Home and the garage over it: Use waits for the next level.
            scene.Home.Hide();
            Assert.That(driver.OpenLevel("garage-a", false), Is.True);
            scene.ThemeVisuals.Apply(theme);
            driver.StartPlaying();
            Assert.That(Tap(1), Is.GreaterThanOrEqualTo(0));
            for (int f = 0; f < 600 && scene.Trucks.ActiveCount == 0; f++) driver.Frame(Dt);
            Assert.That(scene.Trucks.ActiveCount, Is.GreaterThan(0), "a truck is out");
            scene.Home.Show();
            GarageView garage = OpenGarage();
            garage.Select("retro");
            Assert.That(garage.ActionLabel.text, Is.EqualTo("Unlock"), "earned: a tap unlocks it");
            Assert.That(garage.Act(), Is.True);
            Assert.That(garage.Act(), Is.True, "Use");
            Assert.That(driver.EquippedSkin.Id, Is.EqualTo("retro"));
            Assert.That(scene.Trucks.Prefab, Is.SameAs(toy), "the trucks out are not swapped under the player");
            garage.Close();

            // The next level: the player's own skin, over the theme's truck.
            scene.ThemeVisuals.Apply(theme);
            Assert.That(scene.Trucks.Prefab.Model, Is.EqualTo(TruckModels.Retro));

            // A chosen skin that no longer exists: the default, and so the theme's truck again.
            driver.Progress.Garage.SelectedSkinId = "rocket";
            scene.ThemeVisuals.Apply(theme);
            Assert.That(driver.EquippedSkin.Id, Is.EqualTo("classic"));
            Assert.That(scene.Trucks.Prefab, Is.SameAs(toy));
        }

        /// <summary>Plays garage-a to the win, one line per frame of what the rules decide.</summary>
        List<string> PlayAndTrace(GameSessionDriver driver)
        {
            var trace = new List<string>();
            scene.Home.Hide();
            Assert.That(driver.OpenLevel("garage-a", false), Is.True);
            driver.StartPlaying();
            void Record(int f)
            {
                string trucks = string.Join(";", driver.Session.Fleet.OnRoad.Select(m =>
                    string.Format(CultureInfo.InvariantCulture, "{0}:{1:F4},{2:F4},{3:F4},{4}", m.State, m.X, m.Y, m.Angle, m.HasCargo)));
                trace.Add($"{f}|{driver.Session.Game.Board.Remaining}|{driver.Screen}|{trucks}");
            }
            int frame = 0;
            Assert.That(Tap(1), Is.GreaterThanOrEqualTo(0));
            for (; frame < 3000 && !driver.Session.Game.State.CanTap(0); frame++)
            {
                driver.Frame(Dt);
                Record(frame);
            }
            Assert.That(Tap(0), Is.GreaterThanOrEqualTo(0));
            for (; frame < 8000 && driver.Screen != FlowScreen.Won; frame++)
            {
                driver.Frame(Dt);
                Record(frame);
            }
            Assert.That(driver.Screen, Is.EqualTo(FlowScreen.Won));
            trace.Add("stars " + driver.Progress.BestStars("garage-a") + ", coins " + driver.Coins);
            return trace;
        }

        [UnityTest]
        public IEnumerator ASkinChangesNoRule()
        {
            yield return null;
            GameSessionDriver driver = Launch();
            SetCoins(driver, 400);
            yield return null;
            List<string> classic = PlayAndTrace(driver);

            // The same start, the mini bought and used in the garage first (its price given back, so coins compare).
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
            driver = Launch();
            SetCoins(driver, 400);
            yield return null;
            GarageView garage = OpenGarage();
            garage.Select("mini");
            garage.Act();
            garage.ConfirmPurchase();
            garage.Act();
            Assert.That(driver.EquippedSkin.Id, Is.EqualTo("mini"));
            garage.Close();
            SetCoins(driver, 400);
            List<string> mini = PlayAndTrace(driver);
            Assert.That(scene.Trucks.Prefab.Model, Is.EqualTo(TruckModels.Mini), "the level was driven with the mini");

            Assert.That(mini.Count, Is.EqualTo(classic.Count), "as many frames to the win");
            for (int i = 0; i < classic.Count; i++) Assert.That(mini[i], Is.EqualTo(classic[i]), "frame " + i);
        }
    }
}
