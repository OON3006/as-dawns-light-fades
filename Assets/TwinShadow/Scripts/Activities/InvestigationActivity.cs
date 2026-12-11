using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;
using static AsDawnsLightFades.Loc;

namespace AsDawnsLightFades
{
    /// <summary>สืบสวนในห้องหนึ่งห้อง: ตรวจได้ 3 จุดต่อช่วงเวลา หลักฐานที่พบเก็บเข้าสมุดอัตโนมัติ</summary>
    public class InvestigationActivity : Activity
    {
        readonly string location;
        int checksLeft = Story.Checks;
        // ผลการตรวจล่าสุดที่แสดงในกล่องด้านล่าง
        string findTitle, findText;
        Evidence lastFound;
        bool handwritten;

        public InvestigationActivity(GameManager game, string location) : base(game) => this.location = location;

        /// <summary>ยังไม่ได้ตรวจอะไรเลย (ย้อนกลับได้โดยไม่เสียเวลา)</summary>
        public bool Untouched => checksLeft == Story.Checks;

        public override void Begin()
        {
            game.Mode = GameMode.Investigate;
            game.CurrentInvestigation = this;
            Show();
        }

        void Show()
        {
            Stage.SetScene(Art.Investigation(location), Art.TagsFor(location, true));
            Stage.ShowHotspots(location, Look);
            Render();
        }

        public void OnLanguageChanged()
        {
            findTitle = null;
            lastFound = null;
            Show();
        }

        /// <summary>เหตุผลที่จุดนี้ยังตรวจไม่ได้ (null = ตรวจได้)</summary>
        public static string LockMessage(GameState s, string spot)
        {
            if (spot == "c4" && !s.HasFound("key"))
                return T("ล็อกเกอร์หมายเลข 27 ถูกล็อกอยู่ ต้องหากุญแจของนทีก่อน", "Locker 27 is locked. You need to find Nathee's key first.");
            var h = Story.H.FirstOrDefault(x => x.lockSpot == spot);
            if (h != null && s.HeartsOf(h) < Story.LockHearts)
                return T($"ต้องสนิทกับ{h.nick}มากกว่านี้ (หัวใจ {Story.LockHearts} ดวงขึ้นไป) เธอถึงจะยอมให้ค้นตรงนี้",
                         $"You need to be closer to {h.nick} ({Story.LockHearts}+ hearts) before she'll let you search here.");
            return null;
        }

        /// <summary>วาดกล่องด้านล่างเวทีใหม่ (ผลการตรวจ ปุ่มจุดสืบสวน ปุ่มออก)</summary>
        public void Render()
        {
            var s = State;
            Stage.RefreshHotspots(s.HasExamined, sp => LockMessage(s, sp) != null);
            var dock = game.Dock;
            dock.Clear();
            var chk = Ui.V("chk-row");
            for (int i = 0; i < Story.Checks; i++) chk.Add(Ui.V(i < checksLeft ? "chk-dot on" : "chk-dot"));
            chk.Add(Ui.L(T($"ตรวจได้อีก {checksLeft} จุด", $"{checksLeft} {(checksLeft == 1 ? "check" : "checks")} left"), "chk", true));
            dock.Add(Ui.Row("invhead", Ui.L(Story.LocName[location], "invtitle", true), chk));
            dock.Add(FindBox());
            var g = new List<VisualElement>();
            foreach (var sp in Art.SpotsOf(location))
            {
                bool ex = s.HasExamined(sp);
                string lk = ex ? null : LockMessage(s, sp);
                var b = Ui.B(Story.Spots[sp].name, ex ? T("ตรวจแล้ว", "Checked") : lk != null ? T("ล็อกอยู่", "Locked") : T("แตะเพื่อตรวจ", "Tap to examine"), () => Look(sp), "btn cell spot-btn", true);
                b.Insert(0, Ui.V(ex ? "spot-dot done" : lk != null ? "spot-dot lock" : "spot-dot"));
                if (ex) b.AddToClassList("dim");
                if (lk != null) b[2].AddToClassList("warn-text");
                g.Add(b);
            }
            dock.Add(game.DockGrid(g));
            dock.Add(Ui.Row("row-end", Ui.B(Untouched ? T("ย้อนกลับ (ไม่เสียเวลา)", "Go back (no time used)") : T("จบการสืบสวน", "Finish investigating"), null, () =>
            {
                if (Untouched) game.Hub();
                else game.Run(game.EndSlot());
            }, "btn", true)));
        }

        VisualElement FindBox()
        {
            var f = Ui.V("find");
            if (findTitle == null)
            {
                f.Add(Ui.L(T("แตะจุดสีเหลืองในภาพ หรือเลือกจากปุ่มด้านล่าง เพื่อตรวจสิ่งของ", "Tap a yellow spot in the picture, or pick from the buttons below, to examine it."), "find-text"));
                return f;
            }
            f.Add(Ui.L(findTitle, "find-title", true));
            f.Add(Ui.L(findText, handwritten ? "find-text hand" : "find-text"));
            if (lastFound != null)
            {
                var got = Ui.V("got");
                got.Add(Ui.Img(Art.Icon(lastFound.icon), "got-icon"));
                got.Add(Ui.L(T("เก็บเข้าสมุดสืบสวนแล้ว: ", "Added to your notebook: ") + lastFound.name, "got-text", true));
                f.Add(got);
            }
            return f;
        }

        void ShowFind(string title, string text, Evidence got, bool hand)
        {
            findTitle = title; findText = text; lastFound = got; handwritten = hand;
            Render();
        }

        /// <summary>ตรวจจุดหนึ่งจุด</summary>
        void Look(string sp)
        {
            if (game.Mode != GameMode.Investigate || game.CurrentInvestigation != this) return;
            var s = State;
            var spot = Story.Spots[sp];
            var it = Case.AtSpot(sp);
            if (s.HasExamined(sp)) { ShowFind(spot.name, it != null ? it.text : spot.empty, null, it != null && it.hand); return; }
            var lk = LockMessage(s, sp);
            if (lk != null) { Sound.Fail(); ShowFind(spot.name, lk, null, false); return; }
            if (checksLeft <= 0) { ShowFind(spot.name, T("หมดเวลาสำหรับช่วงนี้แล้ว ต้องกลับมาใหม่คราวหน้า", "You're out of time for this period. Come back another time."), null, false); return; }
            checksLeft--;
            s.MarkExamined(sp);
            Sound.Select();
            if (it != null && s.Collect(it.id))
            {
                Sound.Clue();
                Stage.Toast(Art.Icon(it.icon), T("ได้หลักฐาน: ", "Evidence found: ") + it.name);
            }
            string intro = sp == "c4" ? T("กุญแจปลาวาฬหมุนได้พอดี ในล็อกเกอร์มีกล่องเล็ก ๆ ที่นทีเขียนว่า “หลักฐาน” ", "The whale key turns perfectly. Inside the locker is a small box Nathee labeled “Evidence”. ") : "";
            game.Save();
            game.RefreshHud();
            ShowFind(spot.name, it != null ? intro + it.text : spot.empty, it, it != null && it.hand);
        }
    }
}
