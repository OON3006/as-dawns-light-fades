using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using FontAsset = UnityEngine.TextCore.Text.FontAsset;
using static AsDawnsLightFades.Loc;

namespace AsDawnsLightFades
{
    /// <summary>
    /// สร้างชิ้นส่วน UI Toolkit ที่ใช้ซ้ำทั้งเกม (ป้ายข้อความ ปุ่ม ภาพ ตาราง แผ่นซ้อนทับ การ์ดหลักฐาน)
    /// ทุกหน้าจอสร้าง UI ผ่านคลาสนี้ จึงหน้าตาและพฤติกรรมเหมือนกันทั้งเกม
    /// </summary>
    public class UiFactory
    {
        readonly FontAsset fontRegular, fontBold;
        readonly SoundManager sound;
        readonly VisualElement root;
        int actionFrame = -1;

        /// <summary>ความกว้างล่าสุดของหน้าจอ ใช้คำนวณจำนวนคอลัมน์ของตารางในแผ่นซ้อนทับ</summary>
        public float RootWidth { get; set; } = 960f;

        public UiFactory(VisualElement root, FontAsset regular, FontAsset bold, SoundManager sound)
        {
            this.root = root;
            fontRegular = regular;
            fontBold = bold;
            this.sound = sound;
        }

        /// <summary>มีการกดปุ่มในเฟรมนี้แล้วหรือยัง (กันคลิกเดียวทำงานซ้ำสองอย่าง)</summary>
        public bool ActedThisFrame => actionFrame == Time.frameCount;
        public void MarkAction() => actionFrame = Time.frameCount;

        // ---------------------------------------------------------------- ชิ้นส่วนพื้นฐาน
        public static void AddClasses(VisualElement e, string cls)
        {
            if (string.IsNullOrEmpty(cls)) return;
            foreach (var c in cls.Split(' ')) if (c.Length > 0) e.AddToClassList(c);
        }

        public VisualElement V(string cls = null)
        {
            var e = new VisualElement();
            AddClasses(e, cls);
            return e;
        }

        TE Txt<TE>(TE e, bool bold) where TE : TextElement
        {
            e.enableRichText = false;
            e.style.unityTextGenerator = TextGeneratorType.Advanced;
            e.style.unityFontDefinition = FontDefinition.FromSDFFont(bold ? fontBold : fontRegular);
            return e;
        }

        public Label L(string text, string cls = null, bool bold = false)
        {
            var l = Txt(new Label(text), bold);
            AddClasses(l, cls);
            return l;
        }

        /// <summary>ปุ่มแบบ VisualElement + ClickEvent (Button ของ UI Toolkit ไม่รับคลิกเมื่ออยู่ใน ScrollView บน WebGL)</summary>
        public VisualElement B(string text, string sub, Action act, string cls = "btn", bool bold = false)
        {
            var b = V(cls);
            b.Add(L(text, "btn-text", bold));
            if (sub != null) b.Add(L(sub, "btn-sub"));
            b.RegisterCallback<ClickEvent>(e =>
            {
                e.StopPropagation();
                if (!b.enabledInHierarchy || ActedThisFrame) return;
                MarkAction();
                sound.Select();
                act();
            });
            return b;
        }

        public VisualElement Row(string cls, params VisualElement[] kids)
        {
            var r = V(cls);
            foreach (var k in kids) r.Add(k);
            return r;
        }

        public VisualElement Chip(string text, string cls = "chip") => L(text, cls, true);

        // ---------------------------------------------------------------- ภาพ
        public static void SetImage(VisualElement e, Pic p)
        {
            e.style.backgroundImage = p.tex != null ? Background.FromTexture2D(p.tex) : Background.FromVectorImage(p.img);
            e.style.backgroundSize = new BackgroundSize(Length.Percent(100), Length.Percent(100));
        }

        public VisualElement Img(Pic p, string cls = null)
        {
            var e = V(cls);
            e.pickingMode = PickingMode.Ignore;
            SetImage(e, p);
            return e;
        }

        /// <summary>รูปหน้าของตัวละคร ครอปจากภาพเต็มตัว</summary>
        public VisualElement Face(Heroine h, char expr, float size)
        {
            var box = V("face");
            box.style.width = size; box.style.height = size; box.style.flexShrink = 0;
            var pic = Art.Portrait(h, expr);
            var img = Img(pic, "face-img");
            if (pic.custom)
            {
                // ภาพที่เจ้าของเกมใส่เอง: ไม่รู้ตำแหน่งหน้า จึงแสดงส่วนบนของภาพเต็มกรอบ
                img.style.width = size; img.style.height = size; img.style.left = 0; img.style.top = 0;
                img.style.backgroundSize = new BackgroundSize(BackgroundSizeType.Cover);
                img.style.backgroundPositionY = new BackgroundPosition(BackgroundPositionKeyword.Top);
            }
            else
            {
                float s = size / 200f;
                img.style.width = 400 * s; img.style.height = 560 * s;
                img.style.left = -100 * s; img.style.top = -110 * s;
            }
            box.Add(img);
            return box;
        }

        public VisualElement HeartsRow(int n, string color)
        {
            var row = V("hearts");
            for (int i = 0; i < GameState.MaxHearts; i++) row.Add(Img(Art.Heart(i < n, color), "heart"));
            return row;
        }

        /// <summary>การ์ดหลักฐานหนึ่งใบ (ใช้ทั้งในสมุดสืบสวนและตอนกล่าวหา)</summary>
        public VisualElement Card(Evidence it, int index, bool explained)
        {
            var c = V("card");
            c.style.rotate = new Rotate(new Angle(((index * 37) % 7 - 3) * .4f, AngleUnit.Degree));
            var pin = V("pin");
            pin.pickingMode = PickingMode.Ignore;
            c.Add(pin);
            var head = V("card-head");
            head.Add(Img(Art.Icon(it.icon), "card-icon"));
            var col = V();
            col.style.flexShrink = 1;
            col.Add(L(it.name, "card-name", true));
            col.Add(L(it.where, "card-where"));
            head.Add(col);
            c.Add(head);
            c.Add(L(it.text, it.hand ? "card-text hand" : "card-text"));
            if (explained) c.Add(L(T("มีคำอธิบายแล้ว", "Explained"), "stamp", true));
            foreach (var t in c.Query<Label>().ToList()) t.pickingMode = PickingMode.Ignore;
            return c;
        }

        // ---------------------------------------------------------------- ตาราง
        /// <summary>
        /// ตารางแบบแบ่งแถวเอง (flex-wrap ของ UI Toolkit คำนวณความสูงแถวผิดเมื่อข้อความขึ้นบรรทัดใหม่ ทำให้ซ้อนทับส่วนถัดไป)
        /// avail = ความกว้างที่ใช้ได้, gap = ระยะห่างรวมซ้ายขวาของแต่ละช่อง, padCls = ช่องว่างเติมแถวสุดท้ายให้ขนาดเท่ากัน
        /// </summary>
        public VisualElement Grid(IList<VisualElement> items, float minCell, float avail, float gap, string cls, string padCls)
        {
            var g = V(cls);
            int cols = Mathf.Clamp((int)((avail + gap) / (minCell + gap)), 1, Mathf.Max(1, items.Count));
            // กำหนดความกว้างตายตัว เพื่อให้วัดความสูงของข้อความที่ตัดบรรทัดได้ถูกต้อง
            float cellW = Mathf.Floor((avail + gap) / cols - gap) - 1f;
            for (int i = 0; i < items.Count; i += cols)
            {
                var row = V("grid-row");
                for (int j = 0; j < cols; j++)
                {
                    var c = i + j < items.Count ? items[i + j] : V(padCls);
                    c.style.width = cellW;
                    c.style.flexGrow = 0; c.style.flexShrink = 0;
                    c.style.flexBasis = StyleKeyword.Auto;
                    row.Add(c);
                }
                g.Add(row);
            }
            return g;
        }

        /// <summary>ตารางในแผ่นซ้อนทับ ความกว้างขึ้นกับหน้าจอ</summary>
        public VisualElement SheetGrid(IList<VisualElement> items, float minCell, float gap, string cls, string padCls) =>
            Grid(items, minCell, Mathf.Min(1040f, RootWidth - 24f) - 48f, gap, cls, padCls);

        // ---------------------------------------------------------------- ตัวควบคุม
        /// <summary>ตัวเลือกแบบแถบปุ่ม (เลือกได้หนึ่งอัน)</summary>
        public VisualElement Seg(string[] opts, int cur, Action<int> pick)
        {
            var r = V("seg");
            for (int i = 0; i < opts.Length; i++)
            {
                int k = i;
                r.Add(B(opts[i], null, () => pick(k), i == cur ? "btn seg-btn on" : "btn seg-btn", true));
            }
            return r;
        }

        /// <summary>ตัวปรับระดับ 0-10 ด้วยปุ่ม -/+ และแถบที่แตะได้ทีละช่อง</summary>
        public VisualElement Level(int val, Action<int> set)
        {
            var row = V("level");
            row.Add(B("-", null, () => set(val - 1), "btn lv-btn", true));
            var bar = V("lv-bar");
            for (int i = 1; i <= 10; i++)
            {
                int k = i;
                var seg = V(i <= val ? "lv-seg on" : "lv-seg");
                seg.RegisterCallback<ClickEvent>(e =>
                {
                    e.StopPropagation();
                    if (ActedThisFrame) return;
                    MarkAction();
                    set(k == val && k == 1 ? 0 : k);
                });
                bar.Add(seg);
            }
            row.Add(bar);
            row.Add(B("+", null, () => set(val + 1), "btn lv-btn", true));
            row.Add(L(val == 0 ? T("ปิด", "Off") : val * 10 + "%", "lv-val", true));
            return row;
        }

        // ---------------------------------------------------------------- แผ่นซ้อนทับ
        /// <summary>สร้างพื้นที่เลื่อนได้ทับทั้งจอ พร้อมแผ่นกระดาษตรงกลาง</summary>
        public ScrollView Overlay(out VisualElement sheet, string sheetCls = "sheet")
        {
            var sv = new ScrollView(ScrollViewMode.Vertical);
            sv.AddToClassList("overlay");
            sv.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            sv.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            sv.mouseWheelScrollSize = 60f;
            sheet = V(sheetCls);
            sv.Add(sheet);
            root.Add(sv);
            return sv;
        }

        /// <summary>แตะพื้นหลังรอบแผ่นกระดาษเพื่อปิด</summary>
        public static void CloseOnBackdrop(ScrollView ov, Action close)
        {
            ov.RegisterCallback<ClickEvent>(e =>
            {
                if (e.target == ov || e.target == ov.contentContainer || e.target == ov.contentViewport) close();
            });
        }

        public static bool IsOn(VisualElement e) => e.ClassListContains("on");
        public static void SetOn(VisualElement e, bool on) { if (on) e.AddToClassList("on"); else e.RemoveFromClassList("on"); }

        /// <summary>จัดเนื้อหาใน ScrollView ให้อยู่กลาง (ตัวเลือก USS แบบลูกตรงไม่ตรงกับโครงสร้าง ScrollView ใน Unity 6)</summary>
        public static void Center(VisualElement c, bool vertical)
        {
            c.style.alignItems = Align.Center;
            if (vertical)
            {
                c.style.justifyContent = Justify.Center;
                // ระยะขอบที่ SheetGrid ใช้คำนวณความกว้าง (ตัวเลือก USS ของ ScrollView ใช้ไม่ได้ จึงกำหนดในโค้ด)
                c.style.paddingLeft = 12; c.style.paddingRight = 12;
                c.style.paddingTop = 8; c.style.paddingBottom = 8;
            }
            // ไม่ให้กล่องเนื้อหาหดเท่าช่องมอง มิฉะนั้นเลื่อนลงไปดูส่วนล่างไม่ได้
            c.style.flexShrink = 0;
        }
    }
}
