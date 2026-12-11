using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;
using static AsDawnsLightFades.Loc;

namespace AsDawnsLightFades
{
    /// <summary>กล่องบทพูดใต้เวที: พิมพ์ข้อความทีละตัว แสดงป้ายชื่อผู้พูด และให้เลือกคำตอบ</summary>
    public class DialogueBox
    {
        readonly GameManager game;
        readonly UiFactory ui;
        readonly VisualElement dock;
        readonly StageView stage;
        readonly SoundManager sound;
        bool advanceRequested;

        /// <summary>ตัวเลือกล่าสุดที่ผู้เล่นกด (-1 = ยังไม่ได้เลือก)</summary>
        public int LastChoice { get; private set; } = -1;

        public DialogueBox(GameManager game, UiFactory ui, VisualElement dock, StageView stage, SoundManager sound)
        {
            this.game = game; this.ui = ui; this.dock = dock; this.stage = stage; this.sound = sound;
        }

        /// <summary>ผู้เล่นแตะหรือกดปุ่มเพื่ออ่านต่อ</summary>
        public void RequestAdvance()
        {
            if (game.Mode != GameMode.Talk || ui.ActedThisFrame || game.AnyPanelOpen) return;
            advanceRequested = true;
        }

        /// <summary>แสดงบทพูดหนึ่งบรรทัด แล้วรอให้ผู้เล่นอ่านต่อ</summary>
        public IEnumerator Say(string line, Heroine h = null)
        {
            char code = line[0];
            string text = line.Substring(1);
            game.Mode = GameMode.Talk;
            dock.Clear();

            // ผู้พูดเป็นได้ทั้ง Player และ Heroine: ใช้ชนิดแม่ Character แล้วให้แต่ละคลาสบอกชื่อของตัวเอง
            Character speaker = code == '>' ? game.Player : code != '~' ? h : null;
            if (speaker is Heroine her) stage.SetExpression(her, code);
            if (speaker != null)
            {
                var n = ui.L(speaker.DisplayName, "name", true);
                n.style.backgroundColor = speaker.Col;
                dock.Add(n);
            }
            var p = ui.L("", code == '~' ? "text narr" : "text");
            dock.Add(p);
            var next = ui.L(T("แตะเพื่ออ่านต่อ »", "Tap to continue »"), "next", true);
            next.visible = false;
            dock.Add(next);

            int[] idx = StringInfo.ParseCombiningCharacters(text);
            advanceRequested = false;

            float t = 0; int shown = 0;
            while (shown < idx.Length)
            {
                float delay = Settings.CharDelay;
                if (advanceRequested || delay <= 0f) { advanceRequested = false; break; }
                t += Time.deltaTime;
                int want = Mathf.Min(idx.Length, (int)(t / delay) + 1);
                if (want != shown)
                {
                    shown = want;
                    p.text = text.Substring(0, shown < idx.Length ? idx[shown] : text.Length);
                    if (shown % 5 == 0) sound.Blip();
                }
                yield return null;
            }
            p.text = text;
            next.visible = true;
            while (!advanceRequested) yield return null;
            advanceRequested = false;
        }

        public IEnumerator Play(IEnumerable<string> lines, Heroine h = null)
        {
            foreach (var l in lines) yield return Say(l, h);
        }

        /// <summary>แสดงตัวเลือก แล้วรอจนผู้เล่นเลือก (ผลอยู่ใน LastChoice)</summary>
        public IEnumerator Choose(IList<string> opts, string head = null)
        {
            game.Mode = GameMode.Choice;
            dock.Clear();
            dock.Add(ui.L(head ?? T("เลือกคำตอบ", "Choose your reply"), "sec", true));
            LastChoice = -1;
            for (int i = 0; i < opts.Count; i++)
            {
                int k = i;
                dock.Add(ui.B(opts[i], null, () => LastChoice = k, "btn choice"));
            }
            while (LastChoice < 0) yield return null;
        }
    }
}
