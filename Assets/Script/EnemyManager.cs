using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public List<GameObject> prefab = new List<GameObject>();
    public Transform[] path;
    public List<GameObject> enemys = new List<GameObject>();
    private bool isStop = false;
    private bool isSpawning = false;

    private UIManager uiManager;
    private WaveManager waveManager;

    void Start()
    {
        uiManager = GameObject.Find("Canvas")?.GetComponent<UIManager>();
        waveManager = WaveManager.Instance ?? GetComponent<WaveManager>();
        if (waveManager == null)
        {
            waveManager = FindObjectOfType<WaveManager>();
        }
        
        if (!IsPathValid())
        {
            Debug.LogWarning("[EnemyManager] Start: path 无效，尝试从场景中查找路径点");
            FindPathPointsInScene();
        }
        
        if (!IsPathValid())
        {
            Debug.LogWarning("[EnemyManager] Start: 场景中未找到路径点，创建默认路径");
            CreateDefaultPath();
        }
        
        Debug.Log($"[EnemyManager] 路径初始化完成，共 {path.Length} 个路径点");
        
        for (int i = 0; i < prefab.Count; i++)
        {
            Enemy config = prefab[i].GetComponent<Enemy>();
            if (config != null)
            {
                config.id = i;
            }
        }
        
        if (waveManager != null)
        {
            Debug.Log("[EnemyManager] WaveManager 存在，敌人生成由 WaveManager 负责");
        }
        else
        {
            Debug.Log("[EnemyManager] WaveManager 不存在，等待 UIManager 启动敌人生成");
        }
    }
    
    private bool IsPathValid()
    {
        if (path == null || path.Length == 0)
            return false;
        
        for (int i = 0; i < path.Length; i++)
        {
            if (path[i] == null)
            {
                Debug.LogWarning($"[EnemyManager] IsPathValid: 路径点 {i} 为 null");
                return false;
            }
        }
        
        return true;
    }
    
    private void FindPathPointsInScene()
    {
        try
        {
            GameObject[] pathObjects = GameObject.FindGameObjectsWithTag("PathPoint");
            if (pathObjects.Length > 0)
            {
                System.Array.Sort(pathObjects, (a, b) => 
                {
                    int numA = ExtractNumber(a.name);
                    int numB = ExtractNumber(b.name);
                    return numA.CompareTo(numB);
                });
                
                path = new Transform[pathObjects.Length];
                for (int i = 0; i < pathObjects.Length; i++)
                {
                    path[i] = pathObjects[i].transform;
                }
                
                Debug.Log($"[EnemyManager] 从场景中找到 {path.Length} 个路径点");
                return;
            }
        }
        catch (UnityException e)
        {
            Debug.Log($"[EnemyManager] PathPoint tag 未定义，跳过通过 tag 查找: {e.Message}");
        }
        
        Transform[] children = GetComponentsInChildren<Transform>();
        List<Transform> pathPoints = new List<Transform>();
        for (int i = 1; i < children.Length; i++)
        {
            if (children[i].name.StartsWith("PathPoint"))
            {
                pathPoints.Add(children[i]);
            }
        }
        
        if (pathPoints.Count > 0)
        {
            pathPoints.Sort((a, b) => 
            {
                int numA = ExtractNumber(a.name);
                int numB = ExtractNumber(b.name);
                return numA.CompareTo(numB);
            });
            
            path = pathPoints.ToArray();
            Debug.Log($"[EnemyManager] 从子物体中找到 {path.Length} 个路径点");
        }
    }
    
    private int ExtractNumber(string name)
    {
        string numStr = System.Text.RegularExpressions.Regex.Match(name, @"\d+").Value;
        return int.TryParse(numStr, out int num) ? num : 0;
    }

    public IEnumerator Create()
    {
        if (isSpawning)
        {
            Debug.LogWarning("[EnemyManager] Create() 已在运行中，忽略重复调用");
            yield break;
        }
        
        isSpawning = true;
        Debug.Log("[EnemyManager] Create() 协程开始");
        
        while (!isStop)
        {
            if (GameData.enemyCount > 0 && prefab.Count > 0 && IsPathValid())
            {
                GameData.enemyCount--;
                if (uiManager != null)
                {
                    uiManager.UpdateBattleData();
                }
                
                int index = Random.Range(0, prefab.Count);
                GameObject enemy = Instantiate(prefab[index]);
                Enemy enemyConfig = enemy.GetComponent<Enemy>();
                
                enemy.transform.position = path[0].position;
                enemy.transform.eulerAngles = path[0].eulerAngles;
                enemyConfig.SetData(path, this);
                enemys.Add(enemy);
                
                Debug.Log($"[EnemyManager] 生成敌人: {enemy.name}, 剩余敌人: {GameData.enemyCount}");
            }
            else if (prefab.Count == 0)
            {
                Debug.LogWarning("EnemyManager: prefab list is empty! Creating default enemy prefab...");
                CreateDefaultEnemyPrefab();
                yield return new WaitForEndOfFrame();
                continue;
            }
            else if (!IsPathValid())
            {
                Debug.LogWarning("EnemyManager: path is invalid! Creating default path...");
                CreateDefaultPath();
                yield return new WaitForEndOfFrame();
                continue;
            }
            
            if (GameData.enemyCount <= 0)
            {
                break;
            }
            
            yield return new WaitForSecondsRealtime(3f / GameData.gameSpeed);
        }
        
        isSpawning = false;
        Debug.Log("[EnemyManager] Create() 协程结束");
    }

    public void SpawnDefaultEnemy()
    {
        if (prefab.Count == 0)
        {
            CreateDefaultEnemyPrefab();
        }
        
        if (!IsPathValid())
        {
            Debug.LogWarning("[EnemyManager] SpawnDefaultEnemy: path 无效，创建默认路径");
            CreateDefaultPath();
        }
        
        if (!IsPathValid())
        {
            Debug.LogError("[EnemyManager] SpawnDefaultEnemy: path 仍无效，无法生成敌人");
            return;
        }
        
        int index = Random.Range(0, prefab.Count);
        GameObject enemy = Instantiate(prefab[index]);
        Enemy enemyConfig = enemy.GetComponent<Enemy>();
        
        enemy.transform.position = path[0].position;
        enemy.transform.eulerAngles = path[0].eulerAngles;
        enemyConfig.SetData(path, this);
        
        enemys.Add(enemy);
        
        if (uiManager != null)
            uiManager.UpdateBattleData();
    }

    public void Stop()
    {
        isStop = true;
        isSpawning = false;
        StopAllCoroutines();
        
        foreach (GameObject enemy in enemys)
        {
            if (enemy != null)
            {
                Destroy(enemy);
            }
        }
        
        enemys.Clear();
    }

    public void Reset()
    {
        Stop();
        isStop = false;
        isSpawning = false;
        Init();
    }
    
    public void Init()
    {
        if (!IsPathValid())
        {
            Debug.LogWarning("[EnemyManager] Init: path 无效，尝试从场景中查找路径点");
            FindPathPointsInScene();
        }
        
        if (!IsPathValid())
        {
            Debug.LogWarning("[EnemyManager] Init: 场景中未找到路径点，创建默认路径");
            CreateDefaultPath();
        }
        
        Debug.Log($"[EnemyManager] Init 完成，路径点数量: {path.Length}");
    }

    private void CreateDefaultPath()
    {
        // 先检查是否已有路径点子对象，避免重复创建
        List<Transform> existingPoints = new List<Transform>();
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            if (child.name.StartsWith("PathPoint_"))
            {
                existingPoints.Add(child);
            }
        }
        
        if (existingPoints.Count >= 2)
        {
            // 排序已有路径点
            existingPoints.Sort((a, b) =>
            {
                int numA = ExtractNumber(a.name);
                int numB = ExtractNumber(b.name);
                return numA.CompareTo(numB);
            });
            path = existingPoints.ToArray();
            Debug.Log($"[EnemyManager] 复用已有默认路径，共 {path.Length} 个路径点");
            return;
        }
        
        // 清理旧路径点
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.name.StartsWith("PathPoint_"))
            {
                DestroyImmediate(child.gameObject);
            }
        }
        
        List<Transform> pathPoints = new List<Transform>();
        
        Vector3[] positions = {
            new Vector3(-15, 0.5f, -10),
            new Vector3(-5, 0.5f, -10),
            new Vector3(0, 0.5f, 0),
            new Vector3(5, 0.5f, 10),
            new Vector3(15, 0.5f, 10)
        };
        
        for (int i = 0; i < positions.Length; i++)
        {
            GameObject pathPoint = new GameObject($"PathPoint_{i}");
            pathPoint.transform.position = positions[i];
            pathPoint.transform.SetParent(transform);
            
            if (i < positions.Length - 1)
            {
                Vector3 direction = positions[i + 1] - positions[i];
                pathPoint.transform.rotation = Quaternion.LookRotation(direction);
            }
            
            pathPoints.Add(pathPoint.transform);
        }
        
        path = pathPoints.ToArray();
        Debug.Log("[EnemyManager] 创建了默认路径");
    }

    private void CreateDefaultEnemyPrefab()
    {
        GameObject enemyPrefab = new GameObject("DefaultEnemy");
        enemyPrefab.tag = "Enemy";
        
        SphereCollider collider = enemyPrefab.AddComponent<SphereCollider>();
        collider.radius = 0.5f;
        
        MeshFilter meshFilter = enemyPrefab.AddComponent<MeshFilter>();
        meshFilter.mesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
        
        MeshRenderer renderer = enemyPrefab.AddComponent<MeshRenderer>();
        Material material = new Material(Shader.Find("Standard"));
        material.color = new Color(0.9f, 0.1f, 0.1f);
        renderer.material = material;
        
        Rigidbody rb = enemyPrefab.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        
        Enemy enemyComponent = enemyPrefab.AddComponent<Enemy>();
        enemyPrefab.AddComponent<EnemyHealthBar>();
        
        enemyComponent.moving = false;
        
        #if UNITY_EDITOR
        if (!System.IO.Directory.Exists("Assets/Resources"))
        {
            System.IO.Directory.CreateDirectory("Assets/Resources");
        }
        UnityEditor.PrefabUtility.SaveAsPrefabAsset(enemyPrefab, "Assets/Resources/DefaultEnemy.prefab");
        #endif
        
        prefab.Add(enemyPrefab);
        
        Debug.Log("[EnemyManager] 创建了默认敌人预制体");
    }

    private void OnDestroy()
    {
        foreach (GameObject prefabObj in prefab)
        {
            if (prefabObj != null && prefabObj.name == "DefaultEnemy")
            {
                Destroy(prefabObj);
            }
        }
    }
}
