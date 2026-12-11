using System.Collections.Generic;

namespace AsDawnsLightFades
{
    /// <summary>
    /// แฟ้มคดีของรอบนี้: หลักฐานทุกชิ้นสร้างตามคนร้ายที่สุ่มได้ ค้นได้ทั้งตามจุดสืบสวนและตามรหัส
    /// สร้างใหม่เมื่อเปลี่ยนภาษา เพื่อให้ชื่อและข้อความของหลักฐานเป็นภาษาปัจจุบัน
    /// </summary>
    public class CaseFile
    {
        readonly Dictionary<string, Evidence> bySpot = new Dictionary<string, Evidence>();
        readonly Dictionary<string, Evidence> byId = new Dictionary<string, Evidence>();

        public string CulpritId { get; private set; }

        public CaseFile(string culpritId) => Rebuild(culpritId);

        public void Rebuild(string culpritId)
        {
            CulpritId = culpritId;
            Story.BuildItems(culpritId, bySpot, byId);
        }

        /// <summary>หลักฐานที่ซ่อนอยู่ที่จุดนี้ (null = ไม่มีอะไร)</summary>
        public Evidence AtSpot(string spot) => bySpot.TryGetValue(spot, out var e) ? e : null;
        public Evidence Get(string id) => byId[id];
        public IEnumerable<Evidence> All => byId.Values;
        public Evidence StatementOf(Heroine h) => byId[h.id + "_t"];

        public List<Evidence> GetAll(IEnumerable<string> ids)
        {
            var list = new List<Evidence>();
            foreach (var id in ids) list.Add(byId[id]);
            return list;
        }
    }
}
