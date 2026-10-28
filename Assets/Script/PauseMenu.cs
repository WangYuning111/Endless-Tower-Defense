using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static PauseMenu Instance { get; private set; }

    [Header("Panel References")]
    public GameObject pausePanel;
    public GameObject settingsPanel;
    public GameObject confirmPanel;

    [Header("Pause Panel Buttons")]
    public Button resumeButton;
    public Button restartButton;
    public Button settingsButton;
    public Button quitToMenuButton;
    public Button quitGameButton;

    [Header("Settings Panel")]
    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    public Button settingsBackButton;

    [Header("Confirm Panel")]
    public Text confirmText;
    public Button confirmYesButton;
    public Button confirmNoButton;

    [Header("Background")]
    public Image backgroundOverlay;

    private bool isPaused = false;
    private string pendingAction = "";
    private Font legacyFont;
    private bool settingsOpenedFromPause = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == "MainMenu" || sceneName == "LevelSelect")
        {
            Destroy(gameObject);
            return;
        }

        InitializeUI();

        if (pausePanel != null)
            pausePanel.SetActive(false);
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
        if (confirmPanel != null)
            confirmPanel.SetActive(false);

        SetupButtonListeners();
        LoadSettings();
    }

    private void InitializeUI()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("PauseMenu: Canvas not found!");
            return;
        }

        if (backgroundOverlay == null)
        {
            GameObject bgObj = new GameObject("PauseBackground");
            bgObj.transform.SetParent(canvas.transform, false);
            backgroundOverlay = bgObj.AddComponent<Image>();
            backgroundOverlay.color = new Color(0.02f, 0.03f, 0.06f, 0.85f);
            bgObj.SetActive(false);

            RectTransform bgRect = bgObj.GetComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;
        }

        if (pausePanel == null)
        {
            GameObject panelObj = CreateStylishPanel(canvas.transform, "PausePanel", new Vector2(0.30f, 0.12f), new Vector2(0.70f, 0.88f), "游戏暂停", true);
            pausePanel = panelObj;

            // 内容容器（独立于装饰元素，避免 LayoutGroup 冲突）
            GameObject contentContainer = new GameObject("ContentContainer");
            contentContainer.transform.SetParent(pausePanel.transform, false);
            RectTransform contentRect = contentContainer.AddComponent<RectTransform>();
            contentRect.anchorMin = Vector2.zero;
            contentRect.anchorMax = Vector2.one;
            contentRect.sizeDelta = Vector2.zero;

            VerticalLayoutGroup contentLayout = contentContainer.AddComponent<VerticalLayoutGroup>();
            contentLayout.spacing = 10;
            contentLayout.padding = new RectOffset(40, 40, 80, 30);
            contentLayout.childAlignment = TextAnchor.MiddleCenter;
            contentLayout.childControlWidth = true;
            contentLayout.childControlHeight = true;
            contentLayout.childForceExpandWidth = true;
            contentLayout.childForceExpandHeight = false;

            CreatePauseButtons(contentContainer.transform);
        }
        CreateSettingsPanel(canvas.transform);
        CreateConfirmPanel(canvas.transform);
    }

    private GameObject CreateStylishPanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, string title, bool isMainPanel)
    {
        GameObject panelObj = new GameObject(name);
        panelObj.transform.SetParent(parent, false);
        panelObj.SetActive(false);

        RectTransform panelRect = panelObj.AddComponent<RectTransform>();
        panelRect.anchorMin = anchorMin;
        panelRect.anchorMax = anchorMax;
        panelRect.sizeDelta = Vector2.zero;
        panelRect.anchoredPosition = Vector2.zero;

        Image panelBg = panelObj.AddComponent<Image>();
        panelBg.color = new Color(0.04f, 0.06f, 0.10f, 0.97f);

        // 外发光边框 - 科技蓝色
        GameObject glowBorder = new GameObject("GlowBorder");
        glowBorder.transform.SetParent(panelObj.transform, false);
        RectTransform glowRect = glowBorder.AddComponent<RectTransform>();
        glowRect.anchorMin = Vector2.zero;
        glowRect.anchorMax = Vector2.one;
        glowRect.sizeDelta = Vector2.zero;
        glowRect.anchoredPosition = Vector2.zero;
        Image glowImage = glowBorder.AddComponent<Image>();
        glowImage.color = new Color(0.20f, 0.55f, 0.95f, 0.6f);

        // 主边框
        GameObject borderObj = new GameObject("Border");
        borderObj.transform.SetParent(panelObj.transform, false);
        RectTransform borderRect = borderObj.AddComponent<RectTransform>();
        borderRect.anchorMin = Vector2.zero;
        borderRect.anchorMax = Vector2.one;
        borderRect.sizeDelta = new Vector2(-8, -8);
        borderRect.anchoredPosition = Vector2.zero;
        Image borderImage = borderObj.AddComponent<Image>();
        borderImage.color = new Color(0.12f, 0.30f, 0.50f, 0.7f);

        // 内发光层
        GameObject innerGlow = new GameObject("InnerGlow");
        innerGlow.transform.SetParent(panelObj.transform, false);
        RectTransform innerRect = innerGlow.AddComponent<RectTransform>();
        innerRect.anchorMin = Vector2.zero;
        innerRect.anchorMax = Vector2.one;
        innerRect.sizeDelta = new Vector2(-16, -16);
        innerRect.anchoredPosition = Vector2.zero;
        Image innerImage = innerGlow.AddComponent<Image>();
        innerImage.color = new Color(0.15f, 0.40f, 0.70f, 0.1f);

        // 扫描线效果
        GameObject scanLines = new GameObject("ScanLines");
        scanLines.transform.SetParent(panelObj.transform, false);
        RectTransform scanRect = scanLines.AddComponent<RectTransform>();
        scanRect.anchorMin = Vector2.zero;
        scanRect.anchorMax = Vector2.one;
        scanRect.sizeDelta = new Vector2(-16, -16);
        scanRect.anchoredPosition = Vector2.zero;
        Image scanImage = scanLines.AddComponent<Image>();
        scanImage.color = new Color(0.08f, 0.15f, 0.25f, 0.04f);
        scanImage.raycastTarget = false;

        // 四角装饰
        float cornerSize = 24f;
        float cornerThick = 2.5f;
        Color cornerColor = new Color(0.35f, 0.70f, 1.0f, 0.6f);
        CreateCornerDecoration(panelObj.transform, "CornerTL", new Vector2(0, 1), new Vector2(1, -1), cornerSize, cornerThick, cornerColor);
        CreateCornerDecoration(panelObj.transform, "CornerTR", new Vector2(1, 1), new Vector2(-1, -1), cornerSize, cornerThick, cornerColor);
        CreateCornerDecoration(panelObj.transform, "CornerBL", new Vector2(0, 0), new Vector2(1, 1), cornerSize, cornerThick, cornerColor);
        CreateCornerDecoration(panelObj.transform, "CornerBR", new Vector2(1, 0), new Vector2(-1, 1), cornerSize, cornerThick, cornerColor);

        // 标题装饰线
        GameObject titleLine = new GameObject("TitleLine");
        titleLine.transform.SetParent(panelObj.transform, false);
        RectTransform lineRect = titleLine.AddComponent<RectTransform>();
        lineRect.anchorMin = new Vector2(0.2f, 0.90f);
        lineRect.anchorMax = new Vector2(0.8f, 0.91f);
        lineRect.sizeDelta = Vector2.zero;
        lineRect.anchoredPosition = Vector2.zero;
        Image lineImage = titleLine.AddComponent<Image>();
        lineImage.color = new Color(0.30f, 0.70f, 1.0f, 0.5f);

        // 标题
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(panelObj.transform, false);
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.92f);
        titleRect.anchorMax = new Vector2(0.5f, 0.98f);
        titleRect.sizeDelta = new Vector2(300, 40);
        titleRect.anchoredPosition = Vector2.zero;
        
        Text titleText = titleObj.AddComponent<Text>();
        titleText.text = title;
        titleText.fontSize = 36;
        titleText.color = new Color(0.60f, 0.85f, 1.0f);
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // 添加阴影效果
        Shadow shadow = titleObj.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0.3f, 0.6f, 0.8f);
        shadow.effectDistance = new Vector2(2, -2);

        if (isMainPanel)
        {
            // 面板自身仅作装饰容器，LayoutGroup 由外部 contentContainer 管理
        }

        return panelObj;
    }

    private void CreateCornerDecoration(Transform parent, string name, Vector2 anchorDir, Vector2 sizeDir, float size, float thickness, Color color)
    {
        // 水平线段
        GameObject hLine = new GameObject(name + "_H");
        hLine.transform.SetParent(parent, false);
        RectTransform hRect = hLine.AddComponent<RectTransform>();
        hRect.anchorMin = new Vector2(anchorDir.x, anchorDir.y);
        hRect.anchorMax = new Vector2(anchorDir.x, anchorDir.y);
        hRect.pivot = new Vector2(anchorDir.x > 0.5f ? 1 : 0, 0.5f);
        hRect.anchoredPosition = new Vector2(sizeDir.x * 12f, sizeDir.y * 12f);
        hRect.sizeDelta = new Vector2(size, thickness);
        Image hImg = hLine.AddComponent<Image>();
        hImg.color = color;
        hImg.raycastTarget = false;

        // 垂直线段
        GameObject vLine = new GameObject(name + "_V");
        vLine.transform.SetParent(parent, false);
        RectTransform vRect = vLine.AddComponent<RectTransform>();
        vRect.anchorMin = new Vector2(anchorDir.x, anchorDir.y);
        vRect.anchorMax = new Vector2(anchorDir.x, anchorDir.y);
        vRect.pivot = new Vector2(0.5f, anchorDir.y > 0.5f ? 1 : 0);
        vRect.anchoredPosition = new Vector2(sizeDir.x * 12f, sizeDir.y * 12f);
        vRect.sizeDelta = new Vector2(thickness, size);
        Image vImg = vLine.AddComponent<Image>();
        vImg.color = color;
        vImg.raycastTarget = false;

        // 角点发光
        GameObject dot = new GameObject(name + "_Dot");
        dot.transform.SetParent(parent, false);
        RectTransform dotRect = dot.AddComponent<RectTransform>();
        dotRect.anchorMin = new Vector2(anchorDir.x, anchorDir.y);
        dotRect.anchorMax = new Vector2(anchorDir.x, anchorDir.y);
        dotRect.pivot = new Vector2(0.5f, 0.5f);
        dotRect.anchoredPosition = new Vector2(sizeDir.x * 12f, sizeDir.y * 12f);
        dotRect.sizeDelta = new Vector2(thickness * 3, thickness * 3);
        Image dotImg = dot.AddComponent<Image>();
        dotImg.color = new Color(color.r, color.g, color.b, color.a * 1.3f);
        dotImg.raycastTarget = false;
    }

    private void CreatePauseButtons(Transform parent)
    {
        legacyFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        if (resumeButton == null)
        {
            resumeButton = CreateStylishButton(parent, "ResumeButton", "▶ 继续游戏", new Color(0.20f, 0.75f, 0.35f));
            resumeButton.onClick.AddListener(Resume);
        }

        if (restartButton == null)
        {
            restartButton = CreateStylishButton(parent, "RestartButton", "↻ 重新开始", new Color(0.25f, 0.55f, 0.85f));
            restartButton.onClick.AddListener(() => ShowConfirm("确定要重新开始吗？", "restart"));
        }

        if (settingsButton == null)
        {
            settingsButton = CreateStylishButton(parent, "SettingsButton", "⚙ 设置", new Color(0.55f, 0.65f, 0.80f));
            settingsButton.onClick.AddListener(ShowSettings);
        }

        if (quitToMenuButton == null)
        {
            quitToMenuButton = CreateStylishButton(parent, "QuitToMenuButton", "⌂ 回到主菜单", new Color(0.75f, 0.55f, 0.25f));
            quitToMenuButton.onClick.AddListener(() => ShowConfirm("确定要回到主菜单吗？", "menu"));
        }

        if (quitGameButton == null)
        {
            quitGameButton = CreateStylishButton(parent, "QuitGameButton", "✕ 退出游戏", new Color(0.85f, 0.35f, 0.35f));
            quitGameButton.onClick.AddListener(() => ShowConfirm("确定要退出游戏吗？", "quit"));
        }
    }

    private Button CreateStylishButton(Transform parent, string name, string text, Color accentColor)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);

        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0, 0.5f);
        btnRect.anchorMax = new Vector2(1, 0.5f);
        btnRect.sizeDelta = new Vector2(0, 55);

        LayoutElement layoutElement = btnObj.AddComponent<LayoutElement>();
        layoutElement.preferredHeight = 55;
        layoutElement.flexibleWidth = 1;

        // 按钮背景
        Image btnBg = btnObj.AddComponent<Image>();
        btnBg.color = new Color(0.08f, 0.12f, 0.18f, 0.95f);

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = btnBg;

        ColorBlock colors = btn.colors;
        colors.normalColor = new Color(0.08f, 0.12f, 0.18f, 0.95f);
        colors.highlightedColor = new Color(0.12f, 0.20f, 0.30f, 0.98f);
        colors.pressedColor = accentColor * 0.6f + Color.black * 0.4f;
        colors.disabledColor = new Color(0.06f, 0.08f, 0.12f, 0.5f);
        colors.fadeDuration = 0.15f;
        btn.colors = colors;

        // 左侧装饰条
        GameObject accentBar = new GameObject("AccentBar");
        accentBar.transform.SetParent(btnObj.transform, false);
        RectTransform accentRect = accentBar.AddComponent<RectTransform>();
        accentRect.anchorMin = new Vector2(0, 0.2f);
        accentRect.anchorMax = new Vector2(0, 0.8f);
        accentRect.sizeDelta = new Vector2(4, 0);
        accentRect.anchoredPosition = new Vector2(8, 0);
        Image accentImage = accentBar.AddComponent<Image>();
        accentImage.color = accentColor;

        // 底部发光线
        GameObject bottomLine = new GameObject("BottomLine");
        bottomLine.transform.SetParent(btnObj.transform, false);
        RectTransform lineRect = bottomLine.AddComponent<RectTransform>();
        lineRect.anchorMin = new Vector2(0, 0);
        lineRect.anchorMax = new Vector2(1, 0);
        lineRect.sizeDelta = new Vector2(-20, 2);
        lineRect.anchoredPosition = new Vector2(0, 3);
        Image lineImage = bottomLine.AddComponent<Image>();
        lineImage.color = accentColor * 0.6f;

        // 按钮文字
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        Text btnText = textObj.AddComponent<Text>();
        btnText.text = text;
        btnText.fontSize = 24;
        btnText.color = new Color(0.90f, 0.95f, 1.0f);
        btnText.alignment = TextAnchor.MiddleCenter;
        btnText.font = legacyFont;

        // 文字阴影
        Shadow textShadow = textObj.AddComponent<Shadow>();
        textShadow.effectColor = new Color(0f, 0.2f, 0.4f, 0.6f);
        textShadow.effectDistance = new Vector2(1, -1);

        return btn;
    }

    private void CreateSettingsPanel(Transform parent)
    {
        if (settingsPanel == null)
        {
            settingsPanel = CreateStylishPanel(parent, "PauseSettingsPanel", new Vector2(0.18f, 0.10f), new Vector2(0.82f, 0.90f), "游戏设置", false);
            settingsPanel.SetActive(false);
        }

        legacyFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        Transform settingsContent = settingsPanel.transform.Find("SettingsContent");
        if (settingsContent == null)
        {
            GameObject contentObj = new GameObject("SettingsContent");
            contentObj.transform.SetParent(settingsPanel.transform, false);

            RectTransform contentRect = contentObj.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0.05f, 0.05f);
            contentRect.anchorMax = new Vector2(0.95f, 0.86f);
            contentRect.sizeDelta = Vector2.zero;
            contentRect.anchoredPosition = Vector2.zero;

            VerticalLayoutGroup layout = contentObj.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 20;
            layout.padding = new RectOffset(50, 50, 40, 30);
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            // 音量说明
            CreateVolumeSection(contentObj.transform);

            if (masterVolumeSlider == null)
            {
                CreateStylishSlider(contentObj.transform, "MasterVolume", "🔊 主音量", ref masterVolumeSlider);
            }

            if (musicVolumeSlider == null)
            {
                CreateStylishSlider(contentObj.transform, "MusicVolume", "🎵 音乐音量", ref musicVolumeSlider);
            }

            if (sfxVolumeSlider == null)
            {
                CreateStylishSlider(contentObj.transform, "SFXVolume", "🔔 音效音量", ref sfxVolumeSlider);
            }

            // 分隔线
            CreateSeparator(contentObj.transform);

            if (settingsBackButton == null)
            {
                settingsBackButton = CreateStylishButton(contentObj.transform, "BackButton", "← 返回", new Color(0.40f, 0.60f, 0.85f));
                settingsBackButton.onClick.AddListener(HideSettings);
            }
        }
    }

    private void CreateVolumeSection(Transform parent)
    {
        GameObject sectionObj = new GameObject("VolumeSection");
        sectionObj.transform.SetParent(parent, false);

        RectTransform sectionRect = sectionObj.AddComponent<RectTransform>();
        sectionRect.anchorMin = new Vector2(0, 0.5f);
        sectionRect.anchorMax = new Vector2(1, 0.5f);
        sectionRect.sizeDelta = new Vector2(0, 44);

        LayoutElement layoutElement = sectionObj.AddComponent<LayoutElement>();
        layoutElement.preferredHeight = 44;
        layoutElement.flexibleWidth = 1;

        // 图标
        GameObject iconObj = new GameObject("Icon");
        iconObj.transform.SetParent(sectionObj.transform, false);
        RectTransform iconRect = iconObj.AddComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0, 0.25f);
        iconRect.anchorMax = new Vector2(0, 0.75f);
        iconRect.sizeDelta = new Vector2(34, 34);
        iconRect.anchoredPosition = new Vector2(17, 0);
        Text iconText = iconObj.AddComponent<Text>();
        iconText.text = "♪";
        iconText.fontSize = 30;
        iconText.color = new Color(0.30f, 0.70f, 1.0f);
        iconText.alignment = TextAnchor.MiddleCenter;
        iconText.font = legacyFont;

        Shadow iconShadow = iconObj.AddComponent<Shadow>();
        iconShadow.effectColor = new Color(0f, 0.3f, 0.6f, 0.5f);
        iconShadow.effectDistance = new Vector2(1, -1);

        // 标题
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(sectionObj.transform, false);
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.1f, 0.2f);
        titleRect.anchorMax = new Vector2(0.5f, 0.8f);
        titleRect.sizeDelta = Vector2.zero;
        Text titleText = titleObj.AddComponent<Text>();
        titleText.text = "音量设置";
        titleText.fontSize = 26;
        titleText.color = new Color(0.60f, 0.85f, 1.0f);
        titleText.alignment = TextAnchor.MiddleLeft;
        titleText.font = legacyFont;

        Shadow titleShadow = titleObj.AddComponent<Shadow>();
        titleShadow.effectColor = new Color(0f, 0.3f, 0.6f, 0.5f);
        titleShadow.effectDistance = new Vector2(2, -2);

        // 右侧装饰线
        GameObject decoLine = new GameObject("DecoLine");
        decoLine.transform.SetParent(sectionObj.transform, false);
        RectTransform decoRect = decoLine.AddComponent<RectTransform>();
        decoRect.anchorMin = new Vector2(0.55f, 0.45f);
        decoRect.anchorMax = new Vector2(0.95f, 0.55f);
        decoRect.sizeDelta = Vector2.zero;
        Image decoImg = decoLine.AddComponent<Image>();
        decoImg.color = new Color(0.15f, 0.35f, 0.60f, 0.4f);
        decoImg.raycastTarget = false;
    }

    private void CreateSeparator(Transform parent)
    {
        GameObject sepObj = new GameObject("Separator");
        sepObj.transform.SetParent(parent, false);

        RectTransform sepRect = sepObj.AddComponent<RectTransform>();
        sepRect.anchorMin = new Vector2(0.1f, 0.5f);
        sepRect.anchorMax = new Vector2(0.9f, 0.5f);
        sepRect.sizeDelta = new Vector2(0, 2);
        sepRect.anchoredPosition = Vector2.zero;

        LayoutElement layoutElement = sepObj.AddComponent<LayoutElement>();
        layoutElement.preferredHeight = 2;
        layoutElement.flexibleWidth = 1;

        Image sepImage = sepObj.AddComponent<Image>();
        sepImage.color = new Color(0.20f, 0.45f, 0.75f, 0.5f);
    }

    private void CreateStylishSlider(Transform parent, string name, string label, ref Slider slider)
    {
        GameObject sliderObj = new GameObject(name);
        sliderObj.transform.SetParent(parent, false);

        RectTransform sliderRect = sliderObj.AddComponent<RectTransform>();
        sliderRect.anchorMin = new Vector2(0, 0.5f);
        sliderRect.anchorMax = new Vector2(1, 0.5f);
        sliderRect.sizeDelta = new Vector2(0, 56);

        LayoutElement layoutElement = sliderObj.AddComponent<LayoutElement>();
        layoutElement.preferredHeight = 56;
        layoutElement.flexibleWidth = 1;

        // 标签
        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(sliderObj.transform, false);
        RectTransform labelRect = labelObj.AddComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0, 0.55f);
        labelRect.anchorMax = new Vector2(0.25f, 1.0f);
        labelRect.sizeDelta = Vector2.zero;

        Text labelText = labelObj.AddComponent<Text>();
        labelText.text = label;
        labelText.fontSize = 22;
        labelText.color = new Color(0.70f, 0.88f, 1.0f);
        labelText.alignment = TextAnchor.MiddleLeft;
        labelText.font = legacyFont;

        Shadow labelShadow = labelObj.AddComponent<Shadow>();
        labelShadow.effectColor = new Color(0f, 0.3f, 0.6f, 0.5f);
        labelShadow.effectDistance = new Vector2(2, -2);

        // 滑块容器
        GameObject sliderContainer = new GameObject("SliderContainer");
        sliderContainer.transform.SetParent(sliderObj.transform, false);
        RectTransform containerRect = sliderContainer.AddComponent<RectTransform>();
        containerRect.anchorMin = new Vector2(0.28f, 0.15f);
        containerRect.anchorMax = new Vector2(1.0f, 0.85f);
        containerRect.sizeDelta = Vector2.zero;

        // Slider
        slider = sliderContainer.AddComponent<Slider>();
        slider.minValue = 0;
        slider.maxValue = 1;
        slider.value = 0.8f;

        // 轨道背景
        GameObject trackBg = new GameObject("TrackBg");
        trackBg.transform.SetParent(sliderContainer.transform, false);
        RectTransform trackRect = trackBg.AddComponent<RectTransform>();
        trackRect.anchorMin = new Vector2(0, 0.3f);
        trackRect.anchorMax = new Vector2(1, 0.7f);
        trackRect.sizeDelta = Vector2.zero;
        Image trackImage = trackBg.AddComponent<Image>();
        trackImage.color = new Color(0.06f, 0.10f, 0.20f, 0.95f);

        // 轨道边框
        GameObject trackBorder = new GameObject("TrackBorder");
        trackBorder.transform.SetParent(trackBg.transform, false);
        RectTransform trackBorderRect = trackBorder.AddComponent<RectTransform>();
        trackBorderRect.anchorMin = Vector2.zero;
        trackBorderRect.anchorMax = Vector2.one;
        trackBorderRect.sizeDelta = new Vector2(4, 4);
        Image trackBorderImg = trackBorder.AddComponent<Image>();
        trackBorderImg.color = new Color(0.15f, 0.35f, 0.60f, 0.5f);
        trackBorderImg.raycastTarget = false;

        // 填充
        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(sliderContainer.transform, false);
        RectTransform fillRect = fill.AddComponent<RectTransform>();
        fillRect.anchorMin = new Vector2(0, 0.25f);
        fillRect.anchorMax = new Vector2(0.5f, 0.75f);
        fillRect.sizeDelta = Vector2.zero;
        Image fillImage = fill.AddComponent<Image>();
        fillImage.color = new Color(0.20f, 0.55f, 0.95f, 1.0f);
        slider.fillRect = fillRect;

        // 填充发光
        GameObject fillGlow = new GameObject("FillGlow");
        fillGlow.transform.SetParent(fill.transform, false);
        RectTransform fillGlowRect = fillGlow.AddComponent<RectTransform>();
        fillGlowRect.anchorMin = Vector2.zero;
        fillGlowRect.anchorMax = Vector2.one;
        fillGlowRect.sizeDelta = new Vector2(0, 3);
        fillGlowRect.anchoredPosition = new Vector2(0, 1);
        Image fillGlowImg = fillGlow.AddComponent<Image>();
        fillGlowImg.color = new Color(0.40f, 0.75f, 1.0f, 0.3f);
        fillGlowImg.raycastTarget = false;

        // 滑块
        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(sliderContainer.transform, false);
        RectTransform handleRect = handle.AddComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(24, 24);
        handleRect.anchoredPosition = new Vector2(110, 0);
        Image handleImage = handle.AddComponent<Image>();
        handleImage.color = new Color(0.45f, 0.80f, 1.0f, 1.0f);
        slider.handleRect = handleRect;

        // 滑块外发光
        GameObject handleGlow = new GameObject("HandleGlow");
        handleGlow.transform.SetParent(handle.transform, false);
        RectTransform glowRect = handleGlow.AddComponent<RectTransform>();
        glowRect.anchorMin = Vector2.zero;
        glowRect.anchorMax = Vector2.one;
        glowRect.sizeDelta = new Vector2(12, 12);
        Image glowImage = handleGlow.AddComponent<Image>();
        glowImage.color = new Color(0.20f, 0.55f, 0.95f, 0.4f);
        glowRect.SetAsFirstSibling();

        // 滑块高光
        GameObject handleHighlight = new GameObject("HandleHighlight");
        handleHighlight.transform.SetParent(handle.transform, false);
        RectTransform highlightRect = handleHighlight.AddComponent<RectTransform>();
        highlightRect.anchorMin = new Vector2(0.2f, 0.5f);
        highlightRect.anchorMax = new Vector2(0.8f, 0.9f);
        highlightRect.sizeDelta = new Vector2(0, 5);
        highlightRect.anchoredPosition = new Vector2(0, 3);
        Image highlightImage = handleHighlight.AddComponent<Image>();
        highlightImage.color = new Color(1f, 1f, 1f, 0.35f);
    }

    private void CreateConfirmPanel(Transform parent)
    {
        if (confirmPanel == null)
        {
            GameObject confirmObj = CreateStylishPanel(parent, "ConfirmPanel", new Vector2(0.30f, 0.30f), new Vector2(0.70f, 0.70f), "", false);
            confirmPanel = confirmObj;
            confirmPanel.SetActive(false);
        }

        if (confirmText == null)
        {
            GameObject textObj = new GameObject("ConfirmText");
            textObj.transform.SetParent(confirmPanel.transform, false);
            RectTransform textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = new Vector2(0, 0.55f);
            textRect.anchorMax = new Vector2(1, 0.85f);
            textRect.sizeDelta = Vector2.zero;

            confirmText = textObj.AddComponent<Text>();
            confirmText.text = "确定要执行此操作吗？";
            confirmText.fontSize = 28;
            confirmText.color = new Color(0.90f, 0.95f, 1.0f);
            confirmText.alignment = TextAnchor.MiddleCenter;
            confirmText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            Shadow textShadow = textObj.AddComponent<Shadow>();
            textShadow.effectColor = new Color(0f, 0.2f, 0.4f, 0.6f);
            textShadow.effectDistance = new Vector2(2, -2);
        }

        Transform btnRow = confirmPanel.transform.Find("BtnRow");
        if (btnRow == null)
        {
            GameObject rowObj = new GameObject("BtnRow");
            rowObj.transform.SetParent(confirmPanel.transform, false);
            RectTransform rowRect = rowObj.AddComponent<RectTransform>();
            rowRect.anchorMin = new Vector2(0.1f, 0.10f);
            rowRect.anchorMax = new Vector2(0.9f, 0.40f);
            rowRect.sizeDelta = Vector2.zero;

            HorizontalLayoutGroup hLayout = rowObj.AddComponent<HorizontalLayoutGroup>();
            hLayout.spacing = 30;
            hLayout.padding = new RectOffset(20, 20, 0, 0);
            hLayout.childAlignment = TextAnchor.MiddleCenter;
            hLayout.childControlWidth = true;
            hLayout.childControlHeight = true;
        }

        if (confirmYesButton == null)
        {
            confirmYesButton = CreateStylishButton(confirmPanel.transform.Find("BtnRow"), "YesButton", "✓ 是", new Color(0.25f, 0.75f, 0.40f));
            confirmYesButton.onClick.AddListener(ConfirmYes);
        }

        if (confirmNoButton == null)
        {
            confirmNoButton = CreateStylishButton(confirmPanel.transform.Find("BtnRow"), "NoButton", "✕ 否", new Color(0.75f, 0.35f, 0.35f));
            confirmNoButton.onClick.AddListener(ConfirmNo);
        }
    }

    private Button CreateButton(Transform parent, string name, string text)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);

        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0, 0.5f);
        btnRect.anchorMax = new Vector2(1, 0.5f);
        btnRect.sizeDelta = new Vector2(0, 50);

        LayoutElement layoutElement = btnObj.AddComponent<LayoutElement>();
        layoutElement.preferredHeight = 50;
        layoutElement.flexibleWidth = 1;

        Image btnImage = btnObj.AddComponent<Image>();
        btnImage.color = new Color(0.12f, 0.22f, 0.38f, 0.92f);

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = btnImage;

        ColorBlock colors = btn.colors;
        colors.normalColor = new Color(0.12f, 0.22f, 0.38f, 0.92f);
        colors.highlightedColor = new Color(0.2f, 0.4f, 0.65f, 1f);
        colors.pressedColor = new Color(0.08f, 0.16f, 0.3f, 1f);
        colors.disabledColor = new Color(0.08f, 0.12f, 0.18f, 0.5f);
        colors.fadeDuration = 0.12f;
        btn.colors = colors;

        // 按钮底部装饰线
        GameObject lineObj = new GameObject("BottomLine");
        lineObj.transform.SetParent(btnObj.transform, false);
        RectTransform lineRect = lineObj.AddComponent<RectTransform>();
        lineRect.anchorMin = new Vector2(0, 0);
        lineRect.anchorMax = new Vector2(1, 0);
        lineRect.sizeDelta = new Vector2(-20, 2);
        lineRect.anchoredPosition = new Vector2(0, 4);
        Image lineImage = lineObj.AddComponent<Image>();
        lineImage.color = new Color(0.4f, 0.65f, 0.9f, 0.4f);

        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);

        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        textRect.offsetMin = new Vector2(0, 2);

        Text btnText = textObj.AddComponent<Text>();
        btnText.text = text;
        btnText.fontSize = 22;
        btnText.color = new Color(0.9f, 0.95f, 1.0f);
        btnText.alignment = TextAnchor.MiddleCenter;
        btnText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        return btn;
    }

    private void CreateSlider(Transform parent, string name, string label, ref Slider slider)
    {
        GameObject sliderObj = new GameObject(name);
        sliderObj.transform.SetParent(parent, false);

        RectTransform sliderRect = sliderObj.AddComponent<RectTransform>();
        sliderRect.anchorMin = new Vector2(0, 0.5f);
        sliderRect.anchorMax = new Vector2(1, 0.5f);
        sliderRect.sizeDelta = new Vector2(0, 56);

        // 标签
        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(sliderObj.transform, false);

        RectTransform labelRect = labelObj.AddComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0, 0.65f);
        labelRect.anchorMax = new Vector2(0.35f, 1.0f);
        labelRect.sizeDelta = Vector2.zero;
        labelRect.anchoredPosition = Vector2.zero;

        Text labelText = labelObj.AddComponent<Text>();
        labelText.text = label;
        labelText.fontSize = 20;
        labelText.color = new Color(0.75f, 0.85f, 0.95f);
        labelText.alignment = TextAnchor.MiddleLeft;
        labelText.font = legacyFont;

        // 数值显示
        GameObject valueObj = new GameObject("ValueText");
        valueObj.transform.SetParent(sliderObj.transform, false);
        RectTransform valueRect = valueObj.AddComponent<RectTransform>();
        valueRect.anchorMin = new Vector2(0.75f, 0.65f);
        valueRect.anchorMax = new Vector2(1.0f, 1.0f);
        valueRect.sizeDelta = Vector2.zero;
        Text valueText = valueObj.AddComponent<Text>();
        valueText.text = "100%";
        valueText.fontSize = 18;
        valueText.color = new Color(0.5f, 0.7f, 0.95f);
        valueText.alignment = TextAnchor.MiddleRight;
        valueText.font = legacyFont;

        slider = sliderObj.AddComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;

        // 滑块背景轨道
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(sliderObj.transform, false);
        RectTransform bgRect = bgObj.AddComponent<RectTransform>();
        bgRect.anchorMin = new Vector2(0, 0.15f);
        bgRect.anchorMax = new Vector2(1, 0.45f);
        bgRect.sizeDelta = new Vector2(-16, 0);
        bgRect.anchoredPosition = new Vector2(-8, 0);
        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.color = new Color(0.08f, 0.12f, 0.18f, 1f);

        // 滑块填充
        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(sliderObj.transform, false);
        RectTransform fillRect = fillObj.AddComponent<RectTransform>();
        fillRect.anchorMin = new Vector2(0, 0.15f);
        fillRect.anchorMax = new Vector2(1, 0.45f);
        fillRect.sizeDelta = new Vector2(-16, 0);
        fillRect.anchoredPosition = new Vector2(-8, 0);
        Image fillImage = fillObj.AddComponent<Image>();
        fillImage.color = new Color(0.25f, 0.55f, 0.9f, 1f);
        slider.fillRect = fillRect;

        // 滑块手柄
        GameObject handleObj = new GameObject("Handle");
        handleObj.transform.SetParent(sliderObj.transform, false);
        RectTransform handleRect = handleObj.AddComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(18, 18);
        Image handleImage = handleObj.AddComponent<Image>();
        handleImage.color = new Color(0.6f, 0.8f, 1.0f, 1f);
        slider.handleRect = handleRect;
        slider.targetGraphic = handleImage;

        Slider tempSlider = slider;
        Text tempValueText = valueText;
        if (name == "MasterVolume")
        {
            tempSlider.onValueChanged.AddListener((value) =>
            {
                if (AudioManager.Instance != null)
                    AudioManager.Instance.SetMasterVolume(value);
                if (tempValueText != null)
                    tempValueText.text = Mathf.RoundToInt(value * 100) + "%";
            });
        }
        else if (name == "MusicVolume")
        {
            tempSlider.onValueChanged.AddListener((value) =>
            {
                if (AudioManager.Instance != null)
                    AudioManager.Instance.SetMusicVolume(value);
                if (tempValueText != null)
                    tempValueText.text = Mathf.RoundToInt(value * 100) + "%";
            });
        }
        else if (name == "SFXVolume")
        {
            tempSlider.onValueChanged.AddListener((value) =>
            {
                if (AudioManager.Instance != null)
                    AudioManager.Instance.SetSFXVolume(value);
                if (tempValueText != null)
                    tempValueText.text = Mathf.RoundToInt(value * 100) + "%";
            });
        }
    }

    private void SetupButtonListeners()
    {
        if (resumeButton != null)
        {
            resumeButton.onClick.RemoveAllListeners();
            resumeButton.onClick.AddListener(Resume);
        }

        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(() => ShowConfirm("确定要重新开始吗？", "restart"));
        }

        if (settingsButton != null)
        {
            settingsButton.onClick.RemoveAllListeners();
            settingsButton.onClick.AddListener(ShowSettings);
        }

        if (quitToMenuButton != null)
        {
            quitToMenuButton.onClick.RemoveAllListeners();
            quitToMenuButton.onClick.AddListener(() => ShowConfirm("确定要回到主菜单吗？", "menu"));
        }

        if (quitGameButton != null)
        {
            quitGameButton.onClick.RemoveAllListeners();
            quitGameButton.onClick.AddListener(() => ShowConfirm("确定要退出游戏吗？", "quit"));
        }

        if (settingsBackButton != null)
        {
            settingsBackButton.onClick.RemoveAllListeners();
            settingsBackButton.onClick.AddListener(HideSettings);
        }

        if (confirmYesButton != null)
        {
            confirmYesButton.onClick.RemoveAllListeners();
            confirmYesButton.onClick.AddListener(ConfirmYes);
        }

        if (confirmNoButton != null)
        {
            confirmNoButton.onClick.RemoveAllListeners();
            confirmNoButton.onClick.AddListener(ConfirmNo);
        }
    }

    private void LoadSettings()
    {
        if (masterVolumeSlider != null)
            masterVolumeSlider.value = SaveManager.MasterVolume;
        if (musicVolumeSlider != null)
            musicVolumeSlider.value = SaveManager.MusicVolume;
        if (sfxVolumeSlider != null)
            sfxVolumeSlider.value = SaveManager.SFXVolume;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            string sceneName = SceneManager.GetActiveScene().name;
            if (sceneName == "MainMenu" || sceneName == "LevelSelect")
                return;
            
            Transform mainPage = transform.parent?.Find("MainPage");
            if (mainPage != null && mainPage.gameObject.activeSelf)
                return;
            
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (isPaused)
        {
            Resume();
        }
        else
        {
            Pause();
        }
    }

    public void Pause()
    {
        if (isPaused) return;

        isPaused = true;
        Time.timeScale = 0;

        if (backgroundOverlay != null)
            backgroundOverlay.gameObject.SetActive(true);
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
        if (confirmPanel != null)
            confirmPanel.SetActive(false);
        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
            StartCoroutine(AnimatePanelScale(pausePanel.transform, 0.85f, 1f, 0.08f));
        }

        Debug.Log("[PauseMenu] 游戏已暂停");
    }

    public void Resume()
    {
        if (!isPaused) return;

        isPaused = false;
        Time.timeScale = 1;

        if (pausePanel != null)
            pausePanel.SetActive(false);
        if (backgroundOverlay != null)
            backgroundOverlay.gameObject.SetActive(false);
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
        if (confirmPanel != null)
            confirmPanel.SetActive(false);

        Debug.Log("[PauseMenu] 游戏已继续");
    }

    public void HidePauseMenu()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);
        if (backgroundOverlay != null)
            backgroundOverlay.gameObject.SetActive(false);
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
        if (confirmPanel != null)
            confirmPanel.SetActive(false);
        
        isPaused = false;
    }

    private System.Collections.IEnumerator AnimatePanelScale(Transform panel, float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float scale = Mathf.Lerp(from, to, Mathf.SmoothStep(0, 1, t));
            panel.localScale = new Vector3(scale, scale, 1f);
            yield return null;
        }
        panel.localScale = Vector3.one;
    }

    public void ShowSettings()
    {
        bool wasPaused = pausePanel != null && pausePanel.activeSelf;
        settingsOpenedFromPause = wasPaused;
        
        if (wasPaused && pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
        
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
            StartCoroutine(AnimatePanelScale(settingsPanel.transform.Find("Border") ?? settingsPanel.transform, 0.9f, 1f, 0.1f));
        }
    }

    private void HideSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
        
        if (settingsOpenedFromPause)
        {
            if (pausePanel != null)
            {
                pausePanel.SetActive(true);
            }
            settingsOpenedFromPause = false;
        }
    }

    private void ShowConfirm(string message, string action)
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        pendingAction = action;
        if (confirmText != null)
            confirmText.text = message;
        if (confirmPanel != null)
            confirmPanel.SetActive(true);
    }

    private void ConfirmYes()
    {
        if (confirmPanel != null)
            confirmPanel.SetActive(false);

        switch (pendingAction)
        {
            case "restart":
                RestartGame();
                break;
            case "menu":
                ReturnToMenu();
                break;
            case "quit":
                QuitGame();
                break;
        }

        pendingAction = "";
    }

    private void ConfirmNo()
    {
        if (confirmPanel != null)
            confirmPanel.SetActive(false);
        if (pausePanel != null)
            pausePanel.SetActive(true);
        pendingAction = "";
    }

    private void RestartGame()
    {
        if (backgroundOverlay != null)
            backgroundOverlay.gameObject.SetActive(false);
        if (pausePanel != null)
            pausePanel.SetActive(false);
        if (confirmPanel != null)
            confirmPanel.SetActive(false);
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
        
        isPaused = false;
        
        UIManager ui = FindObjectOfType<UIManager>();
        if (ui != null)
        {
            ui.RestartGame();
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Game");
        }
    }

    private void ReturnToMenu()
    {
        Time.timeScale = 1f;
        isPaused = false;
        
        UIManager ui = FindObjectOfType<UIManager>();
        if (ui != null)
        {
            ui.ReturnToMainMenu();
        }
        else
        {
            SceneManager.LoadScene("Game");
        }
    }

    private void QuitGame()
    {
        Time.timeScale = 1;
        isPaused = false;
        Debug.Log("[PauseMenu] 退出游戏");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public bool IsPaused => isPaused;
}
