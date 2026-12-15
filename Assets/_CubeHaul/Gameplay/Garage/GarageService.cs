using System;
using System.Collections.Generic;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Progress;

namespace CubeHaul.Gameplay.Garage
{
    /// <summary>Why a skin cannot be unlocked or chosen.</summary>
    public enum SkinRefusal
    {
        None,
        /// <summary>Not a skin of the catalog.</summary>
        UnknownSkin,
        /// <summary>Unlocking: the skin is owned already (free, or unlocked before).</summary>
        AlreadyOwned,
        /// <summary>Choosing: the skin is not owned yet.</summary>
        NotOwned,
        /// <summary>A skin for coins, and the coins free to spend are fewer than its price.</summary>
        NotEnoughCoins,
        /// <summary>A skin for coins, and the economy is off (coins cannot be spent).</summary>
        CoinsUnavailable,
        /// <summary>A skin for progress or an achievement, and the player is not there yet.</summary>
        NotEarnedYet,
    }

    /// <summary>
    /// What the garage shows for one skin (Task 41's API): owned, chosen, and if not owned whether it can be unlocked
    /// now, with the player's count against the count needed (coins: the coins free to spend against the price).
    /// </summary>
    public readonly struct SkinStatus
    {
        public SkinStatus(TruckSkinDefinition skin, bool owned, bool equipped, SkinRefusal unlockRefusal, int have, int need)
        {
            Skin = skin;
            Owned = owned;
            Equipped = equipped;
            UnlockRefusal = unlockRefusal;
            Have = have;
            Need = need;
        }

        public TruckSkinDefinition Skin { get; }
        public bool Owned { get; }
        public bool Equipped { get; }
        /// <summary>Why it cannot be unlocked now (AlreadyOwned for an owned skin), or None: it can.</summary>
        public SkinRefusal UnlockRefusal { get; }
        public bool CanUnlock => UnlockRefusal == SkinRefusal.None;
        /// <summary>The player's count toward the condition (coins, levels, stars, perfect levels); 0 for a free skin.</summary>
        public int Have { get; }
        /// <summary>The count needed (the price for coins); 0 for a free skin.</summary>
        public int Need { get; }

        public override string ToString() => $"{Skin.Id}: {(Equipped ? "chosen" : Owned ? "owned" : UnlockRefusal.ToString())} {Have}/{Need}";
    }

    /// <summary>How an unlock went: the skin, the refusal (None: unlocked now) and, for coins, the payment.</summary>
    public sealed class SkinUnlock
    {
        public SkinUnlock(string skinId, TruckSkinDefinition skin, SkinRefusal refusal, CoinTransaction transaction)
        {
            SkinId = skinId;
            Skin = skin;
            Refusal = refusal;
            Transaction = transaction;
        }

        public string SkinId { get; }
        /// <summary>The skin, or null (an unknown id).</summary>
        public TruckSkinDefinition Skin { get; }
        public SkinRefusal Refusal { get; }
        /// <summary>The coins paid (a skin for coins), or null.</summary>
        public CoinTransaction Transaction { get; }
        public bool Ok => Refusal == SkinRefusal.None;

        public override string ToString() => Ok ? $"{SkinId} unlocked{(Transaction != null ? " (" + Transaction + ")" : "")}" : $"{SkinId}: {Refusal}";
    }

    /// <summary>
    /// The player's truck collection (Task 38, docs/TRUCK_SKINS.md), the API the garage (Task 41) is built on: which
    /// skins are owned, which can be unlocked and how far the player is, unlocking (coins once, or a progress or
    /// achievement condition) and choosing. It changes the progress in memory; the caller saves it (the coins paid and
    /// the skin they bought are in the same snapshot). A refused unlock or choice changes nothing and pays nothing.
    /// The skin shown is always one the player owns: an unknown, removed or not owned choice shows the catalog's default.
    /// A skin is only a look: nothing here reaches the game's rules. Engine-free.
    /// </summary>
    public sealed class GarageService
    {
        readonly PlayerProgress progress;

        /// <param name="economy">The coins (a skin for coins needs it, on); null: coin skins cannot be bought.</param>
        public GarageService(PlayerProgress progress, SkinCatalog catalog, EconomyService economy = null)
        {
            this.progress = progress ?? throw new ArgumentNullException(nameof(progress));
            Catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            if (economy != null && economy.Progress != progress) throw new ArgumentException("the economy is over another progress", nameof(economy));
            Economy = economy;
        }

        /// <summary>A skin was unlocked or chosen.</summary>
        public event Action<GarageService> Changed;

        public PlayerProgress Progress => progress;
        public SkinCatalog Catalog { get; }
        public EconomyService Economy { get; }
        public GarageState State => progress.Garage;
        public IReadOnlyList<TruckSkinDefinition> Skins => Catalog.Skins;

        /// <summary>The skin the trucks are drawn with: the chosen one if it is in the catalog and owned, else the default.</summary>
        public TruckSkinDefinition Equipped
        {
            get
            {
                TruckSkinDefinition s = Catalog.Find(State.SelectedSkinId);
                return s != null && IsOwned(s) ? s : Catalog.Default;
            }
        }

        public string EquippedId => Equipped.Id;

        /// <summary>
        /// Whether the player chose a skin of their own (one that is not the default) that is still valid: owned and in
        /// the catalog. Such a choice wins over a theme's truck model (<see cref="TruckLook"/>, Task 41).
        /// </summary>
        public bool HasOwnChoice => Equipped != Catalog.Default;

        /// <summary>A skin of the catalog the player has: free (the default always is), or unlocked.</summary>
        public bool IsOwned(string skinId)
        {
            TruckSkinDefinition s = Catalog.Find(skinId);
            return s != null && IsOwned(s);
        }

        bool IsOwned(TruckSkinDefinition s) => s.IsFree || s == Catalog.Default || State.Owns(s.Id);

        /// <summary>The skins owned, in the catalog's order.</summary>
        public IReadOnlyList<TruckSkinDefinition> Owned
        {
            get
            {
                var list = new List<TruckSkinDefinition>();
                foreach (TruckSkinDefinition s in Catalog.Skins)
                    if (IsOwned(s)) list.Add(s);
                return list;
            }
        }

        /// <summary>The player's count toward a kind of condition: coins free to spend, levels completed, stars, 3-star levels.</summary>
        public int CountOf(SkinUnlockKind kind)
        {
            switch (kind)
            {
                case SkinUnlockKind.Free: return 0;
                case SkinUnlockKind.Coins: return Economy != null && Economy.Enabled ? Economy.Available : 0;
                case SkinUnlockKind.LevelsCompleted: return progress.CompletedCount;
                case SkinUnlockKind.Stars:
                    int stars = 0;
                    foreach (string id in progress.CompletedLevelIds) stars += progress.BestStars(id);
                    return stars;
                case SkinUnlockKind.PerfectLevels:
                    int perfect = 0;
                    foreach (string id in progress.StarredLevelIds)
                        if (progress.MeasuredStars(id) >= StarRules.MaxStars) perfect++;
                    return perfect;
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }

        /// <summary>Why this skin cannot be unlocked now, or None.</summary>
        public SkinRefusal CheckUnlock(string skinId)
        {
            TruckSkinDefinition s = Catalog.Find(skinId);
            if (s == null) return SkinRefusal.UnknownSkin;
            if (IsOwned(s)) return SkinRefusal.AlreadyOwned;
            if (s.Unlock == SkinUnlockKind.Coins)
            {
                if (Economy == null || !Economy.Enabled) return SkinRefusal.CoinsUnavailable;
                return Economy.Available >= s.Amount ? SkinRefusal.None : SkinRefusal.NotEnoughCoins;
            }
            return CountOf(s.Unlock) >= s.Amount ? SkinRefusal.None : SkinRefusal.NotEarnedYet;
        }

        public SkinStatus StatusOf(string skinId)
        {
            TruckSkinDefinition s = Catalog.Find(skinId) ?? throw new ArgumentException($"unknown skin \"{skinId}\"", nameof(skinId));
            bool owned = IsOwned(s);
            return new SkinStatus(s, owned, owned && Equipped == s, CheckUnlock(skinId), s.IsFree ? 0 : CountOf(s.Unlock), s.Amount);
        }

        /// <summary>Every skin's status, in the catalog's order.</summary>
        public IReadOnlyList<SkinStatus> Statuses()
        {
            var list = new List<SkinStatus>(Catalog.Count);
            foreach (TruckSkinDefinition s in Catalog.Skins) list.Add(StatusOf(s.Id));
            return list;
        }

        /// <summary>
        /// Unlocks a skin: for coins, its price is paid once; for progress or an achievement, the condition must be met.
        /// Refused (nothing paid, nothing unlocked) for an unknown or owned skin, too few coins, the economy off, or a
        /// condition not met. It is not chosen by this (see <see cref="Equip"/>).
        /// </summary>
        public SkinUnlock Unlock(string skinId)
        {
            TruckSkinDefinition s = Catalog.Find(skinId);
            SkinRefusal r = CheckUnlock(skinId);
            if (r != SkinRefusal.None) return new SkinUnlock(skinId, s, r, null);
            CoinTransaction paid = null;
            if (s.Unlock == SkinUnlockKind.Coins)
            {
                PurchaseRefusal p = Economy.TrySpend(s.Amount, SubjectOf(s), out paid);
                if (p != PurchaseRefusal.None) return new SkinUnlock(skinId, s, p == PurchaseRefusal.NotEnoughCoins ? SkinRefusal.NotEnoughCoins : SkinRefusal.CoinsUnavailable, null);
            }
            State.Add(s.Id);
            Changed?.Invoke(this);
            return new SkinUnlock(skinId, s, SkinRefusal.None, paid);
        }

        public bool TryUnlock(string skinId, out SkinUnlock result)
        {
            result = Unlock(skinId);
            return result.Ok;
        }

        /// <summary>The wallet's subject of a skin's payment ("skin-mini").</summary>
        public static string SubjectOf(TruckSkinDefinition skin) => "skin-" + skin.Id;

        /// <summary>
        /// Unlocks every skin whose progress or achievement condition is met now (never one for coins): the ones
        /// unlocked, in the catalog's order. The garage can call it when it opens.
        /// </summary>
        public IReadOnlyList<TruckSkinDefinition> UnlockEarned()
        {
            var list = new List<TruckSkinDefinition>();
            foreach (TruckSkinDefinition s in Catalog.Skins)
                if (s.Unlock != SkinUnlockKind.Coins && s.Unlock != SkinUnlockKind.Free && CheckUnlock(s.Id) == SkinRefusal.None)
                {
                    State.Add(s.Id);
                    list.Add(s);
                }
            if (list.Count > 0) Changed?.Invoke(this);
            return list;
        }

        /// <summary>
        /// Chooses an owned skin for the trucks (kept in the save by its id). Refused, nothing changed, for an unknown
        /// skin or one not owned. Choosing the skin already chosen changes nothing.
        /// </summary>
        public SkinRefusal Equip(string skinId)
        {
            TruckSkinDefinition s = Catalog.Find(skinId);
            if (s == null) return SkinRefusal.UnknownSkin;
            if (!IsOwned(s)) return SkinRefusal.NotOwned;
            if (string.Equals(State.SelectedSkinId, s.Id, StringComparison.Ordinal)) return SkinRefusal.None;
            State.SelectedSkinId = s.Id;
            Changed?.Invoke(this);
            return SkinRefusal.None;
        }
    }
}
