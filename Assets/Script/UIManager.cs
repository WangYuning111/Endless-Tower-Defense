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
    private Text levelText;

    private Transform failPage;
    private Button returnButton;

    private TowerManager towerManager;
    private bool gameResultShown = false;

    void Start()
    {
        EnsureFloatingTextManager();
        EnsureVictoryPanel();
        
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
            
            if (levelText != null)
                levelText.text = $"第{GameData.levelId}关";
            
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

            // 增强战斗HUD样式
            EnhanceBattleHUD();

            // 创建关卡文本（在 Time 旁边）
            if (timeText != null && levelText == null)
            {
                GameObject lvlGO = new GameObject("LevelText");
                lvlGO.transform.SetParent(timeText.transform.parent, false);
                RectTransform lvlRect = lvlGO.AddComponent<RectTransform>();
                // 放在 Time 右边
                RectTransform timeRect = timeText.GetComponent<RectTransform>();
                lvlRect.anchorMin = timeRect.anchorMin;
                lvlRect.anchorMax = timeRect.anchorMax;
                lvlRect.anchoredPosition = timeRect.anchoredPosition + new Vector2(120, 0);
                lvlRect.sizeDelta = new Vector2(100, timeRect.sizeDelta.y);
                levelText = lvlGO.AddComponent<Text>();
                levelText.font = timeText.font;
                levelText.fontSize = timeText.fontSize;
                levelText.color = new Color(0.9f, 0.85f, 0.4f);
                levelText.alignment = TextAnchor.MiddleCenter;
                levelText.text = "第1关";
            }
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
                returnButton.onClick.AddListener(ReturnToMainMenu);
            }
            
            // 增强失败页面样式
            EnhanceFailPage();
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
                
                // 增强塔按钮样式
                EnhanceTowerButtons();
                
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

        if (waveText != null)
            waveText.gameObject.SetActive(false);
        if (nextWaveTimerText != null)
            nextWaveTimerText.gameObject.SetActive(false);
        
        if (enemyCountText != null)
            enemyCountText.color = Color.red;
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
        gameResultShown = false;
        
        if (mainPage != null)
            mainPage.gameObject.SetActive(false);
        if (battlePage != null)
            battlePage.gameObject.SetActive(true);
        
        int levelToLoad = GameData.levelId > 0 ? GameData.levelId : 1;
        GameData.SetLevelData(levelToLoad);
        
        UpdateBattleData();
        if (timeText != null)
            timeText.text = "00:00";
        if (levelText != null)
            levelText.text = $"第{GameData.levelId}关";
        
        StartCoroutine(SimpleCountDown());
        StartCoroutine(SimpleVictoryCheck());
        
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

            // 血量警告：低于30%时脉冲变红
            float hpRatio = GameData.homeHP / GameData.maxHomeHP;
            if (hpRatio <= 0.3f && hpRatio > 0)
            {
                float pulse = Mathf.PingPong(Time.unscaledTime * 3f, 1f);
                Color warningColor = Color.Lerp(new Color(1f, 0.2f, 0.1f), new Color(1f, 0.5f, 0.2f), pulse);
                var fillImg = homeHPSlider.fillRect?.GetComponent<Image>();
                if (fillImg != null) fillImg.color = warningColor;
                if (homeHP != null) homeHP.color = Color.Lerp(Color.red, new Color(1f, 0.6f, 0.2f), pulse);
            }
            else
            {
                var fillImg = homeHPSlider.fillRect?.GetComponent<Image>();
                if (fillImg != null) fillImg.color = new Color(0.25f, 0.75f, 0.35f);
                if (homeHP != null) homeHP.color = Color.white;
            }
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

    IEnumerator SimpleCountDown()
    {
        Debug.Log("[UIManager] SimpleCountDown 开始");
        
        // 5秒倒计时
        if (gameTips != null) gameTips.gameObject.SetActive(true);
        for (int i = 0; i < 5; i++)
        {
            if (gameTipsText != null)
                gameTipsText.text = $"怪物即将到来 {5 - i}";
            yield return new WaitForSecondsRealtime(1);
        }
        if (gameTipsText != null) gameTipsText.text = " ";
        if (gameTips != null) gameTips.gameObject.SetActive(false);

        Debug.Log("[UIManager] 倒计时结束，启动敌人生成");

        // 直接启动 EnemyManager 生成敌人，不使用波次系统
        EnemyManager enemyManager = GameObject.Find("EnemyManager")?.GetComponent<EnemyManager>();
        if (enemyManager == null)
        {
            Debug.LogError("[UIManager] 未找到 EnemyManager！");
            yield break;
        }
        enemyManager.enabled = true;
        enemyManager.Init();
        enemyManager.StartCoroutine(enemyManager.Create());
        Debug.Log("[UIManager] EnemyManager.Create() 已启动");

        // 计时器循环
        while (!gameResultShown)
        {
            yield return new WaitForSecondsRealtime(1);
            GameData.time += 1;
            if (timeText != null)
                timeText.text = $"{(int)(GameData.time / 60)}:{GameData.time % 60:00}";
        }
        Debug.Log("[UIManager] SimpleCountDown 结束");
    }

    public void ShowGameResult(bool win)
    {
        if (gameResultShown)
        {
            Debug.Log($"[UIManager] ShowGameResult called but already shown (win={win}), ignoring");
            return;
        }
        gameResultShown = true;
        
        StopAllCoroutines();
        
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
            Debug.Log("[UIManager] ShowGameResult(true): 显示胜利页面");
            EnsureVictoryPanel();
            
            if (VictoryPanel.Instance != null)
            {
                VictoryPanel.Instance.ShowResult();
            }
            else
            {
                Debug.LogError("[UIManager] ShowGameResult(true): VictoryPanel.Instance 为 null！");
            }
            
            if (Camera.main != null)
            {
                CameraManager cam = Camera.main.GetComponent<CameraManager>();
                if (cam != null)
                    cam.GameStop();
            }
        }
    }

    private void EnsureVictoryPanel()
    {
        if (VictoryPanel.Instance != null && VictoryPanel.Instance.gameObject != null) 
        {
            Debug.Log("[UIManager] EnsureVictoryPanel: VictoryPanel.Instance 已存在，跳过创建");
            return;
        }
        
        Debug.Log("[UIManager] 创建 VictoryPanel GameObject");
        GameObject vpGO = new GameObject("VictoryPanel");
        vpGO.AddComponent<VictoryPanel>();
    }

    public void RestartGame()
    {
        Debug.Log("[UIManager] RestartGame 开始");
        StopAllCoroutines();
        gameResultShown = false;
        
        GameData.SetLevelData(GameData.levelId);
        Debug.Log($"[UIManager] GameData 重置: levelId={GameData.levelId}, enemyCount={GameData.enemyCount}, allEnemyCount={GameData.allEnemyCount}, homeHP={GameData.homeHP}");
        
        EnemyManager enemyManager = GameObject.Find("EnemyManager")?.GetComponent<EnemyManager>();
        if (enemyManager != null)
        {
            enemyManager.Reset();
            enemyManager.enabled = false;
            Debug.Log($"[UIManager] EnemyManager 已重置并禁用");
        }
        else
        {
            Debug.LogError("[UIManager] 未找到 EnemyManager！");
        }
        
        ClearAllTowers();
        
        Time.timeScale = 1f;
        
        UpdateBattleData();
        if (timeText != null)
            timeText.text = "00:00";
        if (levelText != null)
            levelText.text = $"第{GameData.levelId}关";
        
        if (battlePage != null)
            battlePage.gameObject.SetActive(true);
        if (failPage != null)
            failPage.gameObject.SetActive(false);
        
        Debug.Log("[UIManager] 开始倒计时协程");
        StartCoroutine(SimpleCountDown());
        StartCoroutine(SimpleVictoryCheck());
        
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
        GameData.SetLevelData(GameData.levelId);
        GameData.EnterGameDirectly = false;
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
        gameResultShown = false;
        
        EnemyManager enemyManager = GameObject.Find("EnemyManager")?.GetComponent<EnemyManager>();
        if (enemyManager != null)
        {
            enemyManager.enabled = true;
            enemyManager.Init();
            enemyManager.StartCoroutine(enemyManager.Create());
        }
        
        StartCoroutine(SimpleVictoryCheck());
    }
    
    private IEnumerator SimpleVictoryCheck()
    {
        Debug.Log("[UIManager] SimpleVictoryCheck 开始");
        
        EnemyManager enemyManager = null;
        
        while (!gameResultShown)
        {
            yield return new WaitForSecondsRealtime(0.5f);
            
            if (enemyManager == null)
                enemyManager = GameObject.Find("EnemyManager")?.GetComponent<EnemyManager>();
            
            // 失败：基地血量归零
            if (GameData.homeHP <= 0)
            {
                Debug.Log("[UIManager] SimpleVictoryCheck: homeHP<=0, 失败");
                ShowGameResult(false);
                yield break;
            }
            
            // 胜利：所有敌人已生成 且 场上没有存活敌人
            if (GameData.enemyCount <= 0 && enemyManager != null && enemyManager.enemys.Count == 0)
            {
                Debug.Log($"[UIManager] SimpleVictoryCheck: 胜利! enemyCount={GameData.enemyCount}, enemys.Count={enemyManager.enemys.Count}, killCount={GameData.killCount}/{GameData.allEnemyCount}");
                ShowGameResult(true);
                yield break;
            }
        }
        Debug.Log("[UIManager] SimpleVictoryCheck 结束");
    }

    private void EnhanceBattleHUD()
    {
        // 给所有HUD文字添加阴影和描边效果
        Text[] hudTexts = { homeHP, homeHPMax, killText, coinsText, enemyCountText, timeText, speedText };
        foreach (Text txt in hudTexts)
        {
            if (txt == null) continue;
            
            // 添加阴影
            Shadow shadow = txt.gameObject.GetComponent<Shadow>();
            if (shadow == null)
            {
                shadow = txt.gameObject.AddComponent<Shadow>();
                shadow.effectColor = new Color(0f, 0.1f, 0.25f, 0.7f);
                shadow.effectDistance = new Vector2(2, -2);
            }

            // 添加描边
            Outline outline = txt.gameObject.GetComponent<Outline>();
            if (outline == null)
            {
                outline = txt.gameObject.AddComponent<Outline>();
                outline.effectColor = new Color(0.05f, 0.08f, 0.15f, 0.5f);
                outline.effectDistance = new Vector2(1, 1);
            }

            txt.fontStyle = FontStyle.Bold;
        }

        // 增强血量滑条样式
        if (homeHPSlider != null)
        {
            // 滑条背景
            if (homeHPSlider.targetGraphic != null)
            {
                Image bgImg = homeHPSlider.targetGraphic as Image;
                if (bgImg != null)
                {
                    bgImg.color = new Color(0.08f, 0.12f, 0.18f, 0.9f);
                }
            }

            // 滑条填充
            if (homeHPSlider.fillRect != null)
            {
                Image fillImg = homeHPSlider.fillRect.GetComponent<Image>();
                if (fillImg != null)
                {
                    fillImg.color = new Color(0.25f, 0.75f, 0.35f);
                }

                // 填充发光
                GameObject fillGlow = homeHPSlider.fillRect.Find("FillGlow")?.gameObject;
                if (fillGlow == null)
                {
                    fillGlow = new GameObject("FillGlow");
                    fillGlow.transform.SetParent(homeHPSlider.fillRect, false);
                    RectTransform glowRect = fillGlow.AddComponent<RectTransform>();
                    glowRect.anchorMin = Vector2.zero;
                    glowRect.anchorMax = Vector2.one;
                    glowRect.sizeDelta = new Vector2(0, 4);
                    glowRect.anchoredPosition = new Vector2(0, 2);
                    Image glowImg = fillGlow.AddComponent<Image>();
                    glowImg.color = new Color(0.4f, 0.9f, 0.5f, 0.2f);
                    glowImg.raycastTarget = false;
                }
            }
        }

        // 增强倒计时文字样式
        if (timeText != null)
        {
            timeText.fontSize = Mathf.Max(timeText.fontSize, 20);
            timeText.color = new Color(0.85f, 0.90f, 1.0f);
        }

        // 增强敌人计数
        if (enemyCountText != null)
        {
            enemyCountText.fontSize = Mathf.Max(enemyCountText.fontSize, 18);
            enemyCountText.color = new Color(1f, 0.4f, 0.35f);
        }

        Debug.Log("[UIManager] 战斗HUD样式增强完成");
    }

    private void EnhanceFailPage()
    {
        if (failPage == null) return;

        // 增强失败页面文字
        Text[] failTexts = failPage.GetComponentsInChildren<Text>(true);
        foreach (Text txt in failTexts)
        {
            if (txt.gameObject.name.Contains("Title") || txt.fontSize >= 30)
            {
                Shadow shadow = txt.gameObject.GetComponent<Shadow>();
                if (shadow == null)
                {
                    shadow = txt.gameObject.AddComponent<Shadow>();
                    shadow.effectColor = new Color(0.8f, 0.15f, 0.1f, 0.7f);
                    shadow.effectDistance = new Vector2(3, -3);
                }
                txt.color = new Color(1f, 0.25f, 0.2f);
            }

            Outline outline = txt.gameObject.GetComponent<Outline>();
            if (outline == null)
            {
                outline = txt.gameObject.AddComponent<Outline>();
                outline.effectColor = new Color(0.1f, 0.05f, 0.05f, 0.5f);
                outline.effectDistance = new Vector2(1, 1);
            }
        }

        // 增强返回按钮
        if (returnButton != null)
        {
            Image btnImg = returnButton.GetComponent<Image>();
            if (btnImg != null)
            {
                btnImg.color = new Color(0.08f, 0.12f, 0.18f, 0.95f);
            }

            ColorBlock colors = returnButton.colors;
            colors.normalColor = new Color(0.08f, 0.12f, 0.18f, 0.95f);
            colors.highlightedColor = new Color(0.15f, 0.25f, 0.35f, 0.98f);
            colors.pressedColor = new Color(0.5f, 0.2f, 0.15f, 0.8f);
            colors.fadeDuration = 0.15f;
            returnButton.colors = colors;

            Text btnText = returnButton.GetComponentInChildren<Text>();
            if (btnText != null)
            {
                btnText.fontStyle = FontStyle.Bold;
                Shadow btnShadow = btnText.gameObject.GetComponent<Shadow>();
                if (btnShadow == null)
                {
                    btnShadow = btnText.gameObject.AddComponent<Shadow>();
                    btnShadow.effectColor = new Color(0f, 0.2f, 0.4f, 0.5f);
                    btnShadow.effectDistance = new Vector2(1, -1);
                }
            }
        }

        // 增强失败页面背景
        Image failBg = failPage.GetComponent<Image>();
        if (failBg != null)
        {
            failBg.color = new Color(0.03f, 0.02f, 0.02f, 0.85f);
        }

        Debug.Log("[UIManager] 失败页面样式增强完成");
    }

    private void EnhanceTowerButtons()
    {
        if (towerButtons == null) return;

        foreach (Button btn in towerButtons)
        {
            if (btn == null) continue;

            Image btnImg = btn.GetComponent<Image>();
            if (btnImg != null)
            {
                btnImg.color = new Color(0.08f, 0.12f, 0.18f, 0.85f);
            }

            ColorBlock colors = btn.colors;
            colors.normalColor = new Color(0.08f, 0.12f, 0.18f, 0.85f);
            colors.highlightedColor = new Color(0.12f, 0.20f, 0.30f, 0.95f);
            colors.pressedColor = new Color(0.3f, 0.5f, 0.7f, 0.8f);
            colors.fadeDuration = 0.12f;
            btn.colors = colors;

            Text[] btnTexts = btn.GetComponentsInChildren<Text>();
            foreach (Text txt in btnTexts)
            {
                txt.fontStyle = FontStyle.Bold;
                Shadow s = txt.gameObject.GetComponent<Shadow>();
                if (s == null)
                {
                    s = txt.gameObject.AddComponent<Shadow>();
                    s.effectColor = new Color(0f, 0.15f, 0.3f, 0.5f);
                    s.effectDistance = new Vector2(1, -1);
                }
            }
        }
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
        if (!gameResultShown && GameData.enemyCount <= 0 && GameData.killCount >= GameData.allEnemyCount && GameData.homeHP > 0)
        {
            Debug.Log($"[UIManager] Update: enemyCount={GameData.enemyCount}, killCount={GameData.killCount}, allEnemyCount={GameData.allEnemyCount}, homeHP={GameData.homeHP}, 显示胜利页面");
            ShowGameResult(true);
        }
    }
}
