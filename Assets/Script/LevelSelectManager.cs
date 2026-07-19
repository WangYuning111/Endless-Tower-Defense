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
        // 创建确认对话框
        GameObject confirmObj = new GameObject("ResetConfirm");
        confirmObj.transform.SetParent(transform, false);

        RectTransform confirmRect = confirmObj.AddComponent<RectTransform>();
        confirmRect.anchorMin = new Vector2(0.35f, 0.4f);
        confirmRect.anchorMax = new Vector2(0.65f, 0.6f);
        confirmRect.sizeDelta = Vector2.zero;

        Image bg = confirmObj.AddComponent<Image>();
        bg.color = new Color(0.06f, 0.08f, 0.12f, 0.96f);

        Text text = new GameObject("Text").AddComponent<Text>();
        text.transform.SetParent(confirmObj.transform, false);
        text.text = "确定要重置所有进度吗？";
        text.fontSize = 24;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        RectTransform textRect = text.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.1f, 0.55f);
        textRect.anchorMax = new Vector2(0.9f, 0.9f);
        textRect.sizeDelta = Vector2.zero;

        Button yesBtn = CreateButton(confirmObj.transform, "Yes", new Vector2(0.15f, 0.1f), new Vector2(0.45f, 0.4f));
        yesBtn.onClick.AddListener(() =>
        {
            SaveManager.ResetAllProgress();
            InitializeLevelButtons();
            Destroy(confirmObj);
        });

        Button noBtn = CreateButton(confirmObj.transform, "No", new Vector2(0.55f, 0.1f), new Vector2(0.85f, 0.4f));
        noBtn.onClick.AddListener(() => Destroy(confirmObj));
    }

    private Button CreateButton(Transform parent, string text, Vector2 anchorMin, Vector2 anchorMax)
    {
        GameObject btnObj = new GameObject(text + "Button");
        btnObj.transform.SetParent(parent, false);

        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = anchorMin;
        btnRect.anchorMax = anchorMax;
        btnRect.sizeDelta = Vector2.zero;

        Image image = btnObj.AddComponent<Image>();
        image.color = new Color(0.12f, 0.22f, 0.38f);

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = image;

        Text btnText = new GameObject("Text").AddComponent<Text>();
        btnText.transform.SetParent(btnObj.transform, false);
        btnText.text = text;
        btnText.fontSize = 20;
        btnText.color = Color.white;
        btnText.alignment = TextAnchor.MiddleCenter;
        btnText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        RectTransform textRect = btnText.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        return btn;
    }
}
