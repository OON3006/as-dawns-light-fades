using System;
using System.IO;
using System.Linq;
using System.Reflection;
using AsDawnsLightFades;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using FontAsset = UnityEngine.TextCore.Text.FontAsset;

/// <summary>เมนูและคำสั่ง batchmode: สร้างฉาก ตรวจภาพ และ build เป็น WebGL</summary>
public static class TwinShadowBuild
{
    const string ScenePath = "Assets/TwinShadow/Main.unity";
    static string ProjectDir => Path.GetDirectoryName(Application.dataPath);
    /// <summary>
    /// Unity ตั้งชื่อไฟล์ใน Build/ ตามชื่อโฟลเดอร์ที่ build ลงไป (TwinShadowWebGL.loader.js ฯลฯ) และหน้าเว็บกับลิงก์สาธารณะใช้ชื่อนี้
    /// จึง build ลงโฟลเดอร์ทำงานชื่อเดิมก่อน แล้วคัดลอกไปโฟลเดอร์ปลายทาง (ข้างโฟลเดอร์โปรเจกต์) ทุกโฟลเดอร์ให้เหมือนกัน
    /// </summary>
    static string OutDir => Path.Combine(ProjectDir, "Builds", "TwinShadowWebGL");
    static readonly string[] PublishDirs = { "As Dawn's Light FadesWebGL", "As Dawn's Light FadesWeb" };
    /// <summary>ฉบับสมบูรณ์: ภาพของเจ้าของอยู่ในเกมแล้ว ไม่มีระบบเปลี่ยนภาพ (define TS_FINAL) ไปอยู่โฟลเดอร์แยกของตัวเอง</summary>
    static readonly string[] FinalDirs = { "As Dawn's Light FadesFinal" };

    [MenuItem("As Dawn's Light Fades/Setup Scene")]
    public static void SetupScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cam = new GameObject("Camera").AddComponent<Camera>();
        cam.tag = "MainCamera";
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color32(11, 14, 31, 255);
        new GameObject("Game").AddComponent<GameManager>();
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        Debug.Log("[TS] scene saved: " + ScenePath);
    }

    /// <summary>เปิดตัวจัดข้อความขั้นสูง (ICU + HarfBuzz) ของ UI Toolkit เพื่อให้สระและวรรณยุกต์ไทยวางถูกตำแหน่ง</summary>
    [MenuItem("As Dawn's Light Fades/Enable Advanced Text")]
    public static void EnableAdvancedText()
    {
        bool done = false;
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies().Where(a => a.GetName().Name.Contains("UIElements")))
        {
            Type[] types;
            try { types = asm.GetTypes(); } catch (ReflectionTypeLoadException e) { types = e.Types.Where(t => t != null).ToArray(); }
            foreach (var t in types)
            {
                var p = t.GetProperty("enableAdvancedText", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                if (p == null || !p.CanWrite) continue;
                p.SetValue(null, true);
                Debug.Log($"[TS] advanced text enabled via {t.FullName} -> {p.GetValue(null)}");
                done = true;
            }
        }
        if (!done) Debug.LogWarning("[TS] enableAdvancedText setting not found");
        AssetDatabase.SaveAssets();
    }

    /// <summary>ตรวจว่า SVG ทุกภาพแปลงได้ และขนาดของ VectorImage ตรงกับ viewBox</summary>
    [MenuItem("As Dawn's Light Fades/Probe Art")]
    public static void Probe()
    {
        void Log(string name, Pic p) => Debug.Log(p.tex != null ? $"[TS] {name}: bitmap {p.tex.width}x{p.tex.height}" : $"[TS] {name}: vector {p.img.width}x{p.img.height} viewBox {p.size.x}x{p.size.y} file={p.fromFile} verts={p.verts}{(p.verts > 60000 ? " TOO MANY" : "")}");
        foreach (var h in Story.H) foreach (var e in "nhsyac") Art.Portrait(h, e);
        Log("portrait", Art.Portrait(Story.H[0], 'n'));
        foreach (var h in Story.H) Log("portrait_" + h.id, Art.Portrait(h, 'h'));
        foreach (var loc in Story.LocOrder) { Log("inv_" + loc, Art.Investigation(loc)); Log("loc_" + loc, Art.Location(loc)); }
        for (int i = 0; i < 3; i++) Log("hub" + i, Art.Hub(i));
        Log("hall", Art.Hall());
        Log("night", Art.Night());
        Log("icon", Art.Icon("paper"));
        Log("heart", Art.Heart(true, "#ff0000"));
        foreach (var sp in Story.Spots.Keys) { var r = Art.SpotBounds(sp); if (r.width < 10 || r.height < 10) Debug.LogWarning($"[TS] tiny spot bounds {sp} {r}"); }
        Debug.Log($"[TS] spot c1 bounds {Art.SpotBounds("c1")}");
        var fa = FontAsset.CreateFontAsset(Resources.Load<Font>("Fonts/NotoSansThai-Regular"));
        Debug.Log($"[TS] thai font asset: {(fa != null ? fa.name : "NULL")} glyphs ok={(fa != null && fa.TryAddCharacters("กขคนที่", out _))}");

        int total = 0;
        foreach (var culprit in Story.H.Select(h => h.id))
        {
            var bySpot = new System.Collections.Generic.Dictionary<string, Evidence>();
            var byId = new System.Collections.Generic.Dictionary<string, Evidence>();
            Story.BuildItems(culprit, bySpot, byId);
            int ev = byId.Values.Count(i => i.kind == "ev");
            total += ev;
            Debug.Log($"[TS] culprit {culprit}: spots={bySpot.Count} ev={ev} dec={byId.Values.Count(i => i.kind == "dec")}");
        }
    }

    [MenuItem("As Dawn's Light Fades/Build WebGL")]
    public static void BuildWebGL() => BuildWeb(false);

    /// <summary>build ฉบับสมบูรณ์: ไม่มีปุ่ม "เปลี่ยนภาพในเกม" ไม่แตะโฟลเดอร์เว็บเดิม</summary>
    [MenuItem("As Dawn's Light Fades/Build Final (no image editor)")]
    public static void BuildFinal() => BuildWeb(true);

    static void BuildWeb(bool final)
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);

        PlayerSettings.companyName = "TwinShadow"; // ชื่อภายใน ห้ามเปลี่ยน: เบราว์เซอร์ใช้เป็นที่เก็บเซฟของผู้เล่น
        PlayerSettings.productName = "TwinShadow"; // ชื่อเกมที่แสดงจริงอยู่ใน HudView.GameTitle และ WebPage/index.html
        PlayerSettings.runInBackground = true;
        PlayerSettings.SplashScreen.show = false;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.decompressionFallback = false;
        PlayerSettings.WebGL.dataCaching = false;
        PlayerSettings.WebGL.nameFilesAsHashes = false;
        PlayerSettings.WebGL.showDiagnostics = false;
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
        PlayerSettings.WebGL.template = "APPLICATION:Minimal";
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Medium);
        PlayerSettings.stripEngineCode = true;
        PlayerSettings.SetIl2CppCompilerConfiguration(NamedBuildTarget.WebGL, Il2CppCompilerConfiguration.Master);
        PlayerSettings.SetIl2CppCodeGeneration(NamedBuildTarget.WebGL, Il2CppCodeGeneration.OptimizeSize);
        PlayerSettings.WebGL.debugSymbolMode = WebGLDebugSymbolMode.Off;
        // ไฟล์ .wasm ต้องเล็กกว่า 32 MiB จึงจะเผยแพร่เป็น artifact ได้: ให้คอมไพเลอร์ปรับเพื่อขนาดไฟล์
        var ubs = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("UnityEditor.WebGL.UserBuildSettings")).FirstOrDefault(t => t != null);
        var opt = ubs?.GetProperty("codeOptimization", BindingFlags.Static | BindingFlags.Public);
        if (opt != null)
        {
            opt.SetValue(null, Enum.Parse(opt.PropertyType, Enum.GetNames(opt.PropertyType).Contains("DiskSizeLTO") ? "DiskSizeLTO" : "DiskSize"));
            Debug.Log("[TS] code optimization -> " + opt.GetValue(null));
        }
        else Debug.LogWarning("[TS] WebGL codeOptimization setting not found");

        if (Directory.Exists(OutDir)) Directory.Delete(OutDir, true);
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = OutDir,
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
            extraScriptingDefines = final ? new[] { "TS_FINAL" } : null,
        });
        var s = report.summary;
        Debug.Log($"[TS] build {s.result} size={s.totalSize} errors={s.totalErrors} time={s.totalTime}");
        if (s.result != BuildResult.Succeeded) throw new Exception("WebGL build failed");

        var page = File.ReadAllText(Path.Combine(ProjectDir, "WebPage", "index.html"));
        File.WriteAllText(Path.Combine(OutDir, "index.html"), page.Replace("%NAME%", "TwinShadowWebGL"));
            // แม่แบบของหน้า: หน้าเว็บใช้ไฟล์นี้สร้าง index.html ใหม่ตอนเจ้าของบันทึกภาพเริ่มต้น (ต้องตรงกับ index.html ทุกตัวอักษร)
            File.WriteAllText(Path.Combine(OutDir, "Build", "page.txt"), page.Replace("%NAME%", "TwinShadowWebGL"));
        // โฮสต์ artifact ไม่ให้บริการไฟล์ .data: แปลงเป็นข้อความ base64 ที่หน้าเว็บถอดกลับเอง
        var data = Path.Combine(OutDir, "Build", "TwinShadowWebGL.data");
        var dataB64 = Convert.ToBase64String(File.ReadAllBytes(data));
        File.WriteAllText(data + ".txt", dataB64);
        File.Delete(data);
        // เปิดด้วยการดับเบิลคลิก index.html (file://): เบราว์เซอร์ไม่ให้ fetch ไฟล์ในเครื่อง หน้าเว็บจึงอ่านไฟล์เกมจาก <script> เหล่านี้แทน
        var wasm = Path.Combine(OutDir, "Build", "TwinShadowWebGL.wasm");
        WritePacked(data + ".js", "data", dataB64);
        WritePacked(wasm + ".js", "wasm", Convert.ToBase64String(File.ReadAllBytes(wasm)));
        var tpl = Path.Combine(OutDir, "TemplateData");
        if (Directory.Exists(tpl)) Directory.Delete(tpl, true);
        foreach (var f in Directory.GetFiles(OutDir, "*", SearchOption.AllDirectories))
            Debug.Log($"[TS] out {f.Substring(OutDir.Length)} {new FileInfo(f).Length}");

        foreach (var name in final ? FinalDirs : PublishDirs)
        {
            var dest = Path.Combine(Path.GetDirectoryName(ProjectDir), name);
            if (Directory.Exists(dest)) Directory.Delete(dest, true);
            CopyDir(OutDir, dest);
            Debug.Log($"[TS] copied to {dest}");
        }
    }

    static void CopyDir(string from, string to)
    {
        Directory.CreateDirectory(to);
        foreach (var f in Directory.GetFiles(from)) File.Copy(f, Path.Combine(to, Path.GetFileName(f)), true);
        foreach (var d in Directory.GetDirectories(from)) CopyDir(d, Path.Combine(to, Path.GetFileName(d)));
    }

    /// <summary>บรรจุไฟล์เป็นสคริปต์: (self.TS_files ||= {})[key] = "base64"</summary>
    static void WritePacked(string path, string key, string b64) =>
        File.WriteAllText(path, "(self.TS_files=self.TS_files||{})." + key + "=\"" + b64 + "\";\n");

    /// <summary>เรียกจาก batchmode: ทำทุกขั้นตอนแล้วปิด Editor</summary>
    public static void CI()
    {
        try
        {
            EnableAdvancedText();
            // ไม่เขียนทับฉากที่ผู้ใช้แก้ไว้
            if (!File.Exists(Path.Combine(ProjectDir, ScenePath))) SetupScene();
            TwinShadowArt.ExportMissing();
            if (!TwinShadowArt.Check()) throw new Exception("art check failed");
            Probe();
            if (Environment.GetCommandLineArgs().Contains("-tsProbeOnly")) { EditorApplication.Exit(0); return; }
            BuildWeb(Environment.GetCommandLineArgs().Contains("-tsFinal"));
            EditorApplication.Exit(0);
        }
        catch (Exception e)
        {
            Debug.LogError("[TS] CI failed: " + e);
            EditorApplication.Exit(1);
        }
    }
}
