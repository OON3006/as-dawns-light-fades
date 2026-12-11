using UnityEngine;
using UnityEngine.UIElements;

namespace AsDawnsLightFades
{
    /// <summary>
    /// คลาสแม่ (abstract) ของหน้าต่างที่เปิดทับเกม เช่น สมุดสืบสวน ตั้งค่า บทสอนเล่น
    /// จัดการการเปิด ปิด และวาดใหม่ให้เหมือนกันทุกหน้า ส่วนเนื้อหาแต่ละหน้าเขียนใน Draw() ของคลาสลูก (polymorphism)
    /// </summary>
    public abstract class OverlayPanel
    {
        protected readonly GameManager game;
        protected readonly UiFactory ui;
        protected readonly VisualElement sheet;
        float drawnWidth = -1f;

        /// <summary>พื้นที่เลื่อนได้ที่ทับทั้งจอ</summary>
        public ScrollView Overlay { get; }
        public bool IsOpen => UiFactory.IsOn(Overlay);

        protected OverlayPanel(GameManager game, string sheetClass = "sheet", bool closeOnBackdrop = true)
        {
            this.game = game;
            ui = game.Ui;
            Overlay = ui.Overlay(out sheet, sheetClass);
            if (closeOnBackdrop) UiFactory.CloseOnBackdrop(Overlay, Close);
        }

        /// <summary>วาดเนื้อหาของหน้านี้ลงใน sheet (sheet ถูกล้างให้แล้ว)</summary>
        protected abstract void Draw();

        public virtual void Open()
        {
            UiFactory.SetOn(Overlay, true);
            Redraw();
            ScrollToTop();
        }

        /// <summary>ผู้เล่นขอปิด (คลาสลูกเปลี่ยนพฤติกรรมได้ เช่น บันทึกก่อนปิด)</summary>
        public virtual void Close() => Hide();

        /// <summary>ซ่อนทันทีโดยไม่ทำอย่างอื่น (ใช้ตอนกลับหน้าแรก)</summary>
        public void Hide() => UiFactory.SetOn(Overlay, false);

        public void Redraw()
        {
            sheet.Clear();
            drawnWidth = ui.RootWidth;
            Draw();
        }

        protected void ScrollToTop() => Overlay.scrollOffset = Vector2.zero;

        /// <summary>หน้าจอเปลี่ยนขนาดมากพอ: วาดใหม่ให้จำนวนคอลัมน์ของตารางพอดี</summary>
        public virtual void OnResize(float width)
        {
            if (IsOpen && Mathf.Abs(width - drawnWidth) > 30f) Redraw();
        }

        public virtual void OnLanguageChanged()
        {
            if (IsOpen) Redraw();
        }

        /// <summary>หัวกระดาษ: ชื่อหน้าและปุ่มปิด</summary>
        protected VisualElement Header(string title, string closeText)
        {
            var top = ui.V("sheet-top");
            top.Add(ui.L(title, "h2", true));
            top.Add(ui.B(closeText, null, Close, "btn", true));
            return top;
        }
    }
}
