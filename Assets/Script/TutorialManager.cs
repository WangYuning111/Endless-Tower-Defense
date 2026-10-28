using UnityEngine;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; }

    public GameObject tutorialPanel;
    public Text titleText;
    public Text descriptionText;
    public Button nextButton;
    public Button skipButton;

    private readonly string[] titles = {
        "欢迎来到塔防世界！",
        "建造防御塔",
        "消灭敌人",
        "保护水晶"
    };

    private readonly string[] descriptions = {
        "敌人将从路径起点出现，试图摧毁你的水晶。",
        "点击地面上的塔基，消耗金币建造防御塔来阻挡敌人。",
        "防御塔会自动攻击范围内的敌人，合理搭配是关键。",
        "不要让敌人耗尽水晶的血量，坚持消灭所有敌人即可获胜！"
    };

    private int currentStep = 0;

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

    void Start()
    {
        if (SaveManager.TutorialComplete)
        {
            HideTutorial();
            return;
        }

        InitializeUI();
        SetupButtons();
        ShowStep(0);
    }

    private void InitializeUI()
    {
        if (tutorialPanel != null) return;

        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null) return;

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // 全屏遮罩
        GameObject panelObj = new GameObject("TutorialPanel");
        panelObj.transform.SetParent(canvas.transform, false);
        tutorialPanel = panelObj;

        Image bg = panelObj.AddComponent<Image>();
        bg.color = new Color(0.02f, 0.03f, 0.06f, 0.88f);

        RectTransform rect = panelObj.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;

        // 内容面板
        GameObject contentObj = new GameObject("Content");
        contentObj.transform.SetParent(panelObj.transform, false);
        RectTransform contentRect = contentObj.AddComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0.20f, 0.18f);
        contentRect.anchorMax = new Vector2(0.80f, 0.82f);
        contentRect.sizeDelta = Vector2.zero;

        // 外发光边框
        GameObject glowBorder = new GameObject("GlowBorder");
        glowBorder.transform.SetParent(contentObj.transform, false);
        RectTransform glowRect = glowBorder.AddComponent<RectTransform>();
        glowRect.anchorMin = Vector2.zero;
        glowRect.anchorMax = Vector2.one;
        glowRect.sizeDelta = Vector2.zero;
        Image glowImg = glowBorder.AddComponent<Image>();
        glowImg.color = new Color(0.20f, 0.55f, 0.95f, 0.5f);

        // 主边框
        GameObject borderObj = new GameObject("Border");
        borderObj.transform.SetParent(contentObj.transform, false);
        RectTransform borderRect = borderObj.AddComponent<RectTransform>();
        borderRect.anchorMin = Vector2.zero;
        borderRect.anchorMax = Vector2.one;
        borderRect.sizeDelta = new Vector2(-8, -8);
        Image borderImg = borderObj.AddComponent<Image>();
        borderImg.color = new Color(0.12f, 0.30f, 0.50f, 0.7f);

        // 背景
        Image contentBg = contentObj.AddComponent<Image>();
        contentBg.color = new Color(0.04f, 0.06f, 0.10f, 0.97f);

        // 内发光
        GameObject innerGlow = new GameObject("InnerGlow");
        innerGlow.transform.SetParent(contentObj.transform, false);
        RectTransform innerRect = innerGlow.AddComponent<RectTransform>();
        innerRect.anchorMin = Vector2.zero;
        innerRect.anchorMax = Vector2.one;
        innerRect.sizeDelta = new Vector2(-16, -16);
        Image innerImg = innerGlow.AddComponent<Image>();
        innerImg.color = new Color(0.15f, 0.40f, 0.70f, 0.08f);

        // 四角装饰
        float cornerSize = 20f;
        float cornerThick = 2f;
        Color cornerColor = new Color(0.35f, 0.70f, 1.0f, 0.5f);
        CreateCornerDecoration(contentObj.transform, "CornerTL", new Vector2(0, 1), new Vector2(1, -1), cornerSize, cornerThick, cornerColor);
        CreateCornerDecoration(contentObj.transform, "CornerTR", new Vector2(1, 1), new Vector2(-1, -1), cornerSize, cornerThick, cornerColor);
        CreateCornerDecoration(contentObj.transform, "CornerBL", new Vector2(0, 0), new Vector2(1, 1), cornerSize, cornerThick, cornerColor);
        CreateCornerDecoration(contentObj.transform, "CornerBR", new Vector2(1, 0), new Vector2(-1, 1), cornerSize, cornerThick, cornerColor);

        // 步骤指示器
        GameObject stepIndicator = new GameObject("StepIndicator");
        stepIndicator.transform.SetParent(contentObj.transform, false);
        RectTransform stepRect = stepIndicator.AddComponent<RectTransform>();
        stepRect.anchorMin = new Vector2(0.5f, 0.88f);
        stepRect.anchorMax = new Vector2(0.5f, 0.95f);
        stepRect.sizeDelta = new Vector2(200, 28);
        Text stepText = stepIndicator.AddComponent<Text>();
        stepText.fontSize = 18;
        stepText.color = new Color(0.40f, 0.65f, 0.90f);
        stepText.alignment = TextAnchor.MiddleCenter;
        stepText.font = font;

        // 标题
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(contentObj.transform, false);
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.05f, 0.62f);
        titleRect.anchorMax = new Vector2(0.95f, 0.86f);
        titleRect.sizeDelta = Vector2.zero;
        titleText = titleObj.AddComponent<Text>();
        titleText.fontSize = 32;
        titleText.color = new Color(0.50f, 0.78f, 1.0f);
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.font = font;

        Shadow titleShadow = titleObj.AddComponent<Shadow>();
        titleShadow.effectColor = new Color(0f, 0.3f, 0.6f, 0.6f);
        titleShadow.effectDistance = new Vector2(2, -2);

        // 分隔线
        GameObject sepLine = new GameObject("SepLine");
        sepLine.transform.SetParent(contentObj.transform, false);
        RectTransform sepRect = sepLine.AddComponent<RectTransform>();
        sepRect.anchorMin = new Vector2(0.2f, 0.58f);
        sepRect.anchorMax = new Vector2(0.8f, 0.59f);
        sepRect.sizeDelta = Vector2.zero;
        Image sepImg = sepLine.AddComponent<Image>();
        sepImg.color = new Color(0.20f, 0.45f, 0.75f, 0.4f);

        // 描述
        GameObject descObj = new GameObject("Description");
        descObj.transform.SetParent(contentObj.transform, false);
        RectTransform descRect = descObj.AddComponent<RectTransform>();
        descRect.anchorMin = new Vector2(0.08f, 0.30f);
        descRect.anchorMax = new Vector2(0.92f, 0.55f);
        descRect.sizeDelta = Vector2.zero;
        descriptionText = descObj.AddComponent<Text>();
        descriptionText.fontSize = 24;
        descriptionText.color = new Color(0.85f, 0.90f, 0.95f);
        descriptionText.alignment = TextAnchor.MiddleCenter;
        descriptionText.font = font;

        Shadow descShadow = descObj.AddComponent<Shadow>();
        descShadow.effectColor = new Color(0f, 0.15f, 0.3f, 0.5f);
        descShadow.effectDistance = new Vector2(1, -1);

        // 按钮行
        GameObject btnRow = new GameObject("ButtonRow");
        btnRow.transform.SetParent(contentObj.transform, false);
        RectTransform btnRowRect = btnRow.AddComponent<RectTransform>();
        btnRowRect.anchorMin = new Vector2(0.1f, 0.06f);
        btnRowRect.anchorMax = new Vector2(0.9f, 0.24f);
        btnRowRect.sizeDelta = Vector2.zero;

        HorizontalLayoutGroup hLayout = btnRow.AddComponent<HorizontalLayoutGroup>();
        hLayout.spacing = 30;
        hLayout.padding = new RectOffset(20, 20, 0, 0);
        hLayout.childAlignment = TextAnchor.MiddleCenter;
        hLayout.childControlWidth = true;
        hLayout.childControlHeight = true;
        hLayout.childForceExpandWidth = true;

        skipButton = CreateTutorialButton(btnRow.transform, "SkipButton", "跳 过", new Color(0.55f, 0.65f, 0.80f));
        nextButton = CreateTutorialButton(btnRow.transform, "NextButton", "下一步", new Color(0.20f, 0.75f, 0.35f));
    }

    private void CreateCornerDecoration(Transform parent, string name, Vector2 anchorDir, Vector2 sizeDir, float size, float thickness, Color color)
    {
        GameObject hLine = new GameObject(name + "_H");
        hLine.transform.SetParent(parent, false);
        RectTransform hRect = hLine.AddComponent<RectTransform>();
        hRect.anchorMin = new Vector2(anchorDir.x, anchorDir.y);
        hRect.anchorMax = new Vector2(anchorDir.x, anchorDir.y);
        hRect.pivot = new Vector2(anchorDir.x > 0.5f ? 1 : 0, 0.5f);
        hRect.anchoredPosition = new Vector2(sizeDir.x * 10f, sizeDir.y * 10f);
        hRect.sizeDelta = new Vector2(size, thickness);
        Image hImg = hLine.AddComponent<Image>();
        hImg.color = color;
        hImg.raycastTarget = false;

        GameObject vLine = new GameObject(name + "_V");
        vLine.transform.SetParent(parent, false);
        RectTransform vRect = vLine.AddComponent<RectTransform>();
        vRect.anchorMin = new Vector2(anchorDir.x, anchorDir.y);
        vRect.anchorMax = new Vector2(anchorDir.x, anchorDir.y);
        vRect.pivot = new Vector2(0.5f, anchorDir.y > 0.5f ? 1 : 0);
        vRect.anchoredPosition = new Vector2(sizeDir.x * 10f, sizeDir.y * 10f);
        vRect.sizeDelta = new Vector2(thickness, size);
        Image vImg = vLine.AddComponent<Image>();
        vImg.color = color;
        vImg.raycastTarget = false;
    }

    private Button CreateTutorialButton(Transform parent, string name, string label, Color accentColor)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);

        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.sizeDelta = new Vector2(0, 50);

        LayoutElement layoutElement = btnObj.AddComponent<LayoutElement>();
        layoutElement.preferredHeight = 50;
        layoutElement.flexibleWidth = 1;

        Image btnImage = btnObj.AddComponent<Image>();
        btnImage.color = new Color(0.08f, 0.12f, 0.18f, 0.95f);

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = btnImage;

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
        Image accentImg = accentBar.AddComponent<Image>();
        accentImg.color = accentColor;

        // 底部发光线
        GameObject bottomLine = new GameObject("BottomLine");
        bottomLine.transform.SetParent(btnObj.transform, false);
        RectTransform lineRect = bottomLine.AddComponent<RectTransform>();
        lineRect.anchorMin = new Vector2(0, 0);
        lineRect.anchorMax = new Vector2(1, 0);
        lineRect.sizeDelta = new Vector2(-20, 2);
        lineRect.anchoredPosition = new Vector2(0, 3);
        Image lineImg = bottomLine.AddComponent<Image>();
        lineImg.color = accentColor * 0.6f;

        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        Text btnText = textObj.AddComponent<Text>();
        btnText.text = label;
        btnText.fontSize = 24;
        btnText.color = new Color(0.90f, 0.95f, 1.0f);
        btnText.alignment = TextAnchor.MiddleCenter;
        btnText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        Shadow textShadow = textObj.AddComponent<Shadow>();
        textShadow.effectColor = new Color(0f, 0.2f, 0.4f, 0.5f);
        textShadow.effectDistance = new Vector2(1, -1);

        return btn;
    }

    private void SetupButtons()
    {
        if (nextButton != null)
        {
            nextButton.onClick.RemoveAllListeners();
            nextButton.onClick.AddListener(OnNext);
        }

        if (skipButton != null)
        {
            skipButton.onClick.RemoveAllListeners();
            skipButton.onClick.AddListener(OnSkip);
        }
    }

    public void ShowStep(int step)
    {
        if (step < 0 || step >= titles.Length)
        {
            CompleteTutorial();
            return;
        }

        currentStep = step;

        if (tutorialPanel != null)
            tutorialPanel.SetActive(true);

        Time.timeScale = 0f;

        if (titleText != null)
            titleText.text = titles[step];

        if (descriptionText != null)
            descriptionText.text = descriptions[step];

        Text btnText = nextButton?.GetComponentInChildren<Text>();
        if (btnText != null)
        {
            btnText.text = step == titles.Length - 1 ? "开始游戏" : "下一步";
        }
    }

    private void OnNext()
    {
        currentStep++;
        if (currentStep < titles.Length)
        {
            ShowStep(currentStep);
        }
        else
        {
            CompleteTutorial();
        }
    }

    private void OnSkip()
    {
        CompleteTutorial();
    }

    private void CompleteTutorial()
    {
        SaveManager.TutorialComplete = true;
        HideTutorial();
    }

    public void HideTutorial()
    {
        Time.timeScale = 1f;
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);
    }
}
