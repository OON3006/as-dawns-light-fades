using System;
using UnityEngine;

namespace AsDawnsLightFades
{
    /// <summary>การตั้งค่าของผู้เล่น (เสียง ภาษา ขนาดตัวอักษร ความเร็วข้อความ) เก็บแยกจากเซฟเกม</summary>
    public static class Settings
    {
        [Serializable]
        class Data
        {
            public int music = 6, sfx = 8, textSize = 1, speed = 1;
            public bool mute;
            public string lang = "th";
            public bool tutorialDone;
        }

        const string Key = "ngaofaafaed-settings-v1";
        static Data d = new Data();

        public static readonly float[] TextScales = { 0.9f, 1f, 1.15f, 1.3f };
        /// <summary>วินาทีต่อหนึ่งตัวอักษร (0 = แสดงทันที)</summary>
        public static readonly float[] CharDelays = { 0.04f, 0.022f, 0.01f, 0f };

        public static int Music { get => d.music; set { d.music = Mathf.Clamp(value, 0, 10); Save(); } }
        public static int Sfx { get => d.sfx; set { d.sfx = Mathf.Clamp(value, 0, 10); Save(); } }
        public static bool Mute { get => d.mute; set { d.mute = value; Save(); } }
        public static int TextSize { get => d.textSize; set { d.textSize = Mathf.Clamp(value, 0, TextScales.Length - 1); Save(); } }
        public static int Speed { get => d.speed; set { d.speed = Mathf.Clamp(value, 0, CharDelays.Length - 1); Save(); } }
        public static string Lang { get => d.lang; set { d.lang = value == "en" ? "en" : "th"; Save(); } }
        public static bool TutorialDone { get => d.tutorialDone; set { d.tutorialDone = value; Save(); } }

        public static float MusicVol => d.mute ? 0f : d.music / 10f;
        public static float SfxVol => d.mute ? 0f : d.sfx / 10f;
        public static float TextScale => TextScales[d.textSize];
        public static float CharDelay => CharDelays[d.speed];

        public static void Load()
        {
            try
            {
                var j = PlayerPrefs.GetString(Key, "");
                if (!string.IsNullOrEmpty(j)) d = JsonUtility.FromJson<Data>(j) ?? new Data();
            }
            catch { d = new Data(); }
            d.music = Mathf.Clamp(d.music, 0, 10);
            d.sfx = Mathf.Clamp(d.sfx, 0, 10);
            d.textSize = Mathf.Clamp(d.textSize, 0, TextScales.Length - 1);
            d.speed = Mathf.Clamp(d.speed, 0, CharDelays.Length - 1);
            if (d.lang != "en") d.lang = "th";
        }

        static void Save()
        {
            try { PlayerPrefs.SetString(Key, JsonUtility.ToJson(d)); PlayerPrefs.Save(); }
            catch (Exception e) { Debug.LogWarning("Settings save failed: " + e.Message); }
        }
    }

    /// <summary>เลือกข้อความตามภาษาที่ตั้งไว้</summary>
    public static class Loc
    {
        public static bool En => Settings.Lang == "en";
        public static string T(string th, string en) => En ? en : th;
    }
}
