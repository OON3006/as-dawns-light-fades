using System.Collections;
using System.Linq;
using static AsDawnsLightFades.Loc;

namespace AsDawnsLightFades
{
    /// <summary>
    /// ใช้เวลาหนึ่งช่วงกับตัวละครหญิงหนึ่งคน
    /// ลำดับฉาก: e1 → e2 (2 หัวใจ) → e3 ความทรงจำเกี่ยวกับนที (3 หัวใจ) → คำให้การ (4 หัวใจ)
    /// </summary>
    public class RomanceActivity : Activity
    {
        readonly Heroine heroine;

        public RomanceActivity(GameManager game, Heroine heroine) : base(game) => this.heroine = heroine;

        public override void Begin() => game.Run(Play());

        void Gain(int amount)
        {
            State.AddHearts(heroine, amount);
            if (amount > 0)
            {
                Sound.Heart();
                Stage.Toast(Art.Heart(true, heroine.color), T($"ความสนิทกับ{heroine.nick} +{amount}", $"Closeness with {heroine.nick} +{amount}"));
            }
            game.Save();
        }

        IEnumerator Play()
        {
            var h = heroine;
            var s = State;
            game.Mode = GameMode.Talk;
            Stage.SetScene(Art.Location(h.room), Art.TagsFor(h.room));
            Stage.ShowPortrait(h, 'n');
            int stage = s.StageOf(h), hearts = s.HeartsOf(h);

            // ฉากจีบถัดไป ถ้าหัวใจถึงเกณฑ์
            bool eventDone = false;
            if (stage < 3 && (stage == 0 || hearts >= stage + 1))
            {
                eventDone = true;
                var ev = h.EventAt(stage);
                yield return Dialogue.Play(ev.lines, h);
                if (stage == 2 && s.IsCulprit(h) && !string.IsNullOrEmpty(h.tell)) yield return Dialogue.Say(h.tell, h);
                yield return Dialogue.Choose(ev.ch.Select(c => c.text).ToList());
                var ch = ev.ch[Dialogue.LastChoice];
                Gain(ch.gain);
                yield return Dialogue.Play(ch.reply, h);
                s.SetStage(h, stage + 1);
            }

            // คำให้การ: ถ้าจบ e3 แล้วหัวใจถึง 4 เธอจะเล่าต่อทันทีในการพบกันครั้งเดียวกัน
            if (s.StageOf(h) == 3 && s.HeartsOf(h) >= 4 && (!eventDone || stage == 2))
            {
                if (eventDone) yield return Dialogue.Say(T($"~{h.nick}เงียบไปครู่หนึ่ง ก่อนจะตัดสินใจเล่าเรื่องวันนั้นให้ผมฟัง", $"~{h.nick} is quiet for a moment, then decides to tell me about that day."), h);
                bool isCulprit = s.IsCulprit(h);
                yield return Dialogue.Play(isCulprit ? h.cul : h.inn, h);
                var t = Case.StatementOf(h);
                s.Collect(t.id);
                if (!isCulprit) s.MarkCleared(h.id);
                Sound.Clue();
                Stage.Toast(Art.Icon("note"), T("บันทึก" + t.name + "แล้ว", "Recorded: " + t.name));
                s.SetStage(h, 4);
            }
            else if (!eventDone)
            {
                // ยังไม่ถึงเกณฑ์ฉากถัดไป: ใช้เวลาด้วยกันธรรมดา
                yield return Dialogue.Say(T("~ผมใช้เวลาช่วงนี้กับ" + h.nick, "~I spend this time with " + h.nick + "."), h);
                yield return Dialogue.Say(h.hang, h);
                Gain(1);
                if (stage == 3 && s.HeartsOf(h) >= 4)
                    yield return Dialogue.Say(T($"~ดูเหมือน{h.nick}อยากเล่าอะไรบางอย่างให้ฟัง ถ้ามาหาเธออีกครั้ง", $"~It seems {h.nick} wants to tell me something. I should visit her again."), h);
            }
            Stage.HidePortrait();
            game.RefreshHud();
            game.Save();
            yield return game.EndSlot();
        }
    }
}
