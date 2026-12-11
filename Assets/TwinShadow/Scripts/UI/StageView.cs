using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace AsDawnsLightFades
{
    /// <summary>จุดสืบสวนหนึ่งจุดบนฉาก: พื้นที่กด วงกลมกะพริบ และป้ายชื่อ</summary>
    public class Hotspot
    {
        public string Spot { get; }
        public Rect Area { get; }
        public Vector2 Mark { get; }
        public VisualElement Hit { get; }
        public VisualElement Marker { get; }
        public Label Name { get; }
        public bool Hover { get; set; }
        public bool Done { get; set; }

        public Hotspot(string spot, Rect area, Vector2 mark, VisualElement hit, VisualElement marker, Label name)
        {
            Spot = spot; Area = area; Mark = mark; Hit = hit; Marker = marker; Name = name;
        }
    }

    /// <summary>
    /// เวที 16:9 กลางจอ: ภาพฉาก ตัวอักษรบนฉาก จุดสืบสวน ภาพตัวละคร และป้ายแจ้งเตือน
    /// พิกัดทั้งหมดอิงภาพขนาด 1600x900 แล้วย่อตามความกว้างจริง
    /// </summary>
    public class StageView
    {
        readonly UiFactory ui;
        readonly VisualElement sceneEl, tagLayer, hotLayer, portraitEl, toastEl, toastIcon;
        readonly Label toastText;
        readonly List<Label> tagLabels = new List<Label>();
        readonly List<Hotspot> hots = new List<Hotspot>();
        Tag[] tags = new Tag[0];
        bool toastOn;
        float toastUntil;
        char expr;

        public VisualElement Root { get; }
        public float Width { get; private set; } = 960f;
        /// <summary>ภาพฉากที่แสดงอยู่</summary>
        public Pic Scene { get; private set; }
        /// <summary>ตัวละครที่ยืนอยู่บนเวที (null = ไม่มี)</summary>
        public Heroine OnStage { get; private set; }

        public StageView(UiFactory ui, Action onClick)
        {
            this.ui = ui;
            Root = ui.V("stage");
            sceneEl = ui.V("fill"); sceneEl.pickingMode = PickingMode.Ignore;
            tagLayer = ui.V("layer"); tagLayer.pickingMode = PickingMode.Ignore;
            hotLayer = ui.V("layer"); hotLayer.pickingMode = PickingMode.Ignore;
            portraitEl = ui.V("portrait"); portraitEl.pickingMode = PickingMode.Ignore;
            toastEl = ui.V("toast"); toastEl.pickingMode = PickingMode.Ignore;
            toastIcon = ui.V("toast-icon");
            toastText = ui.L("", "toast-text", true);
            toastEl.Add(toastIcon); toastEl.Add(toastText);
            Root.Add(sceneEl); Root.Add(tagLayer); Root.Add(portraitEl); Root.Add(hotLayer); Root.Add(toastEl);
            Root.RegisterCallback<ClickEvent>(_ => onClick());
        }

        float K => Width / 1600f;

        public void Resize(float width)
        {
            Width = width;
            float h = width * 9f / 16f;
            Root.style.width = width; Root.style.height = h;
            float ph = h * 1.03f, pw = ph * 400f / 560f;
            portraitEl.style.width = pw; portraitEl.style.height = ph;
            portraitEl.style.left = (width - pw) / 2f; portraitEl.style.top = 0;
            LayoutTags();
            LayoutHotspots();
        }

        // ---------------------------------------------------------------- ฉาก
        public void SetScene(Pic p, Tag[] sceneTags = null)
        {
            Scene = p;
            UiFactory.SetImage(sceneEl, p);
            tags = sceneTags ?? new Tag[0];
            tagLayer.Clear(); tagLabels.Clear();
            foreach (var t in tags)
            {
                var l = ui.L(Story.TagText(t.text), "tag", t.bold);
                l.style.color = Story.Hex(t.color);
                l.style.opacity = t.opacity;
                l.pickingMode = PickingMode.Ignore;
                tagLayer.Add(l); tagLabels.Add(l);
            }
            LayoutTags();
            ClearHotspots();
        }

        void LayoutTags()
        {
            float k = K;
            for (int i = 0; i < tagLabels.Count; i++)
            {
                var t = tags[i]; var l = tagLabels[i];
                l.style.fontSize = t.size * k;
                l.style.left = t.x * k;
                l.style.top = (t.y - t.size * 1.2f) * k;
                l.style.translate = new Translate(t.mid ? Length.Percent(-50) : 0, 0);
            }
        }

        // ---------------------------------------------------------------- จุดสืบสวน
        public void ShowHotspots(string loc, Action<string> onPick)
        {
            ClearHotspots();
            foreach (var sp in Art.SpotsOf(loc))
            {
                var b = Art.SpotBounds(sp);
                var m = Art.Mark[sp];
                var area = Rect.MinMaxRect(Mathf.Min(b.xMin, m.x - 60), Mathf.Min(b.yMin, m.y - 60), Mathf.Max(b.xMax, m.x + 60), Mathf.Max(b.yMax, m.y + 60));
                var hot = new Hotspot(sp, area, m, ui.V("hit"), ui.V("marker"), ui.L(Story.Spots[sp].name, "spot-name", true));
                hot.Marker.pickingMode = PickingMode.Ignore;
                hot.Name.pickingMode = PickingMode.Ignore;
                hot.Hit.RegisterCallback<PointerEnterEvent>(_ => { hot.Hover = true; UiFactory.SetOn(hot.Name, true); });
                hot.Hit.RegisterCallback<PointerLeaveEvent>(_ => { hot.Hover = false; UiFactory.SetOn(hot.Name, false); });
                string spot = sp;
                hot.Hit.RegisterCallback<ClickEvent>(e =>
                {
                    e.StopPropagation();
                    ui.MarkAction();
                    onPick(spot);
                });
                hotLayer.Add(hot.Hit); hotLayer.Add(hot.Marker); hotLayer.Add(hot.Name);
                hots.Add(hot);
            }
            LayoutHotspots();
        }

        public void RefreshHotspots(Func<string, bool> isDone, Func<string, bool> isLocked)
        {
            foreach (var h in hots)
            {
                h.Done = isDone(h.Spot);
                h.Marker.EnableInClassList("done", h.Done);
                h.Marker.EnableInClassList("lock", !h.Done && isLocked(h.Spot));
            }
            ShowSpotNames();
        }

        public void ClearHotspots()
        {
            hotLayer.Clear();
            hots.Clear();
        }

        void LayoutHotspots()
        {
            float k = K;
            foreach (var h in hots)
            {
                h.Hit.style.left = h.Area.x * k; h.Hit.style.top = h.Area.y * k;
                h.Hit.style.width = h.Area.width * k; h.Hit.style.height = h.Area.height * k;
                float d = Mathf.Max(18f, 34f * k), bw = Mathf.Max(2f, 4f * k);
                var m = h.Marker.style;
                m.width = d; m.height = d;
                m.left = h.Mark.x * k - d / 2; m.top = h.Mark.y * k - d / 2;
                m.borderTopWidth = bw; m.borderBottomWidth = bw; m.borderLeftWidth = bw; m.borderRightWidth = bw;
                var r = new Length(d / 2);
                m.borderTopLeftRadius = r; m.borderTopRightRadius = r; m.borderBottomLeftRadius = r; m.borderBottomRightRadius = r;
                h.Name.style.left = h.Mark.x * k;
                h.Name.style.top = h.Mark.y * k - d / 2 - 36;
                h.Name.style.translate = new Translate(Length.Percent(-50), 0);
            }
            ShowSpotNames();
        }

        /// <summary>จอกว้างพอ: แสดงชื่อของที่ยังไม่ได้ตรวจตลอด (จอสัมผัสไม่มีการชี้ค้าง) จอแคบ: แสดงเมื่อชี้เท่านั้น</summary>
        void ShowSpotNames()
        {
            bool wide = Width >= 700;
            foreach (var h in hots) h.Name.EnableInClassList("show", wide && !h.Done);
        }

        // ---------------------------------------------------------------- ตัวละคร
        public void ShowPortrait(Heroine h, char e)
        {
            OnStage = h; expr = e;
            UiFactory.SetImage(portraitEl, Art.Portrait(h, e));
            portraitEl.AddToClassList("on");
        }

        /// <summary>เปลี่ยนสีหน้า (ถ้าเป็นคนอื่นจะเปลี่ยนตัวละครด้วย)</summary>
        public void SetExpression(Heroine h, char e)
        {
            if (OnStage == null || OnStage.id != h.id) { ShowPortrait(h, e); return; }
            if (expr != e) { expr = e; UiFactory.SetImage(portraitEl, Art.Portrait(h, e)); }
        }

        public void HidePortrait()
        {
            portraitEl.RemoveFromClassList("on");
            OnStage = null;
        }

        // ---------------------------------------------------------------- แจ้งเตือนและทุกเฟรม
        public void Toast(Pic icon, string text)
        {
            UiFactory.SetImage(toastIcon, icon);
            toastText.text = text;
            toastEl.AddToClassList("on");
            toastOn = true;
            toastUntil = Time.time + 2.8f;
        }

        /// <summary>ซ่อนป้ายแจ้งเตือนเมื่อหมดเวลา และทำให้จุดสืบสวนกะพริบ</summary>
        public void Tick(float time)
        {
            if (toastOn && time > toastUntil) { toastEl.RemoveFromClassList("on"); toastOn = false; }
            foreach (var h in hots)
            {
                float s = h.Hover ? 1.45f : h.Done ? 1f : 1f + 0.22f * (0.5f + 0.5f * Mathf.Sin(time * 4f));
                h.Marker.style.scale = new Scale(new Vector3(s, s, 1));
            }
        }

        /// <summary>วาดภาพฉากและตัวละครใหม่ หลังเจ้าของเกมเปลี่ยนภาพ</summary>
        public void RefreshArt()
        {
            if (Scene != null && Scene.key != null)
            {
                var p = Art.ByKey(Scene.key);
                if (p != null) { Scene = p; UiFactory.SetImage(sceneEl, p); }
            }
            if (OnStage != null) UiFactory.SetImage(portraitEl, Art.Portrait(OnStage, expr));
        }
    }
}
