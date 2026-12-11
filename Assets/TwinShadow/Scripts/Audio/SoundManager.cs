using UnityEngine;

namespace AsDawnsLightFades
{
    /// <summary>เสียงประกอบและดนตรีพื้นหลัง สังเคราะห์ด้วยโค้ดทั้งหมด (ไม่มีไฟล์เสียง)</summary>
    public class SoundManager : MonoBehaviour
    {
        const int Rate = 32000;
        AudioSource fx, music;
        AudioClip blip, select, clue, heart, fail;

        void Awake()
        {
            fx = gameObject.AddComponent<AudioSource>();
            fx.playOnAwake = false;
            music = gameObject.AddComponent<AudioSource>();
            music.playOnAwake = false;
            music.loop = true;
            music.volume = 0.2f;

            blip = Seq("blip", new[] { 76 }, 0.03f, 0.02f, 0.3f);
            select = Seq("select", new[] { 72, 79 }, 0.06f, 0.08f, 0.15f);
            clue = Seq("clue", new[] { 81, 84, 88, 93 }, 0.09f, 0.4f, 0f);
            heart = Seq("heart", new[] { 72, 76, 79, 84 }, 0.07f, 0.15f, 0.1f);
            fail = Seq("fail", new[] { 64, 60, 57 }, 0.14f, 0.3f, 0.2f);

            music.clip = BuildMusic();
            Apply();
            music.Play();
        }

        /// <summary>ใช้ระดับเสียงจากการตั้งค่า (เรียกทุกครั้งที่ผู้เล่นปรับ)</summary>
        public void Apply()
        {
            music.volume = 0.32f * Settings.MusicVol;
            fx.volume = Settings.SfxVol;
        }

        void Shot(AudioClip c, float v, float pitch = 1f)
        {
            if (fx.volume <= 0f) return;
            fx.pitch = pitch;
            fx.PlayOneShot(c, v);
        }

        public void Blip() => Shot(blip, 0.14f, Random.Range(0.95f, 1.08f));
        public void Select() => Shot(select, 0.4f);
        public void Clue() => Shot(clue, 0.5f);
        public void Heart() => Shot(heart, 0.45f);
        public void Fail() => Shot(fail, 0.45f);

        static float Hz(int midi) => 440f * Mathf.Pow(2f, (midi - 69) / 12f);

        static AudioClip Seq(string name, int[] notes, float noteLen, float decay, float squareMix)
        {
            int per = (int)(noteLen * Rate);
            int total = per * notes.Length + (int)(Rate * 0.5f);
            var data = new float[total];
            for (int n = 0; n < notes.Length; n++)
            {
                float f = Hz(notes[n]);
                int start = n * per;
                for (int i = 0; start + i < total; i++)
                {
                    float t = i / (float)Rate;
                    float env = Mathf.Min(1f, t / 0.004f) * Mathf.Exp(-t / decay);
                    if (env < 0.001f && t > 0.01f) break;
                    float s = Mathf.Sin(2 * Mathf.PI * f * t);
                    data[start + i] += (s * (1 - squareMix) + Mathf.Sign(s) * squareMix * 0.5f) * env * 0.5f;
                }
            }
            var clip = AudioClip.Create(name, total, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>กล่องดนตรีช้า ๆ วนลูป: Am - F - C - G</summary>
        static AudioClip BuildMusic()
        {
            const float bpm = 66f;
            float eighth = 60f / bpm / 2f;
            int[][] chords =
            {
                new[] { 57, 60, 64, 69 }, new[] { 53, 57, 60, 65 },
                new[] { 48, 52, 55, 60 }, new[] { 55, 59, 62, 67 },
            };
            int[] pattern = { 0, 2, 1, 3, 2, 1, 2, 0 };
            int total = (int)(chords.Length * 8 * eighth * Rate);
            var d = new float[total];
            for (int c = 0; c < chords.Length; c++)
                for (int k = 0; k < 8; k++)
                {
                    int start = (int)((c * 8 + k) * eighth * Rate);
                    AddNote(d, start, Hz(chords[c][pattern[k]] + 12), 0.22f, 0.7f);
                    if (k == 0) AddNote(d, start, Hz(chords[c][0] - 12), 0.3f, 2.0f);
                }
            float max = 0.0001f;
            foreach (var s in d) max = Mathf.Max(max, Mathf.Abs(s));
            for (int i = 0; i < d.Length; i++) d[i] = d[i] / max * 0.6f;
            var clip = AudioClip.Create("music_loop", total, 1, Rate, false);
            clip.SetData(d, 0);
            return clip;
        }

        static void AddNote(float[] buf, int start, float freq, float amp, float decay)
        {
            int len = Mathf.Min(buf.Length, (int)(decay * 5f * Rate));
            for (int i = 0; i < len; i++)
            {
                float t = i / (float)Rate;
                float env = Mathf.Min(1f, t / 0.005f) * Mathf.Exp(-t / decay);
                float s = Mathf.Sin(2 * Mathf.PI * freq * t) + 0.25f * Mathf.Sin(4 * Mathf.PI * freq * t);
                buf[(start + i) % buf.Length] += s * env * amp;
            }
        }
    }
}
