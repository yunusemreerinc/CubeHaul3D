using System;
using System.Collections.Generic;
using System.Globalization;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Progress;

namespace CubeHaul.Gameplay.Achievements
{
    /// <summary>An achievement unlocked just now, and the coins it gave.</summary>
    public sealed class AchievementUnlock
    {
        internal AchievementUnlock(AchievementDefinition definition)
        {
            Definition = definition;
        }

        public AchievementDefinition Definition { get; }
        /// <summary>0: none, the economy is off, or the wallet had no room (then they stay owed).</summary>
        public int Coins { get; internal set; }
    }

    /// <summary>What <see cref="AchievementService.Update"/> did.</summary>
    public sealed class AchievementUpdate
    {
        internal AchievementUpdate(IReadOnlyList<AchievementUnlock> unlocked, int coins, bool changed)
        {
            Unlocked = unlocked;
            Coins = coins;
            Changed = changed;
        }

        public IReadOnlyList<AchievementUnlock> Unlocked { get; }
        /// <summary>Every coin given, those owed from before too.</summary>
        public int Coins { get; }
        /// <summary>The progress changed: save it once.</summary>
        public bool Changed { get; }
    }

    /// <summary>
    /// The achievements over the player's progress (Task 53, docs/ACHIEVEMENTS.md). <see cref="Update"/> unlocks what the
    /// facts have reached and gives its coins in the same progress, so one save writes the win, the achievement and the
    /// coins. Called again with the same facts it does nothing. Coins that cannot be given (the economy is off, the wallet
    /// is full) stay owed and are given once by a later update. Engine-free.
    /// </summary>
    public sealed class AchievementService
    {
        /// <summary>The subject of an achievement's coin transaction.</summary>
        public const string CoinSubject = "achievement";

        static readonly IReadOnlyList<AchievementUnlock> Nothing = new AchievementUnlock[0];

        public AchievementService(AchievementCatalog catalog, PlayerProgress progress, EconomyService economy = null)
        {
            Catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            Progress = progress ?? throw new ArgumentNullException(nameof(progress));
            if (economy != null && economy.Progress != progress) throw new ArgumentException("the economy is over another progress", nameof(economy));
            Economy = economy;
        }

        public AchievementCatalog Catalog { get; }
        public PlayerProgress Progress { get; }
        public EconomyService Economy { get; }
        public AchievementLedger Ledger => Progress.Achievements;
        /// <summary>Coins are given now: the economy is on and open.</summary>
        public bool CoinsOn => Economy != null && Economy.Enabled && Economy.Wallet.StarterGranted;

        /// <summary>How many of the catalog's achievements are unlocked.</summary>
        public int UnlockedCount
        {
            get
            {
                int n = 0;
                foreach (AchievementDefinition a in Catalog.Achievements)
                    if (Ledger.IsUnlocked(a.Id)) n++;
                return n;
            }
        }

        public AchievementUpdate Update(AchievementFacts facts)
        {
            List<AchievementUnlock> unlocked = null;
            int coins = 0;
            bool changed = false;
            foreach (AchievementDefinition a in Catalog.Achievements)
            {
                AchievementUnlock now = null;
                if (!Ledger.IsUnlocked(a.Id))
                {
                    if (facts.Of(a.Kind) < a.Target) continue;
                    Ledger.Unlock(a.Id, a.Version, paid: a.Coins == 0);
                    changed = true;
                    (unlocked ?? (unlocked = new List<AchievementUnlock>())).Add(now = new AchievementUnlock(a));
                }
                if (!Ledger.IsOwed(a.Id) || !CoinsOn) continue;
                if (a.Coins > 0 && Economy.Grant(a.Coins, CoinSubject, a.GrantId, out _) != WalletRefusal.None) continue; // no room: still owed
                Ledger.MarkPaid(a.Id);
                changed = true;
                coins += a.Coins;
                if (now != null) now.Coins = a.Coins;
            }
            return new AchievementUpdate(unlocked ?? Nothing, coins, changed);
        }

        /// <summary>The screen's cards, in the catalog's order.</summary>
        public IReadOnlyList<AchievementCard> Cards(AchievementFacts facts)
        {
            var cards = new List<AchievementCard>(Catalog.Count);
            foreach (AchievementDefinition a in Catalog.Achievements)
                cards.Add(new AchievementCard(a, facts.Of(a.Kind), Ledger.IsUnlocked(a.Id), Ledger.IsOwed(a.Id), CoinsOn));
            return cards;
        }
    }

    /// <summary>One achievement as the screen shows it.</summary>
    public sealed class AchievementCard
    {
        internal AchievementCard(AchievementDefinition definition, int have, bool unlocked, bool owed, bool coinsOn)
        {
            Definition = definition;
            IsUnlocked = unlocked;
            // An unlocked one stays full, whatever a later version's levels or targets say.
            Have = unlocked ? definition.Target : Math.Min(have, definition.Target);
            RewardLine = !coinsOn || definition.Coins == 0 ? ""
                : unlocked && owed ? AchievementTexts.Waiting(definition.Coins)
                : AchievementTexts.Coins(definition.Coins);
        }

        public AchievementDefinition Definition { get; }
        public bool IsUnlocked { get; }
        /// <summary>How far it is, never past the target.</summary>
        public int Have { get; }
        /// <summary>0 to 1.</summary>
        public float Fraction => (float)Have / Definition.Target;
        /// <summary>"3 / 10", or "Unlocked".</summary>
        public string StateLine => IsUnlocked ? AchievementTexts.Unlocked : AchievementTexts.Progress(Have, Definition.Target);
        /// <summary>"+25 coins"; empty with the economy off or without coins.</summary>
        public string RewardLine { get; }
    }

    /// <summary>The achievements' texts (English, as the game's others); names and descriptions are in achievements.json.</summary>
    public static class AchievementTexts
    {
        public const string Title = "Achievements";
        public const string Unlocked = "Unlocked";
        public const string ToastTitle = "Achievement unlocked!";

        public static string Progress(int have, int target) => $"{Number(have)} / {Number(target)}";
        public static string Coins(int coins) => $"+{Number(coins)} coins";
        /// <summary>The wallet had no room for them.</summary>
        public static string Waiting(int coins) => $"{Number(coins)} coins waiting";
        /// <summary>"First Haul · +10 coins".</summary>
        public static string ToastLine(AchievementUnlock unlock) =>
            unlock.Coins > 0 ? $"{unlock.Definition.Name} · {Coins(unlock.Coins)}" : unlock.Definition.Name;
        /// <summary>"3 of 8 unlocked".</summary>
        public static string Summary(int unlocked, int count) => $"{Number(unlocked)} of {Number(count)} unlocked";

        static string Number(int n) => n.ToString(CultureInfo.InvariantCulture);
    }
}
