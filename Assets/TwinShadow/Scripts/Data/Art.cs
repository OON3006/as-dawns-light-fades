using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.UIElements;

namespace AsDawnsLightFades
{
    /// <summary>ภาพเวกเตอร์ที่สร้างจาก SVG พร้อมขนาด viewBox ของมัน</summary>
    public class Pic
    {
        public VectorImage img;
        /// <summary>ชื่อภาพใน Catalog (ใช้วาดใหม่หลังเปลี่ยนภาพ)</summary>
        public string key;
        /// <summary>ภาพพิกเซล (PNG/JPG) ที่ผู้เล่นใส่แทนภาพเวกเตอร์</summary>
        public Texture2D tex;
        public Vector2 size;
        public int verts;
        /// <summary>มาจากไฟล์ในโฟลเดอร์ Resources/Art (ไม่ใช่ภาพที่โค้ดวาด)</summary>
        public bool fromFile;
        /// <summary>ภาพที่ผู้เล่นเปลี่ยนเองในเกม (เก็บไว้ในเบราว์เซอร์)</summary>
        public bool custom;
    }

    /// <summary>ภาพหนึ่งชิ้น: ชื่อในโค้ด, ที่อยู่ไฟล์ใน Resources/Art, ขนาด และ SVG ต้นฉบับ</summary>
    public class ArtEntry
    {
        public string key, path, note;
        public float w, h;
        public Func<string> doc;
    }

    /// <summary>ตัวอักษรที่วางทับฉาก (ตัวแยก SVG ของ Unity ไม่รองรับ &lt;text&gt;)</summary>
    public struct Tag
    {
        public float x, y, size, opacity;
        public string text, color;
        public bool mid, bold;
        public Tag(float x, float y, float size, string color, string text, bool mid = true, bool bold = false, float opacity = 1f)
        { this.x = x; this.y = y; this.size = size; this.color = color; this.text = text; this.mid = mid; this.bold = bold; this.opacity = opacity; }
    }

    /// <summary>ภาพทั้งหมดในเกมวาดด้วย SVG ในโค้ด แล้วแปลงเป็น VectorImage ตอนรันไทม์ (แคชไว้)</summary>
    public static class Art
    {
        public const string Ink = "#2b1d2c", Skin = "#ffe4d4", Skin2 = "#f3c3ad";
        static readonly Dictionary<string, Pic> cache = new Dictionary<string, Pic>();
        static readonly Dictionary<string, Rect> boundsCache = new Dictionary<string, Rect>();

        static string F(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);
        static string R(int n, Func<int, string> f) { var sb = new StringBuilder(); for (int i = 0; i < n; i++) sb.Append(f(i)); return sb.ToString(); }

        public static string Doc(float w, float h, string inner, string defs = "") =>
            $"<svg xmlns='http://www.w3.org/2000/svg' width='{F(w)}' height='{F(h)}' viewBox='0 0 {F(w)} {F(h)}'><defs>{defs}</defs>" +
            $"<rect width='{F(w)}' height='{F(h)}' fill='#000' fill-opacity='0.003'/>{inner}</svg>";

        /// <summary>โฟลเดอร์ภาพที่แก้ไขได้ (ใต้ Assets/TwinShadow/Resources)</summary>
        public const string ArtRoot = "Art";

        static ArtEntry E(string key, string path, float w, float h, Func<string> inner, Func<string> defs = null, string note = "") =>
            new ArtEntry { key = key, path = path, w = w, h = h, note = note, doc = () => Doc(w, h, inner(), defs != null ? defs() : "") };

        /// <summary>ใช้ไฟล์ภาพใน Resources/Art ก่อน (SVG หรือ PNG/JPG) ถ้าไม่มีจึงวาดจากโค้ด</summary>
        public static Pic Get(ArtEntry a)
        {
            if (cache.TryGetValue(a.key, out var p)) return p;
            if (custom.TryGetValue(a.key, out var ct))
            {
                p = new Pic { tex = ct, size = new Vector2(a.w, a.h), custom = true, key = a.key };
                cache[a.key] = p;
                return p;
            }
            string res = ArtRoot + "/" + a.path;
            var vi = Resources.Load<VectorImage>(res);
            if (vi != null) p = new Pic { img = vi, size = new Vector2(a.w, a.h), fromFile = true };
            else
            {
                var tx = Resources.Load<Texture2D>(res);
                if (tx != null) p = new Pic { tex = tx, size = new Vector2(a.w, a.h), fromFile = true };
                else p = Build(a.doc(), a.w, a.h);
            }
            p.key = a.key;
            cache[a.key] = p;
            return p;
        }

        /// <summary>ล้างแคช ให้โหลดไฟล์ภาพใหม่ (ใช้ในเอดิเตอร์)</summary>
        public static void ClearCache() => cache.Clear();

        // ---------------------------------------------------------------- ภาพที่ผู้เล่นเปลี่ยนเองในเกม
        static readonly Dictionary<string, Texture2D> custom = new Dictionary<string, Texture2D>();

        public static void SetCustom(string key, Texture2D tex) { custom[key] = tex; cache.Remove(key); }
        public static void RemoveCustom(string key) { custom.Remove(key); cache.Remove(key); }
        public static bool HasCustom(string key) => custom.ContainsKey(key);
        public static int CustomCount => custom.Count;
        public static List<string> CustomKeys => custom.Keys.ToList();

        /// <summary>หาภาพตามชื่อ (ใช้กับระบบเปลี่ยนภาพ)</summary>
        public static ArtEntry Find(string key) => Catalog().FirstOrDefault(a => a.key == key);
        public static Pic ByKey(string key) { var a = Find(key); return a != null ? Get(a) : null; }

        public static ArtEntry PortraitEntry(Heroine h, char e) => PortraitE(h, e);
        public static ArtEntry LocationEntry(string loc) => LocationE(loc);
        public static ArtEntry InvestigationEntry(string loc) => InvestigationE(loc);
        public static ArtEntry HubEntry(int slot) => HubE(slot);
        public static ArtEntry HallEntry() => HallE();
        public static ArtEntry NightEntry() => NightE();
        public static IEnumerable<string> IconNames => icons.Keys;
        public static ArtEntry IconEntry(string name) => IconE(name);
        public static string EmotionName(char e) => EmoName(e);

        static string EmoName(char e)
        {
            switch (e)
            {
                case 'h': return "happy";
                case 's': return "sad";
                case 'y': return "shy";
                case 'a': return "angry";
                case 'c': return "cold";
                default: return "normal";
            }
        }

        public const string Emotions = "nhsyac";

        static readonly string[] SlotNames = { "morning", "afternoon", "evening" };

        /// <summary>รายการภาพทั้งหมดในเกม ใช้ส่งออกเป็นไฟล์ให้แก้ไข</summary>
        public static IEnumerable<ArtEntry> Catalog()
        {
            foreach (var h in Story.HTh) foreach (var e in Emotions) yield return PortraitE(h, e);
            foreach (var loc in wallColors.Keys) { yield return LocationE(loc); yield return InvestigationE(loc); }
            for (int i = 0; i < 3; i++) yield return HubE(i);
            yield return HallE();
            yield return NightE();
            foreach (var k in icons.Keys) yield return IconE(k);
            foreach (var h in Story.HTh) { yield return HeartE(true, h.color); yield return HeartE(false, h.color); }
            yield return LockE();
            yield return CheckE();
        }

        public static Pic Build(string doc, float w, float h)
        {
            var info = SVGParser.ImportSVG(new StringReader(doc), 96f, 1f, (int)w, (int)h, false);
            // ความละเอียดของเส้นโค้งเทียบกับขนาดภาพ เพื่อให้จำนวนจุดยอดต่ำกว่าขีดจำกัด 65535 ของ UI Toolkit
            float k = Mathf.Max(w, h) / 1600f;
            var opts = new VectorUtils.TessellationOptions
            {
                StepDistance = 12f * k,
                MaxCordDeviation = 1.2f * k,
                MaxTanAngleDeviation = 0.12f,
                SamplingStepSize = 0.05f,
            };
            var geoms = VectorUtils.TessellateScene(info.Scene, opts, info.NodeOpacity);
            int verts = 0;
            foreach (var g in geoms) verts += g.Vertices.Length;
            return new Pic { img = VectorUtils.BuildVectorImage(geoms, 64), size = new Vector2(w, h), verts = verts };
        }

        /// <summary>กรอบของชิ้นงานหนึ่งชิ้นในฉาก ใช้เป็นพื้นที่กดของจุดสืบสวน</summary>
        public static Rect SpotBounds(string spot)
        {
            if (boundsCache.TryGetValue(spot, out var r)) return r;
            var doc = $"<svg xmlns='http://www.w3.org/2000/svg' width='1600' height='900' viewBox='0 0 1600 900'><defs>{Sky}</defs>{SpotArt(spot)}</svg>";
            var info = SVGParser.ImportSVG(new StringReader(doc), 96f, 1f, 1600, 900, false);
            r = VectorUtils.SceneNodeBounds(info.Scene.Root);
            boundsCache[spot] = r;
            return r;
        }

        // ---------------------------------------------------------------- สี
        public static string Shade(string hex, float a)
        {
            int n = Convert.ToInt32(hex.Substring(1), 16);
            int r = n >> 16, g = (n >> 8) & 255, b = n & 255, t = a < 0 ? 0 : 255;
            float p = Mathf.Abs(a);
            r = Mathf.RoundToInt(r + (t - r) * p); g = Mathf.RoundToInt(g + (t - g) * p); b = Mathf.RoundToInt(b + (t - b) * p);
            return "#" + r.ToString("x2") + g.ToString("x2") + b.ToString("x2");
        }

        // ---------------------------------------------------------------- ตัวละคร
        public static Pic Portrait(Heroine h, char e) => Get(PortraitE(h, e));
        static ArtEntry PortraitE(Heroine h, char e) => E($"p_{h.id}_{e}", $"Characters/{h.id}/{h.id}_{EmoName(e)}", 400, 560, () => PortraitSvg(h, e), null,
            "ภาพตัวละคร 400x560 · กรอบ x 100-300, y 110-310 ถูกครอปเป็นรูปหน้าในสมุดและฉากจบ ให้ใบหน้าอยู่ในกรอบนี้");

        static string PortraitSvg(Heroine h, char e)
        {
            string hc = h.hair, hd = Shade(hc, -.22f), hl = Shade(hc, .35f);
            string st = $"stroke='{Ink}' stroke-width='3' stroke-linejoin='round'";
            string back;
            switch (h.style)
            {
                case "long": back = $"<path d='M112,212 Q90,420 102,560 L298,560 Q310,420 288,212 Z' fill='{hd}' {st}/>"; break;
                case "pony": back = $"<path d='M262,180 Q372,190 356,330 Q348,450 304,548 Q300,420 282,322 Z' fill='{hd}' {st}/><path d='M120,220 Q110,330 140,378 L260,378 Q290,330 280,220 Z' fill='{hd}'/>"; break;
                case "bob": back = $"<path d='M112,218 Q98,352 144,394 L256,394 Q302,352 288,218 Z' fill='{hd}' {st}/>"; break;
                case "twin": back = $"<path d='M128,206 Q58,256 66,420 Q78,520 122,560 Q116,440 142,330 Z' fill='{hd}' {st}/><path d='M272,206 Q342,256 334,420 Q322,520 278,560 Q284,440 258,330 Z' fill='{hd}' {st}/><path d='M122,220 Q114,320 140,368 L260,368 Q286,320 278,220 Z' fill='{hd}'/>"; break;
                case "short": back = $"<path d='M118,220 Q110,318 144,350 L256,350 Q290,318 282,220 Z' fill='{hd}' {st}/>"; break;
                default: back = $"<path d='M112,206 Q100,400 108,560 L292,560 Q300,400 288,206 Z' fill='{hd}' {st}/>"; break;
            }
            string bang = h.style == "hime"
                ? $"<path d='M116,262 Q106,138 200,126 Q294,138 284,262 L278,224 L122,224 Z' fill='{hc}' {st}/>"
                : $"<path d='M116,262 Q106,138 200,126 Q294,138 284,262 Q276,214 262,196 L252,234 L236,190 L220,232 L204,186 L186,232 L170,192 L156,236 L142,200 Q126,222 116,262 Z' fill='{hc}' {st}/>";
            int lockLen = h.style == "short" ? 312 : h.style == "bob" ? 372 : 350;
            string locks = $"<path d='M124,234 Q104,300 118,{lockLen} Q134,310 142,246 Z' fill='{hc}' {st}/><path d='M276,234 Q296,300 282,{lockLen} Q266,310 258,246 Z' fill='{hc}' {st}/>";
            const int Y = 272;
            string Eye(int cx)
            {
                if (e == 'h') return $"<path d='M{cx - 17},{Y + 4} Q{cx},{Y - 16} {cx + 17},{Y + 4}' stroke='{Ink}' stroke-width='5' fill='none' stroke-linecap='round'/>";
                int ry = e == 'a' ? 15 : e == 'c' ? 17 : 20, lx = e == 'y' ? -5 : 0;
                string s = $"<ellipse cx='{cx}' cy='{Y}' rx='16' ry='{ry}' fill='#fff'/><ellipse cx='{cx + lx}' cy='{Y + 2}' rx='12' ry='{ry - 3}' fill='{h.eye}'/><ellipse cx='{cx + lx}' cy='{Y + 4}' rx='6' ry='{F((ry - 3) * .5f)}' fill='{Shade(h.eye, -.55f)}'/>";
                if (e != 'c') s += $"<circle cx='{cx + lx + 4}' cy='{Y - 6}' r='4.5' fill='#fff'/>";
                if (e == 'c') s += $"<path d='M{cx - 18},{Y - ry - 4} L{cx + 18},{Y - ry - 4} L{cx + 18},{Y - 3} L{cx - 18},{Y - 3} Z' fill='{Skin}'/><path d='M{cx - 19},{Y - 3} L{cx + 19},{Y - 4}' stroke='{Ink}' stroke-width='5' stroke-linecap='round'/>";
                else s += $"<path d='M{cx - 19},{Y - ry + 7} Q{cx},{Y - ry - 9} {cx + 19},{Y - ry + 5}' stroke='{Ink}' stroke-width='5' fill='none' stroke-linecap='round'/>";
                return s;
            }
            int dy = e == 's' ? -9 : e == 'a' ? 9 : e == 'c' ? 4 : e == 'y' ? -5 : 0;
            string bc = Shade(hc, -.4f);
            string brows = $"<path d='M148,236 L182,{236 + dy}' stroke='{bc}' stroke-width='5' stroke-linecap='round'/><path d='M252,236 L218,{236 + dy}' stroke='{bc}' stroke-width='5' stroke-linecap='round'/>";
            string mouth;
            switch (e)
            {
                case 'h': mouth = $"<path d='M184,324 Q200,348 216,324 Z' fill='#b2384a' stroke='{Ink}' stroke-width='3' stroke-linejoin='round'/>"; break;
                case 's': mouth = $"<path d='M189,336 Q200,327 211,336' stroke='{Ink}' stroke-width='3.5' fill='none' stroke-linecap='round'/>"; break;
                case 'y': mouth = $"<path d='M192,332 Q196,328 200,332 Q204,336 208,332' stroke='{Ink}' stroke-width='3' fill='none' stroke-linecap='round'/>"; break;
                case 'a': mouth = $"<path d='M189,334 L211,329' stroke='{Ink}' stroke-width='3.5' stroke-linecap='round'/>"; break;
                case 'c': mouth = $"<path d='M191,332 L209,332' stroke='{Ink}' stroke-width='3' stroke-linecap='round'/>"; break;
                default: mouth = $"<path d='M190,330 Q200,338 210,330' stroke='{Ink}' stroke-width='3.5' fill='none' stroke-linecap='round'/>"; break;
            }
            string blush = "";
            if (e == 'h' || e == 'y')
            {
                string op = e == 'y' ? ".6" : ".38";
                blush = $"<ellipse cx='152' cy='304' rx='16' ry='7' fill='#ff7b93' opacity='{op}'/><ellipse cx='248' cy='304' rx='16' ry='7' fill='#ff7b93' opacity='{op}'/>";
                if (e == 'y') blush += "<path d='M142,298 l6,-8 M152,299 l6,-8 M240,298 l6,-8 M250,299 l6,-8' stroke='#d94a66' stroke-width='2.5'/>";
            }
            string acc;
            switch (h.acc)
            {
                case "band": acc = $"<path d='M68,500 L134,478 L140,500 L74,524 Z' fill='#c8323f' {st}/>"; break;
                case "scrunchie": acc = $"<circle cx='270' cy='190' r='16' fill='{h.color}' {st}/>"; break;
                case "paint": acc = "<ellipse cx='244' cy='318' rx='9' ry='5' fill='#4a64c8' opacity='.75' transform='rotate(-20 244 318)'/>"; break;
                case "stars": acc = $"<path d='M134,186 l6,13 14,1 -11,9 4,14 -13,-8 -13,8 4,-14 -11,-9 14,-1 Z' fill='#ffd45a' {st}/><path d='M266,186 l6,13 14,1 -11,9 4,14 -13,-8 -13,8 4,-14 -11,-9 14,-1 Z' fill='#ffd45a' {st}/>"; break;
                case "clip": acc = $"<rect x='236' y='168' width='40' height='11' rx='4' fill='{h.color}' transform='rotate(18 256 173)' {st}/>"; break;
                default: acc = $"<path d='M122,190 Q200,128 278,190' stroke='{h.color}' stroke-width='11' fill='none' stroke-linecap='round'/>"; break;
            }
            return back +
                $"<path d='M48,560 Q56,452 150,418 L200,448 L250,418 Q344,452 352,560 Z' fill='#232a4d' {st}/>" +
                $"<path d='M182,346 L182,414 Q200,426 218,414 L218,346 Z' fill='{Skin2}' {st}/>" +
                $"<path d='M160,404 L200,452 L240,404 L226,396 L200,428 L174,396 Z' fill='#f5f6ff' {st}/>" +
                $"<path d='M200,448 L170,472 L174,434 Z M200,448 L230,472 L226,434 Z' fill='{h.color}' {st}/><circle cx='200' cy='449' r='7' fill='{Shade(h.color, -.25f)}'/>" +
                $"<ellipse cx='128' cy='276' rx='12' ry='18' fill='{Skin}' {st}/><ellipse cx='272' cy='276' rx='12' ry='18' fill='{Skin}' {st}/>" +
                $"<path d='M128,240 Q126,322 168,366 Q200,392 232,366 Q274,322 272,240 Q268,160 200,158 Q132,160 128,240 Z' fill='{Skin}' {st}/>" +
                blush + Eye(165) + Eye(235) +
                $"<path d='M200,298 L197,308 L203,308' stroke='{Skin2}' stroke-width='3' fill='none' stroke-linecap='round'/>" +
                mouth + bang + locks + brows +
                $"<path d='M150,162 Q200,146 250,162' stroke='{hl}' stroke-width='7' fill='none' stroke-linecap='round' opacity='.75'/>" +
                acc;
        }

        // ---------------------------------------------------------------- ฉาก
        public const string Sky = "<linearGradient id='sky' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='#252c66'/><stop offset='.62' stop-color='#93598c'/><stop offset='1' stop-color='#f2a173'/></linearGradient>";

        static string Sh(float x, float y, float w) => $"<ellipse cx='{F(x)}' cy='{F(y)}' rx='{F(w)}' ry='{F(w * .11f)}' fill='#000' opacity='.28'/>";

        static string RoomDefs(string w1, string w2) =>
            $"<linearGradient id='wg' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='{w1}'/><stop offset='1' stop-color='{w2}'/></linearGradient>{Sky}" +
            "<radialGradient id='dusk' cx='.7' cy='.25' r='.8'><stop offset='0' stop-color='#ffb58a' stop-opacity='.22'/><stop offset='1' stop-color='#ffb58a' stop-opacity='0'/></radialGradient>";

        static string Room(string fl, string extra)
        {
            string planks = R(8, i => $"<line x1='{(i + 1) * 190}' y1='700' x2='{(i + 1) * 190 - 140}' y2='900' stroke='#000' stroke-opacity='.14' stroke-width='3'/>");
            return $"<rect width='1600' height='900' fill='url(#wg)'/>{extra}" +
                   $"<rect y='700' width='1600' height='200' fill='{fl}'/>{planks}<rect y='690' width='1600' height='12' fill='#000' opacity='.25'/>" +
                   "<rect width='1600' height='900' fill='url(#dusk)'/><rect width='1600' height='900' fill='#141a44' opacity='.18'/>";
        }

        static string Win(int x, int y, int w, int h)
        {
            var city = new StringBuilder();
            for (int i = 0, cx = x; cx < x + w; i++)
            {
                int bw = 24 + (i * 37 % 40), bh = 20 + (i * 53 % 70);
                city.Append($"<rect x='{cx}' y='{y + h - bh}' width='{Math.Min(bw, x + w - cx)}' height='{bh}'/>");
                cx += bw + 4;
            }
            return $"<rect x='{x - 12}' y='{y - 12}' width='{w + 24}' height='{h + 24}' rx='4' fill='#ece5d8'/><rect x='{x}' y='{y}' width='{w}' height='{h}' fill='url(#sky)'/>" +
                   $"<circle cx='{F(x + w * .72f)}' cy='{F(y + h * .32f)}' r='{F(Math.Min(w, h) * .09f)}' fill='#fff1c2'/><g fill='#1d1f45' opacity='.85'>{city}</g>" +
                   $"<rect x='{x + w / 2 - 5}' y='{y}' width='10' height='{h}' fill='#ece5d8'/><rect x='{x}' y='{y + h / 2 - 5}' width='{w}' height='10' fill='#ece5d8'/>";
        }

        static string Bin(int x, int y, string c) =>
            $"{Sh(x + 55, y + 165, 70)}<path d='M{x},{y} L{x + 110},{y} L{x + 98},{y + 160} L{x + 12},{y + 160} Z' fill='{c}' stroke='#20253f' stroke-width='3'/>" +
            $"<rect x='{x - 8}' y='{y - 14}' width='126' height='18' rx='6' fill='{Shade(c, .15f)}' stroke='#20253f' stroke-width='3'/><circle cx='{x + 32}' cy='{y - 16}' r='17' fill='#efe6d4'/><circle cx='{x + 66}' cy='{y - 18}' r='13' fill='#e2d4b8'/>";

        public static readonly Dictionary<string, Vector2> Mark = new Dictionary<string, Vector2>
        {
            { "c1", new Vector2(660, 480) }, { "c2", new Vector2(1405, 560) }, { "c3", new Vector2(950, 140) }, { "c4", new Vector2(282, 440) },
            { "s1", new Vector2(250, 340) }, { "s2", new Vector2(770, 470) }, { "s3", new Vector2(1130, 560) }, { "s4", new Vector2(1180, 118) },
            { "t1", new Vector2(395, 280) }, { "t2", new Vector2(790, 530) }, { "t3", new Vector2(1135, 570) }, { "t4", new Vector2(1240, 128) },
            { "a1", new Vector2(340, 230) }, { "a2", new Vector2(1370, 150) }, { "a3", new Vector2(710, 520) }, { "a4", new Vector2(1040, 470) },
            { "m1", new Vector2(350, 410) }, { "m2", new Vector2(730, 390) }, { "m3", new Vector2(1085, 410) }, { "m4", new Vector2(1420, 390) },
            { "n1", new Vector2(400, 118) }, { "n2", new Vector2(870, 480) }, { "n3", new Vector2(1210, 450) }, { "n4", new Vector2(1440, 350) },
            { "l1", new Vector2(300, 200) }, { "l2", new Vector2(790, 505) }, { "l3", new Vector2(1155, 580) }, { "l4", new Vector2(1360, 420) },
            { "g1", new Vector2(580, 560) }, { "g2", new Vector2(255, 400) }, { "g3", new Vector2(1090, 450) }, { "g4", new Vector2(1390, 480) },
        };

        public static readonly Dictionary<string, Tag[]> SceneTags = new Dictionary<string, Tag[]>
        {
            { "cls", new[] { new Tag(160, 215, 40, "#e8f0e6", "สอบกลางภาค 14 ส.ค.", false, false, .8f) } },
            { "mus", new[] { new Tag(750, 270, 56, "#3a1d2b", "LIVE", true, true) } },
            { "hub", new[] { new Tag(800, 335, 30, "#ffffff", "โรงเรียนอรุณวิทยา", true, true) } },
            { "spot_cls", new[] { new Tag(282, 575, 34, "#1c2240", "27", true, true) } },
            { "spot_sc", new[] { new Tag(860, 531, 18, "#2c1d16", "ประธาน") } },
            { "spot_trk", new[] { new Tag(430, 439, 24, "#c25a1c", "F", true, true) } },
        };

        public static Tag[] TagsFor(string key, bool withSpots = false)
        {
            var list = new List<Tag>();
            if (SceneTags.TryGetValue(key, out var a)) list.AddRange(a);
            if (withSpots && SceneTags.TryGetValue("spot_" + key, out var b)) list.AddRange(b);
            return list.ToArray();
        }

        public static string SpotArt(string s)
        {
            switch (s)
            {
                case "c1": return $"{Sh(660, 762, 160)}<rect x='520' y='540' width='280' height='24' rx='4' fill='#b58258' stroke='#3a2a22' stroke-width='3'/><rect x='532' y='564' width='256' height='64' fill='#8a5d3c'/><rect x='545' y='628' width='16' height='130' fill='#3d3640'/><rect x='760' y='628' width='16' height='130' fill='#3d3640'/><path d='M600,540 L612,470 L648,470 L660,540 Z' fill='#dfe8f2' opacity='.92'/><path d='M630,470 Q618,430 598,404 M630,470 Q642,420 664,400 M630,470 Q632,430 630,390' stroke='#4f7a4f' stroke-width='4' fill='none'/><circle cx='598' cy='400' r='15' fill='#fff'/><circle cx='664' cy='396' r='15' fill='#fff'/><circle cx='630' cy='386' r='15' fill='#fff'/><rect x='690' y='522' width='84' height='16' fill='#e6dccb' transform='rotate(-5 732 530)'/>";
                case "c2": return Bin(1350, 600, "#5a6b8c");
                case "c3": return "<rect x='830' y='150' width='240' height='250' rx='6' fill='#b88a55' stroke='#5b3f24' stroke-width='7'/><rect x='850' y='170' width='90' height='70' fill='#fff' transform='rotate(-4 895 205)'/><rect x='955' y='172' width='96' height='120' fill='#f6f0e2'/><rect x='852' y='262' width='110' height='80' fill='#cfe0f0' transform='rotate(3 907 302)'/><rect x='985' y='310' width='66' height='70' fill='#ffe7a8'/><circle cx='895' cy='172' r='6' fill='#e23a4f'/><circle cx='1003' cy='174' r='6' fill='#e23a4f'/><circle cx='907' cy='264' r='6' fill='#3a6fe2'/>";
                case "c4": return $"{Sh(282, 766, 70)}<rect x='230' y='460' width='104' height='300' fill='#8796b8' stroke='#2a3150' stroke-width='3'/>" + R(3, i => $"<rect x='246' y='{482 + i * 16}' width='72' height='7' fill='#2a3150' opacity='.5'/>") + "<rect x='304' y='610' width='16' height='36' rx='4' fill='#d8b44a' stroke='#2a3150' stroke-width='2'/>";
                case "s1": return $"{Sh(250, 748, 120)}<rect x='150' y='360' width='200' height='380' fill='#8f9bb0' stroke='#2a3150' stroke-width='3'/>" + R(4, i => $"<rect x='166' y='{376 + i * 90}' width='168' height='76' fill='#a5b0c3' stroke='#2a3150' stroke-width='2'/><rect x='226' y='{406 + i * 90}' width='48' height='10' rx='4' fill='#40486a'/>");
                case "s2": return $"{Sh(770, 770, 220)}<rect x='580' y='540' width='380' height='28' rx='4' fill='#6d4a35' stroke='#2c1d16' stroke-width='3'/><rect x='596' y='568' width='348' height='180' fill='#573a29' stroke='#2c1d16' stroke-width='3'/><rect x='640' y='500' width='110' height='40' fill='#f2ece0'/><rect x='646' y='486' width='104' height='16' fill='#e5dcc8'/><rect x='800' y='508' width='120' height='32' rx='3' fill='#d7b45a' stroke='#2c1d16' stroke-width='2'/>";
                case "s3": return $"{Sh(1130, 762, 110)}<rect x='1050' y='580' width='160' height='150' rx='8' fill='#383d52' stroke='#12141f' stroke-width='3'/><circle cx='1130' cy='650' r='30' fill='#7c8299' stroke='#12141f' stroke-width='3'/><line x1='1130' y1='650' x2='1146' y2='632' stroke='#12141f' stroke-width='4'/><rect x='1060' y='730' width='140' height='22' fill='#2a2d3c'/>";
                case "s4": return "<rect x='900' y='130' width='560' height='270' rx='6' fill='#f7f9fc' stroke='#8a93a8' stroke-width='8'/><path d='M940,190 L1160,190 M940,240 L1100,240 M940,290 L1220,290 M1250,190 L1410,190' stroke='#3a5bd0' stroke-width='5' stroke-linecap='round' opacity='.75'/><rect x='1240' y='250' width='180' height='90' fill='none' stroke='#d04a4a' stroke-width='4'/><path d='M1260,300 L1400,300' stroke='#9aa3b8' stroke-width='12' opacity='.6'/>";
                case "t1": return $"{Sh(395, 766, 90)}<rect x='330' y='300' width='130' height='460' fill='#e48a3e' stroke='#40250f' stroke-width='3'/>" + R(3, i => $"<rect x='350' y='{322 + i * 18}' width='90' height='8' fill='#40250f' opacity='.45'/>") + "<circle cx='430' cy='430' r='20' fill='#fff6d0' stroke='#40250f' stroke-width='3'/><rect x='430' y='520' width='16' height='40' rx='4' fill='#d8b44a'/>";
                case "t2": return $"{Sh(790, 770, 210)}<rect x='600' y='650' width='380' height='24' rx='5' fill='#9c6f48' stroke='#3a2618' stroke-width='3'/><rect x='620' y='674' width='16' height='86' fill='#55565f'/><rect x='944' y='674' width='16' height='86' fill='#55565f'/><path d='M660,650 Q650,560 720,556 L880,556 Q940,560 930,650 Z' fill='#283e7a' stroke='#141a36' stroke-width='3'/><rect x='660' y='596' width='270' height='16' fill='#f07f2e'/><path d='M740,560 Q790,500 850,560' stroke='#141a36' stroke-width='8' fill='none'/>";
                case "t3": return Bin(1080, 610, "#3f7a6a");
                case "t4": return "<rect x='1000' y='140' width='480' height='280' rx='6' fill='#20324a' stroke='#0e1726' stroke-width='7'/>" + R(5, i => $"<rect x='1040' y='{172 + i * 46}' width='{300 - i * 44}' height='26' fill='{(i > 0 ? "#7fb3d6" : "#f07f2e")}'/>") + "<path d='M1380,180 L1440,180 M1380,226 L1430,226' stroke='#e6edf5' stroke-width='5'/>";
                case "a1": return $"{Sh(340, 770, 120)}<path d='M240,760 L340,250 L440,760' stroke='#7a5233' stroke-width='12' fill='none'/><line x1='340' y1='300' x2='340' y2='740' stroke='#7a5233' stroke-width='10'/><rect x='180' y='250' width='320' height='230' fill='#173163' stroke='#3a2618' stroke-width='6'/><rect x='180' y='250' width='320' height='120' fill='#2b2f6e'/><circle cx='420' cy='300' r='18' fill='#fff1c2'/><path d='M180,400 Q230,380 280,400 T380,400 T500,400 M180,440 Q230,420 280,440 T380,440 T500,440' stroke='#8fb7ff' stroke-width='5' fill='none'/><rect x='170' y='478' width='340' height='14' fill='#7a5233'/>";
                case "a2":
                {
                    string[] c1 = { "#e8c8a0", "#9ac0d8", "#d89a9a" }, c2 = { "#b9d8a8", "#f2e3b0", "#b0a8e0" };
                    return "<rect x='1220' y='170' width='300' height='460' fill='#8a6343' stroke='#3a2618' stroke-width='4'/>" + R(3, i => $"<rect x='1232' y='{310 + i * 140}' width='276' height='12' fill='#5e412b'/><rect x='{1245 + i * 20}' y='{210 + i * 140}' width='90' height='100' fill='{c1[i]}' stroke='#3a2618' stroke-width='3'/><rect x='{1360 - i * 10}' y='{230 + i * 140}' width='70' height='80' fill='{c2[i]}' stroke='#3a2618' stroke-width='3'/>");
                }
                case "a3": return $"{Sh(710, 770, 170)}<rect x='560' y='580' width='300' height='22' fill='#b38a62' stroke='#3a2618' stroke-width='3'/><rect x='576' y='602' width='16' height='160' fill='#5d4535'/><rect x='828' y='602' width='16' height='160' fill='#5d4535'/><rect x='610' y='540' width='190' height='40' rx='4' fill='#8e2f45' stroke='#2c0f18' stroke-width='3'/><rect x='618' y='532' width='176' height='12' fill='#f2ece0'/><line x1='820' y1='572' x2='850' y2='540' stroke='#e0b44a' stroke-width='6'/>";
                case "a4": return $"{Sh(1040, 770, 140)}<rect x='930' y='560' width='220' height='200' fill='#c9cdd6' stroke='#3b4152' stroke-width='3'/><rect x='950' y='560' width='180' height='40' rx='10' fill='#8f97a8'/><path d='M1040,560 L1040,500 Q1040,488 1060,488 L1080,488' stroke='#6d7487' stroke-width='10' fill='none'/><rect x='960' y='500' width='40' height='60' rx='6' fill='#bfe0ff' opacity='.8'/><line x1='970' y1='500' x2='962' y2='460' stroke='#7a5233' stroke-width='5'/><line x1='985' y1='500' x2='995' y2='456' stroke='#7a5233' stroke-width='5'/><path d='M1090,570 q20,-14 40,0 q-6,26 -40,20 Z' fill='#2c48a8'/>";
                case "m1": return $"{Sh(350, 768, 200)}<rect x='160' y='430' width='380' height='330' rx='8' fill='#1b1416' stroke='#000' stroke-width='3'/><rect x='176' y='560' width='348' height='40' fill='#f4f1ea'/>" + R(12, i => $"<rect x='{190 + i * 28}' y='560' width='14' height='24' fill='#111'/>") + "<rect x='250' y='452' width='200' height='90' fill='#f2ece0' transform='rotate(-3 350 497)'/><path d='M270,480 h160 M270,500 h140 M270,520 h150' stroke='#3a2c22' stroke-width='3'/>";
                case "m2": return $"{Sh(720, 770, 90)}<path d='M690,760 Q640,720 660,650 Q680,610 700,590 L716,420 Q720,400 740,402 Q760,404 758,424 L752,590 Q780,620 790,670 Q800,740 750,764 Z' fill='#2b2b38' stroke='#000' stroke-width='3' transform='rotate(8 720 600)'/><circle cx='725' cy='690' r='14' fill='#ffd45a'/>";
                case "m3": return $"{Sh(1100, 770, 190)}<rect x='940' y='580' width='320' height='22' fill='#3c3236' stroke='#120d10' stroke-width='3'/><rect x='956' y='602' width='16' height='160' fill='#241d20'/><rect x='1228' y='602' width='16' height='160' fill='#241d20'/><rect x='980' y='430' width='210' height='136' rx='8' fill='#111' stroke='#000' stroke-width='3'/><rect x='992' y='442' width='186' height='110' fill='#3a5fd0'/><path d='M1000,500 l20,-20 20,30 20,-40 20,50 20,-30 20,20 20,-25 20,15 20,-10' stroke='#9fe0ff' stroke-width='4' fill='none'/><rect x='1070' y='566' width='30' height='16' fill='#222'/><rect x='1200' y='500' width='40' height='80' rx='6' fill='#1c1c22'/>";
                case "m4": return $"{Sh(1420, 770, 60)}<line x1='1420' y1='760' x2='1420' y2='470' stroke='#1d1d22' stroke-width='8'/><path d='M1380,760 L1420,700 L1460,760' stroke='#1d1d22' stroke-width='7' fill='none'/><rect x='1350' y='410' width='140' height='100' fill='#f2ece0' stroke='#1d1d22' stroke-width='4' transform='rotate(-6 1420 460)'/><path d='M1365,440 h110 M1365,460 h110 M1365,480 h110' stroke='#3a2c22' stroke-width='2'/>";
                case "n1":
                {
                    int[][] p = { new[] { 190, 160 }, new[] { 340, 190 }, new[] { 500, 160 }, new[] { 250, 320 }, new[] { 430, 330 }, new[] { 560, 300 } };
                    return "<rect x='150' y='130' width='500' height='320' rx='6' fill='#b88a55' stroke='#5b3f24' stroke-width='8'/>" + R(6, i => $"<rect x='{p[i][0]}' y='{p[i][1]}' width='74' height='86' fill='{(i % 2 == 1 ? "#f6f0e2" : "#d9e4f0")}' transform='rotate({(i % 3 - 1) * 4} {p[i][0] + 37} {p[i][1] + 43})'/>") + "<path d='M227,200 L377,230 L537,200 M377,230 L287,360 L467,370 L597,340' stroke='#e23a4f' stroke-width='4' fill='none'/>";
                }
                case "n2": return $"{Sh(870, 750, 130)}<rect x='760' y='500' width='220' height='240' fill='#7a5a3c' stroke='#2c1d16' stroke-width='3'/>" + R(3, i => $"<rect x='776' y='{516 + i * 74}' width='188' height='62' fill='#8d6a49' stroke='#2c1d16' stroke-width='2'/><rect x='846' y='{540 + i * 74}' width='48' height='10' rx='4' fill='#d8b44a'/>") + "<circle cx='950' cy='530' r='9' fill='#c9a640' stroke='#2c1d16' stroke-width='2'/>";
                case "n3": return $"{Sh(1210, 770, 170)}<rect x='1060' y='580' width='300' height='22' fill='#6f6658' stroke='#2c2721' stroke-width='3'/><rect x='1076' y='602' width='16' height='160' fill='#4a443c'/><rect x='1328' y='602' width='16' height='160' fill='#4a443c'/><rect x='1110' y='500' width='200' height='80' rx='8' fill='#d8d8d2' stroke='#2c2721' stroke-width='3'/><rect x='1140' y='470' width='140' height='34' fill='#fffdf6' stroke='#2c2721' stroke-width='2'/><circle cx='1290' cy='520' r='6' fill='#3fd07a'/>";
                case "n4": return $"{Sh(1440, 770, 70)}<path d='M1440,440 L1380,760 M1440,440 L1500,760 M1440,440 L1440,760' stroke='#22232a' stroke-width='7'/><rect x='1385' y='370' width='110' height='72' rx='10' fill='#2b2c34' stroke='#000' stroke-width='3'/><circle cx='1440' cy='406' r='24' fill='#5a6075' stroke='#000' stroke-width='3'/><circle cx='1440' cy='406' r='10' fill='#9ab8ff'/>";
                case "l1":
                {
                    string[] cols = { "#e86a6a", "#6ac4e8", "#f0c44a", "#7ed08a", "#b08ae8" };
                    return $"{Sh(300, 758, 170)}<rect x='150' y='220' width='300' height='490' fill='#d6e3e2' stroke='#34494a' stroke-width='4'/><rect x='166' y='236' width='128' height='456' fill='#e9f5f5' opacity='.6' stroke='#34494a' stroke-width='2'/><rect x='306' y='236' width='128' height='456' fill='#e9f5f5' opacity='.6' stroke='#34494a' stroke-width='2'/>"
                        + R(3, r => R(5, c => $"<rect x='{178 + c * 52}' y='{276 + r * 140}' width='24' height='{50 + (c * 7 % 20)}' rx='5' fill='{cols[(c + r) % 5]}' opacity='.85'/>"))
                        + R(3, r => $"<rect x='166' y='{336 + r * 140}' width='268' height='8' fill='#34494a' opacity='.6'/>");
                }
                case "l2": return $"{Sh(790, 770, 250)}<rect x='560' y='580' width='460' height='28' fill='#20262b' stroke='#000' stroke-width='3'/><rect x='580' y='608' width='420' height='150' fill='#cfd6d8' stroke='#34494a' stroke-width='3'/><path d='M700,578 L700,540 L790,530 L880,540 L880,578 Z' fill='#fffdf6' stroke='#34494a' stroke-width='3'/><line x1='790' y1='530' x2='790' y2='578' stroke='#34494a' stroke-width='2'/><path d='M920,578 L920,520 L960,520 L960,578 Z' fill='#bfe8f0' opacity='.85' stroke='#34494a' stroke-width='3'/><rect x='920' y='550' width='40' height='28' fill='#5ad0c0' opacity='.7'/>";
                case "l3": return $"{Sh(1150, 770, 90)}<rect x='1100' y='660' width='110' height='18' rx='6' fill='#5b6066'/><path d='M1112,678 L1100,760 M1198,678 L1210,760' stroke='#3a3e44' stroke-width='8'/><path d='M1095,660 L1110,600 L1200,600 L1215,660 Z' fill='#1f3550' stroke='#0d1726' stroke-width='3'/><path d='M1130,600 Q1155,566 1180,600' stroke='#0d1726' stroke-width='6' fill='none'/><circle cx='1200' cy='640' r='9' fill='#1fa3a0'/>";
                case "l4": return $"{Win(1170, 140, 340, 300)}<rect x='1150' y='452' width='380' height='20' fill='#d9d3c6' stroke='#5d5a52' stroke-width='2'/><path d='M1220,452 q-6,-30 10,-40 q14,10 10,40 Z' fill='#5e9a5a'/><circle cx='1360' cy='446' r='8' fill='none' stroke='#e8e8f0' stroke-width='4'/>";
                case "g1": return $"{Sh(580, 742, 190)}<rect x='420' y='630' width='320' height='22' rx='4' fill='#8d6040' stroke='#3a2618' stroke-width='3'/><rect x='420' y='590' width='320' height='18' rx='4' fill='#9c6c48' stroke='#3a2618' stroke-width='3'/><rect x='440' y='652' width='16' height='80' fill='#3d3640'/><rect x='704' y='652' width='16' height='80' fill='#3d3640'/>";
                case "g2": return "<ellipse cx='255' cy='470' rx='34' ry='50' fill='#1b120c' stroke='#3a2618' stroke-width='5'/><circle cx='262' cy='488' r='4' fill='#ffd88a'/>";
                case "g3": return $"{Sh(1090, 760, 60)}<rect x='1082' y='560' width='16' height='200' fill='#4b4b52'/><rect x='1030' y='470' width='120' height='100' rx='12' fill='#a8423a' stroke='#3a1612' stroke-width='3'/><rect x='1050' y='496' width='80' height='10' rx='3' fill='#3a1612'/><path d='M1040,540 q20,-6 40,4' stroke='#7a2a24' stroke-width='5' fill='none'/>";
                case "g4":
                {
                    int[] xs = { 1290, 1316, 1450, 1476 };
                    return $"{Sh(1390, 762, 170)}<rect x='1260' y='620' width='260' height='20' fill='#f4f1ea' stroke='#6b6355' stroke-width='2'/><rect x='1276' y='640' width='228' height='110' fill='#e8e3d8'/><rect x='1350' y='500' width='80' height='104' fill='#2b2433' stroke='#d8c49a' stroke-width='6'/><path d='M1390,530 q-18,0 -18,22 q0,20 18,26 q18,-6 18,-26 q0,-22 -18,-22 Z' fill='#4a4258'/><path d='M1350,500 l28,0 l-28,28 Z' fill='#111'/>"
                        + R(4, i => $"<circle cx='{xs[i]}' cy='{600 - (i % 2) * 12}' r='14' fill='#fff'/><circle cx='{xs[i] + 10}' cy='{612 - (i % 2) * 8}' r='11' fill='#f6f2ff'/>")
                        + "<rect x='1300' y='604' width='10' height='16' fill='#ffd88a'/><rect x='1470' y='604' width='10' height='16' fill='#ffd88a'/>";
                }
            }
            return "";
        }

        static string LocBg(string loc)
        {
            switch (loc)
            {
                case "cls": return Room("#6b5140", $"{Win(1100, 120, 400, 290)}<rect x='110' y='120' width='660' height='320' rx='8' fill='#6b4a33'/><rect x='126' y='136' width='628' height='288' fill='#2f4f43'/><path d='M160,300 q120,-30 260,0' stroke='#e8f0e6' stroke-width='4' fill='none' opacity='.3'/><rect x='120' y='460' width='104' height='300' fill='#7a88a8' stroke='#2a3150' stroke-width='3'/><rect x='340' y='460' width='104' height='300' fill='#7a88a8' stroke='#2a3150' stroke-width='3'/><rect x='980' y='560' width='200' height='20' fill='#a37350' opacity='.7'/><rect x='990' y='580' width='12' height='120' fill='#3d3640' opacity='.7'/><rect x='1158' y='580' width='12' height='120' fill='#3d3640' opacity='.7'/>");
                case "sc": return Room("#4c5168", $"{Win(420, 120, 360, 250)}<rect x='1260' y='430' width='60' height='270' fill='#6d4a35'/><rect x='1240' y='420' width='100' height='16' fill='#d7b45a'/>");
                case "trk":
                {
                    string t = R(20, i => $"<line x1='{i * 80}' y1='0' x2='{i * 80}' y2='700' stroke='#fff' stroke-opacity='.12' stroke-width='2'/>") + R(9, i => $"<line x1='0' y1='{i * 80}' x2='1600' y2='{i * 80}' stroke='#fff' stroke-opacity='.12' stroke-width='2'/>");
                    return Room("#3e5552", $"{t}{Win(620, 110, 320, 130)}<rect x='120' y='300' width='100' height='460' fill='#c87632' stroke='#40250f' stroke-width='3'/><rect x='224' y='300' width='100' height='460' fill='#d07e38' stroke='#40250f' stroke-width='3'/>");
                }
                case "art": return Room("#8e7766", $"{Win(560, 110, 400, 260)}<circle cx='120' cy='120' r='26' fill='#e86a6a' opacity='.5'/><circle cx='1080' cy='420' r='18' fill='#6ac4e8' opacity='.5'/><circle cx='160' cy='820' r='30' fill='#f0c44a' opacity='.5'/><circle cx='1200' cy='840' r='22' fill='#b08ae8' opacity='.6'/>");
                case "mus":
                {
                    string p = R(16, i => $"<line x1='{i * 100}' y1='0' x2='{i * 100}' y2='700' stroke='#000' stroke-opacity='.2' stroke-width='3'/>");
                    return Room("#3b2a26", $"{p}<rect x='640' y='120' width='220' height='260' fill='#f0c44a' opacity='.85'/><rect x='960' y='140' width='180' height='230' fill='#7ab8e8' opacity='.85'/><circle cx='1050' cy='250' r='50' fill='#3a1d2b' opacity='.7'/>");
                }
                case "news": return Room("#5a5346", $"{Win(780, 130, 300, 220)}<rect x='40' y='620' width='90' height='80' fill='#e8e1cf'/><rect x='46' y='600' width='80' height='22' fill='#d8d0bb'/><rect x='1500' y='600' width='80' height='100' fill='#e8e1cf'/>");
                case "lab":
                {
                    string t = R(27, i => $"<line x1='{i * 60}' y1='0' x2='{i * 60}' y2='700' stroke='#2a4a48' stroke-opacity='.12' stroke-width='2'/>") + R(12, i => $"<line x1='0' y1='{i * 60}' x2='1600' y2='{i * 60}' stroke='#2a4a48' stroke-opacity='.12' stroke-width='2'/>");
                    string[] cc = { "#e8a0a0", "#a0c8e8", "#e8d8a0", "#a8e0b0" };
                    return Room("#6c7a80", $"{t}<rect x='520' y='140' width='320' height='190' fill='#f6f2e4' stroke='#34494a' stroke-width='4'/>" + R(18, i => $"<rect x='{534 + (i % 9) * 33}' y='{156 + (i / 9) * 40}' width='28' height='32' fill='{cc[i % 4]}'/>"));
                }
            }
            // gdn
            return "<rect width='1600' height='900' fill='url(#sky)'/><circle cx='1240' cy='200' r='54' fill='#fff1c2'/><circle cx='1240' cy='200' r='110' fill='#fff1c2' opacity='.12'/><rect x='0' y='470' width='1600' height='130' fill='#3a3560'/>"
                + R(14, i => $"<rect x='{700 + i * 64}' y='{400 + (i * 29 % 60)}' width='52' height='200' fill='#2e2a52'/><rect x='{712 + i * 64}' y='{430 + (i * 29 % 60)}' width='12' height='14' fill='#ffd88a' opacity='{(i % 3 > 0 ? ".2" : ".8")}'/>")
                + "<rect x='0' y='600' width='1600' height='300' fill='#2b4636'/><path d='M0,700 Q800,660 1600,720 L1600,900 L0,900 Z' fill='#233b2e'/><path d='M600,900 Q700,700 900,640 L1000,640 Q860,720 820,900 Z' fill='#5b5a4e' opacity='.6'/>"
                + "<rect x='180' y='300' width='150' height='460' fill='#4a3324' stroke='#22170f' stroke-width='4'/><path d='M180,520 q-60,-40 -120,-30 M330,480 q70,-30 120,-20' stroke='#4a3324' stroke-width='24' fill='none'/>"
                + "<ellipse cx='300' cy='230' rx='290' ry='150' fill='#1f3a2a'/><ellipse cx='420' cy='170' rx='200' ry='110' fill='#264632'/><ellipse cx='180' cy='180' rx='170' ry='100' fill='#22402e'/>";
        }

        static readonly Dictionary<string, string[]> wallColors = new Dictionary<string, string[]>
        {
            { "cls", new[] { "#dccdb2", "#b9a68b" } }, { "sc", new[] { "#bcc5d8", "#8e99b3" } }, { "trk", new[] { "#a5c7c4", "#6f9694" } },
            { "art", new[] { "#efe2c8", "#d6c2a0" } }, { "mus", new[] { "#5b2d3f", "#3a1d2b" } }, { "news", new[] { "#a7b39a", "#7b876f" } },
            { "lab", new[] { "#d8ecea", "#a9cbc8" } }, { "gdn", new[] { "#000000", "#000000" } },
        };

        static readonly Dictionary<string, string[]> locSpots = new Dictionary<string, string[]>();
        public static string[] SpotsOf(string loc)
        {
            if (!locSpots.TryGetValue(loc, out var a))
            {
                a = Story.Spots.Where(kv => kv.Value.loc == loc).Select(kv => kv.Key).ToArray();
                locSpots[loc] = a;
            }
            return a;
        }

        /// <summary>ฉากห้องเปล่า (ใช้ตอนคุยกับตัวละคร)</summary>
        public static Pic Location(string loc) => Get(LocationE(loc));
        static ArtEntry LocationE(string loc) =>
            E("loc_" + loc, $"Scenes/Rooms/{loc}_room", 1600, 900, () => LocBg(loc), () => RoomDefs(wallColors[loc][0], wallColors[loc][1]),
              "ฉากห้องเปล่า 1600x900 ใช้ตอนคุยกับตัวละคร");

        /// <summary>ฉากห้องพร้อมสิ่งของทั้ง 4 จุดให้สืบ</summary>
        public static Pic Investigation(string loc) => Get(InvestigationE(loc));
        static ArtEntry InvestigationE(string loc) =>
            E("inv_" + loc, $"Scenes/Rooms/{loc}_investigate", 1600, 900, () => LocBg(loc) + string.Concat(SpotsOf(loc).Select(SpotArt)), () => RoomDefs(wallColors[loc][0], wallColors[loc][1]),
              "ฉากสืบสวน 1600x900 · จุดกดสืบยังอยู่ตำแหน่งเดิม ถ้าย้ายสิ่งของให้แก้ Art.Mark ในโค้ดด้วย");

        public static Pic Hub(int slot) => Get(HubE(slot));
        static ArtEntry HubE(int slot) => E("hub" + slot, $"Scenes/School/school_{slot}_{SlotNames[slot]}", 1600, 900, () => HubSvg(slot), () =>
        {
            string[][] sk = { new[] { "#7cc3f0", "#ffe2bd" }, new[] { "#4aa4ef", "#cfeaff" }, new[] { "#252c66", "#f2a173" } };
            return $"<linearGradient id='hs' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='{sk[slot][0]}'/><stop offset='1' stop-color='{sk[slot][1]}'/></linearGradient>";
        }, "หน้าโรงเรียน 1600x900 · ชื่อโรงเรียนเป็นตัวอักษรที่เกมวางทับ");

        static string HubSvg(int slot)
        {
            string lit = slot == 2 ? ".85" : ".2";
            string w = R(3, r => R(14, c =>
            {
                bool warm = (r * 7 + c * 3) % 4 == 0;
                return $"<rect x='{330 + c * 68}' y='{360 + r * 80}' width='40' height='46' fill='{(warm ? "#ffd88a" : "#e9f0ff")}' opacity='{(warm ? lit : ".35")}'/>";
            }));
            string trees = R(9, i => $"<ellipse cx='{120 + i * 170}' cy='{640 - (i % 3) * 14}' rx='{100 + (i % 3) * 10}' ry='{70 + (i % 2) * 16}' fill='{(i % 2 == 1 ? "#2f5a3c" : "#29503a")}'/>");
            int sunX = slot == 2 ? 1260 : 1300, sunY = slot == 0 ? 220 : slot == 1 ? 140 : 300;
            return $"<rect width='1600' height='900' fill='url(#hs)'/><circle cx='{sunX}' cy='{sunY}' r='60' fill='#fff4cf' opacity='.9'/>" +
                   "<rect x='300' y='300' width='1000' height='360' fill='#d9cfc0' stroke='#4b4250' stroke-width='5'/><rect x='300' y='290' width='1000' height='26' fill='#a8483f'/><rect x='740' y='160' width='120' height='140' fill='#cfc4b4' stroke='#4b4250' stroke-width='5'/><path d='M720,170 L800,100 L880,170 Z' fill='#a8483f' stroke='#4b4250' stroke-width='5'/><circle cx='800' cy='226' r='34' fill='#fff' stroke='#4b4250' stroke-width='5'/><path d='M800,226 L800,204 M800,226 L816,234' stroke='#4b4250' stroke-width='5'/>" +
                   w + trees + "<rect x='0' y='680' width='1600' height='220' fill='#7a7266'/><path d='M640,900 L740,680 L860,680 L960,900 Z' fill='#9b9285'/>" +
                   (slot == 2 ? "<rect width='1600' height='900' fill='#20184a' opacity='.22'/>" : "");
        }

        public static Pic Hall() => Get(HallE());
        static ArtEntry HallE() => E("hall", "Scenes/hall_memorial", 1600, 900, () =>
        {
            string chairs = R(3, r => R(15, c => $"<rect x='{20 + c * 100 + (r % 2) * 40}' y='{720 + r * 60}' width='70' height='60' rx='10' fill='#1b1d33' opacity='{F(.9f - r * .1f)}'/>"));
            return "<rect width='1600' height='900' fill='#1a1530'/><rect x='200' y='80' width='1200' height='520' fill='#5a1626'/>"
                + R(12, i => $"<rect x='{200 + i * 100}' y='80' width='50' height='520' fill='#4a1220'/>")
                + "<rect x='120' y='560' width='1360' height='110' fill='#3b2a26'/><rect x='700' y='200' width='200' height='260' fill='#2b2433' stroke='#d8c49a' stroke-width='10'/><path d='M800,250 q-40,0 -40,50 q0,46 40,60 q40,-14 40,-60 q0,-50 -40,-50 Z' fill='#4a4258'/><path d='M700,200 l50,0 l-50,50 Z' fill='#000'/>"
                + R(14, i => $"<circle cx='{560 + i * 36}' cy='{520 - (i % 2) * 18}' r='{18 + (i % 3) * 4}' fill='#fff'/>")
                + "<rect width='1600' height='900' fill='url(#spot)'/>" + chairs;
        }, () => "<radialGradient id='spot' cx='.5' cy='.3' r='.6'><stop offset='0' stop-color='#fff4d6' stop-opacity='.35'/><stop offset='1' stop-color='#fff4d6' stop-opacity='0'/></radialGradient>",
           "หอประชุมวันพิธีรำลึก 1600x900");

        public static Pic Night() => Get(NightE());
        static ArtEntry NightE() => E("night", "Scenes/title_night", 1600, 900, () =>
        {
            var stars = new StringBuilder();
            long s = 7;
            for (int i = 0; i < 90; i++)
            {
                s = s * 16807 % 2147483647; long x = s % 1580 + 10;
                s = s * 16807 % 2147483647; long y = s % 520;
                stars.Append($"<circle cx='{x}' cy='{y}' r='{1 + (i % 3)}' fill='#fff' opacity='{F(.3f + (i % 5) * .12f)}'/>");
            }
            string w = R(3, r => R(14, c => $"<rect x='{330 + c * 68}' y='{420 + r * 76}' width='40' height='44' fill='#ffd88a' opacity='{((r * 5 + c * 7) % 9 == 0 ? ".85" : ".07")}'/>"));
            return $"<rect width='1600' height='900' fill='url(#tsky)'/>{stars}<circle cx='1180' cy='230' r='120' fill='#e9ecff'/><circle cx='1140' cy='205' r='120' fill='#141a44' opacity='.25'/><rect x='300' y='380' width='1000' height='360' fill='#0d0f24'/><rect x='740' y='250' width='120' height='140' fill='#0d0f24'/><path d='M720,260 L800,190 L880,260 Z' fill='#0d0f24'/>{w}<rect x='0' y='740' width='1600' height='160' fill='#06071a'/><path d='M1060,740 q0,-150 40,-190 q40,30 40,190 Z' fill='#000'/><ellipse cx='1100' cy='520' rx='26' ry='30' fill='#000'/><rect x='1080' y='534' width='40' height='8' rx='3' fill='#a9b8ff' opacity='.9'/>";
        }, () => "<linearGradient id='tsky' x1='0' y1='0' x2='0' y2='1'><stop offset='0' stop-color='#05061a'/><stop offset='1' stop-color='#2a2560'/></linearGradient>",
           "หน้าแรกและฉากกลางคืน 1600x900");

        // ---------------------------------------------------------------- ไอคอน
        static readonly Dictionary<string, string> icons = new Dictionary<string, string>
        {
            { "paper", "<rect x='9' y='5' width='22' height='30' rx='2' fill='#fffdf6' stroke='#3a2c22' stroke-width='2'/><path d='M13,13h14M13,18h14M13,23h10' stroke='#3a2c22' stroke-width='2'/>" },
            { "book", "<rect x='7' y='7' width='26' height='27' rx='2' fill='#8e2f45' stroke='#3a2c22' stroke-width='2'/><rect x='11' y='7' width='3' height='27' fill='#3a2c22'/><rect x='17' y='13' width='12' height='5' fill='#f2e9d6'/>" },
            { "letter", "<rect x='5' y='10' width='30' height='21' rx='2' fill='#fffdf6' stroke='#3a2c22' stroke-width='2'/><path d='M5,11 L20,23 L35,11' stroke='#3a2c22' stroke-width='2' fill='none'/>" },
            { "photo", "<rect x='6' y='8' width='28' height='25' fill='#fffdf6' stroke='#3a2c22' stroke-width='2'/><rect x='9' y='11' width='22' height='15' fill='#8fb0d8'/><path d='M9,26 L16,18 L21,23 L25,19 L31,26 Z' fill='#3f6a4a'/>" },
            { "key", "<circle cx='13' cy='14' r='7' fill='none' stroke='#3a2c22' stroke-width='3'/><path d='M18,19 L32,33 M27,28 L31,24 M30,31 L33,28' stroke='#3a2c22' stroke-width='3' stroke-linecap='round'/>" },
            { "phone", "<rect x='12' y='4' width='17' height='32' rx='3' fill='#2b2c34' stroke='#3a2c22' stroke-width='2'/><rect x='14' y='8' width='13' height='22' fill='#9ab8ff'/>" },
            { "bottle", "<rect x='16' y='4' width='9' height='6' fill='#3a2c22'/><rect x='11' y='10' width='19' height='25' rx='4' fill='#fffdf6' stroke='#3a2c22' stroke-width='2'/><circle cx='17' cy='24' r='2' fill='#3a2c22'/><circle cx='23' cy='28' r='2' fill='#3a2c22'/>" },
            { "box", "<path d='M6,14 L20,7 L34,14 L34,30 L20,36 L6,30 Z' fill='#c0c6d6' stroke='#3a2c22' stroke-width='2'/><path d='M6,14 L20,21 L34,14 M20,21 L20,36' stroke='#3a2c22' stroke-width='2' fill='none'/>" },
            { "audio", "<rect x='5' y='10' width='30' height='20' rx='3' fill='#2b2c34' stroke='#3a2c22' stroke-width='2'/><circle cx='14' cy='20' r='4' fill='#f2e9d6'/><circle cx='26' cy='20' r='4' fill='#f2e9d6'/><rect x='13' y='25' width='14' height='3' fill='#e23a4f'/>" },
            { "brush", "<path d='M9,33 L25,13' stroke='#7a5233' stroke-width='4' stroke-linecap='round'/><path d='M25,13 L31,6 Q35,8 33,12 L27,17 Z' fill='#2c48a8' stroke='#3a2c22' stroke-width='2'/>" },
            { "card", "<rect x='5' y='10' width='30' height='20' rx='3' fill='#fffdf6' stroke='#3a2c22' stroke-width='2'/><rect x='5' y='14' width='30' height='5' fill='#3a2c22'/><rect x='9' y='23' width='10' height='3' fill='#3a2c22'/>" },
            { "money", "<rect x='4' y='11' width='32' height='18' rx='2' fill='#bfe0b0' stroke='#3a2c22' stroke-width='2'/><circle cx='20' cy='20' r='5' fill='none' stroke='#3a2c22' stroke-width='2'/>" },
            { "sim", "<path d='M10,5 L26,5 L32,11 L32,35 L10,35 Z' fill='#e8d18a' stroke='#3a2c22' stroke-width='2'/><rect x='15' y='17' width='12' height='12' fill='#c9a640' stroke='#3a2c22' stroke-width='1.5'/>" },
            { "ring", "<circle cx='20' cy='23' r='10' fill='none' stroke='#9aa0b8' stroke-width='4'/><path d='M15,11 L20,6 L25,11 Z' fill='#a9d8ff' stroke='#3a2c22' stroke-width='1.5'/>" },
            { "camera", "<rect x='5' y='12' width='30' height='20' rx='3' fill='#2b2c34' stroke='#3a2c22' stroke-width='2'/><rect x='13' y='8' width='10' height='5' fill='#2b2c34'/><circle cx='20' cy='22' r='6' fill='#9ab8ff' stroke='#f2e9d6' stroke-width='2'/>" },
            { "flower", "<circle cx='20' cy='14' r='6' fill='#fff' stroke='#3a2c22' stroke-width='1.5'/><circle cx='13' cy='19' r='6' fill='#fff' stroke='#3a2c22' stroke-width='1.5'/><circle cx='27' cy='19' r='6' fill='#fff' stroke='#3a2c22' stroke-width='1.5'/><path d='M20,22 L20,36' stroke='#4f7a4f' stroke-width='3'/>" },
            { "note", "<path d='M6,8 H34 V27 H17 L10,34 V27 H6 Z' fill='#fffdf6' stroke='#3a2c22' stroke-width='2'/><path d='M11,15h18M11,21h12' stroke='#3a2c22' stroke-width='2'/>" },
        };

        public static Pic Icon(string name) => Get(IconE(icons.ContainsKey(name) ? name : "paper"));
        static ArtEntry IconE(string name) => E("i_" + name, "Icons/" + name, 40, 40, () => icons[name], null, "ไอคอนหลักฐาน 40x40");

        public static Pic Heart(bool on, string color) => Get(HeartE(on, color));
        static ArtEntry HeartE(bool on, string color)
        {
            var who = Story.HTh.FirstOrDefault(h => h.color == color);
            string name = (who != null ? who.id : color.TrimStart('#')) + (on ? "_full" : "_empty");
            return E($"h_{on}_{color}", "UI/Hearts/heart_" + name, 20, 20, () =>
                $"<path d='M10,17 C3,12 1,9 1,6 A4.5,4.5 0 0,1 10,4 A4.5,4.5 0 0,1 19,6 C19,9 17,12 10,17 Z' fill='{(on ? color : "none")}' stroke='{color}' stroke-width='1.8'/>",
                null, "หัวใจความสนิท 20x20");
        }

        public static Pic Lock() => Get(LockE());
        static ArtEntry LockE() => E("lock", "UI/lock", 40, 40, () =>
            "<path d='M13,18 V13 A7,7 0 0,1 27,13 V18' stroke='#2b1d2c' stroke-width='4' fill='none'/><rect x='9' y='18' width='22' height='17' rx='3' fill='#e23a4f' stroke='#2b1d2c' stroke-width='3'/>",
            null, "ไอคอนกุญแจล็อก 40x40");

        public static Pic Check() => Get(CheckE());
        static ArtEntry CheckE() => E("check", "UI/check", 40, 40, () =>
            "<path d='M9,21 L17,29 L32,11' stroke='#e23a4f' stroke-width='6' fill='none' stroke-linecap='round' stroke-linejoin='round'/>",
            null, "เครื่องหมายถูก 40x40");
    }
}
