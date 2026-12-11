using System;
using System.Collections.Generic;
using UnityEngine;

namespace AsDawnsLightFades
{
    /// <summary>
    /// สถานะของเกมหนึ่งรอบ (บันทึกเป็น JSON ได้)
    /// ข้อมูลทั้งหมดเป็น private และแก้ได้ผ่านเมธอดเท่านั้น (encapsulation) เพื่อคุมกติกา เช่น หัวใจไม่เกิน 5 ดวง
    /// ชื่อฟิลด์ต้องคงเดิม เพื่อให้เซฟเก่ายังโหลดได้
    /// </summary>
    [Serializable]
    public class GameState
    {
        public const int MaxHearts = 5;

        [SerializeField] string culprit;
        [SerializeField] int day = 1, slot;
        [SerializeField] int[] hearts = new int[6], stage = new int[6];
        [SerializeField] List<string> examined = new List<string>(), found = new List<string>(), cleared = new List<string>();

        /// <summary>เริ่มคดีใหม่ สุ่มคนร้ายจากหกคน</summary>
        public static GameState NewCase() => new GameState { culprit = Story.H[UnityEngine.Random.Range(0, Story.H.Length)].id };

        // ---------------------------------------------------------------- คนร้าย
        public string CulpritId => culprit;
        public Heroine Culprit => Story.ById(culprit);
        public bool IsCulprit(Heroine h) => h.id == culprit;

        // ---------------------------------------------------------------- เวลา
        public int Day => day;
        public int Slot => slot;
        public bool IsMemorialDay => day > Story.Days;
        public int DaysLeft => Story.Days - day + 1;
        public int PeriodsLeft => (Story.Days - day) * Story.Slots.Length + (Story.Slots.Length - slot);

        /// <summary>ไปช่วงเวลาถัดไป คืนค่า true เมื่อหมดวันแล้ว (ต้องเรียก NextDay ต่อ)</summary>
        public bool NextSlot() { slot++; return slot >= Story.Slots.Length; }
        public void NextDay() { day++; slot = 0; }

        // ---------------------------------------------------------------- ความสนิท
        static int Index(Heroine h) => Story.IndexOf(h.id);
        public int HeartsOf(Heroine h) => hearts[Index(h)];
        public void AddHearts(Heroine h, int amount) { int i = Index(h); hearts[i] = Mathf.Clamp(hearts[i] + amount, 0, MaxHearts); }
        public int StageOf(Heroine h) => stage[Index(h)];
        public void SetStage(Heroine h, int value) => stage[Index(h)] = value;

        // ---------------------------------------------------------------- การสืบสวน
        public bool HasExamined(string spot) => examined.Contains(spot);
        public void MarkExamined(string spot) { if (!examined.Contains(spot)) examined.Add(spot); }

        public IReadOnlyList<string> Found => found;
        public bool HasFound(string evidenceId) => found.Contains(evidenceId);
        /// <summary>เก็บหลักฐานเข้าสมุด คืนค่า true ถ้าเป็นชิ้นใหม่</summary>
        public bool Collect(string evidenceId)
        {
            if (found.Contains(evidenceId)) return false;
            found.Add(evidenceId);
            return true;
        }

        /// <summary>คนบริสุทธิ์ที่ให้คำให้การแล้ว (หลักฐานลวงของเธอมีคำอธิบาย)</summary>
        public bool IsCleared(string heroineId) => cleared.Contains(heroineId);
        public void MarkCleared(string heroineId) { if (!cleared.Contains(heroineId)) cleared.Add(heroineId); }

        /// <summary>ตรวจว่าเซฟที่โหลดมาสมบูรณ์</summary>
        public bool IsValid =>
            Story.ById(culprit) != null && hearts != null && hearts.Length == 6 && stage != null && stage.Length == 6 &&
            examined != null && found != null && cleared != null;

        // ---------------------------------------------------------------- สำหรับทดสอบอัตโนมัติเท่านั้น
        internal void DebugSetCulprit(string id) => culprit = id;
        internal void DebugJumpTo(int newDay, int newSlot) { day = newDay; slot = newSlot; }
        internal void DebugSetHeroine(Heroine h, int newStage, int newHearts) { stage[Index(h)] = newStage; hearts[Index(h)] = newHearts; }
        internal void DebugSetFound(IEnumerable<string> ids) { found.Clear(); found.AddRange(ids); }
    }
}
