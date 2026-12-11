using System.Collections.Generic;
using static AsDawnsLightFades.Loc;

namespace AsDawnsLightFades
{
    /// <summary>สมุดสืบสวน: หลักฐานที่เก็บได้ สถานะผู้ต้องสงสัย และสรุปคดีกับวิธีเล่น</summary>
    public class NotebookPanel : OverlayPanel
    {
        enum Tab { Evidence, Suspects, Case }
        Tab tab = Tab.Evidence;

        public NotebookPanel(GameManager game) : base(game) { }

        public override void Open()
        {
            if (game.State == null) return;
            base.Open();
        }

        protected override void Draw()
        {
            var s = game.State;
            if (s == null) return;
            var items = game.Case.GetAll(s.Found);
            sheet.Add(Header(T("สมุดสืบสวน", "Case Notebook"), T("ปิดสมุด", "Close")));

            var tabs = ui.V("tabs");
            foreach (var (k, label) in new[]
                     {
                         (Tab.Evidence, T($"หลักฐาน ({items.Count})", $"Evidence ({items.Count})")),
                         (Tab.Suspects, T("ผู้ต้องสงสัย", "Suspects")),
                         (Tab.Case, T("คดีและวิธีเล่น", "Case & how to play")),
                     })
                tabs.Add(ui.B(label, null, () => { tab = k; Redraw(); }, tab == k ? "btn tab on" : "btn tab", true));
            sheet.Add(tabs);

            if (tab == Tab.Evidence) DrawEvidence(s, items);
            else if (tab == Tab.Suspects) DrawSuspects(s);
            else DrawCase();
        }

        void DrawEvidence(GameState s, List<Evidence> items)
        {
            if (items.Count == 0)
            {
                sheet.Add(ui.L(T("ยังไม่มีหลักฐาน ลองไปสืบสวนในห้องต่าง ๆ ดูก่อน", "No evidence yet. Try investigating the rooms first."), "p"));
                return;
            }
            sheet.Add(ui.L(T($"หลักฐานบางชิ้นเป็นของลวง วันพิธีต้องเลือก {Story.Need} ชิ้นที่ชี้ตัวคนร้ายจริงเท่านั้น",
                             $"Some items are red herrings. On memorial day you must pick only the {Story.Need} that truly point to the culprit."), "p small"));
            var cards = new List<UnityEngine.UIElements.VisualElement>();
            for (int i = 0; i < items.Count; i++) cards.Add(ui.Card(items[i], i, items[i].IsDecoy && s.IsCleared(items[i].who)));
            sheet.Add(ui.SheetGrid(cards, 240f, 14f, "cards", "card-pad"));
        }

        void DrawSuspects(GameState s)
        {
            var prof = new List<UnityEngine.UIElements.VisualElement>();
            foreach (var h in Story.H)
            {
                int hearts = s.HeartsOf(h);
                bool open = hearts >= Story.LockHearts;
                bool statement = s.HasFound(h.id + "_t");
                var item = ui.V("prof-item");
                item.style.borderLeftColor = h.Col;
                item.Add(ui.Face(h, 'n', 84));
                var tx = ui.V("prof-text");
                tx.Add(ui.L($"{h.name} ({h.nick})", "prof-name", true));
                tx.Add(ui.L(h.role, "prof-role"));
                tx.Add(ui.HeartsRow(hearts, h.color));
                tx.Add(ui.L($"{Story.LocName[h.room]}: " + (open ? T("ค้นจุดลับได้แล้ว", "secret spot unlocked") : T($"จุดลับยังล็อก (ต้องมี {Story.LockHearts} หัวใจ)", $"secret spot locked (needs {Story.LockHearts} hearts)")), open ? "prof-line ok" : "prof-line"));
                tx.Add(ui.L(T("คำให้การ: ", "Statement: ") + (statement ? T("ได้แล้ว", "obtained") : T("ยังไม่ได้ (ต้องมี 4 หัวใจ)", "not yet (needs 4 hearts)")), statement ? "prof-line ok" : "prof-line"));
                item.Add(tx);
                prof.Add(item);
            }
            sheet.Add(ui.SheetGrid(prof, 290f, 12f, "prof", "prof-pad"));
        }

        void DrawCase()
        {
            sheet.Add(ui.L(T("สามเดือนก่อน นทีน้องชายฝาแฝดของคุณจากไปหลังถูกใส่ร้ายจนทั้งโรงเรียนหันหลังให้ ข้อความสุดท้ายของเขาบอกว่าหนึ่งในหกคนในรูปหมู่คือต้นเหตุ คนร้ายถูกสุ่มใหม่ทุกครั้งที่เริ่มเกม และหลักฐานในแต่ละห้องจะเปลี่ยนตามคนร้ายรอบนั้น",
                             "Three months ago your twin brother Nathee died after being framed until the whole school turned on him. His last message says one of the six people in the group photo caused it. The culprit is chosen at random every new game, and the evidence in each room changes with her."), "p"));
            foreach (var s in En
                         ? new[]
                         {
                             $"• Each day has 3 time periods. There are {Story.Days} days in total.",
                             "• Investigate: examine 3 spots per period. If you haven't examined anything yet, you can go back without using time.",
                             "• Spend time with someone to grow closer. At 3 hearts you can search the secret spot in her room. At 4 hearts she gives you her statement.",
                             "• An innocent girl's statement explains the suspicious-looking red herrings. The culprit's statement contradicts the evidence.",
                             $"• On memorial day, choose the culprit and present {Story.Need} pieces of evidence against her. Every one must be correct.",
                             "• The game saves automatically every period, in this browser.",
                         }
                         : new[]
                         {
                             $"• แต่ละวันมี 3 ช่วงเวลา มีทั้งหมด {Story.Days} วัน",
                             "• สืบสวน: ตรวจสิ่งของในห้องได้ 3 จุดต่อช่วงเวลา ถ้ายังไม่ตรวจอะไรเลยย้อนกลับได้โดยไม่เสียเวลา",
                             "• ใช้เวลากับใครสักคน: เพิ่มความสนิท เมื่อถึง 3 หัวใจจะค้นจุดลับในห้องของเธอได้ เมื่อถึง 4 หัวใจเธอจะให้คำให้การ",
                             "• คำให้การของคนบริสุทธิ์จะอธิบายหลักฐานลวงที่ดูน่าสงสัย ส่วนคำให้การของคนร้ายจะขัดกับหลักฐาน",
                             $"• วันพิธีรำลึก เลือกคนร้ายแล้วยื่นหลักฐาน {Story.Need} ชิ้นที่ชี้ตัวเธอ ต้องถูกทุกชิ้น",
                             "• เกมบันทึกอัตโนมัติทุกช่วงเวลาในเบราว์เซอร์นี้",
                         })
                sheet.Add(ui.L(s, "p"));
            sheet.Add(ui.Row("row-end", ui.B(T("ดูบทสอนเล่นอีกครั้ง", "View the tutorial again"), null, () => { Close(); game.Tutorial.Open(); }, "btn", true)));
        }
    }
}
