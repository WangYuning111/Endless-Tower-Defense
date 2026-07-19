using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private Transform mainPage;
    private Button startGameButton;
    private Button setingButton;
    private Button quitButton;
    private Button[] towerButtons;
    private Button lastClick;
    private Button btn_Pause;
    public Sprite pauseSprite;
    public Sprite continueSprite;

    private Transform battlePage;
    private Transform gameTips;
    private Text gameTipsText;

    private Text homeHP;
    private Text homeHPMax;
    private Slider homeHPSlider;
    private Text killText;
    private Text coinsText;
    private Text enemyCountText;
    private Text timeText;
    private Text waveText;
    private Text nextWaveTimerText;
    private Text speedText;

    private Transform failPage;
    private Button returnButton;

    private Transform victoryPage;
    private Text victoryScoreText;
    private Text victoryTimeText;
    private Text victoryKillsText;
    private Text victoryHPText;
    private Text victoryRewardText;
    private Image[] starImages;
    private Button victoryNextButton;
    private Button victoryRestartButton;
    private Button victoryMenuButton;

    private TowerManager towerManager;

    void Start()
    {
        EnsureFloatingTextManager();
        
        towerManager = GameObject.Find("TowerManager")?.GetComponent<TowerManager>();
        
        battlePage = transform.Find("BattlePage");
        mainPage = transform.Find("MainPage");
        
        if (GameData.EnterGameDirectly)
        {
            GameData.EnterGameDirectly = false;
            
            if (battlePage != null)
                battlePage.gameObject.SetActive(true);
            if (mainPage != null)
                mainPage.gameObject.SetActive(false);
            
            UpdateBattleData();
            
            StartDirectGame();
            
            if (Camera.main != null)
            {
                CameraManager cam = Camera.main.GetComponent<CameraManager>();
                if (cam != null)
                    cam.GameStart();
            }
            
            return;
        }
        
        if (towerManager != null)
            towerManager.enabled = false;
        
        if (battlePage != null)
        {
            gameTips = battlePage.Find("GameTips");
            gameTipsText = gameTips?.Find("Text")?.GetComponent<Text>();
            
            homeHP = battlePage.Find("HomeHP/Text")?.GetComponent<Text>();
            homeHPMax = battlePage.Find("HomeHP/TextMax")?.GetComponent<Text>();
            homeHPSlider = battlePage.Find("HomeHP/Slider")?.GetComponent<Slider>();
            killText = battlePage.Find("Kill/Text")?.GetComponent<Text>();
            coinsText = battlePage.Find("Coins/Text")?.GetComponent<Text>();
            enemyCountText = battlePage.Find("EnemyCount/Text")?.GetComponent<Text>();
            timeText = battlePage.Find("Time")?.GetComponent<Text>();
            
            waveText = battlePage.Find("WaveText")?.GetComponent<Text>();
            nextWaveTimerText = battlePage.Find("NextWaveTimer")?.GetComponent<Text>();
            speedText = battlePage.Find("SpeedText")?.GetComponent<Text>();
        }

        if (mainPage != null)
        {
            startGameButton = mainPage.Find("Btn_Start")?.GetComponent<Button>();
            setingButton = mainPage.Find("Btn_Settings")?.GetComponent<Button>();
            quitButton = mainPage.Find("Btn_Quit")?.GetComponent<Button>();

            if (startGameButton != null)
                startGameButton.onClick.AddListener(OnStartGameButtonClick);
            if (setingButton != null)
                setingButton.onClick.AddListener(OnSettingsButtonClick);
            if (quitButton != null)
                quitButton.onClick.AddListener(OnQuitButtonButtonClick);
        }

        failPage = transform.Find("FailPage");
        if (failPage != null)
        {
            failPage.gameObject.SetActive(false);
            returnButton = failPage.Find("ReturnButton")?.GetComponent<Button>();
            if (returnButton != null)
            {
                returnButton.onClick.AddListener(OnReturnToMenu);
            }
        }

        if (battlePage != null)
        {
            btn_Pause = battlePage.Find("Btn_Pause")?.GetComponent<Button>();
            if (btn_Pause != null)
            {
                btn_Pause.onClick.AddListener(() =>
                {
                    if (PauseMenu.Instance != null)
                    {
                        PauseMenu.Instance.TogglePause();
                    }
                    else
                    {
                        ToggleSimplePause();
                    }
                });
            }

            Transform towerButtonsParent = battlePage.Find("TowerButtons");
            if (towerButtonsParent != null)
            {
                towerButtons = new Button[5];
                for (int i = 0; i < 5 && i < towerButtonsParent.childCount; i++)
                {
                    towerButtons[i] = towerButtonsParent.GetChild(i).GetComponent<Button>();
                }
                
                if (towerButtons[0] != null && towerManager != null)
                {
                    towerManager.selectIndex = 0;
                    towerButtons[0].GetComponent<Image>().color = Color.yellow;
                    lastClick = towerButtons[0];
                }
                
                for (int i = 0; i < towerButtons.Length; i++)
                {
                    var index = i;
                    var btn = towerButtons[i];
                    if (btn != null)
                    {
                        btn.onClick.AddListener(
                            () =>
                            {
                                if (towerManager != null)
                                {
                                    towerManager.selectIndex = index;
                                    if (lastClick != null)
                                    {
                                        lastClick.GetComponent<Image>().color = new Color(0, 0, 0, 0.782f);
                                    }
                                    btn.GetComponent<Image>().color = Color.yellow;
                                    lastClick = btn;
                                }
                            }
                        );
                    }
                }

                for (int i = 0; towerManager != null && i < towerManager.prefabs.Count && i < towerButtons.Length; i++)
                {
                    if (towerButtons[i] != null)
                    {
                        var coin = towerManager.prefabs[i].GetComponent<Tower>().expend;
                        Text coinsTextBtn = towerButtons[i].transform.Find("Coins")?.GetComponent<Text>();
                        if (coinsTextBtn != null)
                            coinsTextBtn.text = coin.ToString();
                    }
                }
            }
        }

        victoryPage = transform.Find("VictoryPanel");
        if (victoryPage != null)
        {
            victoryScoreText = victoryPage.Find("ScoreText")?.GetComponent<Text>();
            victoryTimeText = victoryPage.Find("TimeText")?.GetComponent<Text>();
            victoryKillsText = victoryPage.Find("KillsText")?.GetComponent<Text>();
            victoryHPText = victoryPage.Find("HPText")?.GetComponent<Text>();
            victoryRewardText = victoryPage.Find("RewardText")?.GetComponent<Text>();
            
            starImages = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                Transform star = victoryPage.Find($"Star{i + 1}");
                if (star != null)
                    starImages[i] = star.GetComponent<Image>();
            }
            
            victoryNextButton = victoryPage.Find("Btn_Next")?.GetComponent<Button>();
            victoryRestartButton = victoryPage.Find("Btn_Restart")?.GetComponent<Button>();
            victoryMenuButton = victoryPage.Find("Btn_Menu")?.GetComponent<Button>();
            
            if (victoryNextButton != null)
                victoryNextButton.onClick.AddListener(OnNextLevel);
            if (victoryRestartButton != null)
                victoryRestartButton.onClick.AddListener(OnRestart);
            if (victoryMenuButton != null)
                victoryMenuButton.onClick.AddListener(OnReturnToMenu);
            
            victoryPage.gameObject.SetActive(false);
        }

        if (waveText != null)
            waveText.gameObject.SetActive(false);
        if (nextWaveTimerText != null)
            nextWaveTimerText.gameObject.SetActive(false);
    }

    private void ToggleSimplePause()
    {
        if (btn_Pause == null) return;
        
        Image btnImage = btn_Pause.GetComponent<Image>();
        if (btnImage == null) return;
        
        if (Time.timeScale == 1)
        {
            Time.timeScale = 0;
            btnImage.sprite = continueSprite;
        }
        else
        {
            Time.timeScale = GameData.gameSpeed;
            btnImage.sprite = pauseSprite;
        }
    }

    private void OnQuitButtonButtonClick()
    {
        Debug.Log("[UIManager] 退出游戏");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void OnSettingsButtonClick()
    {
        Debug.Log("OnSettingsButtonClick");
        if (PauseMenu.Instance != null)
        {
            PauseMenu.Instance.ShowSettings();
        }
    }

    private void OnStartGameButtonClick()
    {
        if (mainPage != null)
            mainPage.gameObject.SetActive(false);
        if (battlePage != null)
            battlePage.gameObject.SetActive(true);
        
        int levelToLoad = GameData.levelId > 0 ? GameData.levelId : 1;
        GameData.SetLevelData(levelToLoad);
        
        UpdateBattleData();
        if (timeText != null)
            timeText.text = "00:00";
        StartCoroutine(CountDown());
        
        if (Camera.main != null)
        {
            CameraManager cam = Camera.main.GetComponent<CameraManager>();
            if (cam != null)
                cam.GameStart();
        }
        
        if (towerManager != null)
            towerManager.enabled = true;
    }

    public void UpdateBattleData()
    {
        if (homeHP != null)
            homeHP.text = Mathf.Ceil(GameData.homeHP).ToString();
        if (homeHPMax != null)
            homeHPMax.text = GameData.maxHomeHP.ToString();
        
        if (homeHPSlider != null)
        {
            homeHPSlider.maxValue = GameData.maxHomeHP;
            homeHPSlider.value = GameData.homeHP;
        }
        
        if (killText != null)
            killText.text = GameData.killCount.ToString();
        if (coinsText != null)
            coinsText.text = Mathf.Ceil(GameData.coins).ToString();
        if (enemyCountText != null)
            enemyCountText.text = GameData.enemyCount.ToString();
        
        if (speedText != null)
        {
            speedText.text = $"{GameData.gameSpeed}x";
        }
    }

    IEnumerator CountDown()
    {
        Debug.Log($"[UIManager] CountDown 协程开始, Time.timeScale={Time.timeScale}");
        if (gameTips != null)
        {
            gameTips.gameObject.SetActive(true);
        }
        
        for (int i = 0; i < 5; i++)
        {
            if (gameTipsText != null)
                gameTipsText.text = $"怪物即将到来 {5 - i}";
            Debug.Log($"[UIManager] CountDown 倒计时: {5 - i}, Time.timeScale={Time.timeScale}");
            yield return new WaitForSecondsRealtime(1);
        }

        Debug.Log("[UIManager] 倒计时结束，准备启动波次");
        
        if (gameTipsText != null)
            gameTipsText.text = " ";
        if (gameTips != null)
            gameTips.gameObject.SetActive(false);
        
        EnemyManager enemyManager = GameObject.Find("EnemyManager")?.GetComponent<EnemyManager>();
        if (enemyManager != null)
        {
            enemyManager.enabled = true;
            Debug.Log("[UIManager] EnemyManager 已启用");
        }
        else
        {
            Debug.LogError("[UIManager] CountDown: 未找到 EnemyManager！");
        }
        
        WaveManager waveManager = WaveManager.Instance ?? GameObject.Find("EnemyManager")?.GetComponent<WaveManager>();
        if (waveManager == null)
        {
            waveManager = FindObjectOfType<WaveManager>();
        }
        if (waveManager != null)
        {
            Debug.Log("[UIManager] 调用 StartWaveSystem");
            waveManager.StartWaveSystem();
        }
        else
        {
            Debug.LogWarning("[UIManager] CountDown: 未找到 WaveManager！使用 EnemyManager 自带生成逻辑");
            if (enemyManager != null)
            {
                enemyManager.enabled = true;
                enemyManager.Init();
                enemyManager.StartCoroutine(enemyManager.Create());
                Debug.Log("[UIManager] 已启动 EnemyManager.Create() 协程");
            }
            else
            {
                Debug.LogError("[UIManager] CountDown: EnemyManager 也未找到！无法生成敌人");
            }
        }
        
        while (GameData.homeHP > 0)
        {
            bool hasEnemies = false;
            
            if (enemyManager != null)
            {
                hasEnemies = enemyManager.enemys.Count > 0;
            }
            else
            {
                Enemy[] enemies = FindObjectsOfType<Enemy>();
                hasEnemies = enemies.Length > 0;
            }
            
            if (!hasEnemies)
            {
                break;
            }
            
            yield return new WaitForSecondsRealtime(1);
            GameData.time += 1;
            float second = GameData.time % 60;
            if (timeText != null)
                timeText.text = $"{(int)(GameData.time / 60)}:{second.ToString("00")}";
        }
        
        if (GameData.homeHP > 0)
        {
            ShowGameResult(true);
        }
        else
        {
            ShowGameResult(false);
        }
        
        Debug.Log($"[UIManager] CountDown 循环结束. homeHP={GameData.homeHP}");
    }

    public void ShowGameResult(bool win)
    {
        if (!win)
        {
            if (failPage != null)
                failPage.gameObject.SetActive(true);
            
            if (Camera.main != null)
            {
                CameraManager cam = Camera.main.GetComponent<CameraManager>();
                if (cam != null)
                    cam.GameStop();
            }
        }
        else
        {
            if (VictoryPanel.Instance != null)
            {
                VictoryPanel.Instance.ShowResult();
            }
            else if (victoryPage != null)
            {
                ShowVictoryPanel();
            }
            
            if (Camera.main != null)
            {
                CameraManager cam = Camera.main.GetComponent<CameraManager>();
                if (cam != null)
                    cam.GameStop();
            }
        }
    }

    private void ShowVictoryPanel()
    {
        if (victoryPage == null) return;
        
        float hpPercentage = (GameData.homeHP / GameData.maxHomeHP) * 100;
        float timeBonus = Mathf.Max(0, 1000 - GameData.time * 2);
        float killBonus = GameData.killCount * 50;
        float hpBonus = hpPercentage * 10;
        float totalScore = killBonus + hpBonus + timeBonus;
        
        int stars = hpPercentage > 80 ? 3 : hpPercentage > 40 ? 2 : 1;
        
        if (victoryScoreText != null)
            victoryScoreText.text = $"得分: {Mathf.Ceil(totalScore)}";
        if (victoryTimeText != null)
            victoryTimeText.text = $"用时: {Mathf.Floor(GameData.time / 60)}分{Mathf.Floor(GameData.time % 60)}秒";
        if (victoryKillsText != null)
            victoryKillsText.text = $"击杀: {GameData.killCount}";
        if (victoryHPText != null)
            victoryHPText.text = $"剩余血量: {Mathf.Ceil(GameData.homeHP)}/{GameData.maxHomeHP}";
        
        int reward = 100 + GameData.levelId * 50;
        GameData.coins += reward;
        if (victoryRewardText != null)
            victoryRewardText.text = $"奖励: +{reward}金币";
        
        SaveManager.SaveLevelProgress(GameData.levelId, Mathf.CeilToInt(totalScore), stars);
        
        if (GameData.levelId >= 5 && victoryNextButton != null)
        {
            victoryNextButton.interactable = false;
            Image btnImage = victoryNextButton.GetComponent<Image>();
            if (btnImage != null)
                btnImage.color = Color.gray;
        }
        
        victoryPage.gameObject.SetActive(true);
        
        StartCoroutine(ShowStarsAnimation(stars));
    }

    private IEnumerator ShowStarsAnimation(int stars)
    {
        if (starImages == null) yield break;
        
        for (int i = 0; i < stars && i < starImages.Length; i++)
        {
            if (starImages[i] == null) continue;
            
            starImages[i].transform.localScale = Vector3.zero;
            starImages[i].enabled = true;
            
            float timer = 0;
            while (timer < 0.5f)
            {
                timer += Time.deltaTime;
                starImages[i].transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, timer / 0.5f);
                yield return null;
            }
            
            yield return new WaitForSeconds(0.2f);
        }
    }

    private void OnNextLevel()
    {
        GameData.levelId++;
        RestartGame();
    }

    private void OnRestart()
    {
        RestartGame();
    }

    private void OnReturnToMenu()
    {
        ReturnToMainMenu();
    }

    public void RestartGame()
    {
        Debug.Log("[UIManager] RestartGame 开始");
        StopAllCoroutines();
        
        GameData.SetLevelData(GameData.levelId);
        Debug.Log($"[UIManager] GameData 重置: levelId={GameData.levelId}, enemyCount={GameData.enemyCount}, allEnemyCount={GameData.allEnemyCount}, homeHP={GameData.homeHP}");
        
        EnemyManager enemyManager = GameObject.Find("EnemyManager")?.GetComponent<EnemyManager>();
        if (enemyManager != null)
        {
            enemyManager.Reset();
            enemyManager.enabled = false;
            Debug.Log($"[UIManager] EnemyManager 已重置并禁用, enabled={enemyManager.enabled}, path.Length={enemyManager.path?.Length ?? 0}");
        }
        else
        {
            Debug.LogError("[UIManager] 未找到 EnemyManager！");
        }
        
        WaveManager waveManager = WaveManager.Instance ?? GameObject.Find("EnemyManager")?.GetComponent<WaveManager>();
        if (waveManager == null)
        {
            waveManager = FindObjectOfType<WaveManager>();
        }
        if (waveManager != null)
        {
            Debug.Log($"[UIManager] WaveManager 找到, enabled={waveManager.enabled}, gameObject.active={waveManager.gameObject.activeSelf}");
            waveManager.ResetWave();
            Debug.Log("[UIManager] WaveManager 已重置");
        }
        else
        {
            Debug.LogWarning("[UIManager] 未找到 WaveManager！将使用 EnemyManager 自带生成逻辑");
        }
        
        ClearAllTowers();
        
        Time.timeScale = 1f;
        Debug.Log($"[UIManager] Time.timeScale 设置为 {Time.timeScale}");
        
        UpdateBattleData();
        if (timeText != null)
            timeText.text = "00:00";
        
        if (battlePage != null)
            battlePage.gameObject.SetActive(true);
        if (victoryPage != null)
            victoryPage.gameObject.SetActive(false);
        if (failPage != null)
            failPage.gameObject.SetActive(false);
        
        Debug.Log("[UIManager] 开始倒计时协程");
        StartCoroutine(CountDown());
        
        if (Camera.main != null)
        {
            CameraManager cam = Camera.main.GetComponent<CameraManager>();
            if (cam != null)
                cam.GameStart();
        }
        
        if (towerManager != null)
            towerManager.enabled = true;
    }

    private void ClearAllTowers()
    {
        TowerBase[] bases = FindObjectsOfType<TowerBase>();
        foreach (TowerBase tb in bases)
        {
            if (tb.tower != null)
            {
                Destroy(tb.tower);
                tb.tower = null;
            }
        }
        
        Tower[] towers = FindObjectsOfType<Tower>();
        foreach (Tower t in towers)
        {
            if (t != null && t.gameObject != null)
            {
                Destroy(t.gameObject);
            }
        }
        
        Debug.Log("[UIManager] 已清除所有炮台");
    }

    public void ReturnToMainMenu()
    {
        StopAllCoroutines();
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }

    private void ReturnToGamePage()
    {
        GameData.SetLevelData(GameData.levelId);
        
        EnemyManager enemyManager = GameObject.Find("EnemyManager")?.GetComponent<EnemyManager>();
        if (enemyManager != null)
        {
            enemyManager.Stop();
            enemyManager.enabled = false;
        }
        
        Time.timeScale = 0f;
        
        UpdateBattleData();
        if (timeText != null)
            timeText.text = "00:00";
        
        if (battlePage != null)
            battlePage.gameObject.SetActive(true);
        
        if (victoryPage != null)
            victoryPage.gameObject.SetActive(false);
        
        if (failPage != null)
            failPage.gameObject.SetActive(false);
        
        if (towerManager != null)
            towerManager.enabled = false;
    }

    private void EnsureFloatingTextManager()
    {
        if (FloatingTextManager.Instance == null)
        {
            GameObject ftmGO = new GameObject("FloatingTextManager");
            FloatingTextManager ftm = ftmGO.AddComponent<FloatingTextManager>();
            
            GameObject prefab = new GameObject("FloatingText");
            prefab.SetActive(false);
            
            RectTransform rect = prefab.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(150, 50);
            rect.anchoredPosition = Vector2.zero;
            
            Text text = prefab.AddComponent<Text>();
            text.text = "0";
            text.fontSize = 36;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = new Color(1f, 0.85f, 0.3f);
            
            Outline outline = prefab.AddComponent<Outline>();
            outline.effectColor = new Color(0.2f, 0.2f, 0.2f);
            outline.effectDistance = new Vector2(2, 2);
            
            prefab.AddComponent<FloatingText>();
            
            ftm.floatingTextPrefab = prefab;
            
            Debug.Log("[UIManager] Created FloatingTextManager with default prefab");
        }
    }

    private void StartDirectGame()
    {
        EnemyManager enemyManager = GameObject.Find("EnemyManager")?.GetComponent<EnemyManager>();
        if (enemyManager != null)
            enemyManager.enabled = true;
        
        WaveManager waveManager = WaveManager.Instance ?? GameObject.Find("EnemyManager")?.GetComponent<WaveManager>();
        if (waveManager == null)
        {
            waveManager = FindObjectOfType<WaveManager>();
        }
        if (waveManager != null)
        {
            waveManager.StartWaveSystem();
        }
        else
        {
            if (enemyManager != null)
            {
                enemyManager.Init();
                enemyManager.StartCoroutine(enemyManager.Create());
            }
        }
        
        StartCoroutine(VictoryCheckLoop());
    }
    
    private IEnumerator VictoryCheckLoop()
    {
        Debug.Log("[UIManager] VictoryCheckLoop 开始");
        
        while (GameData.homeHP > 0)
        {
            bool hasEnemies = false;
            
            EnemyManager enemyManager = GameObject.Find("EnemyManager")?.GetComponent<EnemyManager>();
            if (enemyManager != null)
            {
                foreach (GameObject enemyObj in enemyManager.enemys)
                {
                    if (enemyObj != null)
                    {
                        Enemy enemyComp = enemyObj.GetComponent<Enemy>();
                        if (enemyComp != null && enemyComp.IsAlive())
                        {
                            hasEnemies = true;
                            break;
                        }
                    }
                }
            }
            else
            {
                Enemy[] enemies = FindObjectsOfType<Enemy>();
                foreach (Enemy enemy in enemies)
                {
                    if (enemy.IsAlive())
                    {
                        hasEnemies = true;
                        break;
                    }
                }
            }
            
            if (!hasEnemies)
            {
                int totalSpawned = GameData.allEnemyCount - GameData.enemyCount;
                if (totalSpawned >= GameData.allEnemyCount || GameData.enemyCount <= 0)
                {
                    Debug.Log($"[UIManager] VictoryCheckLoop: 没有存活敌人且所有敌人已生成, homeHP={GameData.homeHP}, 显示胜利");
                    ShowGameResult(true);
                    yield break;
                }
            }
            
            yield return new WaitForSecondsRealtime(0.5f);
        }
        
        Debug.Log($"[UIManager] VictoryCheckLoop: homeHP<=0, 显示失败");
        ShowGameResult(false);
    }

    public void CoinTips()
    {
        if (gameTips == null) return;
        
        var tips = Instantiate(gameTips.gameObject);
        tips.transform.SetParent(gameTips.transform.parent);
        var t = tips.transform.Find("Text")?.GetComponent<Text>();
        if (t != null)
            t.text = "金币不足";

        tips.transform.position = gameTips.transform.position;
        tips.gameObject.AddComponent<MoveTween>();
        tips.gameObject.SetActive(true);
    }

    public void ShowCoinGain(int amount)
    {
        if (gameTips == null) return;
        
        var tips = Instantiate(gameTips.gameObject);
        tips.transform.SetParent(gameTips.transform.parent);
        var t = tips.transform.Find("Text")?.GetComponent<Text>();
        if (t != null)
        {
            t.text = $"+{amount} 金币";
            t.color = new Color(1f, 0.84f, 0f);
        }

        tips.transform.position = gameTips.transform.position;
        tips.gameObject.AddComponent<MoveTween>();
        tips.gameObject.SetActive(true);
        
        UpdateBattleData();
    }

    void Update()
    {
        if (waveText != null && WaveManager.Instance != null)
        {
            if (WaveManager.Instance.IsSpawning)
            {
                waveText.gameObject.SetActive(true);
                waveText.text = $"第 {WaveManager.Instance.CurrentWave} / {WaveManager.Instance.TotalWaves} 波";
            }
            else
            {
                waveText.gameObject.SetActive(false);
            }
        }
    }
}
