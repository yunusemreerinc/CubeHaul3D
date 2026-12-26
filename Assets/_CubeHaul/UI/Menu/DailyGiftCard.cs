using System;
using CubeHaul.Gameplay.Daily;
using CubeHaul.Gameplay.Gifts;
using CubeHaul.Presentation.Session;
using UnityEngine;
using UnityEngine.UI;
using static CubeHaul.UI.Menu.MenuWidgets;

namespace CubeHaul.UI.Menu
{
    /// <summary>
    /// The daily gift on Home (Task 52, docs/DAILY_GIFT.md): the day of the seven day round, its coins and a Collect button;
    /// once collected, when the next is there (a date, no countdown). Nothing pops up and nothing is lost by not tapping.
    /// Shown only while there are gifts (the economy is on). Built by <see cref="HomeView"/> at run time.
    /// </summary>
    public sealed class DailyGiftCard : MonoBehaviour
    {
        static readonly Color Body = new Color(1, 1, 1, 0.14f);
        static readonly Color Green = new Color32(0x3f, 0x9e, 0x48, 0xff);
        static readonly Color Done = new Color(1, 1, 1, 0.16f);
        static readonly Color Gold = new Color32(0xf6, 0xc0, 0x45, 0xff);
        static readonly Color Empty = new Color(1, 1, 1, 0.25f);
        static readonly Color Soft = new Color(1, 1, 1, 0.85f);

        readonly Image[] steps = new Image[RewardCalendar.Steps];
        Text title, line;
        Button button;

        public Button CollectButton => button;
        public Text CollectLabel => LabelOf(button);
        public Text Title => title;
        public Text Line => line;
        /// <summary>What the card shows now.</summary>
        public GiftCardModel Model { get; private set; }

        internal static DailyGiftCard Build(RectTransform parent, Action collect)
        {
            RectTransform rt = Child("Daily Gift", parent);
            Place(rt, new Vector2(0.5f, 1), new Vector2(0, -64), new Vector2(372, 84));
            var card = rt.gameObject.AddComponent<DailyGiftCard>();
            Image body = Rounded(rt, "Body", Body, 18);
            Stretch(body.rectTransform);
            body.raycastTarget = false;
            var left = new Vector2(0, 0.5f);
            card.title = Label(rt, "Title", "", 18, Color.white, left, new Vector2(126, 24), new Vector2(220, 24));
            card.line = Label(rt, "Line", "", 14, Soft, left, new Vector2(126, 2), new Vector2(228, 20));
            card.title.alignment = card.line.alignment = TextAnchor.MiddleLeft;
            for (int i = 0; i < card.steps.Length; i++)
            {
                card.steps[i] = Rounded(rt, "Step " + (i + 1), Empty, 5);
                card.steps[i].raycastTarget = false;
            }
            card.button = Pill(rt, "Collect", DailyGiftTexts.Collect, new Vector2(1, 0.5f), new Vector2(-66, 0), new Vector2(112, 56), Green, 19);
            card.button.onClick.AddListener(() => collect());
            return card;
        }

        /// <summary>Reads the gift again.</summary>
        public void Refresh(GameSessionDriver driver)
        {
            Model = driver != null ? GiftCardModel.For(driver.Gift, driver.Today, driver.LastSaveOk) : GiftCardModel.For(null, default(DailyDay));
            bool visible = Model.Visible;
            if (gameObject.activeSelf != visible) gameObject.SetActive(visible);
            if (!visible) return;
            Set(title, Model.Title);
            Set(line, Model.Line);
            bool waiting = Model.CanCollect || Model.State == GiftRefusal.WalletFull;
            Set(LabelOf(button), waiting ? DailyGiftTexts.Collect : DailyGiftTexts.Collected);
            button.interactable = Model.CanCollect;
            button.targetGraphic.color = Model.CanCollect ? Green : Done;
            // A day collected is filled, the one to collect is wider: told apart without the color too.
            float x = 16;
            for (int i = 0; i < steps.Length; i++)
            {
                bool next = waiting && i == Model.Filled;
                float width = next ? 34 : 24;
                Place(steps[i].rectTransform, new Vector2(0, 0.5f), new Vector2(x + width / 2, -24), new Vector2(width, i < Model.Filled ? 12 : 6));
                steps[i].color = i < Model.Filled ? Gold : Empty;
                x += width + 6;
            }
        }

        static void Set(Text label, string text)
        {
            if (label.text != text) label.text = text;
        }
    }
}
