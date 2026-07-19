using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Reflection;

/// <summary>
/// 批量 Missing Script 修复工具
/// 一键移除场景中所有对象（包括 Prefab 实例和嵌套子对象）上的 Missing Script 组件。
/// </summary>
public class BulkMissingScriptFixer : EditorWindow
{
    private Vector2 scrollPos;
    private List<string> logMessages = new List<string>();
    private bool includePrefabs = true;
    private bool includeInactive = true;

    [MenuItem("Tools/批量修复所有 Missing Script")]
    static void ShowWindow()
    {
        GetWindow<BulkMissingScriptFixer>("Missing Script 批量修复");
    }

    void OnGUI()
    {
        GUILayout.Label("Missing Script 批量修复工具", EditorStyles.boldLabel);
        GUILayout.Space(10);

        includePrefabs = EditorGUILayout.Toggle("包括 Prefab 实例", includePrefabs);
        includeInactive = EditorGUILayout.Toggle("包括未激活对象", includeInactive);

        GUILayout.Space(10);

        GUI.backgroundColor = new Color(0.8f, 0.3f, 0.3f, 1f);
        if (GUILayout.Button("开始扫描并移除所有 Missing Script", GUILayout.Height(40)))
        {
            FixAllMissingScripts();
        }
        GUI.backgroundColor = Color.white;

        GUILayout.Space(5);
        GUI.backgroundColor = new Color(0.3f, 0.6f, 0.3f, 1f);
        if (GUILayout.Button("仅修复 Canvas 及其子对象", GUILayout.Height(30)))
        {
            FixCanvasOnly();
        }
        GUI.backgroundColor = Color.white;

        GUILayout.Space(5);
        GUI.backgroundColor = new Color(0.3f, 0.5f, 0.6f, 1f);
        if (GUILayout.Button("仅修复 Tower_Base 对象", GUILayout.Height(30)))
        {
            FixTowerBaseOnly();
        }
        GUI.backgroundColor = Color.white;

        GUILayout.Space(10);
        GUILayout.Label("日志:", EditorStyles.boldLabel);

        scrollPos = GUILayout.BeginScrollView(scrollPos, GUILayout.Height(200));
        foreach (var msg in logMessages)
        {
            GUILayout.Label(msg, EditorStyles.wordWrappedLabel);
        }
        GUILayout.EndScrollView();

        GUILayout.Space(5);
        if (GUILayout.Button("清除日志", GUILayout.Height(25)))
        {
            logMessages.Clear();
        }
    }

    void FixAllMissingScripts()
    {
        logMessages.Clear();
        logMessages.Add("开始扫描场景中的所有对象...");

        int totalFixed = 0;
        int objectsChecked = 0;

        // 使用 GameObjectUtility.RemoveMonoBehavioursWithMissingScript 需要 Unity 2021.2+
        // 对于旧版本，使用反射调用
        var removeMethod = typeof(GameObjectUtility).GetMethod(
            "RemoveMonoBehavioursWithMissingScript",
            BindingFlags.Public | BindingFlags.Static);

        if (removeMethod == null)
        {
            logMessages.Add("错误: 当前 Unity 版本不支持自动移除 Missing Script。请手动移除。");
            return;
        }

        GameObject[] allObjects = includeInactive
            ? Resources.FindObjectsOfTypeAll<GameObject>()
            : FindObjectsOfType<GameObject>();

        foreach (GameObject go in allObjects)
        {
            // 跳过 Assets 中的对象（只处理场景中的）
            if (EditorUtility.IsPersistent(go))
                continue;

            objectsChecked++;

            // 检查是否有 Missing Script
            Component[] components = go.GetComponents<Component>();
            bool hasMissing = false;
            foreach (Component c in components)
            {
                if (c == null)
                {
                    hasMissing = true;
                    break;
                }
            }

            if (hasMissing)
            {
                Undo.RecordObject(go, "Remove Missing Scripts");
                removeMethod.Invoke(null, new object[] { go });
                totalFixed++;
                logMessages.Add($"已修复: {GetHierarchyPath(go)}");
            }
        }

        logMessages.Add($"扫描完成。检查了 {objectsChecked} 个对象，修复了 {totalFixed} 个对象。");
        if (totalFixed > 0)
        {
            logMessages.Add("请按 Ctrl+S 保存场景。");
            EditorUtility.DisplayDialog("修复完成", $"已成功移除 {totalFixed} 个对象上的 Missing Script。\n请按 Ctrl+S 保存场景。", "确定");
        }
        else
        {
            logMessages.Add("未找到 Missing Script，场景已干净。");
        }
    }

    void FixCanvasOnly()
    {
        logMessages.Clear();
        var removeMethod = typeof(GameObjectUtility).GetMethod(
            "RemoveMonoBehavioursWithMissingScript",
            BindingFlags.Public | BindingFlags.Static);

        if (removeMethod == null)
        {
            logMessages.Add("错误: Unity 版本不支持自动移除。");
            return;
        }

        Canvas[] canvases = FindObjectsOfType<Canvas>(true);
        int count = 0;
        foreach (Canvas canvas in canvases)
        {
            Undo.RecordObject(canvas.gameObject, "Fix Canvas Missing Scripts");
            removeMethod.Invoke(null, new object[] { canvas.gameObject });
            count++;
            logMessages.Add($"已处理 Canvas: {canvas.name}");

            // 递归处理子对象
            count += FixChildrenRecursive(canvas.transform, removeMethod);
        }

        logMessages.Add($"Canvas 修复完成，共处理 {count} 个对象。");
        EditorUtility.DisplayDialog("Canvas 修复完成", $"已处理 {count} 个对象。请按 Ctrl+S 保存。", "确定");
    }

    void FixTowerBaseOnly()
    {
        logMessages.Clear();
        var removeMethod = typeof(GameObjectUtility).GetMethod(
            "RemoveMonoBehavioursWithMissingScript",
            BindingFlags.Public | BindingFlags.Static);

        if (removeMethod == null)
        {
            logMessages.Add("错误: Unity 版本不支持自动移除。");
            return;
        }

        Transform[] all = FindObjectsOfType<Transform>(true);
        int count = 0;
        foreach (Transform t in all)
        {
            if (t.name.StartsWith("Tower_Base"))
            {
                Undo.RecordObject(t.gameObject, "Fix TowerBase Missing Scripts");
                removeMethod.Invoke(null, new object[] { t.gameObject });
                count++;
                logMessages.Add($"已处理 Tower_Base: {t.name}");

                // 递归处理子对象
                count += FixChildrenRecursive(t, removeMethod);
            }
        }

        logMessages.Add($"Tower_Base 修复完成，共处理 {count} 个对象。");
        EditorUtility.DisplayDialog("Tower_Base 修复完成", $"已处理 {count} 个对象。请按 Ctrl+S 保存。", "确定");
    }

    int FixChildrenRecursive(Transform parent, MethodInfo removeMethod)
    {
        int count = 0;
        foreach (Transform child in parent)
        {
            Component[] components = child.GetComponents<Component>();
            bool hasMissing = false;
            foreach (Component c in components)
            {
                if (c == null)
                {
                    hasMissing = true;
                    break;
                }
            }
            if (hasMissing)
            {
                Undo.RecordObject(child.gameObject, "Remove Missing Scripts");
                removeMethod.Invoke(null, new object[] { child.gameObject });
                count++;
                logMessages.Add($"  已修复子对象: {GetHierarchyPath(child.gameObject)}");
            }
            count += FixChildrenRecursive(child, removeMethod);
        }
        return count;
    }

    string GetHierarchyPath(GameObject go)
    {
        string path = go.name;
        Transform current = go.transform.parent;
        while (current != null)
        {
            path = current.name + "/" + path;
            current = current.parent;
        }
        return path;
    }
}
