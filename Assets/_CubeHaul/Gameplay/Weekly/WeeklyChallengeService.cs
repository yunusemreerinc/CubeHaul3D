using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CubeHaul.Gameplay.Daily;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Progress;

namespace CubeHaul.Gameplay.Weekly
{
    public enum WeeklyRefusal
    {
        None,
        /// <summary>The economy is off: there are no coins; the reward waits.</summary>
        Off,
        /// <summary>No such task or reward, not finished, or collected already.</summary>
        NothingToCollect,
        /// <summary>The coins do not fit in the wallet: nothing was given, the reward waits.</summary>
        WalletFull,
    }

    /// <summary>What collecting did: the coins given, or why none were.</summary>
    public readonly struct WeeklyClaim
    {
        public WeeklyClaim(WeeklyRefusal refusal, int coins)
        {
            Refusal = refusal;
            Coins = coins;
        }

        public WeeklyRefusal Refusal { get; }
        public int Coins { get; }
        public bool Ok => Refusal == WeeklyRefusal.None;
    }

    /// <summary>
    /// The weekly tasks over the player's progress (Task 54, docs/WEEKLY.md). <see cref="Roll"/> opens a new week,
    /// <see cref="Record"/> counts a level won in it, and the player collects each finished task once. All of it changes
    /// the same progress as the win and the wallet, and the caller saves once after it. A week already open keeps its tasks
    /// whatever the config says later, and with the clock turned back the latest week goes on. Engine-free.
    /// </summary>
    public sealed class WeeklyChallengeService
    {
        /// <summary>The subject of a weekly reward's coin transaction.</summary>
        public const string CoinSubject = "weekly";

        public WeeklyChallengeService(WeeklyConfig config, PlayerProgress progress, EconomyService economy = null)
        {
            Config = config ?? throw new ArgumentNullException(nameof(config));
            Progress = progress ?? throw new ArgumentNullException(nameof(progress));
            if (economy != null && economy.Progress != progress) throw new ArgumentException("the economy is over another progress", nameof(economy));
            Economy = economy;
        }

        public WeeklyConfig Config { get; }
        public PlayerProgress Progress { get; }
        public EconomyService Economy { get; }
        public WeeklyState State => Progress.Weekly;
        /// <summary>Coins are given now: the economy is on and open.</summary>
        public bool CoinsOn => Economy != null && Economy.Enabled && Economy.Wallet.StarterGranted;

        /// <summary>The tasks finished, collected or not.</summary>
        public int DoneCount => State.Tasks.Count(State.IsDone);

        /// <summary>A reward can be collected now.</summary>
        public bool HasReward => CoinsOn && (State.Owed.Count > 0 || State.Tasks.Any(t => State.IsDone(t) && !State.IsClaimed(t)));

        /// <summary>
        /// Opens the week when it is later than the saved one: its tasks are chosen from what the player can play now, and
        /// finished tasks left uncollected stay owed. A week that got no task (nothing could be done) is tried again. True
        /// when the progress changed.
        /// </summary>
        public bool Roll(IsoWeek now, Func<WeeklyAccess> access)
        {
            if (access == null) throw new ArgumentNullException(nameof(access));
            bool same = false;
            if (State.Week is IsoWeek week)
            {
                if (now < week || (now == week && State.Tasks.Count > 0)) return false;
                same = now == week;
            }
            IReadOnlyList<WeeklyTask> chosen = Config.Choose(now, access());
            if (same && chosen.Count == 0) return false;
            State.Begin(now, chosen);
            return true;
        }

        /// <summary>
        /// Counts a level of the catalog won now, for the open week (<see cref="Roll"/> first). Only a won result counts; the
        /// same one again, or the level won again in the week, adds nothing. True when the progress changed.
        /// </summary>
        public bool Record(LevelCatalog catalog, LevelResult result)
        {
            if (catalog == null) throw new ArgumentNullException(nameof(catalog));
            if (result == null) throw new ArgumentNullException(nameof(result));
            int index = catalog.IndexOf(result.LevelId);
            if (!result.Won || index < 0 || State.Week == null) return false;
            if (catalog.Layout == null) return State.Record(result.LevelId, null, result.HelpUsed == 0);
            int theme = catalog.Layout.ThemeOf(index);
            if (theme < 0) return false; // in no theme: not a level the player can choose
            return State.Record(catalog[catalog.Layout.BaseOf(index)].LevelId, catalog.Layout.Theme(theme).ThemeId, result.HelpUsed == 0);
        }

        /// <summary>Collects a finished task of the open week. Refused, nothing changes.</summary>
        public WeeklyClaim Claim(string taskId)
        {
            if (!CoinsOn) return new WeeklyClaim(WeeklyRefusal.Off, 0);
            WeeklyTask task = State.Tasks.FirstOrDefault(t => t.Id == taskId);
            if (task == null || !State.IsDone(task) || State.IsClaimed(task)) return new WeeklyClaim(WeeklyRefusal.NothingToCollect, 0);
            if (Economy.Grant(task.Coins, CoinSubject, task.GrantIdFor(State.Week.Value), out _) != WalletRefusal.None) return new WeeklyClaim(WeeklyRefusal.WalletFull, 0);
            State.MarkClaimed(task);
            return new WeeklyClaim(WeeklyRefusal.None, task.Coins);
        }

        /// <summary>Collects the rewards of earlier weeks, each that fits. Refused when none was given.</summary>
        public WeeklyClaim ClaimOwed()
        {
            if (!CoinsOn) return new WeeklyClaim(WeeklyRefusal.Off, 0);
            if (State.Owed.Count == 0) return new WeeklyClaim(WeeklyRefusal.NothingToCollect, 0);
            int coins = 0;
            foreach (WeeklyOwed o in State.Owed.ToArray())
            {
                if (Economy.Grant(o.Coins, CoinSubject, o.GrantId, out _) != WalletRefusal.None) continue;
                State.RemoveOwed(o.GrantId);
                coins += o.Coins;
            }
            return new WeeklyClaim(coins > 0 ? WeeklyRefusal.None : WeeklyRefusal.WalletFull, coins);
        }

        /// <summary>The page's cards: the week's tasks in their order.</summary>
        public IReadOnlyList<WeeklyCard> Cards() => State.Tasks.Select(t => new WeeklyCard(t, State, CoinsOn)).ToArray();

        /// <summary>The coins waiting from earlier weeks; 0 with the economy off (they are kept, not shown).</summary>
        public int OwedCoins => CoinsOn ? (int)Math.Min(State.Owed.Sum(o => (long)o.Coins), int.MaxValue) : 0;
    }

    /// <summary>A weekly task as the page shows it.</summary>
    public sealed class WeeklyCard
    {
        internal WeeklyCard(WeeklyTask task, WeeklyState state, bool coinsOn)
        {
            Task = task;
            Have = Math.Min(state.Count(task), task.Target);
            IsDone = state.IsDone(task);
            CanCollect = IsDone && coinsOn && !state.IsClaimed(task);
            StateLine = !IsDone ? WeeklyTexts.Progress(Have, task.Target) : state.IsClaimed(task) ? WeeklyTexts.Collected : WeeklyTexts.Done;
            RewardLine = coinsOn ? WeeklyTexts.Coins(task.Coins) : "";
        }

        public WeeklyTask Task { get; }
        /// <summary>How far it is, never past the target.</summary>
        public int Have { get; }
        /// <summary>0 to 1.</summary>
        public float Fraction => (float)Have / Task.Target;
        public bool IsDone { get; }
        public bool CanCollect { get; }
        public string Text => WeeklyTexts.Describe(Task);
        /// <summary>"2 / 3", "Done" or "Collected".</summary>
        public string StateLine { get; }
        /// <summary>"+30 coins"; empty with the economy off.</summary>
        public string RewardLine { get; }
    }

    /// <summary>The weekly tasks' texts (English, as the game's others).</summary>
    public static class WeeklyTexts
    {
        public const string Title = "Weekly Tasks";
        public const string Button = "Weekly";
        public const string Collect = "Collect";
        public const string Collected = "Collected";
        public const string Done = "Done";
        public const string RewardReady = "Reward ready";
        public const string NoTasks = "Win more levels to get weekly tasks.";
        public const string WalletFull = "Wallet full: it waits for you.";
        public const string NotSaved = "Not saved yet. The game will try again.";

        public static string Describe(WeeklyTask task)
        {
            string n = N(task.Target);
            bool one = task.Target == 1;
            switch (task.Kind)
            {
                case WeeklyKind.Levels: return one ? "Win a level" : $"Win {n} different levels";
                case WeeklyKind.Themes: return one ? "Win a level in any theme" : $"Win levels in {n} themes";
                default: return one ? "Win a level without boosters" : $"Win {n} levels without boosters";
            }
        }

        public static string Progress(int have, int target) => $"{N(have)} / {N(target)}";
        public static string Coins(int coins) => $"+{N(coins)} coins";
        /// <summary>The rewards kept from earlier weeks.</summary>
        public static string Owed(int coins) => $"From earlier weeks: {N(coins)} coins";

        /// <summary>
        /// When the open week ends: "Ends in 2 d 5 h (Monday 00:00 UTC)", or, with the clock turned back to before it, its
        /// date: "Ends Jan 4, 00:00 UTC".
        /// </summary>
        public static string Ends(IsoWeek week, DateTime now)
        {
            DateTime utc = now.Kind == DateTimeKind.Local ? now.ToUniversalTime() : now;
            TimeSpan left = week.EndDay.StartUtc - utc;
            if (IsoWeek.Of(now) != week) return $"Ends {week.EndDay.ShortName}, 00:00 UTC";
            string time = left.TotalDays >= 1 ? $"{N(left.Days)} d {N(left.Hours)} h" : DailyTexts.Countdown(left);
            return $"Ends in {time} (Monday 00:00 UTC)";
        }

        /// <summary>The Home button's second line: "Reward ready", else "1 / 3" (nothing in a week without tasks).</summary>
        public static string HomeLine(WeeklyChallengeService weekly) =>
            weekly.HasReward ? RewardReady : weekly.State.Tasks.Count == 0 ? "" : Progress(weekly.DoneCount, weekly.State.Tasks.Count);

        static string N(int n) => n.ToString(CultureInfo.InvariantCulture);
    }
}
