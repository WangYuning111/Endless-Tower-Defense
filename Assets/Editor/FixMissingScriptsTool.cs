#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class FixMissingScriptsTool : EditorWindow
{
    [MenuItem("Tools/全面修复场景缺失脚本")]
    public static void ShowWindow()
    {
        GetWindow<FixMissingScriptsTool>("修复缺失脚本");
    }

    private Vector2 scrollPos;
    private List<string> fixLog = new List<string>();

    private void OnGUI()
    {
        GUILayout.Label("Unity 场景 Missing Script 修复工具", EditorStyles.boldLabel);
        GUILayout.Label("此工具会遍历场景中所有对象，移除 Missing Script 组件，\n并自动挂载正确的脚本。", EditorStyles.wordWrappedLabel);
        GUILayout.Space(10);

        if (GUILayout.Button("一键修复当前场景所有缺失脚本", GUILayout.Height(40)))
        {
            fixLog.Clear();
            FixScene();
        }

        GUILayout.Space(10);
        GUILayout.Label("修复日志:", EditorStyles.boldLabel);
        scrollPos = GUILayout.BeginScrollView(scrollPos, GUILayout.Height(200));
        foreach (string log in fixLog)
        {
            GUILayout.Label(log);
        }
        GUILayout.EndScrollView();

        GUILayout.Space(10);
        GUILayout.Label("手动修复指南:", EditorStyles.boldLabel);
        GUILayout.Label("1. 在 Hierarchy 中双击黄色警告定位到具体对象", EditorStyles.wordWrappedLabel);
        GUILayout.Label("2. 在 Inspector 中找到 'Missing (Mono Script)' 组件", EditorStyles.wordWrappedLabel);
        GUILayout.Label("3. 右键 -> Remove Component 移除该组件", EditorStyles.wordWrappedLabel);
        GUILayout.Label("4. 从 Project 窗口拖拽正确的 .cs 文件到对象上", EditorStyles.wordWrappedLabel);
    }

    void FixScene()
    {
        int totalFixed = 0;
        int totalRemoved = 0;

        GameObject[] roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (GameObject root in roots)
        {
            int removed, added;
            FixGameObjectRecursive(root, out removed, out added);
            totalRemoved += removed;
            totalFixed += added;
        }

        fixLog.Add($"修复完成: 移除 {totalRemoved} 个 Missing 组件, 添加 {totalFixed} 个正确脚本。");
        fixLog.Add("请保存场景 (Ctrl+S) 以保留更改。");

        EditorUtility.DisplayDialog("修复完成",
            $"共移除 {totalRemoved} 个 Missing 组件\n共添加 {totalFixed} 个正确脚本\n\n请保存场景 (Ctrl+S) 以保留更改。", "确定");

        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
    }

    void FixGameObjectRecursive(GameObject go, out int removedCount, out int addedCount)
    {
        removedCount = 0;
        addedCount = 0;

        // 使用 SerializedObject 安全地移除 Missing Script
        int missingCount = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
        if (missingCount > 0)
        {
            MonoScript correctScript = FindMatchingScript(go);
            if (correctScript != null)
            {
                // 移除 Missing 组件
                GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
                removedCount += missingCount;

                // 添加正确的脚本（如果还没有的话）
                System.Type scriptType = correctScript.GetClass();
                if (scriptType != null && go.GetComponent(scriptType) == null)
                {
                    go.AddComponent(scriptType);
                    addedCount++;
                    fixLog.Add($"[修复] {go.name} -> 移除 Missing, 添加 {scriptType.Name}");
                }
            }
            else
            {
                // 无法匹配，仅移除
                GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
                removedCount += missingCount;
                fixLog.Add($"[警告] {go.name} -> 移除了 {missingCount} 个 Missing 组件，但无法确定正确的脚本。请手动添加。");
            }
        }

        // 递归处理子对象
        foreach (Transform child in go.transform)
        {
            int childRemoved, childAdded;
            FixGameObjectRecursive(child.gameObject, out childRemoved, out childAdded);
            removedCount += childRemoved;
            addedCount += childAdded;
        }
    }

    MonoScript FindMatchingScript(GameObject go)
    {
        string n = go.name;

        // 精确映射表
        Dictionary<string, string> exactMap = new Dictionary<string, string>
        {
            {"Canvas", "UIManager"},
            {"Main Camera", "CameraManager"},
            {"PauseMenu", "PauseMenu"},
            {"PauseMenuManager", "PauseMenu"},
            {"WaveManager", "WaveManager"},
            {"AudioManager", "AudioManager"},
            {"EnemyManager", "EnemyManager"},
            {"TowerManager", "TowerManager"},
            {"LevelSelectManager", "LevelSelectManager"},
            {"VictoryPanel", "VictoryPanel"},
            {"TutorialManager", "TutorialManager"},
            {"SaveManager", "SaveManager"},
            {"FloatingTextManager", "FloatingTextManager"},
            {"GameSpeedController", "GameSpeedController"},
            {"CoinManager", "CoinManager"},
            {"TowerConfig", "TowerConfig"}
        };

        if (exactMap.ContainsKey(n))
            return FindScript(exactMap[n]);

        if (n.StartsWith("Tower_Base"))
            return FindScript("TowerBase");

        // 尝试直接用对象名查找
        return FindScript(n);
    }

    MonoScript FindScript(string className)
    {
        string[] guids = AssetDatabase.FindAssets($"t:MonoScript {className}");
        foreach (string g in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(g);
            MonoScript ms = AssetDatabase.LoadAssetAtPath<MonoScript>(path);
            if (ms != null && ms.GetClass() != null && ms.GetClass().Name == className)
                return ms;
        }
        return null;
    }
}
#endif
