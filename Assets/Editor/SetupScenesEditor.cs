using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;

public class SetupScenesEditor : EditorWindow
{
    [MenuItem("Tools/设置游戏多关卡系统")]
    static void ShowWindow()
    {
        GetWindow<SetupScenesEditor>("关卡设置");
    }

    void OnGUI()
    {
        GUILayout.Label("一键设置游戏多关卡系统", EditorStyles.boldLabel);
        GUILayout.Label("此工具会自动创建菜单场景的UI并配置Build Settings", EditorStyles.wordWrappedLabel);
        GUILayout.Space(10);

        if (GUILayout.Button("1. 配置 MainMenu 场景", GUILayout.Height(30)))
        {
            SetupMainMenuScene();
        }
        if (GUILayout.Button("2. 配置 LevelSelect 场景", GUILayout.Height(30)))
        {
            SetupLevelSelectScene();
        }
        if (GUILayout.Button("3. 配置 Game 场景（Bootstrapper + UI + 修复TowerBase）", GUILayout.Height(30)))
        {
            SetupGameScene();
        }
        if (GUILayout.Button("4. 配置 Build Settings", GUILayout.Height(30)))
        {
            SetupBuildSettings();
        }
        GUILayout.Space(10);
        GUI.backgroundColor = new Color(0.3f, 0.8f, 0.3f, 1f);
        if (GUILayout.Button("★ 一键完成全部配置", GUILayout.Height(45)))
        {
            SetupMainMenuScene();
            SetupLevelSelectScene();
            SetupGameScene();
            SetupBuildSettings();
            EditorUtility.DisplayDialog("完成", "所有场景UI和Build Settings已配置完成。\n请保存所有场景 (Ctrl+S)。", "确定");
        }
        GUI.backgroundColor = Color.white;
    }

    static void SetupMainMenuScene()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
        if (scene.path == null)
        {
            Debug.LogError("MainMenu.unity 不存在，请先创建场景文件。");
            return;
        }

        var oldObjects = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (var go in oldObjects)
        {
            if (go.name != "Main Camera" && go.name != "Directional Light")
                Undo.DestroyObjectImmediate(go);
        }

        GameObject canvasGO = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem));

        // 创建 AudioManager
        GameObject audioManagerGO = new GameObject("AudioManager");
        AudioManager audioManager = audioManagerGO.AddComponent<AudioManager>();
        AudioSource musicSource = audioManagerGO.AddComponent<AudioSource>();
        AudioSource sfxSource = audioManagerGO.AddComponent<AudioSource>();
        AudioSource uiSource = audioManagerGO.AddComponent<AudioSource>();
        musicSource.playOnAwake = false;
        sfxSource.playOnAwake = false;
        uiSource.playOnAwake = false;
        audioManager.musicSource = musicSource;
        audioManager.sfxSource = sfxSource;
        audioManager.uiSource = uiSource;

        // 创建 MainMenuManager
        GameObject mainMenuManagerGO = new GameObject("MainMenuManager");
        mainMenuManagerGO.AddComponent<MainMenuManager>();

        CreateText(canvasGO.transform, "Title", "Tower Defense", 48, new Vector2(0.5f, 0.8f), new Vector2(0.5f, 0.9f), new Vector2(400, 80));

        // 创建按钮（如果不存在）
        Button startBtn = canvasGO.transform.Find("Btn_Start")?.GetComponent<Button>();
        if (startBtn == null)
            startBtn = CreateButton(canvasGO.transform, "Btn_Start", "开始游戏", new Vector2(0.35f, 0.55f), new Vector2(0.65f, 0.63f));

        Button levelSelectBtn = canvasGO.transform.Find("Btn_LevelSelect")?.GetComponent<Button>();
        if (levelSelectBtn == null)
            levelSelectBtn = CreateButton(canvasGO.transform, "Btn_LevelSelect", "关卡选择", new Vector2(0.35f, 0.45f), new Vector2(0.65f, 0.53f));

        Button settingsBtn = canvasGO.transform.Find("Btn_Settings")?.GetComponent<Button>();
        if (settingsBtn == null)
            settingsBtn = CreateButton(canvasGO.transform, "Btn_Settings", "设置", new Vector2(0.35f, 0.35f), new Vector2(0.65f, 0.43f));

        Button quitBtn = canvasGO.transform.Find("Btn_Quit")?.GetComponent<Button>();
        if (quitBtn == null)
            quitBtn = CreateButton(canvasGO.transform, "Btn_Quit", "退出游戏", new Vector2(0.35f, 0.25f), new Vector2(0.65f, 0.33f));

        // 创建设置面板（如果不存在）
        Transform settingsPanelTransform = canvasGO.transform.Find("SettingsPanel");
        GameObject settingsPanel;
        if (settingsPanelTransform != null)
        {
            settingsPanel = settingsPanelTransform.gameObject;
        }
        else
        {
            settingsPanel = CreatePanel(canvasGO.transform, "SettingsPanel", new Vector2(0.2f, 0.2f), new Vector2(0.8f, 0.8f));
            CreateText(settingsPanel.transform, "Title", "设置", 36, new Vector2(0.5f, 0.9f), new Vector2(0.5f, 0.95f), new Vector2(200, 50));
        }

        Slider masterSlider = settingsPanel.transform.Find("MasterVolume")?.GetComponent<Slider>();
        if (masterSlider == null)
            masterSlider = CreateSlider(settingsPanel.transform, "MasterVolume", "主音量", new Vector2(0.2f, 0.7f), new Vector2(0.8f, 0.75f));

        Slider musicSlider = settingsPanel.transform.Find("MusicVolume")?.GetComponent<Slider>();
        if (musicSlider == null)
            musicSlider = CreateSlider(settingsPanel.transform, "MusicVolume", "音乐音量", new Vector2(0.2f, 0.55f), new Vector2(0.8f, 0.6f));

        Slider sfxSlider = settingsPanel.transform.Find("SFXVolume")?.GetComponent<Slider>();
        if (sfxSlider == null)
            sfxSlider = CreateSlider(settingsPanel.transform, "SFXVolume", "音效音量", new Vector2(0.2f, 0.4f), new Vector2(0.8f, 0.45f));

        Button backBtn = settingsPanel.transform.Find("Btn_Back")?.GetComponent<Button>();
        if (backBtn == null)
            backBtn = CreateButton(settingsPanel.transform, "Btn_Back", "返回", new Vector2(0.35f, 0.2f), new Vector2(0.65f, 0.28f));

        MainMenuManager mmManager = mainMenuManagerGO.GetComponent<MainMenuManager>();
        mmManager.startButton = startBtn;
        mmManager.levelSelectButton = levelSelectBtn;
        mmManager.settingsButton = settingsBtn;
        mmManager.quitButton = quitBtn;
        mmManager.settingsPanel = settingsPanel;
        mmManager.masterVolumeSlider = masterSlider;
        mmManager.musicVolumeSlider = musicSlider;
        mmManager.sfxVolumeSlider = sfxSlider;
        mmManager.settingsBackButton = backBtn;

        settingsPanel.SetActive(false);

        EditorSceneManager.SaveScene(scene);
        Debug.Log("[SetupScenesEditor] MainMenu 场景已配置。");
    }

    static void SetupLevelSelectScene()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/LevelSelect.unity", OpenSceneMode.Single);
        if (scene.path == null)
        {
            Debug.LogError("LevelSelect.unity 不存在，请先创建场景文件。");
            return;
        }

        var oldObjects = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (var go in oldObjects)
        {
            if (go.name != "Main Camera" && go.name != "Directional Light")
                Undo.DestroyObjectImmediate(go);
        }

        GameObject canvasGO = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem));

        // 创建 AudioManager
        GameObject audioManagerGO = new GameObject("AudioManager");
        audioManagerGO.AddComponent<AudioManager>();

        // 创建 LevelSelectManager
        GameObject levelSelectManagerGO = new GameObject("LevelSelectManager");
        LevelSelectManager lsManager = levelSelectManagerGO.AddComponent<LevelSelectManager>();

        CreateText(canvasGO.transform, "Title", "选择关卡", 42, new Vector2(0.5f, 0.85f), new Vector2(0.5f, 0.95f), new Vector2(400, 60));

        List<Button> levelButtons = new List<Button>();
        for (int i = 0; i < 3; i++)
        {
            float xMin = 0.15f + i * 0.28f;
            float xMax = xMin + 0.2f;

            GameObject btnGO = new GameObject("Level" + (i + 1), typeof(Button), typeof(Image));
            btnGO.transform.SetParent(canvasGO.transform, false);
            Image btnImg = btnGO.GetComponent<Image>();
            btnImg.color = new Color(0.2f, 0.6f, 0.9f, 1f);
            Button btn = btnGO.GetComponent<Button>();
            levelButtons.Add(btn);

            RectTransform btnRT = btnGO.GetComponent<RectTransform>();
            btnRT.anchorMin = new Vector2(xMin, 0.5f);
            btnRT.anchorMax = new Vector2(xMax, 0.7f);
            btnRT.anchoredPosition = Vector2.zero;
            btnRT.sizeDelta = Vector2.zero;

            CreateText(btnGO.transform, "Text", "Level " + (i + 1), 28, Vector2.zero, Vector2.one, Vector2.zero);

            GameObject lockGO = new GameObject("Lock", typeof(Text));
            lockGO.transform.SetParent(btnGO.transform, false);
            Text lockText = lockGO.GetComponent<Text>();
            lockText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            lockText.text = "LOCKED";
            lockText.fontSize = 20;
            lockText.color = Color.red;
            lockText.alignment = TextAnchor.MiddleCenter;
            RectTransform lockRT = lockGO.GetComponent<RectTransform>();
            lockRT.anchorMin = Vector2.zero;
            lockRT.anchorMax = Vector2.one;
            lockRT.offsetMin = Vector2.zero;
            lockRT.offsetMax = Vector2.zero;
            lockGO.SetActive(false);

            GameObject scoreGO = new GameObject("Score", typeof(Text));
            scoreGO.transform.SetParent(btnGO.transform, false);
            Text scoreText = scoreGO.GetComponent<Text>();
            scoreText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            scoreText.fontSize = 16;
            scoreText.color = Color.yellow;
            scoreText.alignment = TextAnchor.LowerCenter;
            RectTransform scoreRT = scoreGO.GetComponent<RectTransform>();
            scoreRT.anchorMin = new Vector2(0, 0);
            scoreRT.anchorMax = new Vector2(1, 0.25f);
            scoreRT.offsetMin = Vector2.zero;
            scoreRT.offsetMax = Vector2.zero;
        }

        lsManager.levelButtons = levelButtons.ToArray();

        Button backBtn = CreateButton(canvasGO.transform, "Btn_Back", "返回", new Vector2(0.35f, 0.15f), new Vector2(0.65f, 0.23f));
        Button resetBtn = CreateButton(canvasGO.transform, "Btn_Reset", "重置进度", new Vector2(0.35f, 0.05f), new Vector2(0.65f, 0.13f));
        lsManager.backButton = backBtn;
        lsManager.resetButton = resetBtn;

        EditorSceneManager.SaveScene(scene);
        Debug.Log("[SetupScenesEditor] LevelSelect 场景已配置。");
    }

    static void SetupGameScene()
    {
        string[] scenes = { "Assets/Scenes/Game.unity", "Assets/Scenes/Level2.unity", "Assets/Scenes/Level3.unity" };
        foreach (string scenePath in scenes)
        {
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            if (scene.path == null) continue;

            // 修复 TowerBase
            int fixedCount = 0;
            var allTransforms = FindObjectsOfType<Transform>(true);
            foreach (var t in allTransforms)
            {
                if (!t.name.ToLower().Contains("tower_base")) continue;
                if (PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject))
                {
                    PrefabUtility.UnpackPrefabInstance(t.gameObject, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
                }
                GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
                if (t.GetComponent<TowerBase>() == null)
                {
                    t.gameObject.AddComponent<TowerBase>();
                    fixedCount++;
                }
                if (t.Find("pos") == null)
                {
                    GameObject pos = new GameObject("pos");
                    pos.transform.SetParent(t, false);
                    pos.transform.localPosition = Vector3.zero;
                }
            }
            Debug.Log($"[SetupScenesEditor] {scenePath} 修复了 {fixedCount} 个 TowerBase。");

            // 添加 AudioManager（如果不存在）
            if (FindObjectOfType<AudioManager>() == null)
            {
                GameObject audioManagerGO = new GameObject("AudioManager");
                AudioManager audioManager = audioManagerGO.AddComponent<AudioManager>();
                AudioSource musicSource = audioManagerGO.AddComponent<AudioSource>();
                AudioSource sfxSource = audioManagerGO.AddComponent<AudioSource>();
                AudioSource uiSource = audioManagerGO.AddComponent<AudioSource>();
                musicSource.playOnAwake = false;
                sfxSource.playOnAwake = false;
                uiSource.playOnAwake = false;
                audioManager.musicSource = musicSource;
                audioManager.sfxSource = sfxSource;
                audioManager.uiSource = uiSource;
            }

            // 添加 PauseMenu（如果不存在）
            if (FindObjectOfType<PauseMenu>() == null)
            {
                Canvas canvas = FindObjectOfType<Canvas>();
                if (canvas != null)
                {
                    GameObject pauseMenuGO = new GameObject("PauseMenu");
                    pauseMenuGO.transform.SetParent(canvas.transform, false);
                    pauseMenuGO.AddComponent<PauseMenu>();
                }
            }

            // EnemyManager 独立管理敌人生成，不再依赖 WaveManager
            EnemyManager enemyManager = FindObjectOfType<EnemyManager>();
            if (enemyManager != null)
            {
                enemyManager.enabled = false;
            }

            // 添加 FloatingTextManager（如果不存在）
            if (FindObjectOfType<FloatingTextManager>() == null)
            {
                GameObject ftmGO = new GameObject("FloatingTextManager");
                ftmGO.AddComponent<FloatingTextManager>();
            }

            // 添加 TutorialManager（如果不存在）
            if (FindObjectOfType<TutorialManager>() == null)
            {
                Canvas canvas = FindObjectOfType<Canvas>();
                if (canvas != null)
                {
                    GameObject tutorialGO = new GameObject("TutorialManager");
                    tutorialGO.transform.SetParent(canvas.transform, false);
                    tutorialGO.AddComponent<TutorialManager>();
                }
            }

            // 添加 VictoryPanel（如果不存在）
            if (FindObjectOfType<VictoryPanel>() == null)
            {
                Canvas canvas = FindObjectOfType<Canvas>();
                if (canvas != null)
                {
                    GameObject victoryPanelGO = new GameObject("VictoryPanel");
                    victoryPanelGO.transform.SetParent(canvas.transform, false);
                    VictoryPanel vp = victoryPanelGO.AddComponent<VictoryPanel>();
                    vp.panel = CreatePanel(victoryPanelGO.transform, "VictoryContent", new Vector2(0.25f, 0.25f), new Vector2(0.75f, 0.75f));
                }
            }

            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[SetupScenesEditor] {scenePath} 已配置。");
        }
    }

    static void SetupBuildSettings()
    {
        var scenes = new List<EditorBuildSettingsScene>
        {
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/LevelSelect.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Game.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level2.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level3.unity", true)
        };
        EditorBuildSettings.scenes = scenes.ToArray();
        Debug.Log("[SetupScenesEditor] Build Settings 已更新。");
    }

    static Text CreateText(Transform parent, string name, string content, int fontSize, Vector2 anchorMin, Vector2 anchorMax, Vector2 sizeDelta)
    {
        GameObject go = new GameObject(name, typeof(Text));
        go.transform.SetParent(parent, false);
        Text txt = go.GetComponent<Text>();
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txt.text = content;
        txt.fontSize = fontSize;
        txt.color = Color.white;
        txt.alignment = TextAnchor.MiddleCenter;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = sizeDelta;
        return txt;
    }

    static Button CreateButton(Transform parent, string name, string text, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject btnGO = new GameObject(name, typeof(Button), typeof(Image));
        btnGO.transform.SetParent(parent, false);
        Image img = btnGO.GetComponent<Image>();
        img.color = new Color(0.2f, 0.6f, 0.9f, 1f);
        Button btn = btnGO.GetComponent<Button>();

        RectTransform rt = btnGO.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = Vector2.zero;

        CreateText(btnGO.transform, "Text", text, 24, Vector2.zero, Vector2.one, Vector2.zero);
        return btn;
    }

    static Slider CreateSlider(Transform parent, string name, string label, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject sliderGO = new GameObject(name, typeof(Slider));
        sliderGO.transform.SetParent(parent, false);
        RectTransform rt = sliderGO.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = Vector2.zero;

        Slider slider = sliderGO.GetComponent<Slider>();

        GameObject bg = new GameObject("Background", typeof(Image));
        bg.transform.SetParent(sliderGO.transform, false);
        Image bgImg = bg.GetComponent<Image>();
        bgImg.color = Color.gray;
        RectTransform bgRT = bg.GetComponent<RectTransform>();
        bgRT.anchorMin = Vector2.zero;
        bgRT.anchorMax = Vector2.one;
        bgRT.offsetMin = Vector2.zero;
        bgRT.offsetMax = Vector2.zero;

        GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
        fillArea.transform.SetParent(sliderGO.transform, false);
        RectTransform fillAreaRT = fillArea.GetComponent<RectTransform>();
        fillAreaRT.anchorMin = Vector2.zero;
        fillAreaRT.anchorMax = Vector2.one;
        fillAreaRT.offsetMin = Vector2.zero;
        fillAreaRT.offsetMax = Vector2.zero;

        return slider;
    }

    static GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject panelGO = new GameObject(name, typeof(Image));
        panelGO.transform.SetParent(parent, false);
        Image img = panelGO.GetComponent<Image>();
        img.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);
        RectTransform rt = panelGO.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = Vector2.zero;
        return panelGO;
    }
}
