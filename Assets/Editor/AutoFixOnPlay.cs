#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad]
public class AutoFixOnPlay
{
    static bool autoFixDone = false;

    static AutoFixOnPlay()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    static void OnPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingEditMode && !autoFixDone)
        {
            FixAllMissingScripts();
            autoFixDone = true;
        }
        if (state == PlayModeStateChange.EnteredEditMode)
        {
            autoFixDone = false;
        }
    }

    [MenuItem("Tools/立即修复场景所有缺失脚本")]
    static void FixAllMissingScriptsMenu()
    {
        FixAllMissingScripts();
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("修复完成", "场景中所有 Missing Script 已自动修复。\n请按 Ctrl+S 保存场景。", "确定");
    }

    static void FixAllMissingScripts()
    {
        int totalFixed = 0;
        GameObject[] roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();

        foreach (GameObject root in roots)
        {
            totalFixed += FixGameObject(root);
        }

        if (totalFixed > 0)
        {
            Debug.Log($"[AutoFixOnPlay] 已自动修复 {totalFixed} 个缺失脚本。正在自动保存场景...");
            EditorSceneManager.SaveOpenScenes();
        }
    }

    static int FixGameObject(GameObject go)
    {
        int count = 0;

        // 处理 Missing Script
        int missingCount = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go);
        if (missingCount > 0)
        {
            MonoScript correctScript = FindMatchingScript(go);
            if (correctScript != null)
            {
                GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
                System.Type scriptType = correctScript.GetClass();
                if (scriptType != null && go.GetComponent(scriptType) == null)
                {
                    go.AddComponent(scriptType);
                    count++;
                    Debug.Log($"[AutoFix] {go.name} -> 添加 {scriptType.Name}");
                }
            }
            else
            {
                GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
                Debug.LogWarning($"[AutoFix] {go.name} -> 移除了 Missing 组件，但无法自动确定脚本类型。请手动检查。");
            }
        }

        // 递归处理子对象
        foreach (Transform child in go.transform)
        {
            count += FixGameObject(child.gameObject);
        }

        return count;
    }

    static MonoScript FindMatchingScript(GameObject go)
    {
        string n = go.name;

        // 精确名称映射
        Dictionary<string, string> map = new Dictionary<string, string>
        {
            {"Canvas", "UIManager"},
            {"Main Camera", "CameraManager"},
            {"AudioManager", "AudioManager"},
            {"EnemyManager", "EnemyManager"},
            {"TowerManager", "TowerManager"},
            {"WaveManager", "WaveManager"},
            {"CoinManager", "CoinManager"},
            {"TowerConfig", "TowerConfig"},
            {"GameSpeedController", "GameSpeedController"},
            {"PauseMenuManager", "PauseMenu"},
            {"VictoryPanel", "VictoryPanel"},
            {"TutorialManager", "TutorialManager"},
            {"FloatingTextManager", "FloatingTextManager"},
            {"LevelSelectManager", "LevelSelectManager"},
            {"SaveManager", "SaveManager"},
            {"RuntimeSceneFixer", "RuntimeSceneFixer"},
            {"SceneBootstrapper", "SceneBootstrapper"},
            {"GlobalInputHandler", "GlobalInputHandler"}
        };

        if (map.ContainsKey(n))
            return FindScript(map[n]);

        if (n.StartsWith("Tower_Base"))
            return FindScript("TowerBase");

        return null;
    }

    static MonoScript FindScript(string className)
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
