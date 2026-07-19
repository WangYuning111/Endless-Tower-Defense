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

        GameObject panelObj = new GameObject("TutorialPanel");
        panelObj.transform.SetParent(canvas.transform, false);
        tutorialPanel = panelObj;

        Image bg = panelObj.AddComponent<Image>();
        bg.color = new Color(0.02f, 0.03f, 0.06f, 0.92f);

        RectTransform rect = panelObj.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;

        GameObject contentObj = new GameObject("Content");
        contentObj.transform.SetParent(panelObj.transform, false);
        RectTransform contentRect = contentObj.AddComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0.18f, 0.22f);
        contentRect.anchorMax = new Vector2(0.82f, 0.78f);
        contentRect.sizeDelta = Vector2.zero;

        Image contentBg = contentObj.AddComponent<Image>();
        contentBg.color = new Color(0.06f, 0.08f, 0.12f, 0.96f);

        GameObject borderObj = new GameObject("Border");
        borderObj.transform.SetParent(contentObj.transform, false);
        RectTransform borderRect = borderObj.AddComponent<RectTransform>();
        borderRect.anchorMin = Vector2.zero;
        borderRect.anchorMax = Vector2.one;
        borderRect.sizeDelta = new Vector2(-8, -8);
        Image borderImage = borderObj.AddComponent<Image>();
        borderImage.color = new Color(0.15f, 0.35f, 0.55f, 0.5f);

        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(contentObj.transform, false);
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0, 0.68f);
        titleRect.anchorMax = new Vector2(1, 0.95f);
        titleRect.sizeDelta = Vector2.zero;
        titleText = titleObj.AddComponent<Text>();
        titleText.fontSize = 34;
        titleText.color = new Color(0.55f, 0.78f, 1.0f);
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        GameObject descObj = new GameObject("Description");
        descObj.transform.SetParent(contentObj.transform, false);
        RectTransform descRect = descObj.AddComponent<RectTransform>();
        descRect.anchorMin = new Vector2(0.08f, 0.28f);
        descRect.anchorMax = new Vector2(0.92f, 0.62f);
        descRect.sizeDelta = Vector2.zero;
        descriptionText = descObj.AddComponent<Text>();
        descriptionText.fontSize = 22;
        descriptionText.color = new Color(0.85f, 0.9f, 0.95f);
        descriptionText.alignment = TextAnchor.MiddleCenter;
        descriptionText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        GameObject btnRow = new GameObject("ButtonRow");
        btnRow.transform.SetParent(contentObj.transform, false);
        RectTransform btnRowRect = btnRow.AddComponent<RectTransform>();
        btnRowRect.anchorMin = new Vector2(0.1f, 0.05f);
        btnRowRect.anchorMax = new Vector2(0.9f, 0.22f);
        btnRowRect.sizeDelta = Vector2.zero;

        HorizontalLayoutGroup hLayout = btnRow.AddComponent<HorizontalLayoutGroup>();
        hLayout.spacing = 24;
        hLayout.padding = new RectOffset(20, 20, 0, 0);
        hLayout.childAlignment = TextAnchor.MiddleCenter;
        hLayout.childControlWidth = true;
        hLayout.childControlHeight = true;
        hLayout.childForceExpandWidth = true;

        skipButton = CreateTutorialButton(btnRow.transform, "SkipButton", "跳过");
        nextButton = CreateTutorialButton(btnRow.transform, "NextButton", "下一步");
    }

    private Button CreateTutorialButton(Transform parent, string name, string label)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);

        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.sizeDelta = new Vector2(0, 44);

        LayoutElement layoutElement = btnObj.AddComponent<LayoutElement>();
        layoutElement.preferredHeight = 44;
        layoutElement.flexibleWidth = 1;

        Image btnImage = btnObj.AddComponent<Image>();
        btnImage.color = new Color(0.12f, 0.22f, 0.38f, 0.92f);

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = btnImage;

        ColorBlock colors = btn.colors;
        colors.normalColor = new Color(0.12f, 0.22f, 0.38f, 0.92f);
        colors.highlightedColor = new Color(0.2f, 0.4f, 0.65f, 1f);
        colors.pressedColor = new Color(0.08f, 0.16f, 0.3f, 1f);
        colors.fadeDuration = 0.12f;
        btn.colors = colors;

        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        Text btnText = textObj.AddComponent<Text>();
        btnText.text = label;
        btnText.fontSize = 22;
        btnText.color = new Color(0.9f, 0.95f, 1.0f);
        btnText.alignment = TextAnchor.MiddleCenter;
        btnText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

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
