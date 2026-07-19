using UnityEngine;
using UnityEditor;

public class FixMissingTowerBase : Editor
{
    [MenuItem("Tools/Fix Missing TowerBase Scripts")]
    static void FixMissingScripts()
    {
        GameObject[] allObjects = FindObjectsOfType<GameObject>();
        
        int fixedCount = 0;
        foreach (GameObject obj in allObjects)
        {
            if (obj.name.StartsWith("Tower_Base"))
            {
                Component[] components = obj.GetComponents<Component>();
                foreach (Component comp in components)
                {
                    if (comp == null)
                    {
                        TowerBase existing = obj.GetComponent<TowerBase>();
                        if (existing == null)
                        {
                            obj.AddComponent<TowerBase>();
                            fixedCount++;
                            Debug.Log("Fixed missing TowerBase on: " + obj.name);
                        }
                        break;
                    }
                }
            }
        }
        
        Debug.Log("Fixed " + fixedCount + " Tower_Base objects");
    }
}
