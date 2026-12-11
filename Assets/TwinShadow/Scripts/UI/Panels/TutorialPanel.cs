using UnityEngine;
using UnityEngine.UIElements;
using static AsDawnsLightFades.Loc;

namespace AsDawnsLightFades
{
    /// <summary>บทสอนเล่น 5 หน้า เปิดเองครั้งแรกที่เข้าเกม</summary>
    public class TutorialPanel : OverlayPanel
    {
        public const int Steps = 5;
        int step;

        public TutorialPanel(GameManager game) : base(game, "sheet tut-sheet", closeOnBackdrop: false) { }

        public override void Open()
        {
            step = 0;
            base.Open();
        }

        /// <summary>ปิดบทสอน = ดูจบแล้ว ไม่ต้องเปิดเองอีก</summary>
        public override void Close()
        {
            base.Close();
            Settings.TutorialDone = true;
        }

        /// <summary>เลื่อนหน้า d = +1 ถัดไป, -1 ย้อนกลับ (หน้าสุดท้ายกดถัดไป = ปิด)</summary>
        public void Go(int d)
        {
            int n = step + d;
            if (n >= Steps) { Close(); return; }
            step = Mathf.Max(0, n);
            Redraw();
            ScrollToTop();
        }

        VisualElement Legend(string cls, string text)
        {
            var r = ui.V("legend");
            r.Add(ui.V(cls));
            r.Add(ui.L(text, "legend-text"));
            return r;
        }

        VisualElement HeartLegend(int n, string text)
        {
            var r = ui.V("legend");
            r.Add(ui.HeartsRow(n, "#e23a4f"));
            r.Add(ui.L(text, "legend-text"));
            return r;
        }

        protected override void Draw()
        {
            string title, body;
            var vis = ui.V("tut-vis");
            switch (step)
            {
                case 0:
                    title = T("เป้าหมายของคุณ", "Your goal");
                    body = T($"หนึ่งในหกคนนี้คือคนที่ทำให้นทีต้องจากไป (สุ่มใหม่ทุกรอบ) คุณมีเวลา {Story.Days} วัน ในวันพิธีรำลึก ต้องชี้ตัวเธอและยื่นหลักฐานที่ถูกต้อง {Story.Need} ชิ้น",
                             $"One of these six drove Nathee away (chosen at random every game). You have {Story.Days} days. On memorial day, name her and present {Story.Need} correct pieces of evidence.");
                    var faces = ui.V("tut-faces");
                    foreach (var h in Story.H) faces.Add(ui.Face(h, 'n', 62));
                    vis.Add(faces);
                    break;
                case 1:
                    title = T("วันละ 3 ช่วงเวลา", "3 periods a day");
                    body = T("แต่ละช่วงเวลาเลือกได้หนึ่งอย่าง: ไปสืบสวนในห้อง หรือใช้เวลากับใครสักคน ใช้ให้คุ้ม เพราะเวลามีจำกัด",
                             "In each period you can do one thing: investigate a room, or spend time with someone. Use them well, time is limited.");
                    var row = ui.V("tut-row");
                    foreach (var s in Story.Slots) row.Add(ui.Chip(s));
                    vis.Add(row);
                    var row2 = ui.V("tut-row");
                    row2.Add(ui.Chip(T("สืบสวน", "Investigate"), "chip dark"));
                    row2.Add(ui.L(T("หรือ", "or"), "legend-text"));
                    row2.Add(ui.Chip(T("ใช้เวลากับใครสักคน", "Spend time with someone"), "chip dark"));
                    vis.Add(row2);
                    break;
                case 2:
                    title = T("สืบสวน", "Investigating");
                    body = T("แตะจุดในภาพเพื่อตรวจสิ่งของ ตรวจได้ 3 จุดต่อช่วงเวลา ของที่เป็นหลักฐานจะถูกเก็บเข้าสมุดสืบสวนให้อัตโนมัติ",
                             "Tap spots in the picture to examine things. You get 3 checks per period. Evidence goes into your notebook automatically.");
                    vis.Add(Legend("demo-dot", T("ยังไม่ได้ตรวจ", "Not examined yet")));
                    vis.Add(Legend("demo-dot done", T("ตรวจแล้ว", "Already examined")));
                    vis.Add(Legend("demo-dot lock", T("ล็อกอยู่ (ต้องมีกุญแจ หรือสนิทกับเจ้าของห้องก่อน)", "Locked (needs a key, or the owner's trust)")));
                    break;
                case 3:
                    title = T("ความสนิทและหลักฐานลวง", "Closeness and red herrings");
                    body = T("คุยกับเธอและเลือกคำตอบที่ใส่ใจเพื่อเพิ่มหัวใจ บางหลักฐานดูน่าสงสัยแต่เป็นของลวง คำให้การของคนบริสุทธิ์จะอธิบายมัน ยื่นของลวงแม้ชิ้นเดียว ข้อกล่าวหาจะล้ม",
                             "Talk with her and choose caring replies to earn hearts. Some evidence looks suspicious but is a red herring; an innocent girl's statement explains it. Present even one and your accusation fails.");
                    vis.Add(HeartLegend(3, T("ค้นจุดลับในห้องของเธอได้", "You can search her room's secret spot")));
                    vis.Add(HeartLegend(4, T("เธอจะให้คำให้การ", "She gives you her statement")));
                    break;
                default:
                    title = T("สมุดสืบสวนและการตั้งค่า", "Notebook and settings");
                    body = T("ดูหลักฐานทั้งหมดและสถานะของทุกคนได้ในสมุดสืบสวนมุมขวาบน ปรับเสียง ภาษา ขนาดตัวอักษร และความเร็วข้อความได้ที่ปุ่มตั้งค่า เกมบันทึกให้อัตโนมัติ",
                             "Your evidence and everyone's status are in the Notebook at the top right. Adjust sound, language, text size and text speed in Settings. The game saves automatically.");
                    var r3 = ui.V("tut-row");
                    var nbChip = ui.V("chip-icon");
                    nbChip.Add(ui.Img(Art.Icon("book"), "chip-img"));
                    nbChip.Add(ui.L(T("สมุดสืบสวน", "Notebook"), "chip-label", true));
                    r3.Add(nbChip);
                    r3.Add(ui.Chip(T("ตั้งค่า", "Settings"), "chip dark"));
                    vis.Add(r3);
                    break;
            }

            var top = ui.V("sheet-top");
            top.Add(ui.L(T($"วิธีเล่น {step + 1}/{Steps}", $"How to play {step + 1}/{Steps}"), "tut-step", true));
            top.Add(ui.B(T("ข้าม", "Skip"), null, Close, "btn", true));
            sheet.Add(top);
            sheet.Add(ui.L(title, "h2", true));
            sheet.Add(ui.L(body, "p tut-body"));
            sheet.Add(vis);

            var dots = ui.V("tut-dots");
            for (int i = 0; i < Steps; i++) dots.Add(ui.V(i == step ? "tut-dot on" : "tut-dot"));
            var bar = ui.V("bar");
            bar.Add(dots);
            var right = ui.V("row-end");
            if (step > 0)
            {
                var back = ui.B(T("ย้อนกลับ", "Back"), null, () => Go(-1), "btn", true);
                back.style.marginRight = 10;
                right.Add(back);
            }
            right.Add(ui.B(step == Steps - 1 ? T("เริ่มเลย", "Let's go") : T("ถัดไป", "Next"), null, () => Go(1), "btn big", true));
            bar.Add(right);
            sheet.Add(bar);
        }
    }
}
