using System;
using UnityEngine;

namespace AsDawnsLightFades
{
    /// <summary>ที่เก็บข้อมูลแบบคีย์-ค่า (interface) เปลี่ยนที่เก็บได้โดยไม่ต้องแก้ SaveSystem</summary>
    public interface ISaveStore
    {
        string Read(string key);
        void Write(string key, string value);
        void Delete(string key);
    }

    /// <summary>เก็บใน PlayerPrefs (บนเว็บคือ IndexedDB ของเบราว์เซอร์)</summary>
    public class PlayerPrefsStore : ISaveStore
    {
        public string Read(string key) => PlayerPrefs.GetString(key, "");

        public void Write(string key, string value)
        {
            try { PlayerPrefs.SetString(key, value); PlayerPrefs.Save(); }
            catch (Exception e) { Debug.LogWarning("Save failed: " + e.Message); }
        }

        public void Delete(string key)
        {
            try { PlayerPrefs.DeleteKey(key); PlayerPrefs.Save(); }
            catch { }
        }
    }

    /// <summary>บันทึก โหลด และลบเซฟของเกม</summary>
    public class SaveSystem
    {
        const string Key = "ngaofaafaed-save-v1";
        readonly ISaveStore store;

        public SaveSystem(ISaveStore store) => this.store = store;

        public void Save(GameState state)
        {
            if (state != null) store.Write(Key, JsonUtility.ToJson(state));
        }

        /// <summary>โหลดเซฟ คืนค่า null ถ้าไม่มีหรือเสียหาย</summary>
        public GameState Load()
        {
            try
            {
                var json = store.Read(Key);
                if (string.IsNullOrEmpty(json)) return null;
                var s = JsonUtility.FromJson<GameState>(json);
                return s != null && s.IsValid ? s : null;
            }
            catch { return null; }
        }

        public void Clear() => store.Delete(Key);
    }
}
