using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UIElements;
using FontAsset = UnityEngine.TextCore.Text.FontAsset;
using static AsDawnsLightFades.Loc;

namespace AsDawnsLightFades
{
    /// <summary>ผู้เล่นกำลังทำอะไรอยู่</summary>
    public enum GameMode { Title, Talk, Choice, Hub, Investigate, Accuse, End }

    /// <summary>
    /// ตัวควบคุมหลักของเกม (MonoBehaviour ตัวเดียวในฉาก ชื่อ GameObject ต้องเป็น "Game" เพราะหน้าเว็บส่งข้อความมาที่ชื่อนี้)
    /// สร้างและถือส่วนประกอบทั้งหมด (composition) แล้วเดินเรื่อง: หน้าแรก → บทนำ → วันละ 3 ช่วง → พิธีรำลึก → ฉากจบ
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        static readonly Color Background = Story.Hex("#0b0e1f");

        // ---------------------------------------------------------------- ส่วนประกอบ
        public GameMode Mode { get; set; } = GameMode.Title;
        public GameState State { get; private set; }
        public CaseFile Case { get; private set; }
        public Player Player { get; } = new Player();
        public SaveSystem Saves { get; } = new SaveSystem(new PlayerPrefsStore());
        public SoundManager Sound { get; private set; }

        public UiFactory Ui { get; private set; }
        public StageView Stage { get; private set; }
        public HudView Hud { get; private set; }
        public DialogueBox Dialogue { get; private set; }
        public TitleScreen Title { get; private set; }
        public VisualElement Dock { get; private set; }

        public NotebookPanel Notebook { get; private set; }
        public AccusationPanel Accusation { get; private set; }
        public EndingPanel Ending { get; private set; }
        public SettingsPanel SettingsPanel { get; private set; }
        public TutorialPanel Tutorial { get; private set; }
        public ArtEditorPanel ArtEditor { get; private set; }

        /// <summary>การสืบสวนล่าสุด (ใช้ตอนวาดใหม่และตอนเปลี่ยนภาษา)</summary>
        public InvestigationActivity CurrentInvestigation { get; set; }

        readonly List<OverlayPanel> panels = new List<OverlayPanel>();
        public bool AnyPanelOpen => panels.Any(p => p.IsOpen);

        PanelSettings panelSettings;
        VisualElement root;
        ScrollView page;
        float dockGridWidth;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern float TS_PixelRatio();
        static float PixelRatio() { float r = TS_PixelRatio(); return r > 0.5f && r < 5f ? r : 1f; }
#else
        static float PixelRatio() => Mathf.Clamp(Screen.dpi > 0 ? Screen.dpi / 96f : 1f, 1f, 3f);
#endif

        static float UiScale() => PixelRatio() * Settings.TextScale;
        public void ApplyUiScale() => panelSettings.scale = UiScale();

        // ================================================================ เริ่มต้น
        void Awake()
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            Application.targetFrameRate = 60;
            Settings.Load();

            if (Camera.main == null)
            {
                var cam = new GameObject("Camera").AddComponent<Camera>();
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = Background;
            }
            Sound = gameObject.AddComponent<SoundManager>();

            var fontRegular = MakeFont("Fonts/NotoSansThai-Regular", "Fonts/Roboto-Regular");
            var fontBold = MakeFont("Fonts/NotoSansThai-Bold", "Fonts/Roboto-Bold");

            panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
            panelSettings.scaleMode = PanelScaleMode.ConstantPixelSize;
            panelSettings.scale = UiScale();
            panelSettings.clearColor = true;
            panelSettings.colorClearValue = Background;
            var ts = ScriptableObject.CreateInstance<PanelTextSettings>();
            ts.defaultFontAsset = fontRegular;
            panelSettings.textSettings = ts;

            var uiGo = new GameObject("UI");
            uiGo.SetActive(false);
            var doc = uiGo.AddComponent<UIDocument>();
            doc.panelSettings = panelSettings;
            uiGo.SetActive(true);
            root = doc.rootVisualElement;
            root.styleSheets.Add(Resources.Load<StyleSheet>("TwinShadow"));
            root.AddToClassList("root");
            root.style.unityFontDefinition = FontDefinition.FromSDFFont(fontRegular);
            root.style.unityTextGenerator = TextGeneratorType.Advanced;

            Ui = new UiFactory(root, fontRegular, fontBold, Sound);
            BuildUi();
        }

        void Start()
        {
            ArtEditorPanel.LoadSaved();
            Title.Show();
        }

        static FontAsset MakeFont(string thai, string latin)
        {
            var main = FontAsset.CreateFontAsset(Resources.Load<Font>(thai));
            var fallback = FontAsset.CreateFontAsset(Resources.Load<Font>(latin));
            if (main != null && fallback != null) main.fallbackFontAssetTable = new List<FontAsset> { fallback };
            return main != null ? main : fallback;
        }

        /// <summary>สร้างทุกหน้าจอ ลำดับการสร้าง = ลำดับการซ้อน (สร้างทีหลังอยู่บนกว่า)</summary>
        void BuildUi()
        {
            page = new ScrollView(ScrollViewMode.Vertical);
            page.AddToClassList("page");
            page.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            page.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            page.mouseWheelScrollSize = 60f;
            root.Add(page);

            Hud = new HudView(Ui, () => Notebook.Open(), () => SettingsPanel.Open());
            page.Add(Hud.Root);
            Stage = new StageView(Ui, () => Dialogue.RequestAdvance());
            page.Add(Stage.Root);
            Dock = Ui.V("dock");
            Dock.RegisterCallback<ClickEvent>(_ => Dialogue.RequestAdvance());
            page.Add(Dock);
            Dialogue = new DialogueBox(this, Ui, Dock, Stage, Sound);

            Notebook = Add(new NotebookPanel(this));
            Accusation = Add(new AccusationPanel(this));
            Ending = Add(new EndingPanel(this));
            Title = new TitleScreen(this, Ui, root);
            // หน้าตั้งค่า บทสอนเล่น และเปลี่ยนภาพต้องเปิดทับหน้าแรกได้ จึงสร้างหลังสุด
            SettingsPanel = Add(new SettingsPanel(this));
            Tutorial = Add(new TutorialPanel(this));
            ArtEditor = Add(new ArtEditorPanel(this));

            root.RegisterCallback<GeometryChangedEvent>(_ => Relayout());
            UiFactory.Center(page.contentContainer, false);
            UiFactory.Center(Title.Scroll.contentContainer, true);
            foreach (var p in panels) UiFactory.Center(p.Overlay.contentContainer, true);
            RefreshHud();
        }

        T Add<T>(T panel) where T : OverlayPanel
        {
            panels.Add(panel);
            return panel;
        }

        /// <summary>เรียก coroutine แบบจับข้อผิดพลาด ถ้ามีปัญหาจะแจ้งบนจอและพากลับหน้าเลือกเส้นทาง แทนที่จะค้าง</summary>
        public void Run(IEnumerator co) => StartCoroutine(Safe(co));

        IEnumerator Safe(IEnumerator co)
        {
            var stack = new Stack<IEnumerator>();
            stack.Push(co);
            while (stack.Count > 0)
            {
                object cur;
                try
                {
                    if (!stack.Peek().MoveNext()) { stack.Pop(); continue; }
                    cur = stack.Peek().Current;
                }
                catch (Exception e)
                {
                    Debug.LogError("[TS] " + e);
                    Mode = GameMode.Hub;
                    if (State != null) Hub();
                    Dock.Insert(0, Ui.L(T("เกิดข้อผิดพลาด: ", "Error: ") + e.Message, "hint warn-text"));
                    yield break;
                }
                if (cur is IEnumerator inner) stack.Push(inner);
                else yield return cur;
            }
        }

        // ================================================================ จัดขนาดตามหน้าจอ
        public void Relayout()
        {
            float w = root.resolvedStyle.width, h = root.resolvedStyle.height;
            if (float.IsNaN(w) || w < 10) return;
            float avail = Mathf.Min(w - 16, 1200);
            float sw = avail;
            if (w > h) sw = Mathf.Clamp((h - 64 - 230 - 40) * 16f / 9f, Mathf.Min(avail, 560), avail);
            Hud.SetWidth(sw);
            Stage.Resize(sw);
            Dock.style.width = sw;

            // จำนวนคอลัมน์ของตารางปุ่มขึ้นกับความกว้าง วาดใหม่เมื่อจอเปลี่ยนขนาดมากพอ
            if (Mathf.Abs(sw - dockGridWidth) > 30f && !Title.IsShown)
            {
                if (Mode == GameMode.Hub && State != null) HubDock();
                else if (Mode == GameMode.Investigate && CurrentInvestigation != null) CurrentInvestigation.Render();
            }
            Ui.RootWidth = w;
            foreach (var p in panels) p.OnResize(w);
            Title.Relayout(w, h);
            // ให้แผ่นกระดาษอยู่กลางจอ (min-height แบบเปอร์เซ็นต์ใช้ไม่ได้ใน ScrollView)
            foreach (var p in panels) p.Overlay.contentContainer.style.minHeight = h;
        }

        /// <summary>ตารางปุ่มในกล่องด้านล่างเวที</summary>
        public VisualElement DockGrid(IList<VisualElement> items)
        {
            dockGridWidth = Stage.Width;
            return Ui.Grid(items, 170f, Stage.Width - 44f, 8f, "grid", "cell-pad");
        }

        public void RefreshHud() => Hud.Refresh(State);

        public void Save() => Saves.Save(State);

        // ================================================================ เดินเรื่อง
        void StartCase(GameState state)
        {
            Player.Disguise();
            State = state;
            Case = new CaseFile(state.CulpritId);
            Title.Hide();
            RefreshHud();
        }

        public IEnumerator NewGame()
        {
            StartCase(GameState.NewCase());
            Save();
            Stage.SetScene(Art.Night());
            yield return Dialogue.Play(Story.Prologue);
            yield return DayIntro();
            Hub();
        }

        public void Resume(GameState saved)
        {
            StartCase(saved);
            if (State.IsMemorialDay) new CeremonyActivity(this).Begin();
            else Hub();
        }

        IEnumerator DayIntro()
        {
            Stage.SetScene(Art.Hub(0), Art.TagsFor("hub"));
            Stage.HidePortrait();
            RefreshHud();
            int left = State.DaysLeft;
            yield return Dialogue.Say(T($"~วันที่ {State.Day} — อีก {left} วันจะถึงพิธีรำลึกของนที",
                                        $"~Day {State.Day}: {left} {(left == 1 ? "day" : "days")} until Nathee's memorial."));
        }

        /// <summary>หน้าเลือกว่าช่วงเวลานี้จะทำอะไร</summary>
        public void Hub()
        {
            Mode = GameMode.Hub;
            Stage.HidePortrait();
            RefreshHud();
            Save();
            Stage.SetScene(Art.Hub(State.Slot), Art.TagsFor("hub"));
            HubDock();
            if (!Settings.TutorialDone) Tutorial.Open();
        }

        void HubDock()
        {
            Dock.Clear();
            Dock.Add(Ui.Row("hub-head",
                Ui.L(T("ช่วงเวลานี้จะทำอะไรดี", "What will you do now?"), "hub-title", true),
                Ui.L(T($"เหลือ {State.PeriodsLeft} ช่วงก่อนพิธีรำลึก", $"{State.PeriodsLeft} periods left before the memorial"), "hub-left")));
            if (State.Day == 1 && State.Slot == 0)
                Dock.Add(Ui.L(T("เลือกได้หนึ่งอย่างต่อช่วงเวลา ดูวิธีเล่นได้ทุกเมื่อที่ปุ่มตั้งค่า",
                                "Pick one thing per time period. You can view the tutorial anytime from Settings."), "hint"));

            Dock.Add(Ui.L(T("สืบสวนที่... (ตรวจได้ 3 จุด)", "Investigate... (3 checks)"), "sec", true));
            var rooms = new List<VisualElement>();
            foreach (var loc in Story.LocOrder)
            {
                int n = Art.SpotsOf(loc).Count(State.HasExamined);
                var b = Ui.B(Story.LocName[loc], T($"ตรวจแล้ว {n}/4", $"Checked {n}/4"), () => new InvestigationActivity(this, loc).Begin(), "btn cell", true);
                if (n == 4) b.AddToClassList("dim");
                rooms.Add(b);
            }
            Dock.Add(DockGrid(rooms));

            Dock.Add(Ui.L(T("ใช้เวลากับ... (เพิ่มความสนิท)", "Spend time with... (grow closer)"), "sec", true));
            var girls = new List<VisualElement>();
            foreach (var h in Story.H)
            {
                var b = Ui.B(h.nick, h.role, () => new RomanceActivity(this, h).Begin(), "btn cell girl", true);
                b.style.borderLeftColor = h.Col;
                b.Add(Ui.HeartsRow(State.HeartsOf(h), h.color));
                girls.Add(b);
            }
            Dock.Add(DockGrid(girls));
        }

        /// <summary>จบช่วงเวลา ถ้าหมดวันจะเล่นฉากกลางคืน แล้วขึ้นวันใหม่หรือไปวันพิธี</summary>
        public IEnumerator EndSlot()
        {
            if (State.NextSlot())
            {
                Stage.SetScene(Art.Hub(2), Art.TagsFor("hub"));
                Stage.HidePortrait();
                yield return Dialogue.Play(Story.Evening[State.Day - 1]);
                State.NextDay();
                Save();
                if (State.IsMemorialDay) { yield return new CeremonyActivity(this).Play(); yield break; }
                yield return DayIntro();
            }
            Hub();
        }

        /// <summary>กลับหน้าแรก save=false ใช้ตอนจบเกม (เซฟถูกลบไปแล้ว ห้ามบันทึกเกมที่จบซ้ำ)</summary>
        public void GoTitle(bool save)
        {
            Player.Disguise();
            if (State == null) return;
            if (save) Save();
            StopAllCoroutines();
            ArtEditor.Close(); // ถ้ามีภาพที่ยังไม่บันทึก หน้านี้จะบันทึกก่อนปิดเอง
            foreach (var p in panels) if (p != ArtEditor) p.Hide();
            Stage.HidePortrait();
            Stage.ClearHotspots();
            Dock.Clear();
            State = null; Case = null; CurrentInvestigation = null;
            RefreshHud();
            Mode = GameMode.Title;
            Title.ShowMenuScreen();
        }

        public void SetLanguage(string lang)
        {
            if (Settings.Lang == lang) return;
            Settings.Lang = lang;
            if (State != null) Case.Rebuild(State.CulpritId);
            RefreshHud();
            if (Title.IsShown) Title.Redraw();
            else if (Mode == GameMode.Hub) Hub();
            else if (Mode == GameMode.Investigate && CurrentInvestigation != null) CurrentInvestigation.OnLanguageChanged();
            foreach (var p in panels) p.OnLanguageChanged();
            Relayout();
        }

        /// <summary>เจ้าของเกมเปลี่ยนหรือคืนค่าภาพ: วาดทุกอย่างที่แสดงอยู่ใหม่</summary>
        public void OnArtChanged()
        {
            Title.RefreshArt();
            Stage.RefreshArt();
            if (ArtEditor.IsOpen) ArtEditor.Redraw();
            if (Notebook.IsOpen && State != null) Notebook.Redraw();
            if (State != null && !Title.IsShown && Mode == GameMode.Hub) Hub();
        }

        // ================================================================ ทุกเฟรม
        void Update()
        {
            float r = UiScale();
            if (Mathf.Abs(panelSettings.scale - r) > 0.01f) panelSettings.scale = r;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (ArtEditor.IsOpen) ArtEditor.Close();
                else if (Tutorial.IsOpen) Tutorial.Close();
                else if (SettingsPanel.IsOpen) SettingsPanel.Close();
                else Notebook.Close();
            }
            bool next = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
            if (Tutorial.IsOpen)
            {
                if (next || Input.GetKeyDown(KeyCode.RightArrow)) Tutorial.Go(1);
                else if (Input.GetKeyDown(KeyCode.LeftArrow)) Tutorial.Go(-1);
            }
            else if (next) Dialogue.RequestAdvance();

            Stage.Tick(Time.time);
        }

        // ================================================================ ข้อความจากหน้าเว็บ (SendMessage)
        public void OnArtEditor(string s) => ArtEditor.OnEditorStatus(s);
        public void OnArtSaved(string r) => ArtEditor.OnSaved(r);
        public void OnArtImage(string msg) => ArtEditor.OnImage(msg);

        // ================================================================ สำหรับทดสอบอัตโนมัติ
        void DebugStart()
        {
            if (State == null) StartCase(GameState.NewCase());
            StopAllCoroutines();
            foreach (var p in panels) p.Hide();
        }

        /// <summary>ทดสอบฉากจบ: "win" ได้หลักฐานจริงครบ, "mix" มีหลักฐานลวงปน, อย่างอื่นไม่มีหลักฐาน แล้วข้ามไปวันพิธี</summary>
        public void DbgCeremony(string how)
        {
            DebugStart();
            var ids = new List<string>();
            if (how == "win" || how == "mix") ids.AddRange(Case.All.Where(i => i.PointsToCulprit).Take(how == "win" ? 10 : 6).Select(i => i.id));
            if (how == "mix") ids.AddRange(Case.All.Where(i => i.IsDecoy).Take(4).Select(i => i.id));
            State.DebugSetFound(ids);
            State.DebugJumpTo(Story.Days + 1, 0);
            Debug.Log("[TS] jump to ceremony, culprit=" + State.CulpritId);
            new CeremonyActivity(this).Begin();
        }

        /// <summary>ทดสอบฉากจีบ: "id,stage,hearts,culprit(0/1),day" แล้วเล่นฉากนั้นในช่วงเย็น (ต่อด้วยฉากกลางคืนของวันนั้น)</summary>
        public void DbgRomance(string arg)
        {
            var a = arg.Split(',');
            DebugStart();
            var h = Story.H.First(x => x.id == a[0]);
            State.DebugSetHeroine(h, int.Parse(a[1]), int.Parse(a[2]));
            if (a.Length > 3 && a[3] == "1") State.DebugSetCulprit(h.id);
            State.DebugJumpTo(a.Length > 4 ? int.Parse(a[4]) : State.Day, Story.Slots.Length - 1);
            Case = new CaseFile(State.CulpritId);
            RefreshHud();
            new RomanceActivity(this, h).Begin();
        }

        public void DbgLang(string l) => SetLanguage(l);

        public void Dbg(string _) => Debug.Log("[TS] " + DebugState() + (State != null ? " found=[" + string.Join(",", State.Found) + "]" : ""));

        public string DebugState() => State == null ? "none" : $"culprit={State.CulpritId} day={State.Day} slot={State.Slot} found={State.Found.Count} mode={Mode} lang={Settings.Lang}";
    }
}
