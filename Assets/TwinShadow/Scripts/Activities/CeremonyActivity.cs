using System.Collections;
using System.Collections.Generic;
using System.Linq;
using static AsDawnsLightFades.Loc;

namespace AsDawnsLightFades
{
    /// <summary>วันพิธีรำลึก: นาวาเปิดเผยตัว กล่าวหาคนร้าย และพาไปสู่ฉากจบหนึ่งในสามแบบ</summary>
    public class CeremonyActivity : Activity
    {
        public CeremonyActivity(GameManager game) : base(game) { }

        public override void Begin() => game.Run(Play());

        public IEnumerator Play()
        {
            game.RefreshHud();
            Stage.HidePortrait();
            Stage.SetScene(Art.Hall());
            game.Player.RevealTrueName();
            yield return Dialogue.Play(Story.Ceremony);
            game.Accusation.Begin(this);
        }

        /// <summary>ผลของข้อกล่าวหา picks = null คือยอมรับว่าหลักฐานไม่พอ</summary>
        public IEnumerator Resolve(Heroine suspect, List<string> picks)
        {
            game.Mode = GameMode.Talk;
            var c = State.Culprit;
            Stage.SetScene(Art.Hall());
            bool rightPerson = suspect.id == c.id;
            bool goodEvidence = picks != null && picks.Count == Story.Need && picks.All(id => Case.Get(id).PointsToCulprit);
            string title, summary;
            string accuse = T(">คนที่ทำให้นทีต้องจากไป คือ", ">The one who drove Nathee away is ");
            if (!rightPerson)
            {
                Stage.ShowPortrait(suspect, 'a');
                yield return Dialogue.Play(En
                    ? new[]
                    {
                        accuse + suspect.nick + ".", "aWhat are you talking about?! I didn't do it!", "sWhy... why does it have to be me too?",
                        "~A murmur sweeps through the hall. My accusation collapses in front of everyone.", $"~Further back, {c.nick} stands perfectly still. The corner of her mouth lifts, just slightly.",
                    }
                    : new[]
                    {
                        accuse + suspect.nick, "aนายพูดอะไรของนาย! ฉันไม่ได้ทำ!", "sทำไม... ทำไมต้องเป็นฉันอีกคน",
                        "~เสียงฮือฮาดังไปทั่วหอประชุม ข้อกล่าวหาของผมพังลงต่อหน้าทุกคน", $"~ไกลออกไป {c.nick}ยืนนิ่ง มุมปากของเธอยกขึ้นเพียงนิดเดียว",
                    }, suspect);
                Sound.Fail();
                title = T("BAD END — เงาที่ยังลอยนวล", "BAD END — The Shadow Walks Free");
                summary = T("ผมกล่าวหาคนบริสุทธิ์ และทำให้เธอเจ็บแบบเดียวกับที่นทีเคยเจ็บ ส่วนคนที่ทำจริงยังยิ้มอยู่ในฝูงชน",
                            "I accused an innocent girl and hurt her the same way Nathee was hurt. The real culprit is still smiling in the crowd.");
            }
            else if (!goodEvidence)
            {
                Stage.ShowPortrait(c, 'c');
                yield return Dialogue.Play(En
                    ? new[]
                    {
                        accuse + c.nick + ".", "cThat's all the evidence you have?", "cYou're framing me, just like everyone did to your brother.",
                        "~The teachers ask me to step down from the stage. I know it was her, but no one believes me... just like no one believed Nathee.",
                    }
                    : new[]
                    {
                        accuse + c.nick, "cหลักฐานแค่นี้น่ะเหรอ", "cนายกำลังใส่ร้ายฉัน เหมือนที่ทุกคนเคยทำกับน้องชายนายเลยนะ",
                        "~ครูเชิญผมลงจากเวที ผมรู้ว่าเป็นเธอ แต่ไม่มีใครเชื่อผม... เหมือนที่ไม่มีใครเชื่อนที",
                    }, c);
                Sound.Fail();
                title = T("BAD END — ความจริงที่ไม่มีใครเชื่อ", "BAD END — A Truth No One Believes");
                summary = picks != null
                    ? T("ผมชี้ถูกคน แต่หลักฐานบางชิ้นไม่เกี่ยวข้องกับเธอ ข้อกล่าวหาจึงล้มทั้งหมด", "I named the right person, but some of my evidence had nothing to do with her, so the whole accusation fell apart.")
                    : T($"ผมชี้ถูกคน แต่หลักฐานไม่ถึง {Story.Need} ชิ้น ข้อกล่าวหาจึงไม่มีน้ำหนัก", $"I named the right person, but I had fewer than {Story.Need} pieces of evidence, so no one took it seriously.");
            }
            else
            {
                Stage.ShowPortrait(c, 'n');
                var names = picks.Select(id => Case.Get(id).name).ToList();
                var lines = new List<string>
                {
                    accuse + c.nick + (En ? "." : ""), T("~ผมวางหลักฐานลงบนโต๊ะทีละชิ้น", "~I lay the evidence on the table, one piece at a time."),
                    "~" + string.Join(" · ", names.Take(4)), "~" + string.Join(" · ", names.Skip(4)), "c...",
                };
                lines.AddRange(c.confess);
                lines.Add(T("~หอประชุมเงียบงัน ความจริงที่ถูกฝังไว้สามเดือน ถูกขุดขึ้นมาในที่สุด", "~The hall falls silent. A truth buried for three months has finally been dug up."));
                yield return Dialogue.Play(lines, c);
                // นาวาเลือกว่าจะจัดการกับคนร้ายอย่างไร
                yield return Dialogue.Choose(Story.AfterChoices, T("ผมจะทำอย่างไรกับเธอ", "What will I do about her?"));
                yield return Dialogue.Play(Story.After(Dialogue.LastChoice, c.nick), c);
                Stage.HidePortrait();
                yield return Dialogue.Play(Story.Letter);
                Sound.Clue();
                title = T("TRUE END — ความจริงของนที", "TRUE END — Nathee's Truth");
                summary = T("ชื่อของนทีถูกล้างมลทินต่อหน้าทุกคน โรงเรียนเปิดการสอบสวนใหม่ และความจริงไม่ถูกเรียกว่า “ปัญหาส่วนตัว” อีกต่อไป",
                            "Nathee's name is cleared in front of everyone. The school reopens the investigation, and the truth is no longer called a “personal problem”.");
            }
            Stage.HidePortrait();
            game.Ending.Show(title, summary, rightPerson && goodEvidence);
        }
    }
}
