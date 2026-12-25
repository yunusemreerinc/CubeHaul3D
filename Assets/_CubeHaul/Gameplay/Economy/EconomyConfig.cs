using System;
using System.Collections.Generic;
using System.Globalization;
using CubeHaul.Gameplay.Boosters;
using CubeHaul.Gameplay.Gifts;
using CubeHaul.Levels.Json;

namespace CubeHaul.Gameplay.Economy
{
    /// <summary>
    /// The things coins buy (Task 37, docs/ECONOMY.md): the boosters of Tasks 32–35 and the classic +1 Slot. Ids are
    /// fixed strings, saved in transactions and read from the config; an id not listed here is refused everywhere.
    /// </summary>
    public static class EconomyProducts
    {
        public const string Hint = "hint";
        public const string Undo = "undo";
        public const string WildTruck = "wild-truck";
        public const string Shuffle = "shuffle";
        public const string AddSlot = "add-slot";

        public static readonly IReadOnlyList<string> All = new[] { Hint, Undo, WildTruck, Shuffle, AddSlot };

        public static bool IsKnown(string productId) => productId != null && Array.IndexOf((string[])All, productId) >= 0;

        public static string Of(BoosterKind kind)
        {
            switch (kind)
            {
                case BoosterKind.Hint: return Hint;
                case BoosterKind.Undo: return Undo;
                case BoosterKind.WildTruck: return WildTruck;
                case BoosterKind.Shuffle: return Shuffle;
                default: throw new ArgumentOutOfRangeException(nameof(kind));
            }
        }

        /// <summary>The name the player reads ("Hint", "+1 Slot").</summary>
        public static string NameOf(string productId)
        {
            switch (productId)
            {
                case Hint: return "Hint";
                case Undo: return "Undo";
                case WildTruck: return "Wild Truck";
                case Shuffle: return "Shuffle";
                case AddSlot: return "+1 Slot";
                default: throw new ArgumentException($"unknown product \"{productId}\"", nameof(productId));
            }
        }
    }

    /// <summary>
    /// The economy's numbers (Task 37, docs/ECONOMY.md): what each product costs and what a win pays. Draft balance
    /// values, kept in data (economy.json) so they can be tuned and tested without code. Every product has a price of 0
    /// or more; an unknown product, a negative or too large amount is refused when the config is read. Immutable.
    /// Engine-free.
    /// </summary>
    public sealed class EconomyConfig
    {
        public const string Format = "cubehaul.economy";
        public const int SchemaVersion = 1;
        /// <summary>The largest price or reward a config may hold.</summary>
        public const int MaxAmount = 1_000_000;

        readonly Dictionary<string, int> prices;

        public EconomyConfig(IReadOnlyDictionary<string, int> prices, int startingCoins, int firstWinCoins, int secondStarCoins, int thirdStarCoins, int dailyCoins = 0, RewardCalendar calendar = null)
        {
            if (prices == null) throw new ArgumentNullException(nameof(prices));
            this.prices = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, int> p in prices)
            {
                if (!EconomyProducts.IsKnown(p.Key)) throw new ArgumentException($"unknown product \"{p.Key}\"", nameof(prices));
                this.prices[p.Key] = CheckAmount(p.Value, "price of " + p.Key);
            }
            foreach (string id in EconomyProducts.All)
                if (!this.prices.ContainsKey(id)) throw new ArgumentException($"no price for \"{id}\"", nameof(prices));
            StartingCoins = CheckAmount(startingCoins, nameof(startingCoins));
            FirstWinCoins = CheckAmount(firstWinCoins, nameof(firstWinCoins));
            SecondStarCoins = CheckAmount(secondStarCoins, nameof(secondStarCoins));
            ThirdStarCoins = CheckAmount(thirdStarCoins, nameof(thirdStarCoins));
            DailyCoins = CheckAmount(dailyCoins, nameof(dailyCoins));
            Calendar = calendar;
        }

        static int CheckAmount(int value, string what)
        {
            if (value < 0 || value > MaxAmount) throw new ArgumentOutOfRangeException(what, $"{what} must be 0 to {MaxAmount}, not {value}");
            return value;
        }

        /// <summary>
        /// The draft values (docs/ECONOMY.md), the same as Gameplay/Economy/economy.json: a few hints or undos from the
        /// coins of one first win, a Wild Truck or a Shuffle for about two.
        /// </summary>
        public static readonly EconomyConfig Default = new EconomyConfig(new Dictionary<string, int>
        {
            [EconomyProducts.Hint] = 10,
            [EconomyProducts.Undo] = 5,
            [EconomyProducts.WildTruck] = 30,
            [EconomyProducts.Shuffle] = 20,
            [EconomyProducts.AddSlot] = 25,
        }, startingCoins: 100, firstWinCoins: 20, secondStarCoins: 10, thirdStarCoins: 15, dailyCoins: 30, calendar: new RewardCalendar(new[] { 10, 15, 20, 25, 30, 35, 50 }));

        /// <summary>Coins a player gets once, when the economy first opens for them.</summary>
        public int StartingCoins { get; }
        /// <summary>Coins for a level's first win (its first star).</summary>
        public int FirstWinCoins { get; }
        /// <summary>Coins the first time a level reaches 2 stars.</summary>
        public int SecondStarCoins { get; }
        /// <summary>Coins the first time a level reaches 3 stars.</summary>
        public int ThirdStarCoins { get; }
        /// <summary>Coins for a day's first Daily Puzzle win (Task 51, docs/DAILY.md); 0 in a file that does not name it.</summary>
        public int DailyCoins { get; }
        /// <summary>The daily gift's seven amounts (Task 52, docs/DAILY_GIFT.md); null in a file that does not name them: no gifts.</summary>
        public RewardCalendar Calendar { get; }

        /// <summary>The price of a product; throws for an unknown one.</summary>
        public int PriceOf(string productId)
        {
            if (productId == null || !prices.TryGetValue(productId, out int price)) throw new ArgumentException($"unknown product \"{productId}\"", nameof(productId));
            return price;
        }

        public bool TryPriceOf(string productId, out int price)
        {
            price = 0;
            return productId != null && prices.TryGetValue(productId, out price);
        }

        /// <summary>The coins for reaching star <paramref name="star"/> (1: the first win) of a level; 0 outside 1 to 3.</summary>
        public int CoinsForStar(int star)
        {
            switch (star)
            {
                case 1: return FirstWinCoins;
                case 2: return SecondStarCoins;
                case 3: return ThirdStarCoins;
                default: return 0;
            }
        }

        /// <summary>The most a single level can ever pay (every star once).</summary>
        public int MaxCoinsPerLevel => FirstWinCoins + SecondStarCoins + ThirdStarCoins;

        public bool ContentEquals(EconomyConfig other)
        {
            if (other == null || StartingCoins != other.StartingCoins || FirstWinCoins != other.FirstWinCoins || SecondStarCoins != other.SecondStarCoins ||
                ThirdStarCoins != other.ThirdStarCoins || DailyCoins != other.DailyCoins ||
                !(Calendar == null ? other.Calendar == null : Calendar.ContentEquals(other.Calendar))) return false;
            foreach (string id in EconomyProducts.All)
                if (PriceOf(id) != other.PriceOf(id)) return false;
            return true;
        }

        // ---- The file ----

        /// <summary>
        /// Reads economy.json:
        /// <code>
        /// { "format": "cubehaul.economy", "schemaVersion": 1,
        ///   "prices": { "hint": 10, "undo": 5, "wild-truck": 30, "shuffle": 20, "add-slot": 25 },
        ///   "rewards": { "starting": 100, "firstWin": 20, "secondStar": 10, "thirdStar": 15, "daily": 30,
        ///                "calendar": [10, 15, 20, 25, 30, 35, 50] } }
        /// </code>
        /// Every product must have a price; an unknown product, a negative, fractional or too large amount, or a missing
        /// field (only "daily", added in Task 51, and "calendar", in Task 52, may be left out: 0 and no gifts) is a problem, and a config with problems is not used (null).
        /// </summary>
        public static EconomyConfig Read(string text, out IReadOnlyList<string> problems)
        {
            var list = new List<string>();
            problems = list;
            JsonValue root;
            try
            {
                root = JsonParser.Parse(text ?? "");
            }
            catch (Exception e)
            {
                list.Add("not JSON: " + e.Message);
                return null;
            }
            if (!root.IsObject)
            {
                list.Add("not a JSON object");
                return null;
            }
            JsonValue format = root.Get("format");
            if (format == null || format.Kind != JsonKind.String || format.String != Format) list.Add("not a CubeHaul economy config");
            JsonValue version = root.Get("schemaVersion");
            if (version == null || !version.IsInteger || version.Number != SchemaVersion) list.Add($"schemaVersion must be {SchemaVersion}");
            var prices = new Dictionary<string, int>(StringComparer.Ordinal);
            JsonValue p = root.Get("prices");
            if (p == null || !p.IsObject) list.Add("no prices object");
            else
                foreach (KeyValuePair<string, JsonValue> m in p.Members)
                {
                    if (!EconomyProducts.IsKnown(m.Key)) list.Add($"unknown product \"{m.Key}\"");
                    else if (Amount(m.Value, "price of " + m.Key, list, out int price)) prices[m.Key] = price;
                }
            foreach (string id in EconomyProducts.All)
                if (p != null && p.IsObject && p.Get(id) == null) list.Add($"no price for \"{id}\"");
            int starting = 0, first = 0, second = 0, third = 0, daily = 0;
            RewardCalendar calendar = null;
            JsonValue r = root.Get("rewards");
            if (r == null || !r.IsObject) list.Add("no rewards object");
            else
            {
                foreach (KeyValuePair<string, JsonValue> m in r.Members)
                    if (m.Key != "starting" && m.Key != "firstWin" && m.Key != "secondStar" && m.Key != "thirdStar" && m.Key != "daily" && m.Key != "calendar") list.Add($"unknown reward \"{m.Key}\"");
                Reward(r, "starting", list, ref starting);
                Reward(r, "firstWin", list, ref first);
                Reward(r, "secondStar", list, ref second);
                Reward(r, "thirdStar", list, ref third);
                if (r.Get("daily") != null) Reward(r, "daily", list, ref daily);
                if (r.Get("calendar") != null) calendar = ReadCalendar(r.Get("calendar"), list);
            }
            return list.Count == 0 ? new EconomyConfig(prices, starting, first, second, third, daily, calendar) : null;
        }

        static void Reward(JsonValue rewards, string key, List<string> problems, ref int value)
        {
            JsonValue v = rewards.Get(key);
            if (v == null) problems.Add($"no reward \"{key}\"");
            else Amount(v, "reward " + key, problems, out value);
        }

        static RewardCalendar ReadCalendar(JsonValue v, List<string> problems)
        {
            if (!v.IsArray || v.Items.Count != RewardCalendar.Steps)
            {
                problems.Add($"reward calendar must be a list of {RewardCalendar.Steps} amounts");
                return null;
            }
            var coins = new List<int>();
            foreach (JsonValue item in v.Items)
            {
                if (!Amount(item, "reward calendar", problems, out int n)) return null;
                if (n == 0)
                {
                    problems.Add("reward calendar has a day with no coins");
                    return null;
                }
                coins.Add(n);
            }
            return new RewardCalendar(coins);
        }

        static bool Amount(JsonValue v, string what, List<string> problems, out int value)
        {
            value = 0;
            if (!v.IsInteger || v.Number < 0 || v.Number > MaxAmount)
            {
                problems.Add($"{what} must be a whole number from 0 to {MaxAmount.ToString(CultureInfo.InvariantCulture)}");
                return false;
            }
            value = (int)v.Number;
            return true;
        }
    }
}
