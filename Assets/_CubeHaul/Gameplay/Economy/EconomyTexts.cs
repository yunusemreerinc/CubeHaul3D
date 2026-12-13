using System;
using System.Collections.Generic;
using System.Globalization;

namespace CubeHaul.Gameplay.Economy
{
    /// <summary>The economy's words (Task 37, docs/ECONOMY.md), by key, in English like the other booster texts.</summary>
    public static class EconomyTexts
    {
        public const string Balance = "economy.balance";
        public const string Price = "economy.price";
        public const string Free = "economy.free";
        public const string NotEnough = "economy.not_enough";
        public const string Reward = "economy.reward";
        public const string NoReward = "economy.no_reward";

        static readonly Dictionary<string, string> English = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [Balance] = "{0} coins",
            [Price] = "{0}",
            [Free] = "Free",
            [NotEnough] = "{0} costs {1} coins; you have {2}.",
            [Reward] = "+{0} coins",
            [NoReward] = "No coins this time: this level's stars were paid already.",
        };

        public static IEnumerable<string> Keys => English.Keys;

        public static string Get(string key) => key != null && English.TryGetValue(key, out string text) ? text : key ?? "";

        static string N(int value) => value.ToString(CultureInfo.InvariantCulture);

        /// <summary>"120 coins".</summary>
        public static string BalanceLine(int balance) => string.Format(CultureInfo.InvariantCulture, Get(Balance), N(balance));

        /// <summary>A price badge: "25", or "Free" for 0.</summary>
        public static string PriceLine(int price) => price == 0 ? Get(Free) : string.Format(CultureInfo.InvariantCulture, Get(Price), N(price));

        /// <summary>Why a product cannot be bought: "+1 Slot costs 25 coins; you have 10."</summary>
        public static string NotEnoughLine(string productId, int price, int available) =>
            string.Format(CultureInfo.InvariantCulture, Get(NotEnough), EconomyProducts.NameOf(productId), N(price), N(available));

        /// <summary>"+20 coins".</summary>
        public static string RewardLine(int coins) => string.Format(CultureInfo.InvariantCulture, Get(Reward), N(coins));
    }
}
