using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CubeHaul.Gameplay.Daily;
using CubeHaul.Gameplay.Economy;
using CubeHaul.Gameplay.Gifts;
using CubeHaul.Gameplay.Progress;
using NUnit.Framework;

namespace CubeHaul.Tests.EditMode
{
    /// <summary>
    /// Task 52 (docs/DAILY_GIFT.md): one gift a UTC day, from a seven day round that a missed day never sets back. The day
    /// and its coins change together and are saved together; a second tap, a reopened game or the clock turned back gives
    /// nothing. The Home card is in Play Mode (DailyGiftSceneTests); here the rules, the save and the card's words.
    /// </summary>
    public class DailyGiftTests
    {
        static DailyDay Day(string id)
        {
            Assert.That(DailyDay.TryParse(id, out DailyDay day), Is.True, id);
            return day;
        }

        static readonly int[] Coins = { 10, 15, 20, 25, 30, 35, 50 };

        static EconomyService Open(PlayerProgress progress, bool on = true, EconomyConfig config = null)
        {
            var e = new EconomyService(progress, config ?? EconomyConfig.Default, on);
            e.Open();
            return e;
        }

        static DailyGiftService Gifts(PlayerProgress progress, bool on = true) => new DailyGiftService(Open(progress, on));

        // ---- The calendar ----

        const string Good = "{\"format\":\"cubehaul.economy\",\"schemaVersion\":1,\"prices\":{\"hint\":1,\"undo\":2,\"wild-truck\":3,\"shuffle\":4,\"add-slot\":5}," +
                            "\"rewards\":{\"starting\":6,\"firstWin\":7,\"secondStar\":8,\"thirdStar\":9,\"calendar\":[1,2,3,4,5,6,7]}}";

        [Test]
        public void TheCalendarIsData()
        {
            EconomyConfig c = EconomyConfig.Read(Good, out var problems);
            Assert.That(problems, Is.Empty);
            Assert.That(Enumerable.Range(0, RewardCalendar.Steps).Select(c.Calendar.CoinsAt), Is.EqualTo(new[] { 1, 2, 3, 4, 5, 6, 7 }));
            Assert.That(c.ContentEquals(EconomyConfig.Read(Good.Replace("[1,2,", "[1,3,"), out _)), Is.False);
            EconomyConfig old = EconomyConfig.Read(Good.Replace(",\"calendar\":[1,2,3,4,5,6,7]", ""), out problems);
            Assert.That((problems.Count, old.Calendar), Is.EqualTo((0, (RewardCalendar)null)), "a file from before Task 52: no gifts");
            Assert.That(new DailyGiftService(Open(new PlayerProgress(), true, old)).Check(Day("2026-12-25")), Is.EqualTo(GiftRefusal.Off));
        }

        [TestCase("[1,2,3,4,5,6]")]
        [TestCase("[1,2,3,4,5,6,7,8]")]
        [TestCase("[0,2,3,4,5,6,7]")]
        [TestCase("[-1,2,3,4,5,6,7]")]
        [TestCase("[1.5,2,3,4,5,6,7]")]
        [TestCase("[1000001,2,3,4,5,6,7]")]
        [TestCase("7")]
        public void ABadCalendarIsRefused(string calendar)
        {
            Assert.That(EconomyConfig.Read(Good.Replace("[1,2,3,4,5,6,7]", calendar), out var problems), Is.Null);
            StringAssert.Contains("calendar", string.Join("; ", problems));
        }

        // ---- Collecting ----

        [Test]
        public void ADaysGiftIsCollectedOnce()
        {
            var progress = new PlayerProgress();
            DailyGiftService gifts = Gifts(progress);
            int start = progress.Wallet.Balance, transactions = progress.Wallet.TransactionSequence;
            DailyDay today = Day("2026-12-25");
            GiftClaim claim = gifts.Claim(today);
            Assert.That((claim.Ok, claim.Coins, claim.Step, claim.GrantId), Is.EqualTo((true, 10, 0, "gift-2026-12-25")));
            Assert.That((progress.Gift.LastDay, progress.Gift.Step, progress.Gift.LastGrantId), Is.EqualTo(((DailyDay?)today, 1, "gift-2026-12-25")));

            // A double tap: the second changes nothing at all.
            PlayerProgress after = progress.Clone();
            claim = gifts.Claim(today);
            Assert.That((claim.Refusal, claim.Coins, claim.GrantId), Is.EqualTo((GiftRefusal.Collected, 0, (string)null)));
            Assert.That(progress.ContentEquals(after), Is.True);
            Assert.That((progress.Wallet.Balance, progress.Wallet.TransactionSequence), Is.EqualTo((start + 10, transactions + 1)));
            Assert.That((progress.CompletedCount, progress.Daily.Days.Count, progress.Wallet.RewardedLevelIds.Count), Is.EqualTo((0, 0, 0)), "no level and no puzzle");
        }

        [Test]
        public void TheRoundGoesOnOverMissedDaysMonthsAndYears()
        {
            var progress = new PlayerProgress();
            DailyGiftService gifts = Gifts(progress);
            // Days in a row, a week missed, the end of a month, of a year, and a leap day; the eighth starts the round again.
            string[] days = { "2027-12-24", "2027-12-31", "2028-01-01", "2028-01-31", "2028-02-01", "2028-02-29", "2028-03-01", "2028-03-02" };
            int balance = progress.Wallet.Balance;
            for (int i = 0; i < days.Length; i++)
            {
                GiftClaim claim = gifts.Claim(Day(days[i]));
                Assert.That((claim.Ok, claim.Step, claim.Coins), Is.EqualTo((true, i % 7, Coins[i % 7])), days[i]);
                balance += Coins[i % 7];
                Assert.That(progress.Wallet.Balance, Is.EqualTo(balance));
            }
            Assert.That(gifts.State.Step, Is.EqualTo(1));
        }

        [Test]
        public void TheDayChangesAtMidnightUtc()
        {
            DailyGiftService gifts = Gifts(new PlayerProgress());
            var night = new DateTime(2026, 12, 31, 23, 59, 59, DateTimeKind.Utc);
            Assert.That(gifts.Claim(DailyDay.Of(night)).Ok, Is.True);
            Assert.That(gifts.Claim(DailyDay.Of(night.ToLocalTime())).Refusal, Is.EqualTo(GiftRefusal.Collected), "the same moment in local time");
            Assert.That(gifts.Claim(DailyDay.Of(night.AddSeconds(1))).Ok, Is.True, "a second later it is the next day");
        }

        [Test]
        public void TheClockTurnedBackGivesNothingAndBreaksNothing()
        {
            var progress = new PlayerProgress();
            DailyGiftService gifts = Gifts(progress);
            Assert.That(gifts.Claim(Day("2026-12-25")).Ok, Is.True);
            Assert.That(gifts.Claim(Day("2027-06-01")).Ok, Is.True, "far forward: there is no server to say no");
            PlayerProgress after = progress.Clone();
            foreach (string back in new[] { "2026-12-24", "2026-12-25", "2026-12-26", "2027-05-31", "2027-06-01" })
                Assert.That(gifts.Claim(Day(back)).Ok, Is.False, back);
            Assert.That(gifts.Check(Day("2026-12-26")), Is.EqualTo(GiftRefusal.Behind));
            Assert.That(progress.ContentEquals(after), Is.True);
            Assert.That(gifts.Claim(Day("2027-06-02")).Step, Is.EqualTo(2), "and on from there");
        }

        [Test]
        public void WithTheEconomyOffThereAreNoGifts()
        {
            var progress = new PlayerProgress();
            DailyGiftService gifts = Gifts(progress, on: false);
            Assert.That((gifts.IsOn, gifts.NextCoins, gifts.Claim(Day("2026-12-25")).Refusal), Is.EqualTo((false, 0, GiftRefusal.Off)));
            Assert.That(progress.ContentEquals(new PlayerProgress()), Is.True);
        }

        [Test]
        public void AFullWalletKeepsTheGiftForLater()
        {
            var progress = new PlayerProgress { Wallet = Wallet.Restore(int.MaxValue - 5, 3, true, null) };
            DailyGiftService gifts = Gifts(progress);
            PlayerProgress before = progress.Clone();
            Assert.That(gifts.Claim(Day("2026-12-25")).Refusal, Is.EqualTo(GiftRefusal.WalletFull));
            Assert.That(progress.ContentEquals(before), Is.True, "nothing given, nothing used up");
            Assert.That(gifts.Claim(Day("2026-12-25")).Ok, Is.False);
            Assert.That(progress.Wallet.TryDebit(100, "hint", out _), Is.EqualTo(WalletRefusal.None));
            Assert.That(gifts.Claim(Day("2026-12-25")).Ok, Is.True);
        }

        // ---- The save ----

        sealed class Disk : IProgressStorage
        {
            readonly MemoryProgressStorage inner = new MemoryProgressStorage();
            public bool Full;
            public string ReadMain() => inner.ReadMain();
            public string ReadBackup() => inner.ReadBackup();
            public string ReadTemp() => inner.ReadTemp();
            public void KeepAside(string text) => inner.KeepAside(text);

            public void Write(string text, Func<string, bool> isUsable)
            {
                if (Full) throw new IOException("disk full");
                inner.Write(text, isUsable);
            }
        }

        [Test]
        public void AFailedSaveNeverPartsTheGiftFromItsCoins()
        {
            var disk = new Disk();
            var store = new ProgressStore(disk);
            PlayerProgress progress = store.Load();
            DailyGiftService gifts = Gifts(progress);
            Assert.That(store.Save(progress), Is.True);
            int start = progress.Wallet.Balance;
            DailyDay today = Day("2026-12-25");

            disk.Full = true;
            Assert.That(gifts.Claim(today).Ok, Is.True);
            Assert.That(store.Save(progress), Is.False);
            Assert.That(gifts.Claim(today).Refusal, Is.EqualTo(GiftRefusal.Collected), "not twice while it waits to be saved");

            // Closed before a save worked: neither is there, and the day can be collected again, once.
            PlayerProgress reopened = new ProgressStore(disk).Load();
            Assert.That((reopened.Wallet.Balance, reopened.Gift.LastDay), Is.EqualTo((start, (DailyDay?)null)));

            // Or saved by the next one that works: both are there.
            disk.Full = false;
            Assert.That(store.Save(progress), Is.True);
            reopened = new ProgressStore(disk).Load();
            Assert.That((reopened.Wallet.Balance, reopened.Gift.LastDay), Is.EqualTo((start + 10, (DailyDay?)today)));
            Assert.That(reopened.ContentEquals(progress), Is.True);
            DailyGiftService again = Gifts(reopened);
            Assert.That(again.Claim(today).Refusal, Is.EqualTo(GiftRefusal.Collected), "opened again the same day");
            Assert.That(again.Claim(Day("2026-12-26")).Coins, Is.EqualTo(15), "and the round goes on");
        }

        static PlayerProgress Collected(int gifts)
        {
            var p = new PlayerProgress { SelectedLevelId = "cat" };
            DailyGiftService service = Gifts(p);
            for (int i = 0; i < gifts; i++) Assert.That(service.Claim(new DailyDay(Day("2026-12-25").Number + i)).Ok, Is.True);
            return p;
        }

        [Test]
        public void TheSaveKeepsTheGifts()
        {
            PlayerProgress p = Collected(3);
            string text = ProgressCodec.Write(p);
            StringAssert.Contains("\"schemaVersion\": " + PlayerProgress.CurrentSchemaVersion, text);
            StringAssert.Contains("\"gift\": { \"lastDay\": \"2026-12-27\", \"step\": 3, \"lastGrantId\": \"gift-2026-12-27\" }", text);
            ProgressReadResult read = ProgressCodec.Read(text);
            Assert.That(read.Ok, Is.True, read.Problem);
            Assert.That(read.Progress.ContentEquals(p), Is.True);
            Assert.That(p.Clone().ContentEquals(p), Is.True);
            Assert.That(read.Progress.ContentEquals(Collected(2)), Is.False);
            StringAssert.Contains("\"gift\": { \"lastDay\": null, \"step\": 0, \"lastGrantId\": null }", ProgressCodec.Write(new PlayerProgress()));
        }

        [Test]
        public void ASchema6SaveReadsWithNoGiftsAndLosesNothing()
        {
            PlayerProgress p = Collected(2);
            p.Daily.Record(Day("2026-12-24"), 3, 30);
            string old = ProgressCodec.Write(p).Replace("\"schemaVersion\": " + PlayerProgress.CurrentSchemaVersion, "\"schemaVersion\": 6");
            old = System.Text.RegularExpressions.Regex.Replace(old, "  \"(gift|achievements|weekly|endless)\": .*\n", "");
            var none = new KeyValuePair<string, int>[0];
            string checksum = ProgressCodec.Checksum(6, "cat", new string[0], 0, none, 0, p.Wallet, p.Garage, p.Daily);
            Assert.That(ProgressCodec.Checksum(6, "cat", new string[0], 0, none, 0, p.Wallet, p.Garage, p.Daily, p.Gift), Is.EqualTo(checksum), "not before schema 7");
            old = System.Text.RegularExpressions.Regex.Replace(old, "\"checksum\": \"[0-9a-f]{8}\"", "\"checksum\": \"" + checksum + "\"");
            ProgressReadResult read = ProgressCodec.Read(old);
            Assert.That(read.Ok, Is.True, read.Problem);
            Assert.That((read.SchemaVersion, read.Progress.Gift.LastDay, read.Progress.Gift.Step), Is.EqualTo((6, (DailyDay?)null, 0)));
            p.Gift = new DailyGiftState();
            Assert.That(read.Progress.ContentEquals(p), Is.True);
            Assert.That(Gifts(read.Progress).Claim(Day("2026-12-25")).Ok, Is.True, "an old player's first gift");
        }

        [TestCase("\"step\": 3", "\"step\": 4", "checksum")]
        [TestCase("\"step\": 3", "\"step\": 7", "gift")]
        [TestCase("\"step\": 3", "\"step\": -1", "gift")]
        [TestCase("\"lastDay\": \"2026-12-27\"", "\"lastDay\": \"2026-12-26\"", "gift")]
        [TestCase("\"lastDay\": \"2026-12-27\"", "\"lastDay\": null", "gift")]
        [TestCase("\"lastDay\": \"2026-12-27\", \"step\": 3, \"lastGrantId\": \"gift-2026-12-27\"", "\"lastDay\": null, \"step\": 3, \"lastGrantId\": null", "gift")]
        [TestCase("\"lastDay\": \"2026-12-27\", \"step\": 3, \"lastGrantId\": \"gift-2026-12-27\"", "\"lastDay\": null, \"step\": 0, \"lastGrantId\": null", "checksum")]
        [TestCase("\"gift\":", "\"present\":", "gift")]
        public void AnEditedGiftIsRefused(string from, string to, string problem)
        {
            string text = ProgressCodec.Write(Collected(3));
            StringAssert.Contains(from, text);
            ProgressReadResult read = ProgressCodec.Read(text.Replace(from, to));
            Assert.That(read.Status, Is.EqualTo(ProgressReadStatus.Corrupt));
            StringAssert.Contains(problem, read.Problem);
        }

        // ---- The card ----

        [Test]
        public void TheCardSaysWhatThereIsToCollectAndWhenTheNextComes()
        {
            var progress = new PlayerProgress();
            DailyGiftService gifts = Gifts(progress);
            DailyDay day = Day("2026-12-31");
            GiftCardModel card = GiftCardModel.For(gifts, day);
            Assert.That((card.Visible, card.CanCollect, card.Title, card.Filled, card.Line), Is.EqualTo((true, true, "Daily gift · 1 of 7", 0, "Today: 10 coins")));
            gifts.Claim(day);
            card = GiftCardModel.For(gifts, day);
            Assert.That((card.CanCollect, card.Title, card.Filled, card.Line), Is.EqualTo((false, "Daily gift · 1 of 7", 1, "Next: Jan 1, 00:00 UTC")));
            Assert.That(GiftCardModel.For(gifts, day, saved: false).Line, Is.EqualTo(DailyGiftTexts.NotSaved));
            Assert.That(GiftCardModel.For(gifts, Day("2026-12-01")).Line, Is.EqualTo("Next: Jan 1, 00:00 UTC"), "the clock turned back");

            for (int i = 1; i < 7; i++) gifts.Claim(new DailyDay(day.Number + i));
            card = GiftCardModel.For(gifts, new DailyDay(day.Number + 6));
            Assert.That((card.Day, card.Filled), Is.EqualTo((7, 7)), "the seventh day shows full");
            card = GiftCardModel.For(gifts, new DailyDay(day.Number + 7));
            Assert.That((card.Day, card.Filled, card.CanCollect), Is.EqualTo((1, 0, true)), "then a new round");

            Assert.That(GiftCardModel.For(null, day).Visible, Is.False);
            Assert.That(GiftCardModel.For(Gifts(new PlayerProgress(), on: false), day).Visible, Is.False);
        }
    }
}
