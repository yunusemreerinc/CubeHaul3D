using System;
using System.Collections.Generic;

namespace CubeHaul.Gameplay.Gifts
{
    /// <summary>
    /// The daily gift's coins, one amount for each step of a seven day round (Task 52, docs/DAILY_GIFT.md): data, in
    /// economy.json ("rewards": { "calendar": [...] }). After the seventh the round starts again. Immutable. Engine-free.
    /// </summary>
    public sealed class RewardCalendar
    {
        public const int Steps = 7;

        readonly int[] coins;

        public RewardCalendar(IReadOnlyList<int> coins)
        {
            if (coins == null) throw new ArgumentNullException(nameof(coins));
            if (coins.Count != Steps) throw new ArgumentException($"the calendar has {Steps} steps, not {coins.Count}", nameof(coins));
            this.coins = new int[Steps];
            for (int i = 0; i < Steps; i++)
            {
                if (coins[i] < 1 || coins[i] > Economy.EconomyConfig.MaxAmount) throw new ArgumentOutOfRangeException(nameof(coins), $"step {i + 1} must give 1 to {Economy.EconomyConfig.MaxAmount} coins");
                this.coins[i] = coins[i];
            }
        }

        /// <summary>The coins of a step, 0 to 6.</summary>
        public int CoinsAt(int step) => coins[step];

        public bool ContentEquals(RewardCalendar other)
        {
            if (other == null) return false;
            for (int i = 0; i < Steps; i++)
                if (coins[i] != other.coins[i]) return false;
            return true;
        }
    }
}
