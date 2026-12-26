using System;
using System.Collections.Generic;
using CubeHaul.Gameplay.Achievements;
using CubeHaul.Gameplay.Daily;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Endless;
using CubeHaul.Gameplay.Garage;
using CubeHaul.Gameplay.Gifts;
using CubeHaul.Gameplay.Weekly;

namespace CubeHaul.Gameplay.Progress
{
    /// <summary>
    /// What the player has done (Task 19, docs/PROGRESS.md): the level they are on and the levels they have completed.
    /// Levels are named by their <c>levelId</c>, never by their place in the list, so adding, moving or removing
    /// levels in a later version never shifts anyone's progress onto other levels. Ids of levels this version does not
    /// know are kept as they are (a level taken out and put back keeps its completion). From schema 3 (Task 36,
    /// docs/STARS.md) it also keeps each level's best stars and the count of results recorded; from schema 4 (Task 37,
    /// docs/ECONOMY.md) the coin <see cref="Wallet"/>, so coins and progress are always saved together; from schema 5
    /// (Task 38, docs/TRUCK_SKINS.md) the truck skins unlocked and chosen (<see cref="Garage"/>);
    /// from schema 6 (Task 51, docs/DAILY.md) the daily puzzles won (<see cref="Daily"/>);
    /// from schema 7 (Task 52, docs/DAILY_GIFT.md) the daily gifts collected (<see cref="Gift"/>);
    /// from schema 8 (Task 53, docs/ACHIEVEMENTS.md) the achievements unlocked (<see cref="Achievements"/>);
    /// from schema 9 (Task 54, docs/WEEKLY.md) the weekly tasks (<see cref="Weekly"/>);
    /// from schema 10 (Task 55, docs/ENDLESS.md) the Endless mode's run and best (<see cref="Endless"/>);
    /// from schema 11 (Task 56, docs/DIFFICULTY_BANDS.md) its difficulties. Engine-free.
    /// </summary>
    public sealed class PlayerProgress
    {
        /// <summary>The save's schema version this build writes (ProgressCodec reads it and every older one).</summary>
        public const int CurrentSchemaVersion = 11;

        readonly List<string> completed = new List<string>();
        readonly HashSet<string> completedSet = new HashSet<string>(StringComparer.Ordinal);
        readonly List<string> starred = new List<string>();
        readonly Dictionary<string, int> bestStars = new Dictionary<string, int>(StringComparer.Ordinal);

        /// <summary>The level the player last chose or reached, or null (none yet).</summary>
        public string SelectedLevelId { get; set; }

        /// <summary>Completed level ids, in the order they were first completed.</summary>
        public IReadOnlyList<string> CompletedLevelIds => completed;

        public int CompletedCount => completed.Count;

        /// <summary>
        /// The tutorial version the player finished or skipped (Task 31, docs/TUTORIAL.md); 0: not yet. Schema 2; a schema 1
        /// save reads as 0. It never completes a level or gives anything.
        /// </summary>
        public int TutorialVersion { get; set; }

        /// <summary>Records the tutorial as done at this version; false if it already was at that version or a later one.</summary>
        public bool MarkTutorialDone(int version)
        {
            if (version <= TutorialVersion) return false;
            TutorialVersion = version;
            return true;
        }

        public bool IsCompleted(string levelId) => levelId != null && completedSet.Contains(levelId);

        /// <summary>Marks a level completed; false if it already was (or the id is empty).</summary>
        public bool MarkCompleted(string levelId)
        {
            if (string.IsNullOrEmpty(levelId) || !completedSet.Add(levelId)) return false;
            completed.Add(levelId);
            return true;
        }

        // ---- Stars (schema 3, Task 36) ----

        /// <summary>Levels with measured stars, in the order they first got them.</summary>
        public IReadOnlyList<string> StarredLevelIds => starred;

        /// <summary>
        /// Results recorded so far (schema 3): each recorded result takes the next number, so result ids never repeat in a
        /// save. A save from before schema 3 starts at 0.
        /// </summary>
        public int ResultSequence { get; set; }

        /// <summary>
        /// The level's best measured stars (1 to 3), or 0: none measured. A level completed before stars were measured
        /// (an older save) has none; see <see cref="BestStars"/> and <see cref="IsLegacyCompletion"/>.
        /// </summary>
        public int MeasuredStars(string levelId) => levelId != null && bestStars.TryGetValue(levelId, out int n) ? n : 0;

        /// <summary>
        /// The level's best stars to show: the measured best; 1 for a level completed before stars were measured (it was
        /// won, how is not known, so never more); 0 for a level not won.
        /// </summary>
        public int BestStars(string levelId)
        {
            int measured = MeasuredStars(levelId);
            if (measured > 0) return measured;
            return IsCompleted(levelId) ? 1 : 0;
        }

        /// <summary>Completed before stars were measured (an older save) and not won since.</summary>
        public bool IsLegacyCompletion(string levelId) => IsCompleted(levelId) && MeasuredStars(levelId) == 0;

        /// <summary>
        /// Keeps <paramref name="stars"/> (1 to 3) as the level's best if it beats the best so far; a lower score never
        /// lowers it. The level is marked completed too. Returns the best measured stars after it.
        /// </summary>
        public int RecordStars(string levelId, int stars)
        {
            if (string.IsNullOrEmpty(levelId)) throw new ArgumentException("no level id", nameof(levelId));
            if (stars < 1 || stars > StarRules.MaxStars) throw new ArgumentOutOfRangeException(nameof(stars), "1 to 3 stars");
            MarkCompleted(levelId);
            int before = MeasuredStars(levelId);
            if (stars <= before) return before;
            if (before == 0) starred.Add(levelId);
            bestStars[levelId] = stars;
            return stars;
        }

        /// <summary>The next result id: "result-000001-strawberry" (the count of results, then the level).</summary>
        public string IssueResultId(string levelId)
        {
            if (string.IsNullOrEmpty(levelId)) throw new ArgumentException("no level id", nameof(levelId));
            if (ResultSequence == int.MaxValue) throw new InvalidOperationException("no result ids left");
            ResultSequence++;
            return FormatResultId(ResultSequence, levelId);
        }

        /// <summary>
        /// Records a win: it takes the next result id, its level (or boss, Task 50) is completed, its stars become the
        /// best if they beat it, and the result is stamped with the id and the best before and after. A result that is not
        /// won or was recorded already is refused.
        /// </summary>
        public void Record(LevelResult result)
        {
            if (result == null) throw new ArgumentNullException(nameof(result));
            if (!result.Won) throw new ArgumentException("only a win is recorded", nameof(result));
            if (result.IsRecorded) throw new ArgumentException("the result was recorded already", nameof(result));
            bool first = !IsCompleted(result.LevelId);
            int before = BestStars(result.LevelId);
            string id = IssueResultId(result.LevelId);
            int measured = RecordStars(result.LevelId, result.Stars);
            result.Stamp(id, before, Math.Max(before, measured), first);
        }

        public static string FormatResultId(int sequence, string levelId) =>
            "result-" + sequence.ToString("D6", System.Globalization.CultureInfo.InvariantCulture) + "-" + levelId;

        // ---- Coins (schema 4, Task 37) ----

        Wallet wallet = new Wallet();

        /// <summary>
        /// The player's coins (Task 37, docs/ECONOMY.md): balance, transaction count, starting coins given, stars already
        /// paid for. Kept in this save so a win and its reward are written in the same snapshot. A save from before schema
        /// 4 reads with an empty wallet (0 coins, nothing given yet).
        /// </summary>
        public Wallet Wallet
        {
            get => wallet;
            set => wallet = value ?? throw new ArgumentNullException(nameof(value));
        }

        // ---- Truck skins (schema 5, Task 38) ----

        GarageState garage = new GarageState();

        /// <summary>
        /// The truck skins unlocked and the one chosen, by skin id (Task 38, docs/TRUCK_SKINS.md). Kept in this save with
        /// the wallet, so the coins paid for a skin and the skin are written in the same snapshot. A save from before
        /// schema 5 reads with none unlocked and none chosen (the default skin).
        /// </summary>
        public GarageState Garage
        {
            get => garage;
            set => garage = value ?? throw new ArgumentNullException(nameof(value));
        }

        // ---- Daily puzzles (schema 6, Task 51) ----

        DailyLedger daily = new DailyLedger();

        /// <summary>
        /// The daily puzzles won, by day (Task 51, docs/DAILY.md): apart from the levels, so a day completes, stars and
        /// opens nothing. Kept in this save with the wallet, so a day and its coins are written in the same snapshot. A
        /// save from before schema 6 reads with none.
        /// </summary>
        public DailyLedger Daily
        {
            get => daily;
            set => daily = value ?? throw new ArgumentNullException(nameof(value));
        }

        // ---- Daily gifts (schema 7, Task 52) ----

        DailyGiftState gift = new DailyGiftState();

        /// <summary>
        /// The daily gifts collected (Task 52, docs/DAILY_GIFT.md): the last day, the step of the round and the last gift's
        /// id. Kept in this save with the wallet, so a gift and its coins are written in the same snapshot. A save from
        /// before schema 7 reads with none.
        /// </summary>
        public DailyGiftState Gift
        {
            get => gift;
            set => gift = value ?? throw new ArgumentNullException(nameof(value));
        }

        // ---- Achievements (schema 8, Task 53) ----

        AchievementLedger achievements = new AchievementLedger();

        /// <summary>
        /// The achievements unlocked, and whether their coins were given (Task 53, docs/ACHIEVEMENTS.md). Kept in this save
        /// with the wallet, so an achievement and its coins are written in the same snapshot. A save from before schema 8
        /// reads with none; those its levels have already earned unlock when the game opens.
        /// </summary>
        public AchievementLedger Achievements
        {
            get => achievements;
            set => achievements = value ?? throw new ArgumentNullException(nameof(value));
        }

        // ---- Weekly tasks (schema 9, Task 54) ----

        WeeklyState weekly = new WeeklyState();

        /// <summary>
        /// The week's tasks, what was won in it and the rewards not collected yet (Task 54, docs/WEEKLY.md). Kept in this
        /// save with the wallet, so a win, its tasks and their coins are written in the same snapshot. A save from before
        /// schema 9 reads with none.
        /// </summary>
        public WeeklyState Weekly
        {
            get => weekly;
            set => weekly = value ?? throw new ArgumentNullException(nameof(value));
        }

        // ---- Endless (schema 10, Task 55) ----

        EndlessState endless = new EndlessState();

        /// <summary>
        /// The Endless mode's run, best stage and score (Task 55, docs/ENDLESS.md), apart from the levels' progress. Kept in
        /// this save with the wallet, so a stage cleared and its coins are written in the same snapshot. A save from before
        /// schema 10 reads with none; one from before schema 11 with no difficulty chosen.
        /// </summary>
        public EndlessState Endless
        {
            get => endless;
            set => endless = value ?? throw new ArgumentNullException(nameof(value));
        }

        public PlayerProgress Clone()
        {
            var copy = new PlayerProgress { SelectedLevelId = SelectedLevelId, TutorialVersion = TutorialVersion, ResultSequence = ResultSequence, Wallet = wallet.Clone(), Garage = garage.Clone(), Daily = daily.Clone(), Gift = gift.Clone(), Achievements = achievements.Clone(), Weekly = weekly.Clone(), Endless = endless.Clone() };
            foreach (string id in completed) copy.MarkCompleted(id);
            foreach (string id in starred) copy.RecordStars(id, bestStars[id]);
            return copy;
        }

        public bool ContentEquals(PlayerProgress other)
        {
            if (other == null || !string.Equals(SelectedLevelId, other.SelectedLevelId, StringComparison.Ordinal) || completed.Count != other.completed.Count ||
                TutorialVersion != other.TutorialVersion || ResultSequence != other.ResultSequence || starred.Count != other.starred.Count ||
                !wallet.ContentEquals(other.wallet) || !garage.ContentEquals(other.garage) || !daily.ContentEquals(other.daily) || !gift.ContentEquals(other.gift) ||
                !achievements.ContentEquals(other.achievements) || !weekly.ContentEquals(other.weekly) || !endless.ContentEquals(other.endless)) return false;
            for (int i = 0; i < completed.Count; i++)
                if (!string.Equals(completed[i], other.completed[i], StringComparison.Ordinal)) return false;
            for (int i = 0; i < starred.Count; i++)
                if (!string.Equals(starred[i], other.starred[i], StringComparison.Ordinal) || bestStars[starred[i]] != other.bestStars[starred[i]]) return false;
            return true;
        }

        public override string ToString() =>
            $"on {SelectedLevelId ?? "(none)"}, {completed.Count} completed, {starred.Count} with stars, {ResultSequence} results, tutorial {TutorialVersion}, {wallet}, {garage}, {daily}, {gift}, {achievements}, {weekly}, {endless}";
    }
}
