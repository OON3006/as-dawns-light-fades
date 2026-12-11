namespace AsDawnsLightFades
{
    // บทพูดทุกบรรทัดเป็นสตริงที่ตัวอักษรแรกคือรหัส:
    // '~' = บรรยาย, '>' = ผู้เล่น, n h s y a c = สีหน้าของตัวละครหญิง (ปกติ ยิ้ม เศร้า เขิน โกรธ เย็นชา)

    /// <summary>ตัวเลือกคำตอบหนึ่งข้อในฉากจีบ: ข้อความ ค่าความสนิทที่ได้ และบทตอบกลับ</summary>
    public class Choice
    {
        public string text; public int gain; public string[] reply;
        public Choice(string t, int g, params string[] r) { text = t; gain = g; reply = r; }
    }

    /// <summary>ฉากจีบหนึ่งฉาก: บทพูด แล้วตามด้วยตัวเลือก</summary>
    public class RomanceEvent
    {
        public string[] lines; public Choice[] ch;
        public RomanceEvent(string[] l, params Choice[] c) { lines = l; ch = c; }
    }

    /// <summary>แม่แบบหลักฐานของตัวละคร (วางไว้ที่จุดสืบสวนไหน ชื่อ ไอคอน ข้อความ)</summary>
    public class Clue
    {
        public string spot, name, icon, text;
        public Clue(string s, string n, string i, string t) { spot = s; name = n; icon = i; text = t; }
    }

    /// <summary>ตัวละครหญิงที่จีบได้ (สืบทอดจาก Character) หนึ่งในหกคนจะถูกสุ่มเป็นคนร้าย</summary>
    public class Heroine : Character
    {
        public string role, room, lockSpot, hair, eye, style, acc, motive;
        public RomanceEvent e1, e2;
        /// <summary>ความทรงจำเกี่ยวกับนทีและบาดแผลของเธอ (ต้องมี 3 หัวใจ)</summary>
        public RomanceEvent e3;
        /// <summary>ประโยคที่หลุดออกมาเฉพาะเมื่อเธอเป็นคนร้าย (แทรกท้ายฉาก e3)</summary>
        public string tell;
        public string[] inn, cul, confess;
        public string tesInn, tesCul, hang, love;
        /// <summary>dec = หลักฐานลวงเมื่อเธอบริสุทธิ์, ev = หลักฐานจริงเมื่อเธอเป็นคนร้าย</summary>
        public Clue[] dec, ev;

        public override string DisplayName => nick;

        /// <summary>ฉากจีบตามลำดับขั้น 0, 1, 2</summary>
        public RomanceEvent EventAt(int stage) => stage == 0 ? e1 : stage == 1 ? e2 : e3;
    }

    /// <summary>จุดสืบสวนในห้อง</summary>
    public class Spot
    {
        public string loc, name, empty;
        public Spot(string l, string n, string e) { loc = l; name = n; empty = e; }
    }

    /// <summary>
    /// หลักฐานหนึ่งชิ้นในรอบนี้ kind: "ev" ชี้ตัวคนร้าย, "dec" หลักฐานลวง, "tes" คำให้การคนบริสุทธิ์, "com" ของกลาง
    /// </summary>
    public class Evidence
    {
        public string id, who, kind, name, icon, text, where;
        public bool hand;

        public bool PointsToCulprit => kind == "ev";
        public bool IsDecoy => kind == "dec";
    }
}
