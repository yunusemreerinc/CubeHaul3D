using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Garage;
using CubeHaul.Gameplay.Progress;
using CubeHaul.Gameplay.Visual;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 41 (docs/GARAGE.md): the garage screen's cards (lock, condition, price, the skin in use and what the button
    /// does), the purchase question (asked first, one yes pays once, a second tap pays nothing) and which truck model a
    /// level shows when its theme has one (the player's own skin first; a removed or unknown skin is the default).
    /// </summary>
    public class GarageScreenTests
    {
        static PlayerProgress Won(int won, int stars = 1)
        {
            var p = new PlayerProgress();
            for (int i = 0; i < won; i++) p.RecordStars("level-" + i, stars);
            p.ResultSequence = won;
            return p;
        }

        static GarageService Garage(PlayerProgress p, int coins, bool economyOn = true)
        {
            var e = new EconomyService(p, EconomyConfig.Default, economyOn);
            p.Wallet = Wallet.Restore(coins, 0, true, new KeyValuePair<string, int>[0]);
            return new GarageService(p, SkinCatalog.Builtin, e);
        }

        static GarageCard Card(GarageService g, string id) => GarageScreen.Cards(g).Single(c => c.Id == id);

        // ---- The cards ----

        [Test]
        public void OnFirstUseTheDefaultTruckIsInUseAndTheRestSayHowTheyUnlock()
        {
            GarageService g = Garage(new PlayerProgress(), 0);
            IReadOnlyList<GarageCard> cards = GarageScreen.Cards(g);
            Assert.That(cards.Select(c => c.Id), Is.EqualTo(new[] { "classic", "mini", "retro", "offroad", "electric", "hauler" }), "the catalog's order");

            GarageCard classic = cards[0];
            Assert.That(classic.Equipped && classic.Owned && !classic.Locked, Is.True);
            Assert.That(classic.Badge, Is.EqualTo("In use"));
            Assert.That(classic.Action, Is.EqualTo(GarageAction.None));
            Assert.That(classic.Title, Is.EqualTo("Classic Pickup"));

            Assert.That(cards.Skip(1).All(c => c.Locked && !c.Equipped && c.Badge == "Locked"), Is.True);
            Assert.That(Card(g, "mini").Line, Is.EqualTo("150 coins · you have 0"));
            Assert.That(Card(g, "mini").ActionLabel, Is.EqualTo("Not enough coins"));
            Assert.That(Card(g, "retro").Line, Is.EqualTo("Complete 10 levels · 0/10"));
            Assert.That(Card(g, "offroad").Line, Is.EqualTo("Earn 45 stars · 0/45"));
            Assert.That(Card(g, "electric").Line, Is.EqualTo("400 coins · you have 0"));
            Assert.That(Card(g, "hauler").Line, Is.EqualTo("3 stars on 15 levels · 0/15"));
            Assert.That(cards.Skip(1).All(c => c.Action == GarageAction.None && !c.ActionEnabled), Is.True, "nothing can be unlocked yet");
        }

        [Test]
        public void ACoinSkinIsForSaleOnlyWithTheCoinsAndTheEconomyOn()
        {
            Assert.That(Card(Garage(new PlayerProgress(), 149), "mini").Action, Is.EqualTo(GarageAction.None), "one coin short");
            Assert.That(Card(Garage(new PlayerProgress(), 149), "mini").Progress, Is.EqualTo(149.0 / 150).Within(1e-9));

            GarageCard mini = Card(Garage(new PlayerProgress(), 150), "mini");
            Assert.That(mini.Action, Is.EqualTo(GarageAction.Buy));
            Assert.That(mini.ActionLabel, Is.EqualTo("Unlock · 150"));
            Assert.That(mini.Line, Is.EqualTo("150 coins · you have 150"));

            // Classic play (the economy off): coins cannot be spent, so a coin skin is not on sale.
            GarageCard off = Card(Garage(new PlayerProgress(), 999, economyOn: false), "mini");
            Assert.That(off.Action, Is.EqualTo(GarageAction.None));
            Assert.That(off.ActionLabel, Is.EqualTo("Not on sale"));
            Assert.That(off.Line, Is.EqualTo("150 coins · coins are off"));
        }

        [Test]
        public void AnEarnedSkinIsUnlockedThenChosenInTwoSteps()
        {
            GarageService g = Garage(Won(10), 0);
            GarageCard retro = Card(g, "retro");
            Assert.That(retro.Action, Is.EqualTo(GarageAction.Unlock), "the condition is met: a tap unlocks it, nothing paid");
            Assert.That(retro.Line, Is.EqualTo("Complete 10 levels · 10/10"));
            Assert.That(retro.Locked, Is.True, "not unlocked by itself");

            Assert.That(g.Unlock("retro").Ok, Is.True);
            retro = Card(g, "retro");
            Assert.That(retro.Owned && !retro.Equipped, Is.True, "unlocking does not choose it");
            Assert.That(retro.Badge, Is.EqualTo("Owned"));
            Assert.That(retro.Action, Is.EqualTo(GarageAction.Equip));
            Assert.That(retro.ActionLabel, Is.EqualTo("Use"));

            Assert.That(g.Equip("retro"), Is.EqualTo(SkinRefusal.None));
            Assert.That(Card(g, "retro").Badge, Is.EqualTo("In use"));
            Assert.That(Card(g, "classic").Action, Is.EqualTo(GarageAction.Equip), "the default can always be chosen again");
            Assert.That(GarageScreen.Cards(g).Count(c => c.Equipped), Is.EqualTo(1), "one truck in use");
        }

        [Test]
        public void OnlyAnOwnedSkinCanBeChosen()
        {
            GarageService g = Garage(new PlayerProgress(), 1000);
            foreach (string id in new[] { "mini", "retro", "offroad", "electric", "hauler" })
            {
                Assert.That(g.Equip(id), Is.EqualTo(SkinRefusal.NotOwned), id);
                Assert.That(Card(g, id).Action, Is.Not.EqualTo(GarageAction.Equip), id);
            }
            Assert.That(g.EquippedId, Is.EqualTo("classic"));
        }

        [Test]
        public void TheWordsOfTheGarage()
        {
            TruckSkinDefinition mini = SkinCatalog.Builtin.Find("mini");
            Assert.That(GarageScreen.ConfirmTitle(mini), Is.EqualTo("Unlock City Mini?"));
            Assert.That(GarageScreen.ConfirmBody(mini, 400), Is.EqualTo("This spends 150 of your 400 coins."));
            Assert.That(GarageScreen.Condition(SkinCatalog.Builtin.Find("classic")), Is.EqualTo("Free"));
            Assert.That(GarageScreen.Condition(new TruckSkinDefinition("one", "One", TruckModels.Mini, SkinUnlockKind.LevelsCompleted, 1)), Is.EqualTo("Complete 1 level"));

            var ok = new SkinUnlock("mini", mini, SkinRefusal.None, null);
            Assert.That(GarageScreen.ResultLine(ok, true), Is.EqualTo("City Mini unlocked. Saved on this device."));
            Assert.That(GarageScreen.ResultLine(ok, false), Is.EqualTo("City Mini unlocked. Not saved yet: the game will try again."));
            Assert.That(GarageScreen.ResultLine(new SkinUnlock("mini", mini, SkinRefusal.NotEnoughCoins, null), true), Is.EqualTo("Not enough coins."));
            foreach (SkinRefusal r in System.Enum.GetValues(typeof(SkinRefusal)))
                Assert.That(GarageScreen.RefusalLine(r).Length > 0, Is.EqualTo(r != SkinRefusal.None), r.ToString());
        }

        // ---- The purchase question ----

        [Test]
        public void APurchaseIsAskedFirstAndOneYesPaysOnce()
        {
            PlayerProgress p = new PlayerProgress();
            GarageService g = Garage(p, 400);
            var checkout = new GarageCheckout();

            Assert.That(checkout.Ask(g, "mini"), Is.True);
            Assert.That(checkout.Pending.Id, Is.EqualTo("mini"));
            Assert.That(g.Economy.Available, Is.EqualTo(400), "asking pays nothing");
            Assert.That(g.IsOwned("mini"), Is.False);

            SkinUnlock first = checkout.Confirm(g.Unlock);
            SkinUnlock second = checkout.Confirm(g.Unlock); // the double tap
            Assert.That(first.Ok, Is.True);
            Assert.That(second, Is.Null, "nothing left to confirm: nothing paid");
            Assert.That(g.Economy.Available, Is.EqualTo(250), "paid once");
            Assert.That(checkout.Purchases, Is.EqualTo(1));
            Assert.That(g.Economy.Journal.Count(t => t.Subject == "skin-mini"), Is.EqualTo(1), "one transaction");
            Assert.That(g.IsOwned("mini") && g.EquippedId == "classic", Is.True, "owned, not chosen");

            // Asking again for an owned skin opens nothing.
            Assert.That(checkout.Ask(g, "mini"), Is.False);
            Assert.That(checkout.IsOpen, Is.False);
        }

        [Test]
        public void NoMeansNoAndOnlyACoinSkinThePlayerCanPayIsAsked()
        {
            GarageService g = Garage(new PlayerProgress(), 200);
            var checkout = new GarageCheckout();
            Assert.That(checkout.Ask(g, "electric"), Is.False, "400 coins: too few");
            Assert.That(checkout.Ask(g, "retro"), Is.False, "not for coins");
            Assert.That(checkout.Ask(g, "classic"), Is.False, "owned");
            Assert.That(checkout.Ask(g, "nope"), Is.False, "unknown");
            Assert.That(checkout.Ask(Garage(new PlayerProgress(), 999, economyOn: false), "mini"), Is.False, "economy off");

            Assert.That(checkout.Ask(g, "mini"), Is.True);
            Assert.That(checkout.Cancel(), Is.True);
            Assert.That(checkout.Confirm(g.Unlock), Is.Null, "closed: nothing to confirm");
            Assert.That(g.Economy.Available, Is.EqualTo(200));
            Assert.That(g.IsOwned("mini"), Is.False);
            Assert.That(checkout.Cancel(), Is.False);
        }

        [Test]
        public void ATapDuringTheUnlockFindsNothingToConfirm()
        {
            GarageService g = Garage(new PlayerProgress(), 400);
            var checkout = new GarageCheckout();
            checkout.Ask(g, "mini");
            SkinUnlock inner = null;
            SkinUnlock outer = checkout.Confirm(id =>
            {
                inner = checkout.Confirm(g.Unlock); // a tap arriving while the first is being paid
                return g.Unlock(id);
            });
            Assert.That(inner, Is.Null);
            Assert.That(outer.Ok, Is.True);
            Assert.That(g.Economy.Available, Is.EqualTo(250));
        }

        // ---- Theme and skin ----

        [Test]
        public void ThePlayersOwnSkinWinsOverAThemesTruck()
        {
            Assert.That(TruckLook.Choose(themeHasModel: true, playerHasOwnChoice: true), Is.EqualTo(TruckLookSource.PlayerSkin));
            Assert.That(TruckLook.Choose(themeHasModel: true, playerHasOwnChoice: false), Is.EqualTo(TruckLookSource.Theme));
            Assert.That(TruckLook.Choose(themeHasModel: false, playerHasOwnChoice: true), Is.EqualTo(TruckLookSource.PlayerSkin));
            Assert.That(TruckLook.Choose(themeHasModel: false, playerHasOwnChoice: false), Is.EqualTo(TruckLookSource.PlayerSkin));

            GarageService g = Garage(Won(10), 0);
            Assert.That(g.HasOwnChoice, Is.False, "the default skin");
            g.Unlock("retro");
            Assert.That(g.HasOwnChoice, Is.False, "owned is not chosen");
            g.Equip("retro");
            Assert.That(g.HasOwnChoice, Is.True);
            g.Equip("classic");
            Assert.That(g.HasOwnChoice, Is.False, "the default chosen again");
        }

        [Test]
        public void AnUnknownOrRemovedSkinIsTheDefaultAndNoChoice()
        {
            PlayerProgress p = new PlayerProgress();
            p.Garage.Add("gone");
            p.Garage.SelectedSkinId = "gone"; // a skin removed from the catalog
            GarageService g = Garage(p, 0);
            Assert.That(g.EquippedId, Is.EqualTo("classic"));
            Assert.That(g.HasOwnChoice, Is.False, "the theme's truck may show");
            Assert.That(GarageScreen.Cards(g).Single(c => c.Equipped).Id, Is.EqualTo("classic"));

            p.Garage.SelectedSkinId = "electric"; // chosen but never owned (an edited save)
            Assert.That(g.EquippedId, Is.EqualTo("classic"));
            Assert.That(g.HasOwnChoice, Is.False);
        }

        // ---- The preview ----

        [Test]
        public void ThePreviewIsPlainerOnLowAndStandsStillWithReducedMotion()
        {
            GaragePreviewLook low = GaragePreviewLook.For(QualityTier.Low, false);
            GaragePreviewLook medium = GaragePreviewLook.For(QualityTier.Medium, false);
            GaragePreviewLook high = GaragePreviewLook.For(QualityTier.High, false);
            Assert.That(new[] { low.TextureSize, medium.TextureSize, high.TextureSize }, Is.EqualTo(new[] { 256, 384, 512 }));
            Assert.That(new[] { low.Antialiasing, medium.Antialiasing, high.Antialiasing }, Is.EqualTo(new[] { 1, 2, 4 }));
            Assert.That(low.Turns && medium.Turns && high.Turns, Is.True);
            foreach (QualityTier tier in System.Enum.GetValues(typeof(QualityTier)))
            {
                GaragePreviewLook still = GaragePreviewLook.For(tier, true);
                Assert.That(still.Turns, Is.False, tier.ToString());
                Assert.That(still.SpinDegreesPerSecond, Is.EqualTo(0), tier.ToString());
                Assert.That(still.TextureSize, Is.EqualTo(GaragePreviewLook.For(tier, false).TextureSize), "the same picture, only still");
            }
        }

        [Test]
        public void TheProjectHasThePreviewLayer()
        {
            // ProjectSettings ▸ Tags and Layers: user layer 8 is the garage preview's own (TruckPreview.LayerName).
            string[] lines = File.ReadAllLines(ProjectPaths.Of("ProjectSettings/TagManager.asset"));
            int at = System.Array.IndexOf(lines, "  layers:");
            Assert.That(at, Is.GreaterThanOrEqualTo(0));
            string[] layers = lines.Skip(at + 1).TakeWhile(l => l.StartsWith("  - ") || l == "  -").Select(l => l.Length > 4 ? l.Substring(4) : "").ToArray();
            Assert.That(layers.Length, Is.EqualTo(32));
            Assert.That(layers[8], Is.EqualTo("TruckPreview"));
            Assert.That(layers.Count(l => l == "TruckPreview"), Is.EqualTo(1));
            Assert.That(layers[5], Is.EqualTo("UI"), "the built-in layers as they were");
        }
    }
}
