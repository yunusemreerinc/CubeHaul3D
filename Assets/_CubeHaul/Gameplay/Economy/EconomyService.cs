using System;
using System.Collections.Generic;
using CubeHaul.Gameplay.Progress;

namespace CubeHaul.Gameplay.Economy
{
    /// <summary>Why a product cannot be bought now.</summary>
    public enum PurchaseRefusal
    {
        None,
        /// <summary>Not a product of <see cref="EconomyProducts"/>.</summary>
        UnknownProduct,
        /// <summary>The balance (less the coins held by purchases under way) is below the price.</summary>
        NotEnoughCoins,
        /// <summary>The economy is off: coins cannot be spent (Task 38: a skin for coins cannot be bought).</summary>
        EconomyOff,
        /// <summary>A negative amount.</summary>
        InvalidAmount,
    }

    public enum PurchaseState
    {
        /// <summary>Begun: the price is held, nothing is paid yet.</summary>
        Open,
        /// <summary>The action happened and was paid for (once).</summary>
        Committed,
        /// <summary>The action did not happen: nothing was paid.</summary>
        Cancelled,
        /// <summary>Could not begin (<see cref="CoinPurchase.Refusal"/>): nothing was paid.</summary>
        Refused,
    }

    /// <summary>
    /// One purchase (Task 37, docs/ECONOMY.md): begun before the action, so its price is held and no other purchase can
    /// spend those coins; paid by <see cref="Commit"/> only once the action has happened; dropped by <see cref="Cancel"/>
    /// when it did not. Commit and Cancel act once: a second Commit pays nothing more, a Cancel after a Commit refunds
    /// nothing (the action happened).
    /// </summary>
    public sealed class CoinPurchase
    {
        readonly EconomyService economy;

        internal CoinPurchase(EconomyService economy, string productId, int price, PurchaseRefusal refusal)
        {
            this.economy = economy;
            ProductId = productId;
            Price = price;
            Refusal = refusal;
            State = refusal == PurchaseRefusal.None ? PurchaseState.Open : PurchaseState.Refused;
        }

        public string ProductId { get; }
        /// <summary>The price held (0 with the economy off).</summary>
        public int Price { get; }
        public PurchaseRefusal Refusal { get; }
        public PurchaseState State { get; private set; }
        /// <summary>The payment, once committed (null for a price of 0).</summary>
        public CoinTransaction Transaction { get; private set; }
        public bool Ok => Refusal == PurchaseRefusal.None;

        /// <summary>
        /// The action happened: pays the price (once). True when it is paid (now or before); false for a purchase that was
        /// refused or cancelled.
        /// </summary>
        public bool Commit()
        {
            if (State == PurchaseState.Committed) return true;
            if (State != PurchaseState.Open) return false;
            State = PurchaseState.Committed;
            Transaction = economy.Settle(this, true);
            return true;
        }

        /// <summary>The action did not happen: nothing is paid and the price is free again. No effect once committed.</summary>
        public void Cancel()
        {
            if (State != PurchaseState.Open) return;
            State = PurchaseState.Cancelled;
            economy.Settle(this, false);
        }
    }

    /// <summary>The coins a level's win paid (Task 37): its new star milestones, each paid once.</summary>
    public sealed class LevelReward
    {
        public static readonly LevelReward Nothing = new LevelReward(null, 0, 0, 0, null, WalletRefusal.None);

        public LevelReward(string levelId, int fromStars, int toStars, int coins, CoinTransaction transaction, WalletRefusal refusal)
        {
            LevelId = levelId;
            FromStars = fromStars;
            ToStars = toStars;
            Coins = coins;
            Transaction = transaction;
            Refusal = refusal;
        }

        public string LevelId { get; }
        /// <summary>Stars paid for before.</summary>
        public int FromStars { get; }
        /// <summary>Stars paid for now.</summary>
        public int ToStars { get; }
        /// <summary>Coins paid (0: nothing new).</summary>
        public int Coins { get; }
        public CoinTransaction Transaction { get; }
        /// <summary>Overflow: the coins could not be added (kept owed, paid by a later reconcile).</summary>
        public WalletRefusal Refusal { get; }
        public bool Paid => Coins > 0 && Transaction != null;
    }

    /// <summary>
    /// The offline coin economy (Task 37, docs/ECONOMY.md) over the player's <see cref="PlayerProgress.Wallet"/>: no
    /// ads, no payments, no real money. Off (classic play, cube-hunt parity) it changes nothing: every price is 0 and
    /// nothing is paid or given.
    /// <list type="bullet">
    /// <item>Rewards are data (<see cref="EconomyConfig"/>): the first win of a level and its first 2- and 3-star wins,
    /// each paid once (the wallet remembers the stars paid for), so replaying a level pays nothing unless it reaches a
    /// new star. A reward is computed from the progress itself, so reporting the same win twice, or again after a crash,
    /// pays once.</item>
    /// <item>Purchases: <see cref="Begin"/> before the action holds the price, <see cref="CoinPurchase.Commit"/> after it
    /// pays; a refused, failed or cancelled action pays nothing.</item>
    /// <item>The balance never goes below 0 or past int.MaxValue.</item>
    /// </list>
    /// The wallet lives in the progress save, so the caller saves once after a change and coins and progress are written
    /// in the same snapshot. Engine-free.
    /// </summary>
    public sealed class EconomyService
    {
        public const string StartingSubject = "starting";

        readonly PlayerProgress progress;
        readonly List<CoinTransaction> journal = new List<CoinTransaction>();
        int held;

        public EconomyService(PlayerProgress progress, EconomyConfig config, bool enabled)
        {
            this.progress = progress ?? throw new ArgumentNullException(nameof(progress));
            Config = config ?? throw new ArgumentNullException(nameof(config));
            Enabled = enabled;
        }

        /// <summary>A change of the balance or of the coins held.</summary>
        public event Action<EconomyService> Changed;

        public bool Enabled { get; }
        public EconomyConfig Config { get; }
        public PlayerProgress Progress => progress;
        public Wallet Wallet => progress.Wallet;
        public int Balance => Wallet.Balance;
        /// <summary>Coins held by purchases under way.</summary>
        public int Held => held;
        /// <summary>Coins free to spend: the balance less those held.</summary>
        public int Available => Wallet.Balance - held;

        /// <summary>The transactions made since this service was made (the save keeps only their effects).</summary>
        public IReadOnlyList<CoinTransaction> Journal => journal;

        /// <summary>What a product costs now: its price, 0 with the economy off. Throws for an unknown product.</summary>
        public int PriceOf(string productId)
        {
            int price = Config.PriceOf(productId);
            return Enabled ? price : 0;
        }

        public PurchaseRefusal Check(string productId)
        {
            if (!EconomyProducts.IsKnown(productId)) return PurchaseRefusal.UnknownProduct;
            return PriceOf(productId) <= Available ? PurchaseRefusal.None : PurchaseRefusal.NotEnoughCoins;
        }

        public bool CanAfford(string productId) => Check(productId) == PurchaseRefusal.None;

        /// <summary>
        /// Begins buying a product before its action: the price is held. Refused (nothing held, nothing paid) for an
        /// unknown product or not enough coins.
        /// </summary>
        public CoinPurchase Begin(string productId)
        {
            PurchaseRefusal r = Check(productId);
            var purchase = new CoinPurchase(this, productId, r == PurchaseRefusal.UnknownProduct ? 0 : PriceOf(productId), r);
            if (r == PurchaseRefusal.None && purchase.Price > 0)
            {
                held += purchase.Price;
                Changed?.Invoke(this);
            }
            return purchase;
        }

        /// <summary>Buys a product whose action already happened, in one step (Begin then Commit). False: nothing paid.</summary>
        public bool TryBuy(string productId, out CoinPurchase purchase)
        {
            purchase = Begin(productId);
            return purchase.Commit();
        }

        /// <summary>
        /// Spends coins at once on something that is not a booster (a truck skin, Task 38, docs/TRUCK_SKINS.md): the
        /// coins free to spend (less those held) must cover it. Refused, nothing paid, with the economy off, for a
        /// negative amount or not enough coins. The caller saves the progress, so the coins and what they bought are
        /// written in the same snapshot.
        /// </summary>
        public PurchaseRefusal TrySpend(int amount, string subject, out CoinTransaction transaction)
        {
            transaction = null;
            if (!Enabled) return PurchaseRefusal.EconomyOff;
            if (amount < 0 || string.IsNullOrEmpty(subject)) return PurchaseRefusal.InvalidAmount;
            if (amount > Available) return PurchaseRefusal.NotEnoughCoins;
            if (amount == 0) return PurchaseRefusal.None;
            WalletRefusal r = Wallet.TryDebit(amount, subject, out transaction);
            if (r != WalletRefusal.None) return PurchaseRefusal.NotEnoughCoins;
            journal.Add(transaction);
            Changed?.Invoke(this);
            return PurchaseRefusal.None;
        }

        internal CoinTransaction Settle(CoinPurchase purchase, bool pay)
        {
            if (purchase.Price == 0) return null;
            held -= purchase.Price;
            CoinTransaction t = null;
            if (pay)
            {
                // Held, so there are always enough coins.
                WalletRefusal r = Wallet.TryDebit(purchase.Price, purchase.ProductId, out t);
                if (r != WalletRefusal.None) throw new InvalidOperationException("a held price could not be paid: " + r);
                journal.Add(t);
            }
            Changed?.Invoke(this);
            return t;
        }

        /// <summary>
        /// Opens the economy for the player, once (economy on): the starting coins, and every level already won counts as
        /// paid for at its best stars, so nothing won before the economy (an older save, classic play) pays afterwards.
        /// True when it opened now.
        /// </summary>
        public bool Open()
        {
            if (!Enabled || Wallet.StarterGranted) return false;
            if (Wallet.TryCredit(Config.StartingCoins, StartingSubject, null, out CoinTransaction t) == WalletRefusal.None && t != null) journal.Add(t);
            foreach (string id in progress.CompletedLevelIds) Wallet.MarkRewarded(id, progress.BestStars(id));
            Wallet.MarkStarterGranted();
            Changed?.Invoke(this);
            return true;
        }

        /// <summary>
        /// Pays the level's star milestones not paid yet (economy on and open): from the stars paid for up to its best
        /// stars. Nothing new, nothing paid: a second report of the same win, a replay without a new star, or a level not
        /// won. <paramref name="sourceResultId"/> names the win (LevelResult.ResultId) in the transaction.
        /// </summary>
        public LevelReward Reward(string levelId, string sourceResultId = null)
        {
            if (!Enabled || !Wallet.StarterGranted || string.IsNullOrEmpty(levelId)) return LevelReward.Nothing;
            int before = Wallet.RewardedStars(levelId);
            int best = progress.BestStars(levelId);
            if (best <= before) return LevelReward.Nothing;
            long coins = 0;
            for (int star = before + 1; star <= best; star++) coins += Config.CoinsForStar(star);
            CoinTransaction t = null;
            if (coins > 0)
            {
                WalletRefusal r = coins > int.MaxValue ? WalletRefusal.Overflow : Wallet.TryCredit((int)coins, levelId, sourceResultId, out t);
                // No room for the coins: the stars stay owed (a later reconcile pays them), nothing changes.
                if (r != WalletRefusal.None) return new LevelReward(levelId, before, before, 0, null, r);
                journal.Add(t);
            }
            Wallet.MarkRewarded(levelId, best);
            Changed?.Invoke(this);
            return new LevelReward(levelId, before, best, (int)coins, t, WalletRefusal.None);
        }

        /// <summary>
        /// Pays a daily puzzle's coins (Task 51, docs/DAILY.md; economy on and open). Which day pays, and that it pays once,
        /// is the daily ledger's to say (DailyRun.Finish): this only adds the coins. They are not a level's stars, so
        /// nothing is owed for them later.
        /// </summary>
        public LevelReward RewardDaily(string levelId, int stars, string sourceResultId)
        {
            if (!Enabled || !Wallet.StarterGranted || Config.DailyCoins == 0) return LevelReward.Nothing;
            WalletRefusal r = Grant(Config.DailyCoins, levelId, sourceResultId, out CoinTransaction t);
            if (r != WalletRefusal.None) return new LevelReward(levelId, 0, 0, 0, null, r);
            return new LevelReward(levelId, 0, stars, Config.DailyCoins, t, WalletRefusal.None);
        }

        /// <summary>
        /// Adds coins that are not a level's stars (a daily puzzle, a daily gift, an achievement). That they are given once is the caller's to
        /// keep, in the same progress (its ledger). Refused, nothing changes, when they do not fit.
        /// </summary>
        internal WalletRefusal Grant(int amount, string subject, string source, out CoinTransaction transaction)
        {
            WalletRefusal r = Wallet.TryCredit(amount, subject, source, out transaction);
            if (r != WalletRefusal.None) return r;
            journal.Add(transaction);
            Changed?.Invoke(this);
            return r;
        }

        /// <summary>
        /// Pays every star milestone owed (economy on and open): a level won while the economy was off after it opened, or
        /// a reward that could not be added. Each is paid once. Returns the coins paid.
        /// </summary>
        public int Reconcile()
        {
            if (!Enabled || !Wallet.StarterGranted) return 0;
            int paid = 0;
            var ids = new List<string>(progress.CompletedLevelIds);
            foreach (string id in ids)
            {
                LevelReward r = Reward(id);
                if (r.Paid) paid += r.Coins;
            }
            return paid;
        }
    }
}
