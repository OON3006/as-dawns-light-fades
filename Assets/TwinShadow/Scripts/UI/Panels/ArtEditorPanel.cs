using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UIElements;
using static AsDawnsLightFades.Loc;

namespace AsDawnsLightFades
{
    /// <summary>
    /// หน้า "เปลี่ยนภาพในเกม" (เฉพาะเจ้าของเกม): เลือกรูปจากเครื่องมาแทนภาพตัวละคร ฉาก หรือไอคอน
    /// บนลิงก์ Claude เมื่อบันทึก ภาพจะกลายเป็นภาพเริ่มต้นของผู้เล่นทุกคน (หน้าเว็บ WebPage/index.html เป็นคนอัปโหลดและเผยแพร่)
    /// ในเอดิเตอร์ใช้หน้าต่างเลือกไฟล์ของ Unity และเก็บไว้ใน persistentDataPath/CustomArt
    /// </summary>
    public class ArtEditorPanel : OverlayPanel
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void TS_ArtArm(string keys, int w, int h, int mode);
        [DllImport("__Internal")] static extern void TS_ArtRemove(string keys);
        [DllImport("__Internal")] static extern void TS_ArtLoadAll();
        [DllImport("__Internal")] static extern void TS_ArtSave();
        const bool WebArt = true;
#else
        static void TS_ArtArm(string keys, int w, int h, int mode) { }
        static void TS_ArtRemove(string keys) { foreach (var k in keys.Split(',')) { var p = LocalPath(k); if (File.Exists(p)) File.Delete(p); } }
        static void TS_ArtLoadAll() { }
        static void TS_ArtSave() { }
        const bool WebArt = false;
#endif

        /// <summary>
        /// ฉบับสมบูรณ์ (build ด้วย define TS_FINAL): ภาพของเจ้าของเกมอยู่ในตัวเกมแล้ว จึงปิดระบบเปลี่ยนภาพทั้งหมด
        /// ไม่มีปุ่ม "เปลี่ยนภาพในเกม" และไม่รับภาพที่เคยเปลี่ยนไว้ในเบราว์เซอร์มาทับภาพในเกม
        /// </summary>
#if TS_FINAL
        public static readonly bool Available = false;
#else
        public static readonly bool Available = true;
#endif

        enum Tab { Characters, Scenes, Icons }
        Tab tab = Tab.Characters;
        bool confirmReset;
        string note;
        /// <summary>โหมดแชร์: ภาพที่เปลี่ยนจะเป็นภาพเริ่มต้นของผู้เล่นทุกคนหลังบันทึก</summary>
        bool shared, dirty, saving, saveFailed;

        /// <summary>ผู้เล่นคนนี้เปลี่ยนภาพได้ไหม: บนลิงก์ Claude เฉพาะเจ้าของ (หน้าเว็บแจ้งมา) / ในเอดิเตอร์ได้เสมอ</summary>
        public bool CanEdit { get; private set; } = Available && !WebArt;

        public ArtEditorPanel(GameManager game) : base(game, "sheet art-sheet") { }

        static string LocalPath(string key) => Path.Combine(Application.persistentDataPath, "CustomArt", key + ".png");

        // ---------------------------------------------------------------- ข้อความจากหน้าเว็บ
        /// <summary>"1|shared" หรือ "1|local" = ผู้เล่นคนนี้เปลี่ยนภาพได้</summary>
        public void OnEditorStatus(string s)
        {
            if (!Available) return;
            CanEdit = s.StartsWith("1");
            shared = s.Contains("shared");
            game.Title.RefreshMenu();
            if (game.SettingsPanel.IsOpen) game.SettingsPanel.Redraw();
        }

        /// <summary>ผลการบันทึก: "ok" หรือรหัสข้อผิดพลาด</summary>
        public void OnSaved(string r)
        {
            saving = false;
            if (r == "ok") { dirty = false; SetNote(T("บันทึกแล้ว เกมกำลังโหลดใหม่ด้วยภาพใหม่", "Saved. The game is reloading with the new images.")); return; }
            saveFailed = true;
            SetNote(r == "conflict" ? T("มีการอัปเดตเกมพร้อมกัน เกมจะโหลดใหม่ กรุณาเปลี่ยนภาพอีกครั้ง", "The game was updated at the same time and will reload. Please change the images again.")
                  : r == "not_writer" || r == "not_granted" ? T("บัญชีนี้ไม่มีสิทธิ์บันทึกภาพของเกมนี้", "This account can't save images for this game.")
                  : T("บันทึกไม่สำเร็จ (" + r + ") ลองกดบันทึกอีกครั้ง", "Saving failed (" + r + "). Try saving again."));
        }

        /// <summary>ภาพจากหน้าเว็บ: "key1,key2|base64" (ขึ้นต้น ! = ผู้เล่นเพิ่งเลือก, base64 ว่าง = เปิดไฟล์ไม่ได้)</summary>
        public void OnImage(string msg)
        {
            if (!Available) return;
            bool fromUser = msg.StartsWith("!");
            if (fromUser) msg = msg.Substring(1);
            int bar = msg.IndexOf('|');
            if (bar < 0) return;
            var keys = msg.Substring(0, bar).Split(',').Where(k => Art.Find(k) != null).ToList();
            string b64 = msg.Substring(bar + 1);
            if (b64.Length == 0) { SetNote(T("เปิดไฟล์ภาพนี้ไม่ได้ ลองใช้ไฟล์ PNG หรือ JPG", "Couldn't open that image. Try a PNG or JPG.")); return; }
            if (keys.Count == 0) return;
            var tex = new Texture2D(2, 2);
            try { if (!tex.LoadImage(Convert.FromBase64String(b64))) return; }
            catch (Exception e) { Debug.LogWarning("[art] " + e.Message); return; }
            Apply(keys, tex, fromUser);
        }

        /// <summary>โหลดภาพที่เปลี่ยนไว้ (ตอนเปิดเกม)</summary>
        public static void LoadSaved()
        {
            if (!Available) return;
            if (WebArt) { TS_ArtLoadAll(); return; }
            var dir = Path.Combine(Application.persistentDataPath, "CustomArt");
            if (!Directory.Exists(dir)) return;
            foreach (var f in Directory.GetFiles(dir, "*.png"))
            {
                var tex = new Texture2D(2, 2);
                if (tex.LoadImage(File.ReadAllBytes(f))) { tex.wrapMode = TextureWrapMode.Clamp; Art.SetCustom(Path.GetFileNameWithoutExtension(f), tex); }
            }
        }

        // ---------------------------------------------------------------- เปิด ปิด บันทึก
        public override void Open()
        {
            if (!CanEdit) return;
            confirmReset = false; note = null;
            base.Open();
        }

        /// <summary>โหมดแชร์: ปิดหน้านี้ = บันทึกให้ทุกคน (ถ้าบันทึกพลาด กดปิดอีกครั้งเพื่อปิดโดยไม่บันทึก)</summary>
        public override void Close()
        {
            if (!IsOpen) return;
            if (shared && dirty && !saveFailed) { Save(); return; }
            if (saving) return;
            base.Close();
            game.Title.RefreshMenu(); // อัปเดตจำนวนภาพที่เปลี่ยนไว้
        }

        void Save()
        {
            if (!shared || !dirty || saving) return;
            saving = true; saveFailed = false;
            SetNote(T("กำลังบันทึกภาพให้ผู้เล่นทุกคน... อย่าเพิ่งปิดหน้านี้", "Saving images for every player... please keep this page open."));
            TS_ArtSave();
        }

        void SetNote(string s)
        {
            note = s;
            if (IsOpen) Redraw();
        }

        // ---------------------------------------------------------------- เนื้อหา
        protected override void Draw()
        {
            sheet.Add(Header(T("เปลี่ยนภาพในเกม", "Change game images"), T("ปิด", "Close")));
            if (note != null) sheet.Add(ui.L(note, "p warn-text", true));
            if (shared && (dirty || saving))
            {
                var sv = ui.B(saving ? T("กำลังบันทึก...", "Saving...") : T("บันทึกให้ผู้เล่นทุกคน", "Save for every player"), null, Save, "btn big", true);
                sv.SetEnabled(!saving);
                sheet.Add(ui.Row("row-end", sv));
            }
            sheet.Add(ui.L(T("กด “เปลี่ยนภาพ” แล้วเลือกรูปจากเครื่องของคุณ เกมจะย่อและครอปให้พอดีเอง ภาพใหม่ใช้ได้ทันที กด “คืนค่า” เพื่อกลับไปใช้ภาพเดิม",
                             "Tap “Change” and pick a picture from your device. The game resizes and crops it for you and uses it right away. Tap “Reset” to go back to the original."), "p"));
            sheet.Add(ui.L(shared
                ? T("เฉพาะคุณ (เจ้าของเกม) ที่เห็นหน้านี้ เมื่อกด “บันทึกให้ผู้เล่นทุกคน” หรือปิดหน้านี้ ภาพที่เปลี่ยนจะกลายเป็นภาพเริ่มต้นถาวรของทุกคนที่เล่นเกมนี้ และเกมจะโหลดใหม่หนึ่งครั้ง",
                    "Only you (the game's owner) can see this page. When you tap “Save for every player” or close this page, your images become the permanent default for everyone who plays, and the game reloads once.")
                : WebArt
                ? T("โหมดทดสอบบนเครื่อง: ภาพที่เปลี่ยนจะบันทึกไว้ในเบราว์เซอร์นี้เท่านั้น",
                    "Local test mode: changed images are saved in this browser only.")
                : T("ในเอดิเตอร์ ภาพที่เปลี่ยนเก็บไว้ใน persistentDataPath/CustomArt ถ้าอยากให้ติดไปกับเกมถาวร ให้วางไฟล์ใน Resources/Art ตามคู่มือ HOW_TO_EDIT_ART.md",
                    "In the Editor, changed images are kept in persistentDataPath/CustomArt. To ship them with the game, put files in Resources/Art (see HOW_TO_EDIT_ART.md)."), "p small"));

            var tabs = ui.V("tabs");
            foreach (var (k, label) in new[] { (Tab.Characters, T("ตัวละคร", "Characters")), (Tab.Scenes, T("ฉาก", "Scenes")), (Tab.Icons, T("ไอคอน", "Icons")) })
                tabs.Add(ui.B(label, null, () => { tab = k; Redraw(); }, tab == k ? "btn tab on" : "btn tab", true));
            sheet.Add(tabs);

            if (tab == Tab.Characters)
            {
                foreach (var h in Story.H)
                {
                    var keys = Art.Emotions.Select(e => Art.PortraitEntry(h, e)).ToList();
                    var head = ui.V("art-head");
                    head.Add(ui.L($"{h.name} ({h.nick})", "art-name", true));
                    var acts = ui.V("art-acts");
                    acts.Add(UploadButton(T("เปลี่ยนทั้ง 6 อารมณ์", "Change all 6 moods"), keys, "btn"));
                    if (keys.Any(a => Art.HasCustom(a.key))) acts.Add(ui.B(T("คืนค่าทั้งหมดของเธอ", "Reset her images"), null, () => ResetImages(keys), "btn", true));
                    head.Add(acts);
                    sheet.Add(head);
                    sheet.Add(ui.SheetGrid(keys.Select(a => Tile(a, MoodName(a.key.Last()))).ToList(), 130f, 10f, "art-grid", "art-pad"));
                }
            }
            else if (tab == Tab.Scenes)
            {
                var list = Art.Catalog().Where(a => a.path.StartsWith("Scenes/")).ToList();
                sheet.Add(ui.SheetGrid(list.Select(a => Tile(a, SceneName(a))).ToList(), 220f, 10f, "art-grid", "art-pad"));
            }
            else
            {
                var list = Art.Catalog().Where(a => !a.path.StartsWith("Scenes/") && !a.path.StartsWith("Characters/")).ToList();
                sheet.Add(ui.SheetGrid(list.Select(a => Tile(a, Path.GetFileName(a.path))).ToList(), 120f, 10f, "art-grid", "art-pad"));
            }

            var foot = ui.V("set-acts");
            int n = Art.CustomCount;
            if (n > 0)
                foot.Add(ui.B(confirmReset ? T("กดอีกครั้งเพื่อยืนยัน", "Tap again to confirm") : T($"คืนค่าภาพทั้งหมด ({n})", $"Reset all images ({n})"), null, () =>
                {
                    if (!confirmReset) { confirmReset = true; Redraw(); return; }
                    confirmReset = false;
                    ResetImages(Art.CustomKeys.Select(Art.Find).Where(a => a != null).ToList());
                }, confirmReset ? "btn big" : "btn", true));
            sheet.Add(foot);
        }

        static string MoodName(char e) =>
            e == 'n' ? T("ปกติ", "Normal") : e == 'h' ? T("ดีใจ", "Happy") : e == 's' ? T("เศร้า", "Sad") :
            e == 'y' ? T("เขิน", "Shy") : e == 'a' ? T("โกรธ", "Angry") : T("เย็นชา", "Cold");

        static string SceneName(ArtEntry a)
        {
            string f = Path.GetFileName(a.path);
            if (f == "title_night") return T("หน้าแรก (กลางคืน)", "Title (night)");
            if (f == "hall_memorial") return T("หอประชุมวันพิธี", "Memorial hall");
            if (f.StartsWith("school_")) return T("ลานโรงเรียน ", "School yard ") + (f.EndsWith("morning") ? T("ตอนเช้า", "morning") : f.EndsWith("afternoon") ? T("ตอนบ่าย", "afternoon") : T("ตอนเย็น", "evening"));
            bool inv = f.EndsWith("_investigate");
            string loc = f.Replace("_investigate", "").Replace("_room", "");
            return (Story.LocName.TryGetValue(loc, out var nm) ? nm : loc) + (inv ? T(" (สืบสวน)", " (investigate)") : "");
        }

        /// <summary>ช่องภาพหนึ่งช่อง: ภาพตัวอย่าง ชื่อ ปุ่มเปลี่ยน และปุ่มคืนค่า</summary>
        VisualElement Tile(ArtEntry a, string label)
        {
            var t = ui.V("art-tile");
            var frame = ui.V("art-frame");
            frame.style.height = 0; frame.style.paddingTop = Length.Percent(Mathf.Clamp(a.h / a.w * 100f, 40f, 150f));
            var pic = ui.V("art-pic");
            pic.pickingMode = PickingMode.Ignore;
            UiFactory.SetImage(pic, Art.Get(a));
            pic.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Contain);
            frame.Add(pic);
            if (Art.HasCustom(a.key)) frame.Add(ui.L(T("เปลี่ยนแล้ว", "Changed"), "art-badge", true));
            t.Add(frame);
            t.Add(ui.L(label, "art-label", true));
            var row = ui.V("art-btns");
            row.Add(UploadButton(T("เปลี่ยนภาพ", "Change"), new List<ArtEntry> { a }, "btn art-btn"));
            if (Art.HasCustom(a.key)) row.Add(ui.B(T("คืนค่า", "Reset"), null, () => ResetImages(new List<ArtEntry> { a }), "btn art-btn", true));
            t.Add(row);
            return t;
        }

        /// <summary>
        /// ปุ่มเลือกรูป บนเว็บต้อง "เตรียม" ตอนกดลง เพราะเบราว์เซอร์เปิดหน้าต่างเลือกไฟล์ได้เฉพาะระหว่างที่ผู้ใช้แตะจริง
        /// หน้าเว็บจะเปิดหน้าต่างให้ตอนปล่อยนิ้ว
        /// </summary>
        VisualElement UploadButton(string text, List<ArtEntry> entries, string cls)
        {
            var a = entries[0];
            string keys = string.Join(",", entries.Select(x => x.key));
            int mode = a.path.StartsWith("Scenes/") ? 0 : a.path.StartsWith("Characters/") ? 1 : 2;
            float longSide = Mathf.Max(a.w, a.h);
            float k = longSide >= 1000f ? 1f : (mode == 1 ? 840f : 256f) / longSide;
            int w = Mathf.RoundToInt(a.w * k), h = Mathf.RoundToInt(a.h * k);
            var b = ui.B(text, null, () => PickLocal(entries), cls, true);
            b.RegisterCallback<PointerDownEvent>(_ => TS_ArtArm(keys, w, h, mode), TrickleDown.TrickleDown);
            return b;
        }

        void PickLocal(List<ArtEntry> entries)
        {
            if (WebArt) return; // บนเว็บหน้าเว็บเป็นคนเปิดหน้าต่างเลือกไฟล์
#if UNITY_EDITOR
            string path = UnityEditor.EditorUtility.OpenFilePanel(T("เลือกรูป", "Choose an image"), "", "png,jpg,jpeg");
            if (string.IsNullOrEmpty(path)) return;
            var tex = new Texture2D(2, 2);
            if (!tex.LoadImage(File.ReadAllBytes(path))) { SetNote(T("เปิดไฟล์ภาพนี้ไม่ได้", "Couldn't open that image")); return; }
            Directory.CreateDirectory(Path.Combine(Application.persistentDataPath, "CustomArt"));
            var png = tex.EncodeToPNG();
            foreach (var e in entries) File.WriteAllBytes(LocalPath(e.key), png);
            Apply(entries.Select(e => e.key), tex, true);
#else
            SetNote(T("เปลี่ยนภาพในเกมได้เฉพาะตอนเล่นบนเว็บ", "Changing images works in the web version"));
#endif
        }

        void Apply(IEnumerable<string> keys, Texture2D tex, bool fromUser)
        {
            tex.wrapMode = TextureWrapMode.Clamp;
            if (fromUser && shared) { dirty = true; saveFailed = false; }
            foreach (var k in keys) Art.SetCustom(k, tex);
            note = null;
            game.OnArtChanged();
        }

        void ResetImages(List<ArtEntry> entries)
        {
            if (entries.Count == 0) return;
            TS_ArtRemove(string.Join(",", entries.Select(e => e.key)));
            foreach (var e in entries) Art.RemoveCustom(e.key);
            if (shared) { dirty = true; saveFailed = false; }
            game.OnArtChanged();
        }
    }
}
