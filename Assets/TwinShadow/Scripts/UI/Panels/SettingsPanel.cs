using UnityEngine.UIElements;
using static AsDawnsLightFades.Loc;

namespace AsDawnsLightFades
{
    /// <summary>หน้าตั้งค่า: ภาษา เสียง ขนาดตัวอักษร ความเร็วข้อความ และทางลัดไปหน้าอื่น</summary>
    public class SettingsPanel : OverlayPanel
    {
        public SettingsPanel(GameManager game) : base(game, "sheet set-sheet") { }

        VisualElement SettingRow(string label, VisualElement control, string note = null)
        {
            var r = ui.V("set-row");
            var lc = ui.V("set-label-col");
            lc.Add(ui.L(label, "set-label", true));
            if (note != null) lc.Add(ui.L(note, "set-note"));
            r.Add(lc);
            control.AddToClassList("set-ctl");
            r.Add(control);
            return r;
        }

        protected override void Draw()
        {
            var sound = game.Sound;
            sheet.Add(Header(T("ตั้งค่า", "Settings"), T("ปิด", "Close")));

            bool talking = !game.Title.IsShown && (game.Mode == GameMode.Talk || game.Mode == GameMode.Choice);
            sheet.Add(SettingRow("ภาษา / Language", ui.Seg(new[] { "ไทย", "English" }, En ? 1 : 0, i => game.SetLanguage(i == 1 ? "en" : "th")),
                talking ? T("บทพูดในฉากนี้จะเปลี่ยนภาษาเมื่อจบฉาก", "Dialogue in this scene switches after the scene ends.") : null));
            sheet.Add(SettingRow(T("เพลงประกอบ", "Music"), ui.Level(Settings.Music, v => { Settings.Music = v; sound.Apply(); Redraw(); })));
            sheet.Add(SettingRow(T("เสียงเอฟเฟกต์", "Sound effects"), ui.Level(Settings.Sfx, v => { Settings.Sfx = v; sound.Apply(); sound.Select(); Redraw(); })));
            sheet.Add(SettingRow(T("เสียงทั้งหมด", "All sound"), ui.Seg(new[] { T("มีเสียง", "Sound on"), T("ปิดเสียง", "Muted") }, Settings.Mute ? 1 : 0,
                i => { Settings.Mute = i == 1; sound.Apply(); Redraw(); })));
            sheet.Add(SettingRow(T("ขนาดตัวอักษร", "Text size"), ui.Seg(En ? new[] { "Small", "Normal", "Large", "Extra large" } : new[] { "เล็ก", "ปกติ", "ใหญ่", "ใหญ่มาก" }, Settings.TextSize,
                i => { Settings.TextSize = i; game.ApplyUiScale(); Redraw(); })));
            sheet.Add(SettingRow(T("ความเร็วข้อความ", "Text speed"), ui.Seg(En ? new[] { "Slow", "Normal", "Fast", "Instant" } : new[] { "ช้า", "ปกติ", "เร็ว", "ทันที" }, Settings.Speed,
                i => { Settings.Speed = i; Redraw(); })));

            var acts = ui.V("set-acts");
            acts.Add(ui.B(T("ดูวิธีเล่น", "View tutorial"), null, () => { Close(); game.Tutorial.Open(); }, "btn", true));
            if (game.ArtEditor.CanEdit) acts.Add(ui.B(T("เปลี่ยนภาพในเกม", "Change game images"), null, () => { Close(); game.ArtEditor.Open(); }, "btn", true));
            if (!game.Title.IsShown && game.State != null)
            {
                var inv = game.CurrentInvestigation;
                bool canLeave = game.Mode == GameMode.Hub || (game.Mode == GameMode.Investigate && inv != null && inv.Untouched);
                var back = ui.B(T("กลับหน้าแรก", "Back to title"),
                    canLeave ? T("เกมบันทึกไว้แล้ว", "Your progress is saved")
                             : game.Mode == GameMode.Investigate ? T("จบการสืบสวนก่อน", "Finish investigating first") : T("ใช้ได้หลังจบฉากนี้", "Available after this scene"),
                    () => game.GoTitle(true), "btn", true);
                back.SetEnabled(canLeave);
                acts.Add(back);
            }
            sheet.Add(acts);
            sheet.Add(ui.L(T("การตั้งค่าบันทึกไว้ในเบราว์เซอร์นี้ · เสียงจะเริ่มหลังแตะหน้าจอครั้งแรก", "Settings are saved in this browser · Sound starts after your first tap."), "set-foot"));
        }
    }
}
