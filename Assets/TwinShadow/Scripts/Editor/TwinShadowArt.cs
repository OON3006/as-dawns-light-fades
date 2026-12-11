using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using AsDawnsLightFades;
using Unity.VectorGraphics;
using Unity.VectorGraphics.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// ภาพทุกชิ้นในเกมเป็นไฟล์ใน Assets/TwinShadow/Resources/Art แก้ได้ด้วยโปรแกรมวาดภาพทั่วไป
/// เกมจะใช้ไฟล์ก่อนเสมอ ถ้าลบไฟล์ทิ้ง เกมจะกลับไปใช้ภาพต้นฉบับที่วาดด้วยโค้ด
/// </summary>
public static class TwinShadowArt
{
    public const string Folder = "Assets/TwinShadow/Resources/" + Art.ArtRoot;
    const string ListFile = "Assets/TwinShadow/ART_LIST.md";
    static readonly string[] Exts = { ".svg", ".png", ".jpg", ".jpeg" };

    static string Header(ArtEntry a) =>
        "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" +
        $"<!-- As Dawn's Light Fades · {a.path} · {a.note}\n" +
        $"     แก้ไขด้วย Inkscape, Illustrator, Figma หรือโปรแกรมที่บันทึก SVG ได้ · คงขนาด viewBox 0 0 {a.w} {a.h} ไว้\n" +
        "     ใช้ภาพ PNG/JPG แทนได้: ลบไฟล์ .svg นี้แล้ววางไฟล์ชื่อเดียวกันลงไป · ลบไฟล์ทิ้งเพื่อกลับไปใช้ภาพต้นฉบับ -->\n";

    /// <summary>ไฟล์ของภาพนี้ที่มีอยู่แล้ว (นามสกุลใดก็ได้) หรือ null</summary>
    static string Existing(ArtEntry a) =>
        Exts.Select(x => $"{Folder}/{a.path}{x}").FirstOrDefault(File.Exists);

    static int Export(bool overwrite)
    {
        int n = 0;
        foreach (var a in Art.Catalog())
        {
            var have = Existing(a);
            if (have != null && !overwrite) continue;
            if (have != null && overwrite && !have.EndsWith(".svg")) AssetDatabase.DeleteAsset(have);
            var file = $"{Folder}/{a.path}.svg";
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            File.WriteAllText(file, Header(a) + a.doc(), new UTF8Encoding(false));
            n++;
        }
        WriteList();
        AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
        Art.ClearCache();
        return n;
    }

    static void WriteList()
    {
        var sb = new StringBuilder();
        sb.AppendLine("# รายการภาพในเกม (Art list)");
        sb.AppendLine();
        sb.AppendLine("ไฟล์ทั้งหมดอยู่ใน `Assets/TwinShadow/Resources/Art/` ดูวิธีแก้ใน `HOW_TO_EDIT_ART.md`");
        sb.AppendLine();
        sb.AppendLine("| ไฟล์ | ขนาด (viewBox) | ใช้ที่ |");
        sb.AppendLine("|---|---|---|");
        foreach (var a in Art.Catalog()) sb.AppendLine($"| `{a.path}` | {a.w}×{a.h} | {a.note} |");
        File.WriteAllText(ListFile, sb.ToString(), new UTF8Encoding(false));
    }

    [MenuItem("As Dawn's Light Fades/Art/Export Missing Art Files")]
    public static void ExportMissing()
    {
        int n = Export(false);
        Debug.Log($"[TS] art: exported {n} missing file(s) to {Folder}");
    }

    [MenuItem("As Dawn's Light Fades/Art/Reset All Art To Original")]
    public static void ResetAll()
    {
        if (!Application.isBatchMode && !EditorUtility.DisplayDialog("Reset all art",
                "เขียนทับภาพทุกไฟล์ด้วยภาพต้นฉบับ? ภาพที่คุณแก้ไว้จะหายทั้งหมด\nOverwrite every art file with the original? Your edits will be lost.",
                "Reset", "Cancel")) return;
        Debug.Log($"[TS] art: reset {Export(true)} file(s)");
    }

    [MenuItem("As Dawn's Light Fades/Art/Open Art Folder")]
    public static void OpenFolder()
    {
        if (!Directory.Exists(Folder)) ExportMissing();
        EditorUtility.RevealInFinder(Folder + "/Characters");
    }

    /// <summary>ตรวจว่าภาพทุกชิ้นโหลดได้ และจำนวนจุดยอดไม่เกินขีดจำกัดของ UI Toolkit</summary>
    [MenuItem("As Dawn's Light Fades/Art/Check Art Files")]
    public static bool Check()
    {
        bool ok = true;
        int files = 0, png = 0, maxV = 0; string maxName = "";
        foreach (var a in Art.Catalog())
        {
            var path = Existing(a);
            if (path == null) { Debug.LogWarning($"[TS] art: no file for {a.path} (uses built-in art)"); continue; }
            files++;
            if (!path.EndsWith(".svg")) { png++; if (AssetDatabase.LoadAssetAtPath<Texture2D>(path) == null) { ok = false; Debug.LogError($"[TS] art: cannot load {path}"); } continue; }
            var vi = AssetDatabase.LoadAssetAtPath<VectorImage>(path);
            if (vi == null) { ok = false; Debug.LogError($"[TS] art: {path} did not import as a VectorImage. Check the SVG and its import settings."); continue; }
            int v = VertexCount(vi);
            if (v > maxV) { maxV = v; maxName = a.path; }
            if (v > 60000) { ok = false; Debug.LogError($"[TS] art: {path} has {v} vertices (limit 65535). Simplify it or raise Step Distance in its import settings."); }
            // ขอบเส้นที่ล้นกรอบทำให้ขนาดต่างไปเล็กน้อยได้ เตือนเฉพาะเมื่อสัดส่วนต่างกันชัดเจน
            if (Mathf.Abs(vi.width / vi.height - a.w / a.h) / (a.w / a.h) > 0.05f)
                Debug.LogWarning($"[TS] art: {path} is {vi.width}x{vi.height}, expected ratio of {a.w}x{a.h}; it will be stretched.");
        }
        Debug.Log($"[TS] art check: {files} files ({png} bitmap), largest {maxName} {maxV} verts, ok={ok}");
        return ok;
    }

    static int VertexCount(VectorImage vi)
    {
        var so = new SerializedObject(vi);
        foreach (var name in new[] { "vertices", "m_Vertices" })
        {
            var p = so.FindProperty(name);
            if (p != null && p.isArray) return p.arraySize;
        }
        return -1;
    }
}

/// <summary>ตั้งค่านำเข้าไฟล์ภาพในโฟลเดอร์ Art ครั้งแรก (หลังจากนั้นปรับใน Inspector ได้เอง)</summary>
class TwinShadowArtImport : AssetPostprocessor
{
    static bool InArt(string p) => p.Replace('\\', '/').StartsWith(TwinShadowArt.Folder + "/");

    void OnPreprocessAsset()
    {
        if (!InArt(assetPath) || !(assetImporter is SVGImporter svg) || !assetImporter.importSettingsMissing) return;
        // ให้ความละเอียดเส้นโค้งเท่ากับภาพที่โค้ดวาด (Art.Build) เทียบกับขนาดภาพ
        float k = 1f;
        try
        {
            var m = Regex.Match(File.ReadAllText(assetPath), @"viewBox\s*=\s*['""]\s*[-\d.]+[\s,]+[-\d.]+[\s,]+([\d.]+)[\s,]+([\d.]+)");
            if (m.Success)
                k = Mathf.Max(float.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture), float.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture)) / 1600f;
        }
        catch { }
        svg.SvgType = SVGType.VectorImage;
        svg.ViewportOptions = ViewportOptions.PreserveViewport;
        svg.AdvancedMode = true;
        svg.StepDistance = 12f * k;
        svg.SamplingStepDistance = 20f;
        svg.MaxCordDeviationEnabled = true;
        svg.MaxCordDeviation = 1.2f * k;
        svg.MaxTangentAngleEnabled = true;
        svg.MaxTangentAngle = 7f;
        svg.GradientResolution = 64;
    }

    void OnPreprocessTexture()
    {
        if (!InArt(assetPath) || !assetImporter.importSettingsMissing) return;
        var t = (TextureImporter)assetImporter;
        t.textureType = TextureImporterType.Default;
        t.npotScale = TextureImporterNPOTScale.None;
        t.mipmapEnabled = false;
        t.alphaIsTransparency = true;
        t.wrapMode = TextureWrapMode.Clamp;
        t.maxTextureSize = 2048;
        t.textureCompression = TextureImporterCompression.CompressedHQ;
    }
}
