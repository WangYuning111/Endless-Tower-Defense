using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelSelectManager : MonoBehaviour
{
    [Header("Level Buttons")]
    public Button[] levelButtons;
    public Image[] starImages;
    public Text[] levelScoreTexts;
    public GameObject[] lockObjects;

    [Header("Other")]
    public Button backButton;
    public Button resetProgressButton;
    public Button resetButton;

    private const int TOTAL_LEVELS = 5;

    private void Start()
    {
        InitializeLevelButtons();
        
        if (backButton != null)
        {
            backButton.onClick.AddListener(ReturnToMenu);
        }

        if (resetProgressButton != null)
        {
            resetProgressButton.onClick.AddListener(ShowResetConfirm);
        }
    }

    private void InitializeLevelButtons()
    {
        for (int i = 0; i < TOTAL_LEVELS && i < levelButtons.Length; i++)
        {
            int level = i + 1;
            bool isUnlocked = SaveManager.IsLevelUnlocked(level);
            int stars = SaveManager.GetLevelStars(level);
            int score = SaveManager.GetLevelScore(level);

            if (levelButtons[i] != null)
            {
                levelButtons[i].interactable = isUnlocked;
                levelButtons[i].onClick.AddListener(() => SelectLevel(level));
            }

            if (lockObjects[i] != null)
            {
                lockObjects[i].SetActive(!isUnlocked);
            }

            // 更新星级显示
            for (int j = 0; j < 3; j++)
            {
                int starIndex = i * 3 + j;
                if (starIndex < starImages.Length)
                {
                    starImages[starIndex].enabled = j < stars;
                }
            }

            // 更新分数显示
            if (levelScoreTexts[i] != null)
            {
                levelScoreTexts[i].text = score > 0 ? $"{score}分" : "";
            }
        }
    }

    private void SelectLevel(int level)
    {
        GameData.levelId = level;
        GameData.EnterGameDirectly = true;
        SceneManager.LoadScene("Game");
    }

    private void ReturnToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    private void ShowResetConfirm()
    {
        // 创建半透明遮罩
        GameObject overlay = new GameObject("ResetOverlay");
        overlay.transform.SetParent(transform, false);
        RectTransform overlayRect = overlay.AddComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.sizeDelta = Vector2.zero;
        Image overlayBg = overlay.AddComponent<Image>();
        overlayBg.color = new Color(0.02f, 0.03f, 0.06f, 0.7f);

        // 确认对话框
        GameObject confirmObj = new GameObject("ResetConfirm");
        confirmObj.transform.SetParent(overlay.transform, false);

        RectTransform confirmRect = confirmObj.AddComponent<RectTransform>();
        confirmRect.anchorMin = new Vector2(0.30f, 0.30f);
        confirmRect.anchorMax = new Vector2(0.70f, 0.70f);
        confirmRect.sizeDelta = Vector2.zero;

        // 外发光边框
        GameObject glowBorder = new GameObject("GlowBorder");
        glowBorder.transform.SetParent(confirmObj.transform, false);
        RectTransform glowRect = glowBorder.AddComponent<RectTransform>();
        glowRect.anchorMin = Vector2.zero;
        glowRect.anchorMax = Vector2.one;
        glowRect.sizeDelta = Vector2.zero;
        Image glowImg = glowBorder.AddComponent<Image>();
        glowImg.color = new Color(0.20f, 0.55f, 0.95f, 0.5f);

        // 主边框
        GameObject borderObj = new GameObject("Border");
        borderObj.transform.SetParent(confirmObj.transform, false);
        RectTransform borderRect = borderObj.AddComponent<RectTransform>();
        borderRect.anchorMin = Vector2.zero;
        borderRect.anchorMax = Vector2.one;
        borderRect.sizeDelta = new Vector2(-8, -8);
        Image borderImg = borderObj.AddComponent<Image>();
        borderImg.color = new Color(0.12f, 0.30f, 0.50f, 0.7f);

        // 背景
        Image bg = confirmObj.AddComponent<Image>();
        bg.color = new Color(0.04f, 0.06f, 0.10f, 0.97f);

        // 标题
        GameObject titleObj = new GameObject("Title");
        titleObj.transform.SetParent(confirmObj.transform, false);
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.85f);
        titleRect.anchorMax = new Vector2(0.5f, 0.95f);
        titleRect.sizeDelta = new Vector2(250, 36);
        Text titleText = titleObj.AddComponent<Text>();
        titleText.text = "重置进度";
        titleText.fontSize = 26;
        titleText.color = new Color(0.60f, 0.85f, 1.0f);
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        Shadow titleShadow = titleObj.AddComponent<Shadow>();
        titleShadow.effectColor = new Color(0f, 0.3f, 0.6f, 0.6f);
        titleShadow.effectDistance = new Vector2(2, -2);

        // 确认文字
        Text text = new GameObject("Text").AddComponent<Text>();
        text.transform.SetParent(confirmObj.transform, false);
        text.text = "确定要重置所有进度吗？\n此操作不可撤销！";
        text.fontSize = 22;
        text.color = new Color(0.85f, 0.90f, 1.0f);
        text.alignment = TextAnchor.MiddleCenter;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        RectTransform textRect = text.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.1f, 0.45f);
        textRect.anchorMax = new Vector2(0.9f, 0.80f);
        textRect.sizeDelta = Vector2.zero;

        Shadow textShadow = text.gameObject.AddComponent<Shadow>();
        textShadow.effectColor = new Color(0f, 0.2f, 0.4f, 0.5f);
        textShadow.effectDistance = new Vector2(1, -1);

        // 按钮行
        GameObject btnRow = new GameObject("BtnRow");
        btnRow.transform.SetParent(confirmObj.transform, false);
        RectTransform btnRowRect = btnRow.AddComponent<RectTransform>();
        btnRowRect.anchorMin = new Vector2(0.1f, 0.10f);
        btnRowRect.anchorMax = new Vector2(0.9f, 0.35f);
        btnRowRect.sizeDelta = Vector2.zero;

        HorizontalLayoutGroup hLayout = btnRow.AddComponent<HorizontalLayoutGroup>();
        hLayout.spacing = 30;
        hLayout.padding = new RectOffset(20, 20, 0, 0);
        hLayout.childAlignment = TextAnchor.MiddleCenter;
        hLayout.childControlWidth = true;
        hLayout.childControlHeight = true;

        Button yesBtn = CreateStylishConfirmButton(btnRow.transform, "确认重置", new Color(0.85f, 0.35f, 0.35f));
        yesBtn.onClick.AddListener(() =>
        {
            SaveManager.ResetAllProgress();
            InitializeLevelButtons();
            Destroy(overlay);
        });

        Button noBtn = CreateStylishConfirmButton(btnRow.transform, "取消", new Color(0.40f, 0.60f, 0.85f));
        noBtn.onClick.AddListener(() => Destroy(overlay));
    }

    private Button CreateStylishConfirmButton(Transform parent, string text, Color accentColor)
    {
        GameObject btnObj = new GameObject(text + "Button");
        btnObj.transform.SetParent(parent, false);

        LayoutElement le = btnObj.AddComponent<LayoutElement>();
        le.preferredHeight = 50;
        le.flexibleWidth = 1;

        Image image = btnObj.AddComponent<Image>();
        image.color = new Color(0.08f, 0.12f, 0.18f, 0.95f);

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = image;

        ColorBlock colors = btn.colors;
        colors.normalColor = new Color(0.08f, 0.12f, 0.18f, 0.95f);
        colors.highlightedColor = new Color(0.12f, 0.20f, 0.30f, 0.98f);
        colors.pressedColor = accentColor * 0.6f + Color.black * 0.4f;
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

        Text btnText = new GameObject("Text").AddComponent<Text>();
        btnText.transform.SetParent(btnObj.transform, false);
        btnText.text = text;
        btnText.fontSize = 22;
        btnText.color = new Color(0.90f, 0.95f, 1.0f);
        btnText.alignment = TextAnchor.MiddleCenter;
        btnText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        RectTransform textRect = btnText.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        Shadow textShadow = btnText.gameObject.AddComponent<Shadow>();
        textShadow.effectColor = new Color(0f, 0.2f, 0.4f, 0.5f);
        textShadow.effectDistance = new Vector2(1, -1);

        return btn;
    }
}
