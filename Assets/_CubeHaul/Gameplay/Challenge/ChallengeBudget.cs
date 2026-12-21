using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Levels;

namespace CubeHaul.Gameplay.Challenge
{
    /// <summary>Why a challenge tactic cannot be used now (Task 49, docs/CHALLENGE.md).</summary>
    public enum ChallengeBlock
    {
        None = 0,
        /// <summary>This challenge does not list the tactic: it is off for the whole level.</summary>
        NotAllowed,
        /// <summary>The tactic is allowed but costs more than the budget has left; nothing is spent.</summary>
        NoBudget,
    }

    /// <summary>How much of the tactic budget is left, for the warnings (Task 49).</summary>
    public enum ChallengeState
    {
        /// <summary>Nothing has stopped being affordable yet.</summary>
        Plenty = 0,
        /// <summary>Something was spent and at least one allowed tactic no longer fits, but another still does.</summary>
        Low,
        /// <summary>No allowed tactic fits any more (or there never was one): only crate taps are left, which stay free.</summary>
        Exhausted,
    }

    /// <summary>One spend: what was used, what it cost and how the budget stood before and after.</summary>
    public readonly struct ChallengeSpend
    {
        public ChallengeSpend(string action, int cost, int remaining, ChallengeState before, ChallengeState after)
        {
            Action = action;
            Cost = cost;
            Remaining = remaining;
            Before = before;
            After = after;
        }

        public string Action { get; }
        public int Cost { get; }
        public int Remaining { get; }
        public ChallengeState Before { get; }
        public ChallengeState After { get; }

        /// <summary>The spend moved the budget to a worse state: time for a warning.</summary>
        public bool Worsened => After > Before;
    }

    /// <summary>
    /// The tactic budget of a challenge level (Task 49, docs/CHALLENGE.md). Tapping a crate is always free: in a
    /// classic level every crate is tapped exactly once, so a plain tap limit is either no limit or no win. What a
    /// challenge limits instead is the optional planning tactics (hint, undo, Wild Truck, Shuffle, +1 Slot): each one
    /// the level allows has a cost in tactic points, paid from one budget that is not coins. A tactic is charged only
    /// after it worked (<see cref="Spend"/> after the action, or <see cref="Try"/>); a refused, failed or cancelled one
    /// costs nothing. Undo never gives tactic points back, its own cost included. The budget starts full on every
    /// start and restart of the level (a new instance, <see cref="For"/>). When it runs out only the paid tactics stop:
    /// the board plays on with the classic stuck/won rules. Stars and coins are the normal ones (a tactic still counts
    /// as help, and still costs its coins when the economy is on). Engine-free.
    /// </summary>
    public sealed class ChallengeBudget
    {
        readonly ChallengeRules rules;
        readonly Dictionary<string, int> uses = new Dictionary<string, int>(StringComparer.Ordinal);

        public ChallengeBudget(ChallengeRules rules)
        {
            this.rules = rules?.DeepCopy() ?? throw new ArgumentNullException(nameof(rules));
            if (rules.Budget < ChallengeRules.MinBudget || rules.Budget > ChallengeRules.MaxBudget)
                throw new ArgumentOutOfRangeException(nameof(rules), "budget out of range");
            Remaining = rules.Budget;
        }

        /// <summary>The level's budget, full; null for a level that is not a challenge (every normal level).</summary>
        public static ChallengeBudget For(LevelDefinition level)
        {
            ChallengeRules challenge = level?.Challenge();
            return challenge == null ? null : new ChallengeBudget(challenge);
        }

        /// <summary>Raised after every spend.</summary>
        public event Action<ChallengeSpend> Spent;

        /// <summary>Tactic points at the start.</summary>
        public int Budget => rules.Budget;

        public int Remaining { get; private set; }

        public int Used => Budget - Remaining;

        /// <summary>The allowed tactics in canonical order (<see cref="ChallengeActions.All"/>).</summary>
        public IReadOnlyList<string> Allowed => ChallengeActions.All.Where(rules.Allows).ToArray();

        public bool Allows(string action) => rules.Allows(action);

        /// <summary>The tactic's cost; 0 when it is not allowed.</summary>
        public int CostOf(string action) => rules.CostOf(action);

        /// <summary>Times the tactic was paid for since the start.</summary>
        public int UsesOf(string action) => action != null && uses.TryGetValue(action, out int n) ? n : 0;

        public ChallengeBlock BlockerFor(string action)
        {
            if (!rules.Allows(action)) return ChallengeBlock.NotAllowed;
            return rules.CostOf(action) > Remaining ? ChallengeBlock.NoBudget : ChallengeBlock.None;
        }

        public bool CanAfford(string action) => BlockerFor(action) == ChallengeBlock.None;

        public ChallengeState State
        {
            get
            {
                IReadOnlyList<string> allowed = Allowed;
                if (!allowed.Any(a => rules.CostOf(a) <= Remaining)) return ChallengeState.Exhausted;
                if (Used > 0 && allowed.Any(a => rules.CostOf(a) > Remaining)) return ChallengeState.Low;
                return ChallengeState.Plenty;
            }
        }

        /// <summary>
        /// Pays for a tactic that has just worked. False, and nothing paid, when it is not allowed or not affordable
        /// (call <see cref="BlockerFor"/> first, before the action).
        /// </summary>
        public bool Spend(string action)
        {
            if (!CanAfford(action)) return false;
            ChallengeState before = State;
            int cost = rules.CostOf(action);
            Remaining -= cost;
            uses[action] = UsesOf(action) + 1;
            Spent?.Invoke(new ChallengeSpend(action, cost, Remaining, before, State));
            return true;
        }

        /// <summary>
        /// Checks the tactic, runs it and pays only when it reports success. The block, None when it was paid for; a
        /// failed action leaves the budget as it was and gives <see cref="ChallengeBlock.None"/> with false in
        /// <paramref name="worked"/>.
        /// </summary>
        public ChallengeBlock Try(string action, Func<bool> act, out bool worked)
        {
            if (act == null) throw new ArgumentNullException(nameof(act));
            worked = false;
            ChallengeBlock block = BlockerFor(action);
            if (block != ChallengeBlock.None) return block;
            worked = act();
            if (worked) Spend(action);
            return ChallengeBlock.None;
        }

        public override string ToString() => $"{Remaining}/{Budget} ({rules})";
    }

    /// <summary>The challenge's words (Task 49), by key, in English like the other booster texts.</summary>
    public static class ChallengeTexts
    {
        public const string Pill = "challenge.pill";
        public const string Cost = "challenge.cost";
        public const string Start = "challenge.start";
        public const string StartNoTactics = "challenge.start.no_tactics";
        public const string SpentLine = "challenge.spent";
        public const string Low = "challenge.low";
        public const string Exhausted = "challenge.exhausted";
        public const string NotAllowed = "challenge.block.not_allowed";
        public const string NoBudget = "challenge.block.no_budget";

        static readonly Dictionary<string, string> English = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [Pill] = "Tactics {0}/{1}",
            [Cost] = "{0}T",
            [Start] = "Challenge: {0} tactic points for {1}. Tapping crates is free.",
            [StartNoTactics] = "Challenge: no tactics, only crate taps. Tapping crates is free.",
            [SpentLine] = "{0}: -{1} tactic points, {2} left.",
            [Low] = "Tactic points running low: {0} left. {1} no longer fits.",
            [Exhausted] = "Tactic points used up: keep going, tapping crates stays free.",
            [NotAllowed] = "This challenge does not allow {0}.",
            [NoBudget] = "{0} costs {1} tactic points; {2} left.",
        };

        public static IEnumerable<string> Keys => English.Keys;

        public static string Get(string key) => key != null && English.TryGetValue(key, out string text) ? text : key ?? "";

        static string N(int value) => value.ToString(CultureInfo.InvariantCulture);

        static string F(string key, params object[] args) => string.Format(CultureInfo.InvariantCulture, Get(key), args);

        /// <summary>The tactic's name the player reads ("Undo", "+1 Slot"); the ids are the economy's products.</summary>
        public static string NameOf(string action) => EconomyProducts.NameOf(action);

        /// <summary>"Tactics 3/5".</summary>
        public static string PillLine(ChallengeBudget budget) => F(Pill, N(budget.Remaining), N(budget.Budget));

        /// <summary>A cost badge: "2T".</summary>
        public static string CostLine(int cost) => F(Cost, N(cost));

        /// <summary>What the level allows, said once when it starts.</summary>
        public static string StartLine(ChallengeBudget budget)
        {
            IReadOnlyList<string> allowed = budget.Allowed;
            if (allowed.Count == 0) return Get(StartNoTactics);
            string list = string.Join(", ", allowed.Select(a => $"{NameOf(a)} {N(budget.CostOf(a))}"));
            return F(Start, N(budget.Budget), list);
        }

        public static string SpendLine(ChallengeSpend spend) => F(SpentLine, NameOf(spend.Action), N(spend.Cost), N(spend.Remaining));

        /// <summary>The warning for a spend that made things worse; null when it did not.</summary>
        public static string WarningLine(ChallengeBudget budget, ChallengeSpend spend)
        {
            if (!spend.Worsened) return null;
            if (spend.After == ChallengeState.Exhausted) return Get(Exhausted);
            string gone = string.Join(", ", budget.Allowed.Where(a => budget.CostOf(a) > budget.Remaining).Select(NameOf));
            return F(Low, N(budget.Remaining), gone);
        }

        public static string BlockLine(ChallengeBudget budget, string action, ChallengeBlock block)
        {
            switch (block)
            {
                case ChallengeBlock.NotAllowed: return F(NotAllowed, NameOf(action));
                case ChallengeBlock.NoBudget: return F(NoBudget, NameOf(action), N(budget.CostOf(action)), N(budget.Remaining));
                default: return "";
            }
        }
    }
}
