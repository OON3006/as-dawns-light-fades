using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// กด Play ในเอดิเตอร์แล้วเริ่มเกมจากฉาก Main.unity เสมอ ไม่ว่าตอนนั้นเปิดฉากไหนอยู่
/// และตอนเปิดโปรเจกต์ ถ้า Unity เปิดฉากว่าง (Untitled) มา ให้เปิดฉาก Main แทน
/// (เกิดเมื่อย้ายโฟลเดอร์โปรเจกต์ หรือดาวน์โหลดจาก GitHub ซึ่งไม่มีโฟลเดอร์ Library)
/// </summary>
[InitializeOnLoad]
public static class PlayFromMainScene
{
    const string MainScene = "Assets/TwinShadow/Main.unity";
    const string OpenedKey = "AsDawnsLightFades.MainSceneOpened";

    static PlayFromMainScene() => EditorApplication.delayCall += Apply;

    public static void Apply()
    {
        var scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(MainScene);
        if (scene == null) return;
        if (EditorSceneManager.playModeStartScene != scene)
        {
            EditorSceneManager.playModeStartScene = scene;
            Debug.Log("[TS] Play starts from " + MainScene);
        }
        OpenMainIfUntitled();
    }

    /// <summary>เปิดฉาก Main แทนฉากว่าง ครั้งเดียวต่อการเปิด Unity และไม่ทับงานที่ยังไม่ได้บันทึก</summary>
    static void OpenMainIfUntitled()
    {
        if (Application.isBatchMode || EditorApplication.isPlayingOrWillChangePlaymode || SessionState.GetBool(OpenedKey, false)) return;
        SessionState.SetBool(OpenedKey, true);
        var active = EditorSceneManager.GetActiveScene();
        if (EditorSceneManager.sceneCount == 1 && string.IsNullOrEmpty(active.path) && !active.isDirty)
            EditorSceneManager.OpenScene(MainScene);
    }
}
