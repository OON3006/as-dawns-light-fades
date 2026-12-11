using UnityEngine;
using static AsDawnsLightFades.Loc;

namespace AsDawnsLightFades
{
    /// <summary>
    /// คลาสแม่ (abstract) ของตัวละครทุกตัวที่พูดได้ในเกม
    /// ลูกแต่ละแบบกำหนดเองว่าจะแสดงชื่อบนป้ายผู้พูดอย่างไร (polymorphism ผ่าน DisplayName)
    /// </summary>
    public abstract class Character
    {
        public string id, name, nick, color;

        /// <summary>ชื่อที่แสดงบนป้ายผู้พูด</summary>
        public abstract string DisplayName { get; }

        /// <summary>สีประจำตัว ใช้เป็นพื้นหลังป้ายชื่อ</summary>
        public Color Col => Story.Hex(color);

        public override string ToString() => DisplayName;
    }

    /// <summary>
    /// ผู้เล่น: ปลอมตัวเป็น "กันต์" นักเรียนย้ายมาใหม่ จนถึงพิธีรำลึกจึงเปิดเผยว่าเป็น "นาวา" พี่ชายฝาแฝดของนที
    /// สถานะการเปิดเผยตัวถูกห่อหุ้มไว้ (encapsulation) เปลี่ยนได้ผ่านเมธอดเท่านั้น
    /// </summary>
    public class Player : Character
    {
        public bool Revealed { get; private set; }

        public Player()
        {
            id = "player";
            color = "#2f8f86";
        }

        public override string DisplayName => Revealed ? T("นาวา", "Nawa") : T("กันต์", "Kan");

        public void RevealTrueName() => Revealed = true;
        public void Disguise() => Revealed = false;
    }
}
