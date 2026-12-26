using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using CubeHaul.Gameplay.Achievements;
using CubeHaul.Gameplay.Daily;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Garage;
using CubeHaul.Gameplay.Endless;
using CubeHaul.Gameplay.Gifts;
using CubeHaul.Gameplay.Weekly;
using CubeHaul.Levels.Json;

namespace CubeHaul.Gameplay.Progress
{
    /// <summary>How reading a save went.</summary>
    public enum ProgressReadStatus
    {
        /// <summary>Read; written by this schema version or an older one (then migrated).</summary>
        Ok,
        /// <summary>Not a save, cut short, edited, or not valid: nothing of it is used.</summary>
        Corrupt,
        /// <summary>A save from a newer version of the game: not understood, nothing of it is used (it is kept aside).</summary>
        NewerVersion,
    }

    public readonly struct ProgressReadResult
    {
        public ProgressReadResult(ProgressReadStatus status, PlayerProgress progress, int schemaVersion, string problem)
        {
            Status = status;
            Progress = progress;
            SchemaVersion = schemaVersion;
            Problem = problem;
        }

        public ProgressReadStatus Status { get; }
        /// <summary>The progress read (Ok), or null.</summary>
        public PlayerProgress Progress { get; }
        /// <summary>The schema version the save said it had, or 0.</summary>
        public int SchemaVersion { get; }
        /// <summary>Why it could not be used, or null.</summary>
        public string Problem { get; }
        public bool Ok => Status == ProgressReadStatus.Ok;
    }

    /// <summary>
    /// The save's text (Task 19, docs/PROGRESS.md): versioned JSON with a checksum, so a file cut short or edited by hand
    /// is recognised and never half-used.
    /// <code>
    /// { "format": "cubehaul.progress", "schemaVersion": 11, "selectedLevelId": "mushroom",
    ///   "completedLevelIds": ["strawberry"], "tutorialVersion": 1,
    ///   "bestStars": { "strawberry": 3 }, "resultSequence": 1,
    ///   "wallet": { "balance": 145, "transactionSequence": 2, "starterGranted": true, "rewardedStars": { "strawberry": 3 } },
    ///   "garage": { "ownedSkinIds": ["mini"], "selectedSkinId": "mini" },
    ///   "daily": { "2026-12-24": { "stars": 3, "coins": 30 } },
    ///   "gift": { "lastDay": "2026-12-25", "step": 1, "lastGrantId": "gift-2026-12-25" },
    ///   "achievements": { "levels-1": { "version": 1, "paid": true } },
    ///   "weekly": { "week": "2026-W52",
    ///     "tasks": [{ "id": "levels-3", "kind": "levels", "target": 3, "coins": 30, "claimed": false }],
    ///     "levels": ["strawberry"], "themes": ["fruits"], "perfect": ["strawberry"],
    ///     "owed": [{ "id": "weekly-2026-W51-themes-2", "coins": 30 }] },
    ///   "endless": { "runs": 3, "run": { "number": 3, "seed": 1234, "stage": 5, "score": 1290, "retries": 2, "source": "generated", "difficulty": "hard" },
    ///     "bestStage": 9, "bestScore": 2800, "paidStage": 9, "last": { "stages": 9, "score": 2800, "difficulty": null },
    ///     "selected": "hard", "bests": [{ "difficulty": "hard", "stage": 4, "score": 1290 }] },
    ///   "checksum": "1f0c55ab" }
    /// </code>
    /// The checksum is FNV-1a (32 bits) over the schema version, the selected id, the completed ids, (from schema 2) the
    /// tutorial version, (from schema 3) the best stars and the result count and (from schema 4, Task 37,
    /// docs/ECONOMY.md) the wallet and (from schema 5, Task 38, docs/TRUCK_SKINS.md) the garage: the truck skins
    /// unlocked and the one chosen; and (from schema 6, Task 51, docs/DAILY.md) the daily puzzles won; and (from
    /// schema 7, Task 52, docs/DAILY_GIFT.md) the daily gifts collected; and (from schema 8, Task 53,
    /// docs/ACHIEVEMENTS.md) the achievements unlocked; and (from schema 9, Task 54, docs/WEEKLY.md) the weekly
    /// tasks; and (from schema 10, Task 55, docs/ENDLESS.md) the Endless mode, with its difficulties from schema 11 (Task 56). Schema 1 to 9 have no run. Schema 1 to 8 have no week. Schema 1 to 7 have none unlocked. Schema 1 to 6 have none collected. Schema 1 to 5 have
    /// no daily puzzles: none won. Schema 1 to 4 have no garage: none unlocked, none chosen (the default skin). Schema 1 to 3 have no wallet: it reads empty (0 coins, no starting coins given, no
    /// stars paid for), and the levels already won are never paid for afterwards (see EconomyService.Open). A save with a lower schema version is
    /// migrated when read, losing nothing: schema 1 (Task 19) has no tutorialVersion and reads as 0; schema 1 and 2 have
    /// no stars, so their completed levels read as won before stars were measured (shown as 1 star, never 3) and the
    /// result count starts at 0. Each checksum is checked as its version wrote it. One with a higher version comes from
    /// a newer game and is not used. Engine-free.
    /// </summary>
    public static class ProgressCodec
    {
        public const string Format = "cubehaul.progress";

        public static string Write(PlayerProgress progress)
        {
            if (progress == null) throw new ArgumentNullException(nameof(progress));
            var sb = new StringBuilder();
            sb.Append("{\n  \"format\": ");
            JsonWriter.WriteString(sb, Format);
            sb.Append(",\n  \"schemaVersion\": ").Append(PlayerProgress.CurrentSchemaVersion.ToString(CultureInfo.InvariantCulture));
            sb.Append(",\n  \"selectedLevelId\": ");
            if (progress.SelectedLevelId == null) sb.Append("null");
            else JsonWriter.WriteString(sb, progress.SelectedLevelId);
            sb.Append(",\n  \"completedLevelIds\": [");
            for (int i = 0; i < progress.CompletedLevelIds.Count; i++)
            {
                if (i > 0) sb.Append(", ");
                JsonWriter.WriteString(sb, progress.CompletedLevelIds[i]);
            }
            sb.Append("],\n  \"tutorialVersion\": ").Append(progress.TutorialVersion.ToString(CultureInfo.InvariantCulture));
            sb.Append(",\n  \"bestStars\": {");
            var stars = new List<KeyValuePair<string, int>>(progress.StarredLevelIds.Count);
            for (int i = 0; i < progress.StarredLevelIds.Count; i++)
            {
                string id = progress.StarredLevelIds[i];
                stars.Add(new KeyValuePair<string, int>(id, progress.MeasuredStars(id)));
                sb.Append(i > 0 ? ", " : " ");
                JsonWriter.WriteString(sb, id);
                sb.Append(": ").Append(progress.MeasuredStars(id).ToString(CultureInfo.InvariantCulture));
            }
            sb.Append(stars.Count > 0 ? " }" : "}");
            sb.Append(",\n  \"resultSequence\": ").Append(progress.ResultSequence.ToString(CultureInfo.InvariantCulture));
            Wallet w = progress.Wallet;
            sb.Append(",\n  \"wallet\": { \"balance\": ").Append(w.Balance.ToString(CultureInfo.InvariantCulture));
            sb.Append(", \"transactionSequence\": ").Append(w.TransactionSequence.ToString(CultureInfo.InvariantCulture));
            sb.Append(", \"starterGranted\": ").Append(w.StarterGranted ? "true" : "false");
            sb.Append(", \"rewardedStars\": {");
            var rewarded = new List<KeyValuePair<string, int>>(w.Pairs());
            for (int i = 0; i < rewarded.Count; i++)
            {
                sb.Append(i > 0 ? ", " : " ");
                JsonWriter.WriteString(sb, rewarded[i].Key);
                sb.Append(": ").Append(rewarded[i].Value.ToString(CultureInfo.InvariantCulture));
            }
            sb.Append(rewarded.Count > 0 ? " } }" : "} }");
            GarageState g = progress.Garage;
            sb.Append(",\n  \"garage\": { \"ownedSkinIds\": [");
            for (int i = 0; i < g.OwnedSkinIds.Count; i++)
            {
                if (i > 0) sb.Append(", ");
                JsonWriter.WriteString(sb, g.OwnedSkinIds[i]);
            }
            sb.Append("], \"selectedSkinId\": ");
            if (g.SelectedSkinId == null) sb.Append("null");
            else JsonWriter.WriteString(sb, g.SelectedSkinId);
            sb.Append(" }");
            sb.Append(",\n  \"daily\": {");
            IReadOnlyList<DailyRecord> days = progress.Daily.Days;
            for (int i = 0; i < days.Count; i++)
            {
                sb.Append(i > 0 ? ", " : " ");
                JsonWriter.WriteString(sb, days[i].Day.Id);
                sb.Append(": { \"stars\": ").Append(days[i].Stars.ToString(CultureInfo.InvariantCulture));
                sb.Append(", \"coins\": ").Append(days[i].Coins.ToString(CultureInfo.InvariantCulture)).Append(" }");
            }
            sb.Append(days.Count > 0 ? " }" : "}");
            DailyGiftState gift = progress.Gift;
            sb.Append(",\n  \"gift\": { \"lastDay\": ");
            WriteStringOrNull(sb, gift.LastDay?.Id);
            sb.Append(", \"step\": ").Append(gift.Step.ToString(CultureInfo.InvariantCulture)).Append(", \"lastGrantId\": ");
            WriteStringOrNull(sb, gift.LastGrantId);
            sb.Append(" }");
            sb.Append(",\n  \"achievements\": {");
            IReadOnlyList<AchievementRecord> unlocked = progress.Achievements.Records;
            for (int i = 0; i < unlocked.Count; i++)
            {
                sb.Append(i > 0 ? ", " : " ");
                JsonWriter.WriteString(sb, unlocked[i].Id);
                sb.Append(": { \"version\": ").Append(unlocked[i].Version.ToString(CultureInfo.InvariantCulture));
                sb.Append(", \"paid\": ").Append(unlocked[i].Paid ? "true" : "false").Append(" }");
            }
            sb.Append(unlocked.Count > 0 ? " }" : "}");
            WriteWeekly(sb, progress.Weekly);
            WriteEndless(sb, progress.Endless);
            sb.Append(",\n  \"checksum\": ");
            JsonWriter.WriteString(sb, Checksum(PlayerProgress.CurrentSchemaVersion, progress.SelectedLevelId, progress.CompletedLevelIds, progress.TutorialVersion,
                stars, progress.ResultSequence, w, g, progress.Daily, gift, progress.Achievements, progress.Weekly, progress.Endless));
            sb.Append("\n}\n");
            return sb.ToString();
        }

        static void WriteWeekly(StringBuilder sb, WeeklyState weekly)
        {
            sb.Append(",\n  \"weekly\": { \"week\": ");
            WriteStringOrNull(sb, weekly.Week?.Id);
            sb.Append(", \"tasks\": [");
            for (int i = 0; i < weekly.Tasks.Count; i++)
            {
                WeeklyTask t = weekly.Tasks[i];
                sb.Append(i > 0 ? ", " : "").Append("{ \"id\": ");
                JsonWriter.WriteString(sb, t.Id);
                sb.Append(", \"kind\": ");
                JsonWriter.WriteString(sb, WeeklyTask.KindName(t.Kind));
                sb.Append(", \"target\": ").Append(t.Target.ToString(CultureInfo.InvariantCulture));
                sb.Append(", \"coins\": ").Append(t.Coins.ToString(CultureInfo.InvariantCulture));
                sb.Append(", \"claimed\": ").Append(weekly.IsClaimed(t) ? "true" : "false").Append(" }");
            }
            sb.Append(']');
            WriteStrings(sb, "levels", weekly.Levels);
            WriteStrings(sb, "themes", weekly.Themes);
            WriteStrings(sb, "perfect", weekly.Perfect);
            sb.Append(", \"owed\": [");
            for (int i = 0; i < weekly.Owed.Count; i++)
            {
                sb.Append(i > 0 ? ", " : "").Append("{ \"id\": ");
                JsonWriter.WriteString(sb, weekly.Owed[i].GrantId);
                sb.Append(", \"coins\": ").Append(weekly.Owed[i].Coins.ToString(CultureInfo.InvariantCulture)).Append(" }");
            }
            sb.Append("] }");
        }

        static void WriteEndless(StringBuilder sb, EndlessState endless)
        {
            sb.Append(FormattableString.Invariant($",\n  \"endless\": {{ \"runs\": {endless.Runs}, \"run\": "));
            if (endless.Run == null) sb.Append("null");
            else
            {
                EndlessRun r = endless.Run;
                sb.Append(FormattableString.Invariant($"{{ \"number\": {r.Number}, \"seed\": {r.Seed}, \"stage\": {r.Stage}, \"score\": {r.Score}, \"retries\": {r.Retries}, \"source\": "));
                WriteStringOrNull(sb, SourceName(r.Source));
                sb.Append(", \"difficulty\": ");
                WriteStringOrNull(sb, r.Difficulty);
                sb.Append(" }");
            }
            sb.Append(FormattableString.Invariant($", \"bestStage\": {endless.BestStage}, \"bestScore\": {endless.BestScore}, \"paidStage\": {endless.PaidStage}, \"last\": "));
            if (!endless.HasLast) sb.Append("null");
            else
            {
                sb.Append(FormattableString.Invariant($"{{ \"stages\": {endless.LastStages}, \"score\": {endless.LastScore}, \"difficulty\": "));
                WriteStringOrNull(sb, endless.LastDifficulty);
                sb.Append(" }");
            }
            sb.Append(", \"selected\": ");
            WriteStringOrNull(sb, endless.Selected);
            sb.Append(", \"bests\": [");
            for (int i = 0; i < endless.Bests.Count; i++)
            {
                EndlessBest b = endless.Bests[i];
                sb.Append(i > 0 ? ", " : "").Append("{ \"difficulty\": ");
                JsonWriter.WriteString(sb, b.Difficulty);
                sb.Append(FormattableString.Invariant($", \"stage\": {b.Stage}, \"score\": {b.Score} }}"));
            }
            sb.Append("] }");
        }

        static string SourceName(EndlessSource source) =>
            source == EndlessSource.Generated ? "generated" : source == EndlessSource.Baked ? "baked" : null;

        static void WriteStrings(StringBuilder sb, string key, IReadOnlyList<string> values)
        {
            sb.Append(", \"").Append(key).Append("\": [");
            for (int i = 0; i < values.Count; i++)
            {
                if (i > 0) sb.Append(", ");
                JsonWriter.WriteString(sb, values[i]);
            }
            sb.Append(']');
        }

        static void WriteStringOrNull(StringBuilder sb, string value)
        {
            if (value == null) sb.Append("null");
            else JsonWriter.WriteString(sb, value);
        }

        public static ProgressReadResult Read(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return Corrupt("empty", 0);
            JsonValue root;
            try
            {
                root = JsonParser.Parse(text);
            }
            catch (Exception e)
            {
                return Corrupt("not JSON: " + e.Message, 0);
            }
            if (!root.IsObject) return Corrupt("not a JSON object", 0);
            JsonValue format = root.Get("format");
            if (format == null || format.Kind != JsonKind.String || format.String != Format) return Corrupt("not a CubeHaul progress save", 0);
            JsonValue version = root.Get("schemaVersion");
            if (version == null || !version.IsInteger || version.Number < 1 || version.Number > int.MaxValue) return Corrupt("no valid schemaVersion", 0);
            int v = (int)version.Number;
            if (v > PlayerProgress.CurrentSchemaVersion)
                return new ProgressReadResult(ProgressReadStatus.NewerVersion, null, v, $"schema version {v} is newer than this game's {PlayerProgress.CurrentSchemaVersion}");

            // Version 1 (the first): selectedLevelId, completedLevelIds, checksum. Version 2 adds tutorialVersion (Task 31);
            // a version 1 save reads with tutorialVersion 0.
            JsonValue selected = root.Get("selectedLevelId");
            string selectedId = null;
            if (selected != null && selected.Kind == JsonKind.String) selectedId = selected.String.Length > 0 ? selected.String : null;
            else if (selected != null && selected.Kind != JsonKind.Null) return Corrupt("selectedLevelId is not a string", v);
            JsonValue list = root.Get("completedLevelIds");
            if (list == null || !list.IsArray) return Corrupt("no completedLevelIds list", v);
            var ids = new List<string>();
            foreach (JsonValue item in list.Items)
            {
                if (item.Kind != JsonKind.String || item.String.Length == 0) return Corrupt("a completed level id is not a non-empty string", v);
                ids.Add(item.String);
            }
            int tutorial = 0;
            if (v >= 2)
            {
                JsonValue t = root.Get("tutorialVersion");
                if (t == null || !t.IsInteger || t.Number < 0 || t.Number > int.MaxValue) return Corrupt("no valid tutorialVersion", v);
                tutorial = (int)t.Number;
            }
            // Version 3 adds bestStars and resultSequence (Task 36); older saves have neither (no stars measured, 0 results).
            var stars = new List<KeyValuePair<string, int>>();
            int sequence = 0;
            if (v >= 3)
            {
                JsonValue best = root.Get("bestStars");
                if (best == null || !best.IsObject) return Corrupt("no bestStars object", v);
                var completedIds = new HashSet<string>(ids, StringComparer.Ordinal);
                foreach (KeyValuePair<string, JsonValue> m in best.Members)
                {
                    if (m.Key.Length == 0) return Corrupt("a bestStars level id is empty", v);
                    if (!m.Value.IsInteger || m.Value.Number < 1 || m.Value.Number > StarRules.MaxStars) return Corrupt($"bestStars of \"{m.Key}\" is not 1 to 3", v);
                    if (!completedIds.Contains(m.Key)) return Corrupt($"bestStars has \"{m.Key}\", which is not completed", v);
                    stars.Add(new KeyValuePair<string, int>(m.Key, (int)m.Value.Number));
                }
                JsonValue seq = root.Get("resultSequence");
                if (seq == null || !seq.IsInteger || seq.Number < 0 || seq.Number > int.MaxValue) return Corrupt("no valid resultSequence", v);
                sequence = (int)seq.Number;
                if (sequence < stars.Count) return Corrupt("resultSequence is lower than the levels with stars", v);
            }
            // Version 4 adds the wallet (Task 37); older saves read with an empty one.
            Wallet wallet = new Wallet();
            if (v >= 4)
            {
                string problem = ReadWallet(root.Get("wallet"), ids, stars, out wallet);
                if (problem != null) return Corrupt(problem, v);
            }
            // Version 5 adds the garage (Task 38); older saves read with none unlocked and none chosen.
            GarageState garage = new GarageState();
            if (v >= 5)
            {
                string problem = ReadGarage(root.Get("garage"), out garage);
                if (problem != null) return Corrupt(problem, v);
            }
            // Version 6 adds the daily puzzles (Task 51); older saves read with none won.
            DailyLedger daily = new DailyLedger();
            if (v >= 6)
            {
                string problem = ReadDaily(root.Get("daily"), out daily);
                if (problem != null) return Corrupt(problem, v);
            }
            // Version 7 adds the daily gifts (Task 52); older saves read with none collected.
            DailyGiftState gift = new DailyGiftState();
            if (v >= 7)
            {
                gift = ReadGift(root.Get("gift"));
                if (gift == null) return Corrupt("no valid gift object", v);
            }
            // Version 8 adds the achievements (Task 53); older saves read with none unlocked.
            AchievementLedger achievements = new AchievementLedger();
            if (v >= 8)
            {
                string problem = ReadAchievements(root.Get("achievements"), out achievements);
                if (problem != null) return Corrupt(problem, v);
            }
            // Version 9 adds the weekly tasks (Task 54); older saves read with no week.
            WeeklyState weekly = new WeeklyState();
            if (v >= 9)
            {
                string problem = ReadWeekly(root.Get("weekly"), out weekly);
                if (problem != null) return Corrupt(problem, v);
            }
            // Version 10 adds the Endless mode (Task 55); older saves read with no run and no best.
            EndlessState endless = new EndlessState();
            if (v >= 10)
            {
                string problem = ReadEndless(root.Get("endless"), v, out endless);
                if (problem != null) return Corrupt(problem, v);
            }
            JsonValue checksum = root.Get("checksum");
            if (checksum == null || checksum.Kind != JsonKind.String) return Corrupt("no checksum", v);
            if (!string.Equals(checksum.String, Checksum(v, selectedId, ids, tutorial, stars, sequence, wallet, garage, daily, gift, achievements, weekly, endless), StringComparison.Ordinal))
                return Corrupt("checksum does not match: cut short or edited", v);

            var progress = new PlayerProgress { SelectedLevelId = selectedId, TutorialVersion = tutorial, ResultSequence = sequence, Wallet = wallet, Garage = garage, Daily = daily, Gift = gift, Achievements = achievements, Weekly = weekly, Endless = endless };
            foreach (string id in ids) progress.MarkCompleted(id);
            foreach (KeyValuePair<string, int> s in stars) progress.RecordStars(s.Key, s.Value);
            return new ProgressReadResult(ProgressReadStatus.Ok, progress, v, null);
        }

        /// <summary>
        /// The wallet of a schema 4 save: a balance and transaction count of 0 or more, whether the starting coins were
        /// given, and the stars paid for per level (1 to 3, never more than the level's best stars: no level is paid for
        /// stars it does not have). Null when it is right, else the problem.
        /// </summary>
        static string ReadWallet(JsonValue w, IReadOnlyList<string> completed, IReadOnlyList<KeyValuePair<string, int>> stars, out Wallet wallet)
        {
            wallet = null;
            if (w == null || !w.IsObject) return "no wallet object";
            JsonValue balance = w.Get("balance");
            if (balance == null || !balance.IsInteger || balance.Number < 0 || balance.Number > int.MaxValue) return "wallet balance is not 0 or more";
            JsonValue seq = w.Get("transactionSequence");
            if (seq == null || !seq.IsInteger || seq.Number < 0 || seq.Number > int.MaxValue) return "no valid wallet transactionSequence";
            JsonValue starter = w.Get("starterGranted");
            if (starter == null || starter.Kind != JsonKind.Boolean) return "no valid wallet starterGranted";
            JsonValue rewarded = w.Get("rewardedStars");
            if (rewarded == null || !rewarded.IsObject) return "no wallet rewardedStars object";
            var completedIds = new HashSet<string>(completed, StringComparer.Ordinal);
            var best = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, int> s in stars) best[s.Key] = s.Value;
            var pairs = new List<KeyValuePair<string, int>>();
            foreach (KeyValuePair<string, JsonValue> m in rewarded.Members)
            {
                if (m.Key.Length == 0) return "a rewardedStars level id is empty";
                if (!m.Value.IsInteger || m.Value.Number < 1 || m.Value.Number > StarRules.MaxStars) return $"rewardedStars of \"{m.Key}\" is not 1 to 3";
                if (!completedIds.Contains(m.Key)) return $"rewardedStars has \"{m.Key}\", which is not completed";
                // The level's best stars as PlayerProgress.BestStars has them: measured, else 1 for a level won before stars.
                int levelBest = best.TryGetValue(m.Key, out int n) ? n : 1;
                if (m.Value.Number > levelBest) return $"rewardedStars of \"{m.Key}\" is more than its best stars";
                pairs.Add(new KeyValuePair<string, int>(m.Key, (int)m.Value.Number));
            }
            wallet = Wallet.Restore((int)balance.Number, (int)seq.Number, starter.Boolean, pairs);
            return null;
        }

        /// <summary>
        /// The garage of a schema 5 save: the skin ids unlocked (non-empty, each once) and the one chosen (a non-empty id or
        /// null). Ids the catalog does not know are kept (GarageService shows the default for them). Null when it is
        /// right, else the problem.
        /// </summary>
        static string ReadGarage(JsonValue g, out GarageState garage)
        {
            garage = null;
            if (g == null || !g.IsObject) return "no garage object";
            JsonValue owned = g.Get("ownedSkinIds");
            if (owned == null || !owned.IsArray) return "no garage ownedSkinIds list";
            var ids = new List<string>();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (JsonValue item in owned.Items)
            {
                if (item.Kind != JsonKind.String || item.String.Length == 0) return "a garage skin id is not a non-empty string";
                if (!seen.Add(item.String)) return $"garage skin \"{item.String}\" is listed twice";
                ids.Add(item.String);
            }
            JsonValue selected = g.Get("selectedSkinId");
            string selectedId = null;
            if (selected != null && selected.Kind == JsonKind.String)
            {
                if (selected.String.Length == 0) return "the garage selectedSkinId is empty";
                selectedId = selected.String;
            }
            else if (selected == null || selected.Kind != JsonKind.Null) return "no valid garage selectedSkinId";
            garage = GarageState.Restore(ids, selectedId);
            return null;
        }

        /// <summary>
        /// The daily puzzles of a schema 6 save: the days won ("yyyy-MM-dd", earliest first, each once), each with 1 to 3
        /// stars and 0 or more coins. Null when it is right, else the problem.
        /// </summary>
        static string ReadDaily(JsonValue d, out DailyLedger daily)
        {
            daily = null;
            if (d == null || !d.IsObject) return "no daily object";
            var ledger = new DailyLedger();
            foreach (KeyValuePair<string, JsonValue> m in d.Members)
            {
                if (!DailyDay.TryParse(m.Key, out DailyDay day)) return $"daily \"{m.Key}\" is not a date";
                if (!ledger.CanPay(day)) return $"daily \"{m.Key}\" is not after the day before it";
                JsonValue stars = m.Value.IsObject ? m.Value.Get("stars") : null;
                if (stars == null || !stars.IsInteger || stars.Number < 1 || stars.Number > StarRules.MaxStars) return $"daily stars of \"{m.Key}\" are not 1 to 3";
                JsonValue coins = m.Value.Get("coins");
                if (coins == null || !coins.IsInteger || coins.Number < 0 || coins.Number > int.MaxValue) return $"daily coins of \"{m.Key}\" are not 0 or more";
                ledger.Record(day, (int)stars.Number, (int)coins.Number);
            }
            daily = ledger;
            return null;
        }

        /// <summary>
        /// The daily gifts of a schema 7 save: the last day ("yyyy-MM-dd") with its gift's id, or null for both (then step
        /// 0), and the next step, 0 to 6. Null when it is not right.
        /// </summary>
        static DailyGiftState ReadGift(JsonValue g)
        {
            if (g == null || !g.IsObject) return null;
            JsonValue last = g.Get("lastDay"), step = g.Get("step"), id = g.Get("lastGrantId");
            if (last == null || step == null || !step.IsInteger || step.Number < 0 || step.Number >= RewardCalendar.Steps || id == null) return null;
            if (last.Kind == JsonKind.Null && id.Kind == JsonKind.Null) return DailyGiftState.Restore(null, (int)step.Number, null);
            if (last.Kind != JsonKind.String || id.Kind != JsonKind.String || !DailyDay.TryParse(last.String, out DailyDay day)) return null;
            return DailyGiftState.Restore(day, (int)step.Number, id.String);
        }

        /// <summary>
        /// The achievements of a schema 8 save: each id once, with the version it was unlocked at (1 or more) and whether
        /// its coins were given. Ids this game does not know are kept. Null when it is right, else the problem.
        /// </summary>
        static string ReadAchievements(JsonValue a, out AchievementLedger ledger)
        {
            ledger = null;
            if (a == null || !a.IsObject) return "no achievements object";
            var read = new AchievementLedger();
            foreach (KeyValuePair<string, JsonValue> m in a.Members)
            {
                if (!AchievementCatalog.IsValidId(m.Key)) return $"achievement \"{m.Key}\" is not an id";
                JsonValue version = m.Value.IsObject ? m.Value.Get("version") : null;
                if (version == null || !version.IsInteger || version.Number < 1 || version.Number > int.MaxValue) return $"achievement \"{m.Key}\" has no valid version";
                JsonValue paid = m.Value.Get("paid");
                if (paid == null || paid.Kind != JsonKind.Boolean) return $"achievement \"{m.Key}\" has no valid paid";
                if (!read.Unlock(m.Key, (int)version.Number, paid.Boolean)) return $"achievement \"{m.Key}\" is listed twice";
            }
            ledger = read;
            return null;
        }

        /// <summary>
        /// The weekly tasks of a schema 9 save: the week ("2026-W52", or null for none yet), its tasks as they were chosen,
        /// the ids won in it and the rewards owed from earlier weeks (<see cref="WeeklyState.Restore"/> checks that they
        /// belong together). Null when it is right, else the problem.
        /// </summary>
        static string ReadWeekly(JsonValue w, out WeeklyState weekly)
        {
            weekly = null;
            if (w == null || !w.IsObject) return "no weekly object";
            JsonValue id = w.Get("week");
            IsoWeek? week = null;
            if (id != null && id.Kind == JsonKind.String && IsoWeek.TryParse(id.String, out IsoWeek parsed)) week = parsed;
            else if (id == null || id.Kind != JsonKind.Null) return "no valid weekly week";
            JsonValue list = w.Get("tasks"), owedList = w.Get("owed");
            if (list == null || !list.IsArray || owedList == null || !owedList.IsArray) return "no weekly tasks or owed list";
            var tasks = new List<WeeklyTask>();
            var claimed = new List<string>();
            foreach (JsonValue t in list.Items)
            {
                string taskId = StringOf(t, "id");
                JsonValue done = t.IsObject ? t.Get("claimed") : null;
                if (!AchievementCatalog.IsValidId(taskId) || !WeeklyTask.TryKind(StringOf(t, "kind"), out WeeklyKind kind) || !TryInt(t, "target", WeeklyTask.MaxTarget, out int target) ||
                    !TryInt(t, "coins", EconomyConfig.MaxAmount, out int coins) || done == null || done.Kind != JsonKind.Boolean) return "a weekly task is not valid";
                tasks.Add(new WeeklyTask(taskId, kind, target, coins));
                if (done.Boolean) claimed.Add(taskId);
            }
            var owed = new List<WeeklyOwed>();
            foreach (JsonValue o in owedList.Items)
            {
                string grant = StringOf(o, "id");
                if (grant == null || !TryInt(o, "coins", EconomyConfig.MaxAmount, out int coins)) return "a weekly reward owed is not valid";
                owed.Add(new WeeklyOwed(grant, coins));
            }
            var ids = new List<string>[3];
            string[] keys = { "levels", "themes", "perfect" };
            for (int i = 0; i < keys.Length; i++)
            {
                ids[i] = new List<string>();
                JsonValue values = w.Get(keys[i]);
                if (values == null || !values.IsArray) return $"no weekly {keys[i]} list";
                foreach (JsonValue item in values.Items)
                {
                    if (item.Kind != JsonKind.String || item.String.Length == 0) return $"a weekly {keys[i]} id is not a non-empty string";
                    ids[i].Add(item.String);
                }
            }
            weekly = WeeklyState.Restore(week, tasks, claimed, ids[0], ids[1], ids[2], owed, out string problem);
            return problem;
        }

        /// <summary>
        /// The Endless mode of a save from schema 10 on; its difficulties are read from schema 11 (Task 56), none before it (<see cref="EndlessState.Restore"/> checks that its numbers belong
        /// together). Null when it is right, else the problem.
        /// </summary>
        static string ReadEndless(JsonValue e, int version, out EndlessState endless)
        {
            endless = null;
            if (e == null || !e.IsObject) return "no endless object";
            if (!TryInt(e, "runs", int.MaxValue, out int runs, 0) || !TryInt(e, "bestStage", int.MaxValue, out int bestStage, 0) ||
                !TryInt(e, "bestScore", int.MaxValue, out int bestScore, 0) || !TryInt(e, "paidStage", int.MaxValue, out int paid, 0)) return "an endless number is not valid";
            JsonValue r = e.Get("run"), last = e.Get("last");
            if (r == null || last == null) return "no endless run or last result";
            EndlessRun run = null;
            string selected = null, runDifficulty = null, lastDifficulty = null;
            var bests = new List<EndlessBest>();
            if (version >= 11)
            {
                JsonValue list = e.Get("bests");
                if (!TryStringOrNull(e, "selected", out selected) || (r.Kind != JsonKind.Null && !TryStringOrNull(r, "difficulty", out runDifficulty)) ||
                    (last.Kind != JsonKind.Null && !TryStringOrNull(last, "difficulty", out lastDifficulty)) || list == null || !list.IsArray) return "the endless difficulties are not valid";
                foreach (JsonValue b in list.Items)
                {
                    if (!TryInt(b, "stage", int.MaxValue, out int stage) || !TryInt(b, "score", int.MaxValue, out int score, 0)) return "an endless difficulty's best is not valid";
                    bests.Add(new EndlessBest(StringOf(b, "difficulty"), stage, score));
                }
            }
            if (r.Kind != JsonKind.Null)
            {
                JsonValue from = r.IsObject ? r.Get("source") : null;
                EndlessSource source = EndlessSource.Unknown;
                bool known = from != null && (from.Kind == JsonKind.Null || from.Kind == JsonKind.String);
                if (known && from.Kind == JsonKind.String)
                {
                    source = from.String == "generated" ? EndlessSource.Generated : EndlessSource.Baked;
                    known = SourceName(source) == from.String;
                }
                if (!known || !TryInt(r, "number", int.MaxValue, out int number) || !TryInt(r, "seed", int.MaxValue, out int seed, 0) || !TryInt(r, "stage", int.MaxValue, out int stage) ||
                    !TryInt(r, "score", int.MaxValue, out int score, 0) || !TryInt(r, "retries", int.MaxValue, out int retries, 0)) return "the endless run is not valid";
                run = new EndlessRun(number, seed, stage, score, retries, source, runDifficulty);
            }
            int lastStages = -1, lastScore = 0;
            if (last.Kind != JsonKind.Null && (!TryInt(last, "stages", int.MaxValue, out lastStages, 0) || !TryInt(last, "score", int.MaxValue, out lastScore, 0)))
                return "the last endless run is not valid";
            endless = EndlessState.Restore(runs, run, bestStage, bestScore, paid, lastStages, lastScore, out string problem, selected, bests, lastDifficulty);
            return problem;
        }

        static bool TryStringOrNull(JsonValue o, string key, out string value)
        {
            JsonValue v = o.IsObject ? o.Get(key) : null;
            value = v != null && v.Kind == JsonKind.String ? v.String : null;
            return v != null && (v.Kind == JsonKind.Null || value != null);
        }

        static string StringOf(JsonValue o, string key)
        {
            JsonValue v = o.IsObject ? o.Get(key) : null;
            return v != null && v.Kind == JsonKind.String ? v.String : null;
        }

        /// <summary>A whole number from <paramref name="min"/> to <paramref name="max"/>.</summary>
        static bool TryInt(JsonValue o, string key, int max, out int value, int min = 1)
        {
            JsonValue v = o.IsObject ? o.Get(key) : null;
            bool ok = v != null && v.IsInteger && v.Number >= min && v.Number <= max;
            value = ok ? (int)v.Number : 0;
            return ok;
        }

        /// <summary>
        /// FNV-1a, 32 bits, over the UTF-16 code units of "v|selected|id,id,…" (schema 1), "v|selected|id,id,…|tutorial"
        /// (schema 2), "v|selected|id,id,…|tutorial|id:stars,id:stars,…|results" (schema 3) or that and
        /// "|balance|transactions|starter(0/1)|id:paid,id:paid,…" (schema 4 on) and "|skin,skin,…|selected" (schema 5 on) and
        /// "|day:stars:coins,…" (schema 6 on) and "|last day|step|gift id" (schema 7 on) and
        /// "|id:version:paid(0/1),…" (schema 8 on) and
        /// "|week|id:kind:target:coins:claimed(0/1),…|level,…|theme,…|perfect,…|owed id:coins,…" (schema 9 on) and
        /// "|runs|bestStage|bestScore|paidStage|lastStages|lastScore|number:seed:stage:score:retries:source" (schema 10 on) and
        /// "|selected|run's difficulty|last's|difficulty:stage:score,…" (schema 11 on), as
        /// 8 lower-case hex digits. The stars and result count do not count before schema 3, the wallet not before schema 4,
        /// the garage not before schema 5, the daily puzzles not before schema 6, the
        /// daily gifts not before schema 7, the achievements not before schema 8, the weekly tasks
        /// not before schema 9, the Endless mode not before schema 10, its difficulties not before schema 11.
        /// </summary>
        public static string Checksum(int schemaVersion, string selectedLevelId, IReadOnlyList<string> completedLevelIds, int tutorialVersion = 0,
            IReadOnlyList<KeyValuePair<string, int>> bestStars = null, int resultSequence = 0, Wallet wallet = null, GarageState garage = null, DailyLedger daily = null,
            DailyGiftState gift = null, AchievementLedger achievements = null, WeeklyState weekly = null, EndlessState endless = null)
        {
            uint h = 2166136261;
            void Mix(string s)
            {
                foreach (char c in s)
                {
                    h ^= c;
                    h *= 16777619;
                }
            }
            Mix(schemaVersion.ToString(CultureInfo.InvariantCulture));
            Mix("|");
            Mix(selectedLevelId ?? "");
            Mix("|");
            for (int i = 0; i < completedLevelIds.Count; i++)
            {
                if (i > 0) Mix(",");
                Mix(completedLevelIds[i]);
            }
            if (schemaVersion >= 2)
            {
                Mix("|");
                Mix(tutorialVersion.ToString(CultureInfo.InvariantCulture));
            }
            if (schemaVersion >= 3)
            {
                Mix("|");
                if (bestStars != null)
                    for (int i = 0; i < bestStars.Count; i++)
                    {
                        if (i > 0) Mix(",");
                        Mix(bestStars[i].Key);
                        Mix(":");
                        Mix(bestStars[i].Value.ToString(CultureInfo.InvariantCulture));
                    }
                Mix("|");
                Mix(resultSequence.ToString(CultureInfo.InvariantCulture));
            }
            if (schemaVersion >= 4)
            {
                Wallet w = wallet ?? new Wallet();
                Mix("|");
                Mix(w.Balance.ToString(CultureInfo.InvariantCulture));
                Mix("|");
                Mix(w.TransactionSequence.ToString(CultureInfo.InvariantCulture));
                Mix("|");
                Mix(w.StarterGranted ? "1" : "0");
                Mix("|");
                bool first = true;
                foreach (KeyValuePair<string, int> r in w.Pairs())
                {
                    if (!first) Mix(",");
                    first = false;
                    Mix(r.Key);
                    Mix(":");
                    Mix(r.Value.ToString(CultureInfo.InvariantCulture));
                }
            }
            if (schemaVersion >= 5)
            {
                GarageState g = garage ?? new GarageState();
                Mix("|");
                for (int i = 0; i < g.OwnedSkinIds.Count; i++)
                {
                    if (i > 0) Mix(",");
                    Mix(g.OwnedSkinIds[i]);
                }
                Mix("|");
                Mix(g.SelectedSkinId ?? "");
            }
            if (schemaVersion >= 6)
            {
                Mix("|");
                IReadOnlyList<DailyRecord> days = (daily ?? new DailyLedger()).Days;
                for (int i = 0; i < days.Count; i++)
                {
                    if (i > 0) Mix(",");
                    Mix(days[i].Day.Id);
                    Mix(":");
                    Mix(days[i].Stars.ToString(CultureInfo.InvariantCulture));
                    Mix(":");
                    Mix(days[i].Coins.ToString(CultureInfo.InvariantCulture));
                }
            }
            if (schemaVersion >= 7)
            {
                DailyGiftState g = gift ?? new DailyGiftState();
                Mix("|");
                Mix(g.LastDay?.Id ?? "");
                Mix("|");
                Mix(g.Step.ToString(CultureInfo.InvariantCulture));
                Mix("|");
                Mix(g.LastGrantId ?? "");
            }
            if (schemaVersion >= 8)
            {
                Mix("|");
                IReadOnlyList<AchievementRecord> records = (achievements ?? new AchievementLedger()).Records;
                for (int i = 0; i < records.Count; i++)
                {
                    if (i > 0) Mix(",");
                    Mix(records[i].Id);
                    Mix(":");
                    Mix(records[i].Version.ToString(CultureInfo.InvariantCulture));
                    Mix(records[i].Paid ? ":1" : ":0");
                }
            }
            if (schemaVersion >= 9)
            {
                WeeklyState w = weekly ?? new WeeklyState();
                void MixAll(IEnumerable<string> parts)
                {
                    Mix("|");
                    Mix(string.Join(",", parts));
                }
                Mix("|");
                Mix(w.Week?.Id ?? "");
                MixAll(w.Tasks.Select(t => FormattableString.Invariant($"{t.Id}:{WeeklyTask.KindName(t.Kind)}:{t.Target}:{t.Coins}:{(w.IsClaimed(t) ? 1 : 0)}")));
                MixAll(w.Levels);
                MixAll(w.Themes);
                MixAll(w.Perfect);
                MixAll(w.Owed.Select(o => FormattableString.Invariant($"{o.GrantId}:{o.Coins}")));
            }
            if (schemaVersion >= 10)
            {
                EndlessState e = endless ?? new EndlessState();
                EndlessRun r = e.Run;
                Mix(FormattableString.Invariant($"|{e.Runs}|{e.BestStage}|{e.BestScore}|{e.PaidStage}|{e.LastStages}|{e.LastScore}|"));
                if (r != null) Mix(FormattableString.Invariant($"{r.Number}:{r.Seed}:{r.Stage}:{r.Score}:{r.Retries}:{SourceName(r.Source)}"));
                if (schemaVersion >= 11) Mix($"|{e.Selected}|{r?.Difficulty}|{e.LastDifficulty}|" + string.Join(",", e.Bests.Select(b => FormattableString.Invariant($"{b.Difficulty}:{b.Stage}:{b.Score}"))));
            }
            return h.ToString("x8", CultureInfo.InvariantCulture);
        }

        static ProgressReadResult Corrupt(string problem, int version) => new ProgressReadResult(ProgressReadStatus.Corrupt, null, version, problem);
    }
}
