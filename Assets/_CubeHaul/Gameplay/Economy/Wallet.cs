using System;
using System.Collections.Generic;
using System.Globalization;

namespace CubeHaul.Gameplay.Economy
{
    public enum CoinTransactionKind
    {
        /// <summary>Coins given: the starting coins, a level's rewards.</summary>
        Grant,
        /// <summary>Coins paid for a product.</summary>
        Spend,
    }

    /// <summary>One change of the balance, with its unique id in this save (Task 37, docs/ECONOMY.md).</summary>
    public sealed class CoinTransaction
    {
        public CoinTransaction(string id, CoinTransactionKind kind, int amount, string subject, string source, int balanceAfter)
        {
            Id = id;
            Kind = kind;
            Amount = amount;
            Subject = subject;
            Source = source;
            BalanceAfter = balanceAfter;
        }

        /// <summary>"tx-000007-spend-hint": the save's transaction count, the kind and the subject.</summary>
        public string Id { get; }
        public CoinTransactionKind Kind { get; }
        /// <summary>Coins moved (never negative; the kind says which way).</summary>
        public int Amount { get; }
        /// <summary>The product bought, the level rewarded, or "starting".</summary>
        public string Subject { get; }
        /// <summary>What caused it: the level result id of a reward, or null.</summary>
        public string Source { get; }
        public int BalanceAfter { get; }

        public override string ToString() => $"{Id}: {(Kind == CoinTransactionKind.Grant ? "+" : "-")}{Amount} ({Subject}{(Source != null ? ", " + Source : "")}) → {BalanceAfter}";
    }

    /// <summary>Why a change of the balance was refused.</summary>
    public enum WalletRefusal
    {
        None,
        /// <summary>A negative amount.</summary>
        NegativeAmount,
        /// <summary>The balance would go below 0.</summary>
        NotEnoughCoins,
        /// <summary>The balance would go past int.MaxValue.</summary>
        Overflow,
    }

    /// <summary>
    /// The player's coins (Task 37, docs/ECONOMY.md), kept in the progress save (schema 4) so coins and progress are
    /// written together, in one checked snapshot, and can never drift apart. The balance is never negative and never
    /// overflows: such a change is refused and nothing changes. <see cref="RewardedStars"/> remembers, per level id, the
    /// stars already paid for, so a reward is paid once however often a win is reported, replayed or recovered.
    /// Engine-free.
    /// </summary>
    public sealed class Wallet
    {
        readonly List<string> rewardedOrder = new List<string>();
        readonly Dictionary<string, int> rewarded = new Dictionary<string, int>(StringComparer.Ordinal);

        public int Balance { get; private set; }
        /// <summary>Transactions made so far: each takes the next number, so ids never repeat in a save.</summary>
        public int TransactionSequence { get; private set; }
        /// <summary>The starting coins were given.</summary>
        public bool StarterGranted { get; private set; }

        /// <summary>Levels with stars paid for, in the order first paid.</summary>
        public IReadOnlyList<string> RewardedLevelIds => rewardedOrder;

        /// <summary>The stars of the level already paid for (0 to 3).</summary>
        public int RewardedStars(string levelId) => levelId != null && rewarded.TryGetValue(levelId, out int n) ? n : 0;

        /// <summary>A wallet as read from a save (the codec checks the values first).</summary>
        public static Wallet Restore(int balance, int sequence, bool starterGranted, IEnumerable<KeyValuePair<string, int>> rewardedStars)
        {
            if (balance < 0) throw new ArgumentOutOfRangeException(nameof(balance));
            if (sequence < 0) throw new ArgumentOutOfRangeException(nameof(sequence));
            var w = new Wallet { Balance = balance, TransactionSequence = sequence, StarterGranted = starterGranted };
            if (rewardedStars != null)
                foreach (KeyValuePair<string, int> r in rewardedStars) w.MarkRewarded(r.Key, r.Value);
            return w;
        }

        /// <summary>Why adding (<paramref name="amount"/> ≥ 0) or taking (&lt; 0) these coins would be refused; None if not.</summary>
        public WalletRefusal Check(long delta)
        {
            long after = Balance + delta;
            if (after < 0) return WalletRefusal.NotEnoughCoins;
            if (after > int.MaxValue) return WalletRefusal.Overflow;
            return WalletRefusal.None;
        }

        /// <summary>Adds coins; refused (nothing changes) for a negative amount or past int.MaxValue.</summary>
        public WalletRefusal TryCredit(int amount, string subject, string source, out CoinTransaction transaction)
        {
            transaction = null;
            if (amount < 0) return WalletRefusal.NegativeAmount;
            WalletRefusal r = Check(amount);
            if (r != WalletRefusal.None) return r;
            Balance += amount;
            transaction = new CoinTransaction(NextId("grant", subject), CoinTransactionKind.Grant, amount, subject, source, Balance);
            return WalletRefusal.None;
        }

        /// <summary>Takes coins; refused (nothing changes) for a negative amount or more than the balance.</summary>
        public WalletRefusal TryDebit(int amount, string subject, out CoinTransaction transaction)
        {
            transaction = null;
            if (amount < 0) return WalletRefusal.NegativeAmount;
            WalletRefusal r = Check(-(long)amount);
            if (r != WalletRefusal.None) return r;
            Balance -= amount;
            transaction = new CoinTransaction(NextId("spend", subject), CoinTransactionKind.Spend, amount, subject, null, Balance);
            return WalletRefusal.None;
        }

        string NextId(string kind, string subject)
        {
            if (TransactionSequence == int.MaxValue) throw new InvalidOperationException("no transaction ids left");
            TransactionSequence++;
            return "tx-" + TransactionSequence.ToString("D6", CultureInfo.InvariantCulture) + "-" + kind + "-" + subject;
        }

        /// <summary>Records the starting coins as given (once).</summary>
        public void MarkStarterGranted() => StarterGranted = true;

        /// <summary>Records the level's stars up to <paramref name="stars"/> as paid for; it never goes down.</summary>
        public void MarkRewarded(string levelId, int stars)
        {
            if (string.IsNullOrEmpty(levelId)) throw new ArgumentException("no level id", nameof(levelId));
            if (stars < 0 || stars > 3) throw new ArgumentOutOfRangeException(nameof(stars));
            if (stars <= RewardedStars(levelId)) return;
            if (!rewarded.ContainsKey(levelId)) rewardedOrder.Add(levelId);
            rewarded[levelId] = stars;
        }

        public Wallet Clone() => Restore(Balance, TransactionSequence, StarterGranted, Pairs());

        public IEnumerable<KeyValuePair<string, int>> Pairs()
        {
            foreach (string id in rewardedOrder) yield return new KeyValuePair<string, int>(id, rewarded[id]);
        }

        public bool ContentEquals(Wallet other)
        {
            if (other == null || Balance != other.Balance || TransactionSequence != other.TransactionSequence || StarterGranted != other.StarterGranted ||
                rewardedOrder.Count != other.rewardedOrder.Count) return false;
            for (int i = 0; i < rewardedOrder.Count; i++)
                if (!string.Equals(rewardedOrder[i], other.rewardedOrder[i], StringComparison.Ordinal) || rewarded[rewardedOrder[i]] != other.rewarded[rewardedOrder[i]])
                    return false;
            return true;
        }

        public override string ToString() => $"{Balance} coins, {TransactionSequence} transactions, {rewardedOrder.Count} levels rewarded";
    }
}
