using System;
using System.Globalization;
using CubeHaul.Gameplay.Daily;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Progress;

namespace CubeHaul.Gameplay.Gifts
{
    /// <summary>
    /// The daily gifts collected, as the save keeps them (schema 7, Task 52, docs/DAILY_GIFT.md): the last day collected,
    /// the step of the seven day round that comes next, and the last gift's id. It only goes forward: a day missed takes
    /// nothing back. Engine-free.
    /// </summary>
    public sealed class DailyGiftState
    {
        /// <summary>The latest day a gift was collected for, or null.</summary>
        public DailyDay? LastDay { get; private set; }
        /// <summary>The step the next gift is from, 0 to 6.</summary>
        public int Step { get; private set; }
        /// <summary>The last gift's id, "gift-2026-12-25", or null. One day has one id, and days only go up, so none repeats.</summary>
        public string LastGrantId { get; private set; }

        public static string GrantIdFor(DailyDay day) => "gift-" + day.Id;

        /// <summary>The state read from a save; null when its parts do not belong together.</summary>
        public static DailyGiftState Restore(DailyDay? lastDay, int step, string grantId)
        {
            if (step < 0 || step >= RewardCalendar.Steps) return null;
            if (lastDay is DailyDay day ? grantId != GrantIdFor(day) : grantId != null || step != 0) return null;
            return new DailyGiftState { LastDay = lastDay, Step = step, LastGrantId = grantId };
        }

        internal void Advance(DailyDay day)
        {
            if (LastDay is DailyDay last && day <= last) throw new InvalidOperationException($"{day} is not after {last}");
            LastDay = day;
            LastGrantId = GrantIdFor(day);
            Step = (Step + 1) % RewardCalendar.Steps;
        }

        public DailyGiftState Clone() => Restore(LastDay, Step, LastGrantId);

        public bool ContentEquals(DailyGiftState other) =>
            other != null && LastDay == other.LastDay && Step == other.Step && string.Equals(LastGrantId, other.LastGrantId, StringComparison.Ordinal);

        public override string ToString() => LastDay is DailyDay day ? $"last gift {day}, step {Step}" : "no gifts";
    }

    public enum GiftRefusal
    {
        None,
        /// <summary>The economy is off or has no calendar: there are no gifts.</summary>
        Off,
        /// <summary>This day's gift was collected.</summary>
        Collected,
        /// <summary>The day is before the last one collected: the device's clock was turned back.</summary>
        Behind,
        /// <summary>The coins do not fit in the wallet: nothing was given or used up.</summary>
        WalletFull,
    }

    /// <summary>What collecting did: the coins and the gift's id, or why nothing happened.</summary>
    public sealed class GiftClaim
    {
        internal GiftClaim(GiftRefusal refusal, DailyDay day, int step = 0, CoinTransaction transaction = null)
        {
            Refusal = refusal;
            Day = day;
            Step = step;
            Transaction = transaction;
        }

        public GiftRefusal Refusal { get; }
        public bool Ok => Refusal == GiftRefusal.None;
        public DailyDay Day { get; }
        /// <summary>The step of the round given, 0 to 6.</summary>
        public int Step { get; }
        public CoinTransaction Transaction { get; }
        public int Coins => Transaction?.Amount ?? 0;
        /// <summary>The gift's id: the source of its transaction.</summary>
        public string GrantId => Transaction?.Source;
    }

    /// <summary>
    /// The daily gift (Task 52, docs/DAILY_GIFT.md): one gift a UTC day (<see cref="DailyDay"/>, as the Daily Puzzle), when
    /// the player collects it. The day must be later than the last one collected, so a second tap or the clock turned back
    /// gives nothing. The coins and the state change together in the same progress; the caller saves once after it, so the
    /// save has both or neither. No server: the clock is the device's. Engine-free.
    /// </summary>
    public sealed class DailyGiftService
    {
        readonly EconomyService economy;

        public DailyGiftService(EconomyService economy)
        {
            this.economy = economy ?? throw new ArgumentNullException(nameof(economy));
        }

        public RewardCalendar Calendar => economy.Config.Calendar;
        public DailyGiftState State => economy.Progress.Gift;
        /// <summary>There are gifts: the economy is on and open, and its config has a calendar.</summary>
        public bool IsOn => economy.Enabled && economy.Wallet.StarterGranted && Calendar != null;

        /// <summary>The coins of the next gift; 0 without gifts.</summary>
        public int NextCoins => IsOn ? Calendar.CoinsAt(State.Step) : 0;

        /// <summary>Why the day's gift cannot be collected; None when it can.</summary>
        public GiftRefusal Check(DailyDay day)
        {
            if (!IsOn) return GiftRefusal.Off;
            if (State.LastDay is DailyDay last && day <= last) return day == last ? GiftRefusal.Collected : GiftRefusal.Behind;
            return economy.Wallet.Check(NextCoins) == WalletRefusal.None ? GiftRefusal.None : GiftRefusal.WalletFull;
        }

        /// <summary>Collects the day's gift. Refused, nothing changes.</summary>
        public GiftClaim Claim(DailyDay day)
        {
            GiftRefusal refusal = Check(day);
            if (refusal != GiftRefusal.None) return new GiftClaim(refusal, day);
            int step = State.Step;
            if (economy.Grant(NextCoins, "daily-gift", DailyGiftState.GrantIdFor(day), out CoinTransaction t) != WalletRefusal.None) return new GiftClaim(GiftRefusal.WalletFull, day);
            State.Advance(day);
            return new GiftClaim(GiftRefusal.None, day, step, t);
        }
    }

    /// <summary>The Home card as it shows for a day.</summary>
    public readonly struct GiftCardModel
    {
        GiftCardModel(GiftRefusal state, int day, int filled, string line)
        {
            State = state;
            Day = day;
            Filled = filled;
            Line = line;
        }

        /// <summary>None: it can be collected. Off: no card.</summary>
        public GiftRefusal State { get; }
        public bool Visible => State != GiftRefusal.Off;
        public bool CanCollect => State == GiftRefusal.None;
        /// <summary>The day of the round shown, 1 to 7: the one to collect, or the one collected.</summary>
        public int Day { get; }
        /// <summary>Days of the round collected, 0 to 7.</summary>
        public int Filled { get; }
        public string Line { get; }
        public string Title => $"Daily gift · {Day.ToString(CultureInfo.InvariantCulture)} of {RewardCalendar.Steps.ToString(CultureInfo.InvariantCulture)}";

        /// <param name="saved">The last save worked; false says the gift is not saved yet.</param>
        public static GiftCardModel For(DailyGiftService gift, DailyDay today, bool saved = true)
        {
            GiftRefusal state = gift != null ? gift.Check(today) : GiftRefusal.Off;
            if (state == GiftRefusal.Off) return new GiftCardModel(state, 0, 0, "");
            int step = gift.State.Step;
            if (state == GiftRefusal.None || state == GiftRefusal.WalletFull)
                return new GiftCardModel(state, step + 1, step, state == GiftRefusal.None ? DailyGiftTexts.Ready(gift.NextCoins) : DailyGiftTexts.WalletFull);
            // Collected (or the clock is behind): the round as it is, the seventh day full rather than empty.
            int day = step == 0 ? RewardCalendar.Steps : step;
            return new GiftCardModel(state, day, day, saved ? DailyGiftTexts.Next(gift.State.LastDay.Value) : DailyGiftTexts.NotSaved);
        }
    }

    /// <summary>The daily gift's texts (English, as the game's others).</summary>
    public static class DailyGiftTexts
    {
        public const string Collect = "Collect";
        public const string Collected = "Collected";
        public const string WalletFull = "Wallet full: it waits for you.";
        public const string NotSaved = "Collected, but not saved yet.";

        /// <summary>"Today: 25 coins".</summary>
        public static string Ready(int coins) => $"Today: {coins.ToString(CultureInfo.InvariantCulture)} coins";

        /// <summary>When the next one is there, a date and no countdown: "Next: Dec 26, 00:00 UTC".</summary>
        public static string Next(DailyDay last) => $"Next: {new DailyDay(last.Number + 1).ShortName}, 00:00 UTC";
    }
}
