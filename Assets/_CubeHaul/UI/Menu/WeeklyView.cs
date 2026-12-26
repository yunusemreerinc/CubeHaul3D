using System.Collections.Generic;
using CubeHaul.Gameplay.Grid;
using CubeHaul.Gameplay.Hud;
using CubeHaul.Gameplay.Weekly;
using CubeHaul.Presentation.Session;
using CubeHaul.UI.Hud;
using UnityEngine;
using UnityEngine.UI;
using static CubeHaul.UI.Menu.MenuWidgets;

namespace CubeHaul.UI.Menu
{
    /// <summary>
    /// The weekly tasks on screen (Task 54, docs/WEEKLY.md): a page over Home with the week's tasks, how far each is, its
    /// coins and Collect, when the week ends, and the rewards kept from earlier weeks. Made at run time by
    /// <see cref="HomeView"/>, so a saved scene needs no change; Home refreshes it, so it follows Monday 00:00 UTC.
    /// </summary>
    public sealed class WeeklyView : MonoBehaviour
    {
        static readonly Rgba BackgroundTop = Rgba.Of(PaletteColor.Parse("#3f5a7a"));
        static readonly Rgba BackgroundBottom = Rgba.Of(PaletteColor.Parse("#1f3149"));
        static readonly Color Grey = new Color32(0x7a, 0x84, 0x92, 0xff);
        static readonly Color Green = new Color32(0x3f, 0x9e, 0x48, 0xff);
        static readonly Color Bar = new Color32(0x5c, 0xc4, 0x64, 0xff);
        static readonly Color Gold = new Color32(0xff, 0xd8, 0x5a, 0xff);
        static readonly Color Soft = new Color(1, 1, 1, 0.8f);
        static readonly Color OpenBody = new Color(1, 1, 1, 0.1f);
        static readonly Color DoneBody = new Color(1, 1, 1, 0.26f);

        const float Top = 128, RowHeight = 92, RowStep = 100;

        /// <summary>One task's parts. The state shows where Collect is not.</summary>
        public sealed class Row
        {
            public string TaskId;
            public RectTransform Root;
            public Image Body, Fill;
            public Text Name, State, Reward;
            public Button Collect;
        }

        readonly List<Row> rows = new List<Row>();
        HomeView home;
        RectTransform page, safe, owedRow;
        Text ends, owedLine, note;
        Button backButton, owedButton;
        bool walletFull;

        public bool IsOpen => page != null && page.gameObject.activeSelf;
        /// <summary>The rows made so far; those past the week's tasks are not active.</summary>
        public IReadOnlyList<Row> Rows => rows;
        /// <summary>When the week ends.</summary>
        public Text Ends => ends;
        /// <summary>No tasks, a full wallet, or a save that failed; else empty.</summary>
        public Text Note => note;
        public bool OwedShowing => owedRow != null && owedRow.gameObject.activeSelf;
        public Text OwedLine => owedLine;
        public Button OwedButton => owedButton;
        public Button BackButton => backButton;

        internal static WeeklyView Build(RectTransform parent, HomeView home)
        {
            RectTransform rt = Child("Weekly Tasks", parent);
            Stretch(rt);
            var view = rt.gameObject.AddComponent<WeeklyView>();
            view.home = home;
            view.BuildPage(rt);
            return view;
        }

        /// <summary>Opens the page on the week as it is now. False without weekly tasks.</summary>
        public bool Open()
        {
            if (home.Driver == null || home.Driver.Weekly == null) return false;
            walletFull = false;
            page.gameObject.SetActive(true);
            Refresh();
            return true;
        }

        public bool Close()
        {
            if (!IsOpen) return false;
            page.gameObject.SetActive(false);
            return true;
        }

        /// <summary>Collects a task's coins (null: those of earlier weeks), once. False when none were given.</summary>
        public bool Collect(string taskId)
        {
            if (!IsOpen) return false;
            WeeklyClaim claim = home.Driver.CollectWeekly(taskId);
            walletFull = claim.Refusal == WeeklyRefusal.WalletFull;
            Refresh();
            home.RefreshWeekly();
            return claim.Ok;
        }

        /// <summary>Reads the week again while the page is open.</summary>
        internal void Refresh()
        {
            if (!IsOpen) return;
            GameSessionDriver driver = home.Driver;
            WeeklyChallengeService weekly = driver.Weekly;
            IReadOnlyList<WeeklyCard> cards = weekly.Cards();
            Set(ends, WeeklyTexts.Ends(weekly.State.Week.Value, driver.Now));
            while (rows.Count < cards.Count) rows.Add(BuildRow(rows.Count));
            for (int i = 0; i < rows.Count; i++)
            {
                bool shown = i < cards.Count;
                rows[i].Root.gameObject.SetActive(shown);
                if (shown) Show(rows[i], cards[i]);
            }
            int owed = weekly.OwedCoins;
            owedRow.gameObject.SetActive(owed > 0);
            Set(owedLine, WeeklyTexts.Owed(owed));
            float below = Top + cards.Count * RowStep;
            owedRow.anchoredPosition = new Vector2(0, -below - 32);
            note.rectTransform.anchoredPosition = new Vector2(0, -below - (owed > 0 ? 90 : 20));
            Set(note, walletFull ? WeeklyTexts.WalletFull : !driver.LastSaveOk ? WeeklyTexts.NotSaved : cards.Count == 0 ? WeeklyTexts.NoTasks : "");
        }

        static void Show(Row row, WeeklyCard card)
        {
            row.TaskId = card.Task.Id;
            Set(row.Name, card.Text);
            Set(row.State, card.StateLine);
            Set(row.Reward, card.RewardLine);
            row.State.color = card.IsDone ? Gold : Soft;
            row.State.gameObject.SetActive(!card.CanCollect);
            row.Collect.gameObject.SetActive(card.CanCollect);
            row.Body.color = card.IsDone ? DoneBody : OpenBody;
            row.Fill.color = card.IsDone ? Gold : Bar;
            row.Fill.rectTransform.anchorMax = new Vector2(card.Fraction, 1);
            row.Fill.gameObject.SetActive(card.Have > 0);
        }

        static void Set(Text label, string text)
        {
            if (label.text != text) label.text = text;
        }

        void BuildPage(RectTransform parent)
        {
            page = Child("Page", parent);
            Stretch(page);
            var image = page.gameObject.AddComponent<Image>();
            image.color = Color.white;
            image.raycastTarget = true; // Home under it takes no touches
            page.gameObject.AddComponent<UiGradient>().Set(0, BackgroundTop, 1, BackgroundBottom);
            safe = Child("Safe", page);
            Stretch(safe);
            safe.gameObject.AddComponent<SafeAreaFitter>();
            var top = new Vector2(0.5f, 1);
            backButton = Pill(safe, "Back", "Back", new Vector2(0, 1), new Vector2(62, -56), new Vector2(96, 48), Grey, 20);
            backButton.onClick.AddListener(() => Close());
            Label(safe, "Title", WeeklyTexts.Title, 28, Color.white, top, new Vector2(48, -46), new Vector2(250, 40));
            ends = Label(safe, "Ends", "", 15, Soft, top, new Vector2(0, -102), new Vector2(380, 24));

            owedRow = Child("Owed", safe);
            Place(owedRow, top, Vector2.zero, new Vector2(388, 64));
            Image body = Rounded(owedRow, "Body", DoneBody, 18);
            Stretch(body.rectTransform);
            body.raycastTarget = false;
            owedLine = Label(owedRow, "Line", "", 15, Color.white, new Vector2(0, 0.5f), new Vector2(136, 0), new Vector2(240, 24));
            owedLine.alignment = TextAnchor.MiddleLeft;
            owedButton = Pill(owedRow, "Collect", WeeklyTexts.Collect, new Vector2(1, 0.5f), new Vector2(-66, 0), new Vector2(108, 48), Green, 18);
            owedButton.onClick.AddListener(() => Collect(null));
            note = Label(safe, "Note", "", 16, Soft, top, Vector2.zero, new Vector2(380, 26));
            page.gameObject.SetActive(false);
        }

        Row BuildRow(int index)
        {
            RectTransform rt = Child("Task " + (index + 1), safe);
            Place(rt, new Vector2(0.5f, 1), new Vector2(0, -Top - RowHeight / 2 - index * RowStep), new Vector2(388, RowHeight));
            var row = new Row { Root = rt, Body = Rounded(rt, "Body", OpenBody, 18) };
            Stretch(row.Body.rectTransform);
            row.Body.raycastTarget = false;
            var left = new Vector2(0, 1);
            var right = new Vector2(1, 1);
            row.Name = Label(rt, "Name", "", 17, Color.white, left, new Vector2(142, -26), new Vector2(252, 26));
            row.Name.alignment = TextAnchor.MiddleLeft;
            row.Reward = Label(rt, "Reward", "", 15, Gold, right, new Vector2(-66, -22), new Vector2(108, 22));
            row.State = Label(rt, "State", "", 16, Soft, right, new Vector2(-66, -60), new Vector2(108, 24));
            row.Collect = Pill(rt, "Collect", WeeklyTexts.Collect, right, new Vector2(-66, -60), new Vector2(108, 48), Green, 18);
            row.Collect.onClick.AddListener(() => Collect(row.TaskId));
            Image track = Rounded(rt, "Track", new Color(0, 0, 0, 0.3f), 6);
            Place(track.rectTransform, left, new Vector2(126, -64), new Vector2(220, 12));
            track.raycastTarget = false;
            row.Fill = Rounded(track.rectTransform, "Fill", Bar, 6);
            row.Fill.rectTransform.anchorMin = Vector2.zero;
            row.Fill.rectTransform.offsetMin = row.Fill.rectTransform.offsetMax = Vector2.zero;
            row.Fill.raycastTarget = false;
            return row;
        }
    }
}
