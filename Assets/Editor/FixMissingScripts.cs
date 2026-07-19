using UnityEngine;
using UnityEditor;

public class FixMissingScripts : EditorWindow
{
    [MenuItem("Tools/Fix Missing Tower Scripts")]
    public static void ShowWindow()
    {
        GetWindow<FixMissingScripts>("修复丢失脚本");
    }

    void OnGUI()
    {
        GUILayout.Label("修复场景中丢失的脚本引用", EditorStyles.boldLabel);
        GUILayout.Space(10);
        
        if (GUILayout.Button("修复所有Tower_Base对象的丢失脚本"))
        {
            FixTowerBaseScripts();
        }
        
        if (GUILayout.Button("清理所有空的脚本引用"))
        {
            RemoveMissingScripts();
        }
    }

    static void FixTowerBaseScripts()
    {
        GameObject[] towerBases = GameObject.FindObjectsOfType<GameObject>();
        int fixedCount = 0;
        
        foreach (GameObject obj in towerBases)
        {
            if (obj.name.StartsWith("Tower_Base1_1"))
            {
                TowerBase existingTowerBase = obj.GetComponent<TowerBase>();
                if (existingTowerBase == null)
                {
                    obj.AddComponent<TowerBase>();
                    Debug.Log("Added TowerBase component to: " + obj.name);
                    fixedCount++;
                }
            }
        }
        
        Debug.Log("修复完成！共修复了 " + fixedCount + " 个对象");
    }

    static void RemoveMissingScripts()
    {
        int removedCount = 0;
        GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();
        
        foreach (GameObject obj in allObjects)
        {
            Component[] components = obj.GetComponents<Component>();
            foreach (Component component in components)
            {
                if (component == null)
                {
                    GameObjectUtility.RemoveMonoBehavioursWithMissingScript(obj);
                    removedCount++;
                    break;
                }
            }
        }
        
        Debug.Log("清理完成！共清理了 " + removedCount + " 个对象的丢失脚本");
    }
}
