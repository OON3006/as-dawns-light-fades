using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;
using static AsDawnsLightFades.Loc;

namespace AsDawnsLightFades
{
    /// <summary>หน้าสรุปฉากจบ: ผลลัพธ์ ตัวตนคนร้าย ความสนิทกับทุกคน และปุ่มเล่นใหม่</summary>
    public class EndingPanel : OverlayPanel
    {
        string title, summary;
        bool win;

        public EndingPanel(GameManager game) : base(game, closeOnBackdrop: false) { }

        public void Show(string endTitle, string endSummary, bool trueEnd)
        {
            title = endTitle; summary = endSummary; win = trueEnd;
            game.Mode = GameMode.End;
            Open();
            game.Saves.Clear();
        }

        /// <summary>ออกจากหน้านี้ได้ด้วยปุ่มเท่านั้น</summary>
        public override void Close() { }

        protected override void Draw()
        {
            var s = game.State;
            var c = s.Culprit;
            int evFound = s.Found.Count(id => game.Case.Get(id).PointsToCulprit);
            var closest = Story.H.Where(h => h.id != c.id).OrderByDescending(s.HeartsOf).First();
            string epilogue;
            if (win && s.HeartsOf(closest) >= 4) epilogue = closest.love;
            else if (win) epilogue = T("ผมกลับบ้านพร้อมความจริง แม่กอดผมนานที่สุดตั้งแต่วันนั้น ความเงียบในบ้านยังอยู่ แต่มันอ่อนโยนขึ้นนิดหนึ่ง",
                                       "I go home with the truth. Mom hugs me longer than she has since that day. The silence at home is still there, but it's a little gentler now.");
            else epilogue = T("ถ้าย้อนเวลากลับไปได้ ผมจะเก็บหลักฐานให้มากกว่านี้ และฟังทุกคนให้ดีกว่านี้ ลองอีกครั้งได้เลย คนร้ายจะถูกสุ่มใหม่",
                              "If I could go back, I'd gather more evidence and listen to everyone more carefully. Try again: the culprit will be chosen anew.");

            sheet.Add(ui.L(title, "h2 end-title", true));
            sheet.Add(ui.L(summary, "p"));
            var rev = ui.V("reveal");
            rev.Add(ui.Face(c, 'c', 130));
            var rt = ui.V("reveal-text");
            var who = ui.L(T($"ความจริง: {c.name} ({c.nick})", $"The truth: {c.name} ({c.nick})"), "p", true);
            who.style.fontSize = 21;
            rt.Add(who);
            rt.Add(ui.L(c.motive, "p"));
            rt.Add(ui.L(T($"หลักฐานที่ชี้ตัวเธอที่คุณพบ {evFound}/10 ชิ้น · ต้องใช้ {Story.Need} ชิ้น", $"Evidence against her you found: {evFound}/10 · needed: {Story.Need}"), "p small"));
            rev.Add(rt);
            sheet.Add(rev);
            if (win && s.HeartsOf(c) >= 4)
                sheet.Add(ui.L(T($"สิ่งที่เจ็บที่สุดคือ ช่วงหกวันนั้น ผมเกือบจะรัก{c.nick}ไปแล้วจริง ๆ", $"What hurts most is that during those six days, I had almost really fallen for {c.nick}."), "p"));
            sheet.Add(ui.L(epilogue, "epi"));

            var prof = new List<VisualElement>();
            foreach (var h in Story.H)
            {
                var item = ui.V("prof-item");
                item.style.borderLeftColor = h.Col;
                item.Add(ui.Face(h, 'h', 84));
                var tx = ui.V("prof-text");
                tx.Add(ui.L(h.nick, "prof-name", true));
                tx.Add(ui.HeartsRow(s.HeartsOf(h), h.color));
                item.Add(tx);
                prof.Add(item);
            }
            sheet.Add(ui.SheetGrid(prof, 290f, 12f, "prof", "prof-pad"));
            var again = ui.Row("row-end",
                ui.B(T("กลับหน้าหลัก", "Back to title"), null, () => game.GoTitle(false), "btn end-back", true),
                ui.B(T("เล่นใหม่ (คนร้ายจะถูกสุ่มใหม่)", "Play again (new random culprit)"), null, () =>
                {
                    Hide();
                    game.Run(game.NewGame());
                }, "btn big", true));
            again.style.marginTop = 16;
            sheet.Add(again);
            sheet.Add(ui.L(Story.Hotline, "care"));
        }
    }
}
