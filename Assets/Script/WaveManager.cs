using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class WaveData
{
    public int enemyCount = 5;
    public float spawnInterval = 2f;
    public float delayAfterWave = 5f;
    public List<GameObject> enemyPrefabs;
}

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    public List<WaveData> waves;
    public Text waveText;
    public Text nextWaveTimerText;
    
    private EnemyManager enemyManager;
    private int currentWave = 0;
    private bool isSpawning = false;
    private bool isWaitingForNextWave = false;
    private float nextWaveTimer = 0f;
    private int totalEnemiesSpawned = 0;
    private int enemiesInCurrentWave = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        enemyManager = GetComponent<EnemyManager>();
        if (enemyManager == null)
        {
            enemyManager = FindObjectOfType<EnemyManager>();
        }
        
        if (waves == null || waves.Count == 0)
        {
            GenerateDefaultWaves();
        }
        
        if (nextWaveTimerText != null)
            nextWaveTimerText.gameObject.SetActive(false);
    }

    public void StartWaveSystem()
    {
        Debug.Log($"[WaveManager] StartWaveSystem 被调用. this.enabled={this.enabled}, this.gameObject.active={this.gameObject.activeSelf}");
        
        if (waves == null || waves.Count == 0)
        {
            Debug.Log("[WaveManager] waves 为空，生成默认波次");
            GenerateDefaultWaves();
        }
        
        if (enemyManager == null)
        {
            enemyManager = GetComponent<EnemyManager>();
            if (enemyManager == null)
            {
                enemyManager = FindObjectOfType<EnemyManager>();
            }
        }
        
        Debug.Log($"[WaveManager] StartWaveSystem 准备启动. waves.Count={waves?.Count}, enemyManager={(enemyManager != null ? "OK" : "NULL")}, GameData.enemyCount={GameData.enemyCount}, Time.timeScale={Time.timeScale}");
        
        if (enemyManager != null)
        {
            Debug.Log($"[WaveManager] enemyManager.path.Length={enemyManager.path?.Length ?? 0}");
        }
        
        StartCoroutine(WaveSequence());
    }

    public void ResetWave()
    {
        StopAllCoroutines();
        currentWave = 0;
        isSpawning = false;
        isWaitingForNextWave = false;
        nextWaveTimer = 0f;
        totalEnemiesSpawned = 0;
        enemiesInCurrentWave = 0;
        
        if (enemyManager == null)
        {
            enemyManager = GetComponent<EnemyManager>();
            if (enemyManager == null)
            {
                enemyManager = FindObjectOfType<EnemyManager>();
            }
        }
        
        if (waves == null || waves.Count == 0)
        {
            GenerateDefaultWaves();
        }
        
        if (waveText != null)
            waveText.text = "波次 0/" + waves.Count;
        if (nextWaveTimerText != null)
            nextWaveTimerText.gameObject.SetActive(false);
        
        Debug.Log($"[WaveManager] 波次已重置. waves.Count={waves.Count}, enemyManager={(enemyManager != null ? "OK" : "NULL")}");
    }

    private IEnumerator WaveSequence()
    {
        Debug.Log($"[WaveManager] WaveSequence 开始. currentWave={currentWave}, waves.Count={waves.Count}, Time.timeScale={Time.timeScale}");
        while (currentWave < waves.Count)
        {
            yield return StartCoroutine(SpawnWave(waves[currentWave]));
            
            currentWave++;
            
            if (currentWave < waves.Count)
            {
                isWaitingForNextWave = true;
                nextWaveTimer = waves[currentWave - 1].delayAfterWave;
                if (nextWaveTimerText != null)
                    nextWaveTimerText.gameObject.SetActive(true);
                
                while (nextWaveTimer > 0)
                {
                    nextWaveTimer -= Time.unscaledDeltaTime;
                    if (nextWaveTimerText != null)
                        nextWaveTimerText.text = $"下一波: {Mathf.Ceil(nextWaveTimer)}s";
                    yield return null;
                }
                
                isWaitingForNextWave = false;
                if (nextWaveTimerText != null)
                    nextWaveTimerText.gameObject.SetActive(false);
            }
        }
        
        Debug.Log("[WaveManager] 所有波次完成");
    }

    private IEnumerator SpawnWave(WaveData waveData)
    {
        isSpawning = true;
        enemiesInCurrentWave = 0;
        
        if (waveText != null)
        {
            waveText.text = $"第 {currentWave + 1} 波";
            waveText.gameObject.SetActive(true);
        }
        
        Debug.Log($"[WaveManager] 波次 {currentWave + 1} 开始！敌人数量: {waveData.enemyCount}, GameData.enemyCount={GameData.enemyCount}, Time.timeScale={Time.timeScale}");

        for (int i = 0; i < waveData.enemyCount; i++)
        {
            if (GameData.enemyCount <= 0)
            {
                Debug.Log($"[WaveManager] GameData.enemyCount<=0, 停止生成. i={i}");
                break;
            }
            
            SpawnEnemy(waveData);
            enemiesInCurrentWave++;
            totalEnemiesSpawned++;
            
            yield return new WaitForSecondsRealtime(waveData.spawnInterval);
        }
        
        if (waveText != null)
        {
            waveText.gameObject.SetActive(false);
        }
        
        isSpawning = false;
    }

    private void SpawnEnemy(WaveData waveData)
    {
        if (GameData.enemyCount <= 0)
        {
            Debug.Log("[WaveManager] SpawnEnemy: enemyCount<=0, 跳过");
            return;
        }
        
        if (enemyManager == null)
        {
            enemyManager = GetComponent<EnemyManager>();
            if (enemyManager == null)
            {
                enemyManager = FindObjectOfType<EnemyManager>();
            }
            Debug.Log($"[WaveManager] SpawnEnemy: 重新获取 enemyManager = {(enemyManager != null ? "OK" : "NULL")}");
        }
        
        if (enemyManager == null)
        {
            Debug.LogError("[WaveManager] SpawnEnemy: enemyManager 为 NULL，无法生成敌人！");
            return;
        }
        
        GameData.enemyCount--;
        
        if (waveData.enemyPrefabs != null && waveData.enemyPrefabs.Count > 0)
        {
            int index = Random.Range(0, waveData.enemyPrefabs.Count);
            GameObject enemy = Instantiate(waveData.enemyPrefabs[index]);
            Enemy enemyConfig = enemy.GetComponent<Enemy>();
            
            if (enemyManager.path != null && enemyManager.path.Length > 0 && enemyManager.path[0] != null)
            {
                enemy.transform.position = enemyManager.path[0].position;
                enemy.transform.eulerAngles = enemyManager.path[0].eulerAngles;
                enemyConfig.SetData(enemyManager.path, enemyManager);
            }
            else
            {
                Debug.LogWarning("[WaveManager] SpawnEnemy: enemyManager.path 无效，使用 SpawnDefaultEnemy");
                Destroy(enemy);
                enemyManager.SpawnDefaultEnemy();
                return;
            }
            
            enemyManager.enemys.Add(enemy);
            
            UIManager ui = FindObjectOfType<UIManager>();
            if (ui != null)
                ui.UpdateBattleData();
        }
        else
        {
            enemyManager.SpawnDefaultEnemy();
        }
        
        Debug.Log($"[WaveManager] 敌人已生成. 剩余enemyCount={GameData.enemyCount}, enemys.Count={enemyManager.enemys.Count}");
    }

    private void GenerateDefaultWaves()
    {
        waves = new List<WaveData>();
        
        int totalEnemies = GameData.allEnemyCount;
        int waveCount = Mathf.Clamp(Mathf.CeilToInt(Mathf.Sqrt(totalEnemies / 5f)), 3, 8);
        int enemiesPerWave = Mathf.CeilToInt((float)totalEnemies / waveCount);
        
        for (int i = 0; i < waveCount; i++)
        {
            WaveData wave = new WaveData();
            wave.enemyCount = enemiesPerWave;
            wave.spawnInterval = Mathf.Max(1f, 3f - i * 0.2f);
            wave.delayAfterWave = Mathf.Max(3f, 8f - i * 0.5f);
            
            waves.Add(wave);
        }
        
        waves[waves.Count - 1].enemyCount += totalEnemies % waveCount;
        
        Debug.Log($"[WaveManager] 自动生成 {waveCount} 个波次");
    }

    public void OnEnemyKilled()
    {
        enemiesInCurrentWave--;
    }

    public int CurrentWave => currentWave + 1;
    public int TotalWaves => waves.Count;
    public bool IsSpawning => isSpawning;
    public bool IsWaitingForNextWave => isWaitingForNextWave;
    public bool AllWavesComplete => currentWave >= waves.Count && !isSpawning;
}
