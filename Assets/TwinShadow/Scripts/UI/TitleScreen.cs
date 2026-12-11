using UnityEngine;
using UnityEngine.UIElements;
using static AsDawnsLightFades.Loc;

namespace AsDawnsLightFades
{
    /// <summary>หน้าแรก: คำเตือนเนื้อหา แล้วตามด้วยเมนูหลัก</summary>
    public class TitleScreen
    {
        public enum View { Warning, Menu }

        readonly GameManager game;
        readonly UiFactory ui;
        readonly VisualElement overlay, background, card;
        Label titleText;

        public ScrollView Scroll { get; }
        public View Current { get; private set; }
        public bool IsShown => overlay.style.display == DisplayStyle.Flex;

        public TitleScreen(GameManager game, UiFactory ui, VisualElement root)
        {
            this.game = game;
            this.ui = ui;
            overlay = ui.V("title-ov");
            background = ui.V();
            background.style.position = Position.Absolute;
            UiFactory.SetImage(background, Art.Night());
            overlay.Add(background);
            Scroll = new ScrollView(ScrollViewMode.Vertical);
            Scroll.AddToClassList("title-scroll");
            Scroll.style.flexGrow = 1;
            Scroll.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            Scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            Scroll.mouseWheelScrollSize = 60f;
            card = ui.V("tcard");
            Scroll.Add(card);
            overlay.Add(Scroll);
            root.Add(overlay);
        }

        /// <summary>เปิดเกม: เริ่มที่คำเตือนเนื้อหา</summary>
        public void Show()
        {
            overlay.style.display = DisplayStyle.Flex;
            ShowWarning();
        }

        /// <summary>กลับจากเกม: ไปที่เมนูหลักเลย</summary>
        public void ShowMenuScreen()
        {
            overlay.style.display = DisplayStyle.Flex;
            ShowMenu();
        }

        public void Hide()
        {
            overlay.style.display = DisplayStyle.None;
            card.Clear();
            titleText = null;
        }

        /// <summary>วาดหน้าที่แสดงอยู่ใหม่ (เช่น หลังเปลี่ยนภาษา)</summary>
        public void Redraw()
        {
            if (!IsShown) return;
            if (Current == View.Menu) ShowMenu(); else ShowWarning();
        }

        /// <summary>วาดเมนูใหม่ ถ้าเมนูแสดงอยู่ (เช่น จำนวนภาพที่เปลี่ยนไว้)</summary>
        public void RefreshMenu()
        {
            if (IsShown && Current == View.Menu) ShowMenu();
        }

        VisualElement LanguageSwitch()
        {
            var r = ui.V("lang-row");
            r.Add(ui.L("ภาษา / Language", "lang-label", true));
            r.Add(ui.Seg(new[] { "ไทย", "English" }, En ? 1 : 0, i => game.SetLanguage(i == 1 ? "en" : "th")));
            return r;
        }

        void ShowWarning()
        {
            Current = View.Warning;
            card.Clear();
            titleText = null;
            var w = ui.V("warn");
            w.Add(LanguageSwitch());
            w.Add(ui.L(T("คำเตือนเนื้อหา", "Content warning"), "warn-h", true));
            w.Add(ui.L(T("เกมนี้เป็นเรื่องแต่งที่มีเนื้อหาเกี่ยวกับการสูญเสีย การกลั่นแกล้ง และการฆ่าตัวตาย โดยไม่มีภาพหรือรายละเอียดของวิธีการ",
                         "This is a work of fiction that deals with loss, bullying and suicide. It does not show or describe any methods."), "warn-p"));
            w.Add(ui.L(T("หากคุณหรือคนใกล้ตัวกำลังรู้สึกไม่ไหว ลองคุยกับคนที่ไว้ใจ หรือโทรสายด่วนสุขภาพจิต 1323 ได้ตลอด 24 ชั่วโมง",
                         "If you or someone close to you is struggling, talk to someone you trust or contact a mental health helpline. In Thailand you can call 1323, 24 hours a day."), "warn-p"));
            w.Add(ui.Row("row-end", ui.B(T("เข้าใจแล้ว", "I understand"), null, ShowMenu, "btn big", true)));
            card.Add(w);
        }

        void ShowMenu()
        {
            Current = View.Menu;
            card.Clear();
            var saved = game.Saves.Load();
            titleText = ui.L(HudView.GameTitle, "title-text", true);
            card.Add(titleText);
            card.Add(ui.L(T("ปลอมตัวเข้าโรงเรียน เพื่อหาคนที่ทำให้น้องชายฝาแฝดต้องจากไป\nหกคนที่จีบได้ หนึ่งในนั้นคือคนร้าย และจะเปลี่ยนไปทุกรอบ",
                            "Go undercover at school to find who drove your twin brother away.\nSix girls to grow close to. One of them is the culprit, and it changes every game."), "title-sub"));
            var menu = ui.V("menu");
            if (saved != null)
            {
                int d = Mathf.Min(saved.Day, Story.Days);
                menu.Add(ui.B(T($"เล่นต่อ (วันที่ {d})", $"Continue (Day {d})"), null, () => game.Resume(saved), "btn big", true));
            }
            menu.Add(ui.B(T("เริ่มคดีใหม่", "New case"), null, () => { game.Saves.Clear(); game.Run(game.NewGame()); }, saved != null ? "btn" : "btn big", true));
            var two = ui.V("menu-two");
            two.Add(ui.B(T("วิธีเล่น", "How to play"), null, game.Tutorial.Open, "btn", true));
            two.Add(ui.B(T("ตั้งค่า", "Settings"), null, game.SettingsPanel.Open, "btn", true));
            menu.Add(two);
            if (game.ArtEditor.CanEdit)
            {
                int n = Art.CustomCount;
                menu.Add(ui.B(T("เปลี่ยนภาพในเกม", "Change game images"), n > 0 ? T($"เปลี่ยนไว้แล้ว {n} ภาพ", $"{n} changed") : null, game.ArtEditor.Open, "btn", true));
            }
            card.Add(menu);
            card.Add(LanguageSwitch());
            game.Relayout();
        }

        public void Relayout(float w, float h)
        {
            float s = Mathf.Max(w / 1600f, h / 900f);
            background.style.width = 1600 * s; background.style.height = 900 * s;
            background.style.left = (w - 1600 * s) / 2f; background.style.top = (h - 900 * s) / 2f;
            if (titleText != null) titleText.style.fontSize = Mathf.Clamp(w * 0.06f, 32f, 64f);
            // ให้การ์ดหน้าแรกอยู่กลางจอ (min-height แบบเปอร์เซ็นต์ใช้ไม่ได้ใน ScrollView)
            Scroll.contentContainer.style.minHeight = h;
        }

        public void RefreshArt()
        {
            UiFactory.SetImage(background, Art.Night());
            if (!game.ArtEditor.IsOpen) RefreshMenu();
        }
    }
}
