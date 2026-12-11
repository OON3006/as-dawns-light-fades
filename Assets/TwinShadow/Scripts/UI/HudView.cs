using System;
using UnityEngine;
using UnityEngine.UIElements;
using static AsDawnsLightFades.Loc;

namespace AsDawnsLightFades
{
    /// <summary>แถบด้านบน: ชื่อเกม วันและช่วงเวลา ปุ่มสมุดสืบสวน และปุ่มตั้งค่า</summary>
    public class HudView
    {
        public const string GameTitle = "As Dawn's Light Fades";

        readonly UiFactory ui;
        readonly Label logo, when;
        readonly VisualElement pips, notebookBtn, settingsBtn;

        public VisualElement Root { get; }

        public HudView(UiFactory ui, Action openNotebook, Action openSettings)
        {
            this.ui = ui;
            Root = ui.V("hud");
            logo = ui.L(GameTitle, "logo", true);
            Root.Add(logo);
            var box = ui.V("when");
            when = ui.L("", "when-text", true);
            pips = ui.V("pips");
            box.Add(when); box.Add(pips);
            Root.Add(box);
            var buttons = ui.V("hud-btns");
            notebookBtn = ui.B("", null, openNotebook, "btn hud-btn", true);
            settingsBtn = ui.B("", null, openSettings, "btn hud-btn", true);
            buttons.Add(notebookBtn); buttons.Add(settingsBtn);
            Root.Add(buttons);
        }

        public void SetWidth(float w) => Root.style.width = w;

        public void Refresh(GameState s)
        {
            ((Label)settingsBtn[0]).text = T("ตั้งค่า", "Settings");
            pips.Clear();
            if (s == null) when.text = "";
            else if (s.IsMemorialDay) when.text = T("วันพิธีรำลึก", "Memorial day");
            else
            {
                string slot = Story.Slots[s.Slot];
                when.text = T($"วันที่ {s.Day}/{Story.Days} · {slot}", $"Day {s.Day}/{Story.Days} · {slot}");
                for (int i = 0; i < Story.Slots.Length; i++) pips.Add(ui.V(i < s.Slot ? "pip on" : i == s.Slot ? "pip now" : "pip"));
            }
            ((Label)notebookBtn[0]).text = T("สมุดสืบสวน", "Notebook") + $" · {(s != null ? s.Found.Count : 0)}";
            notebookBtn.style.display = s != null ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
