using System;
using System.Collections.Generic;

namespace CubeHaul.Gameplay.Garage
{
    /// <summary>What a garage card's button does (Task 41, docs/GARAGE.md).</summary>
    public enum GarageAction
    {
        /// <summary>Nothing: the skin in use, or one that cannot be unlocked yet.</summary>
        None,
        /// <summary>Use an owned skin (choose it for the trucks).</summary>
        Equip,
        /// <summary>Unlock a skin whose progress or achievement condition is met (nothing is paid).</summary>
        Unlock,
        /// <summary>Unlock a skin for coins: asks first (<see cref="GarageCheckout"/>), then pays once.</summary>
        Buy,
    }

    /// <summary>
    /// One card of the garage (Task 41): the skin, its status and what the card says and offers. Built from a
    /// <see cref="SkinStatus"/> by <see cref="GarageScreen.CardFor"/>; the UI only shows it. Engine-free.
    /// </summary>
    public sealed class GarageCard
    {
        internal GarageCard(SkinStatus status, string badge, string line, GarageAction action, string actionLabel, double progress)
        {
            Status = status;
            Badge = badge;
            Line = line;
            Action = action;
            ActionLabel = actionLabel;
            Progress = progress;
        }

        public SkinStatus Status { get; }
        public TruckSkinDefinition Skin => Status.Skin;
        public string Id => Status.Skin.Id;
        public string Title => Status.Skin.Name;
        public bool Owned => Status.Owned;
        public bool Equipped => Status.Equipped;
        public bool Locked => !Status.Owned;
        /// <summary>"In use", "Owned" or "Locked".</summary>
        public string Badge { get; }
        /// <summary>The card's second line: how it is unlocked and how far the player is ("Complete 10 levels · 3/10").</summary>
        public string Line { get; }
        public GarageAction Action { get; }
        /// <summary>The button's word: "In use", "Use", "Unlock", "Unlock · 150", or why not ("Locked", "Not enough coins").</summary>
        public string ActionLabel { get; }
        public bool ActionEnabled => Action != GarageAction.None;
        /// <summary>How far toward unlocking it, 0..1 (1 for an owned skin).</summary>
        public double Progress { get; }

        public override string ToString() => $"{Id}: {Badge} · {Line} · [{ActionLabel}]";
    }

    /// <summary>
    /// The garage screen's words and choices (Task 41, docs/GARAGE.md), engine-free: a card per skin in the catalog's
    /// order (the default always owned and usable), the button each card offers, the purchase question, and the line
    /// that says whether the last change is saved. Only the look of the trucks is chosen here: nothing reaches the
    /// game's rules.
    /// </summary>
    public static class GarageScreen
    {
        public const string Title = "Garage";
        public const string InUse = "In use";
        /// <summary>The status line under the truck in use (its button already says "In use").</summary>
        public const string InUseLine = "Your trucks drive this one.";
        public const string OwnedBadge = "Owned";
        public const string LockedBadge = "Locked";
        public const string Use = "Use";
        public const string UnlockWord = "Unlock";
        public const string Cancel = "Cancel";
        public const string Saved = "Saved on this device.";
        public const string NotSaved = "Not saved yet: the game will try again.";
        public const string NotEnoughCoins = "Not enough coins";
        public const string CoinsOff = "Not on sale";

        /// <summary>How a skin is unlocked, in the player's words ("150 coins", "Complete 10 levels", "Free").</summary>
        public static string Condition(TruckSkinDefinition skin)
        {
            if (skin == null) throw new ArgumentNullException(nameof(skin));
            switch (skin.Unlock)
            {
                case SkinUnlockKind.Free: return "Free";
                case SkinUnlockKind.Coins: return $"{skin.Amount} coins";
                case SkinUnlockKind.LevelsCompleted: return skin.Amount == 1 ? "Complete 1 level" : $"Complete {skin.Amount} levels";
                case SkinUnlockKind.Stars: return skin.Amount == 1 ? "Earn 1 star" : $"Earn {skin.Amount} stars";
                case SkinUnlockKind.PerfectLevels: return skin.Amount == 1 ? "3 stars on 1 level" : $"3 stars on {skin.Amount} levels";
                default: throw new ArgumentOutOfRangeException(nameof(skin));
            }
        }

        /// <summary>The card of one skin.</summary>
        public static GarageCard CardFor(SkinStatus s)
        {
            TruckSkinDefinition skin = s.Skin ?? throw new ArgumentException("no skin", nameof(s));
            if (s.Equipped) return new GarageCard(s, InUse, s.Skin.IsFree ? "Free" : OwnedBadge, GarageAction.None, InUse, 1);
            if (s.Owned) return new GarageCard(s, OwnedBadge, skin.IsFree ? "Free" : OwnedBadge, GarageAction.Equip, Use, 1);

            double progress = s.Need > 0 ? Math.Max(0, Math.Min(1, (double)s.Have / s.Need)) : 0;
            string condition = Condition(skin);
            if (skin.Unlock == SkinUnlockKind.Coins)
            {
                switch (s.UnlockRefusal)
                {
                    case SkinRefusal.None:
                        return new GarageCard(s, LockedBadge, $"{condition} · you have {s.Have}", GarageAction.Buy, $"{UnlockWord} · {skin.Amount}", progress);
                    case SkinRefusal.NotEnoughCoins:
                        return new GarageCard(s, LockedBadge, $"{condition} · you have {s.Have}", GarageAction.None, NotEnoughCoins, progress);
                    default:
                        // The economy is off (classic play): coins cannot be spent, so this skin is not for sale here.
                        return new GarageCard(s, LockedBadge, $"{condition} · coins are off", GarageAction.None, CoinsOff, 0);
                }
            }
            string line = $"{condition} · {Math.Min(s.Have, s.Need)}/{s.Need}";
            return s.CanUnlock
                ? new GarageCard(s, LockedBadge, line, GarageAction.Unlock, UnlockWord, 1)
                : new GarageCard(s, LockedBadge, line, GarageAction.None, LockedBadge, progress);
        }

        /// <summary>Every card, in the catalog's order.</summary>
        public static IReadOnlyList<GarageCard> Cards(GarageService garage)
        {
            if (garage == null) throw new ArgumentNullException(nameof(garage));
            var list = new List<GarageCard>(garage.Catalog.Count);
            foreach (SkinStatus s in garage.Statuses()) list.Add(CardFor(s));
            return list;
        }

        /// <summary>The purchase question's title: "Unlock City Mini?".</summary>
        public static string ConfirmTitle(TruckSkinDefinition skin) => $"Unlock {skin.Name}?";

        /// <summary>The purchase question's line: "This spends 150 of your 400 coins."</summary>
        public static string ConfirmBody(TruckSkinDefinition skin, int available) => $"This spends {skin.Amount} of your {available} coins.";

        /// <summary>The line after an unlock or a choice: what happened, and whether it is saved.</summary>
        public static string ResultLine(SkinUnlock unlock, bool saved)
        {
            if (unlock == null) throw new ArgumentNullException(nameof(unlock));
            if (!unlock.Ok) return RefusalLine(unlock.Refusal);
            return $"{unlock.Skin.Name} unlocked. " + (saved ? Saved : NotSaved);
        }

        /// <summary>Why an unlock or a choice was refused, for the player.</summary>
        public static string RefusalLine(SkinRefusal refusal)
        {
            switch (refusal)
            {
                case SkinRefusal.None: return "";
                case SkinRefusal.UnknownSkin: return "This truck is not in the garage.";
                case SkinRefusal.AlreadyOwned: return "You have this truck already.";
                case SkinRefusal.NotOwned: return "Unlock this truck first.";
                case SkinRefusal.NotEnoughCoins: return "Not enough coins.";
                case SkinRefusal.CoinsUnavailable: return "Coins are off in this game.";
                case SkinRefusal.NotEarnedYet: return "Not unlocked yet.";
                default: throw new ArgumentOutOfRangeException(nameof(refusal));
            }
        }
    }

    /// <summary>
    /// The purchase question of the garage (Task 41): a skin for coins is bought only after the player says yes, and one
    /// yes buys it once. <see cref="Ask"/> opens the question for a skin that can be bought now; <see cref="Confirm"/>
    /// closes it and runs the unlock once; a second tap on the same button (a double tap, or a tap that arrives after the
    /// question closed) finds nothing to confirm and pays nothing. The unlock itself refuses an owned skin, so even a
    /// confirmation that slipped through could not charge twice. Engine-free.
    /// </summary>
    public sealed class GarageCheckout
    {
        /// <summary>The skin being asked about, or null: no question open.</summary>
        public TruckSkinDefinition Pending { get; private set; }
        public bool IsOpen => Pending != null;
        /// <summary>Unlocks run through this checkout (tests: one per yes).</summary>
        public int Purchases { get; private set; }

        /// <summary>Opens the question for a skin the player can buy now; false (nothing open) for anything else.</summary>
        public bool Ask(GarageService garage, string skinId)
        {
            if (garage == null) throw new ArgumentNullException(nameof(garage));
            TruckSkinDefinition s = garage.Catalog.Find(skinId);
            if (s == null || s.Unlock != SkinUnlockKind.Coins || garage.CheckUnlock(skinId) != SkinRefusal.None) return false;
            Pending = s;
            return true;
        }

        /// <summary>
        /// The player said yes: the question closes and <paramref name="unlock"/> runs once for the skin asked about.
        /// Null (nothing run, nothing paid) when no question is open.
        /// </summary>
        public SkinUnlock Confirm(Func<string, SkinUnlock> unlock)
        {
            if (unlock == null) throw new ArgumentNullException(nameof(unlock));
            TruckSkinDefinition s = Pending;
            if (s == null) return null;
            Pending = null; // closed before the unlock runs: a tap during it finds nothing to confirm
            Purchases++;
            return unlock(s.Id);
        }

        /// <summary>The player said no (or left the garage): nothing paid.</summary>
        public bool Cancel()
        {
            if (Pending == null) return false;
            Pending = null;
            return true;
        }
    }

    /// <summary>Where the trucks' model comes from in a level (Task 41, docs/GARAGE.md).</summary>
    public enum TruckLookSource
    {
        /// <summary>The model of the skin the player uses (the standard truck for the default skin).</summary>
        PlayerSkin,
        /// <summary>The theme's own truck model (themes.json visual.truckVariant, listed by the scene).</summary>
        Theme,
    }

    /// <summary>
    /// Which truck model a level shows when its theme has one of its own (Task 41): the player's choice comes first. A
    /// skin the player chose (not the default) is always shown; with the default skin, a theme's own model (when the
    /// scene has it) is shown; else the player's (standard) truck. An unknown, removed or not-owned skin counts as the
    /// default (<see cref="GarageService.Equipped"/>). Only the look: the rules never depend on it. Engine-free.
    /// </summary>
    public static class TruckLook
    {
        public static TruckLookSource Choose(bool themeHasModel, bool playerHasOwnChoice) =>
            themeHasModel && !playerHasOwnChoice ? TruckLookSource.Theme : TruckLookSource.PlayerSkin;
    }

    /// <summary>
    /// How the garage's 3D preview is drawn (Task 41, docs/GARAGE.md) for a quality level and the reduced-motion
    /// setting: the size of its picture, its antialiasing and whether the truck turns. Low quality draws a smaller,
    /// plainer picture; with reduced motion the truck stands still at <see cref="RestYaw"/>. Engine-free.
    /// </summary>
    public readonly struct GaragePreviewLook
    {
        /// <summary>The angle the truck stands at (degrees about the up axis): three quarters, the cab toward the player.</summary>
        public const double RestYaw = -35;
        /// <summary>How fast the truck turns when it may, degrees per second.</summary>
        public const double Spin = 24;

        GaragePreviewLook(int textureSize, int antialiasing, double spinDegreesPerSecond)
        {
            TextureSize = textureSize;
            Antialiasing = antialiasing;
            SpinDegreesPerSecond = spinDegreesPerSecond;
        }

        /// <summary>The preview picture's side, in pixels (square).</summary>
        public int TextureSize { get; }
        /// <summary>Samples per pixel (1, 2 or 4).</summary>
        public int Antialiasing { get; }
        /// <summary>0 under reduced motion: the truck stands still.</summary>
        public double SpinDegreesPerSecond { get; }
        public bool Turns => SpinDegreesPerSecond > 0;

        public static GaragePreviewLook For(Visual.QualityTier tier, bool reducedMotion)
        {
            double spin = reducedMotion ? 0 : Spin;
            switch (tier)
            {
                case Visual.QualityTier.Low: return new GaragePreviewLook(256, 1, spin);
                case Visual.QualityTier.Medium: return new GaragePreviewLook(384, 2, spin);
                default: return new GaragePreviewLook(512, 4, spin);
            }
        }

        public override string ToString() => $"{TextureSize}px ×{Antialiasing}{(Turns ? ", turning" : ", still")}";
    }
}
