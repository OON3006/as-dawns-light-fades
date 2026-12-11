using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;
using static AsDawnsLightFades.Loc;

namespace AsDawnsLightFades
{
    /// <summary>การกล่าวหาในวันพิธี: เลือกผู้ต้องสงสัยหนึ่งคน แล้วเลือกหลักฐานให้ครบ</summary>
    public class AccusationPanel : OverlayPanel
    {
        readonly HashSet<string> selected = new HashSet<string>();
        CeremonyActivity ceremony;
        /// <summary>null = ยังอยู่ขั้นเลือกผู้ต้องสงสัย</summary>
        Heroine suspect;

        public AccusationPanel(GameManager game) : base(game, closeOnBackdrop: false) { }

        /// <summary>เริ่มขั้นเลือกผู้ต้องสงสัย</summary>
        public void Begin(CeremonyActivity owner)
        {
            ceremony = owner;
            game.Mode = GameMode.Accuse;
            suspect = null;
            selected.Clear();
            Open();
        }

        /// <summary>ปิดได้ด้วยการเลือกเท่านั้น (ไม่มีปุ่มปิด)</summary>
        public override void Close() { }

        void PickSuspect(Heroine h)
        {
            suspect = h;
            selected.Clear();
            Redraw();
            ScrollToTop();
        }

        protected override void Draw()
        {
            if (suspect == null) DrawSuspects();
            else DrawEvidence();
        }

        void DrawSuspects()
        {
            sheet.Add(ui.L(T("ใครคือคนที่ทำให้นทีต้องจากไป", "Who drove Nathee away?"), "h2", true));
            sheet.Add(ui.L(T($"เลือกผู้ต้องสงสัยหนึ่งคน แล้วยื่นหลักฐาน {Story.Need} ชิ้นที่ชี้ตัวเธอ", $"Choose one suspect, then present {Story.Need} pieces of evidence that point to her."), "p"));
            var grid = new List<VisualElement>();
            foreach (var h in Story.H)
            {
                var b = ui.B(h.nick, h.role, () => PickSuspect(h), "btn sus-btn", true);
                b.style.borderTopColor = h.Col;
                b.Insert(0, ui.Face(h, 'n', 110));
                grid.Add(b);
            }
            sheet.Add(ui.SheetGrid(grid, 140f, 14f, "sus", "sus-pad"));
        }

        void DrawEvidence()
        {
            var s = game.State;
            var sus = suspect;
            var items = game.Case.GetAll(s.Found);
            var top = ui.V("sheet-top");
            top.Add(ui.L(T("หลักฐานที่ชี้ตัว" + sus.nick, "Evidence against " + sus.nick), "h2", true));
            top.Add(ui.B(T("เปลี่ยนผู้ต้องสงสัย", "Change suspect"), null, () => { suspect = null; Redraw(); ScrollToTop(); }, "btn", true));
            sheet.Add(top);
            sheet.Add(ui.L(T($"เลือกให้ครบ {Story.Need} ชิ้น หลักฐานที่ไม่เกี่ยวข้องแม้ชิ้นเดียวจะทำให้ข้อกล่าวหาล้ม", $"Pick exactly {Story.Need}. Even one unrelated item will make the accusation collapse."), "p"));

            var countLbl = ui.L("", "count", true);
            var go = ui.B(T("กล่าวหา" + sus.nick, "Accuse " + sus.nick), null, () => Submit(sus, selected.ToList()), "btn big", true);
            void Refresh()
            {
                countLbl.text = T($"เลือกแล้ว {selected.Count}/{Story.Need}", $"Selected {selected.Count}/{Story.Need}");
                go.SetEnabled(selected.Count == Story.Need);
            }

            if (items.Count == 0) sheet.Add(ui.L(T("คุณยังไม่มีหลักฐานเลย", "You don't have any evidence yet."), "p"));
            else
            {
                var cards = new List<VisualElement>();
                for (int i = 0; i < items.Count; i++)
                {
                    var it = items[i];
                    var c = ui.Card(it, i, it.IsDecoy && s.IsCleared(it.who));
                    c.AddToClassList("pick");
                    var mark = ui.Img(Art.Check(), "sel-mark");
                    c.Add(mark);
                    void Show(bool on)
                    {
                        c.EnableInClassList("sel", on);
                        mark.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
                    }
                    Show(selected.Contains(it.id));
                    c.RegisterCallback<ClickEvent>(_ =>
                    {
                        if (selected.Contains(it.id)) selected.Remove(it.id);
                        else if (selected.Count < Story.Need) selected.Add(it.id);
                        else return;
                        game.Sound.Select();
                        Show(selected.Contains(it.id));
                        Refresh();
                    });
                    cards.Add(c);
                }
                sheet.Add(ui.SheetGrid(cards, 240f, 14f, "cards", "card-pad"));
            }

            var bar = ui.V("bar");
            bar.Add(countLbl);
            var right = ui.V("row-end");
            if (items.Count < Story.Need)
            {
                var weak = ui.B(T("หลักฐานผมมีไม่พอ...", "I don't have enough evidence..."), null, () => Submit(sus, null), "btn", true);
                weak.style.marginRight = 10;
                right.Add(weak);
            }
            right.Add(go);
            bar.Add(right);
            sheet.Add(bar);
            Refresh();
        }

        /// <summary>ยื่นข้อกล่าวหา picks = null คือยอมรับว่าหลักฐานไม่พอ</summary>
        void Submit(Heroine sus, List<string> picks)
        {
            Hide();
            game.Run(ceremony.Resolve(sus, picks));
        }
    }
}
