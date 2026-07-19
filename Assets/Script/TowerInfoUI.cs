using UnityEngine;
using UnityEngine.UI;

public class TowerInfoUI : MonoBehaviour
{
    private static TowerInfoUI instance;
    public static TowerInfoUI Instance => instance;

    private GameObject infoPanel;
    private Text towerNameText;
    private Text damageText;
    private Text attackSpeedText;
    private Text attackRangeText;
    private Text levelText;
    private Camera mainCamera;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        mainCamera = Camera.main;
    }

    void Start()
    {
        CreateInfoPanel();
        Hide();
    }

    private void CreateInfoPanel()
    {
        if (infoPanel != null) return;

        GameObject canvasObj = FindObjectOfType<Canvas>()?.gameObject;
        if (canvasObj == null)
        {
            canvasObj = new GameObject("Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }

        Sprite whiteSprite = FontHelper.GetWhiteSprite();

        infoPanel = new GameObject("TowerInfoPanel");
        infoPanel.transform.SetParent(canvasObj.transform, false);

        RectTransform rectTransform = infoPanel.AddComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(140, 90);
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.zero;
        rectTransform.pivot = new Vector2(0, 1);

        Image background = infoPanel.AddComponent<Image>();
        background.sprite = whiteSprite;
        background.color = new Color(0.15f, 0.15f, 0.2f, 0.9f);

        GameObject borderObj = new GameObject("Border");
        borderObj.transform.SetParent(infoPanel.transform, false);
        RectTransform borderRect = borderObj.AddComponent<RectTransform>();
        borderRect.anchorMin = Vector2.zero;
        borderRect.anchorMax = Vector2.one;
        borderRect.sizeDelta = Vector2.zero;
        borderRect.pivot = new Vector2(0.5f, 0.5f);
        Image borderImage = borderObj.AddComponent<Image>();
        borderImage.sprite = whiteSprite;
        borderImage.color = new Color(0.6f, 0.6f, 0.8f, 0.5f);

        float yOffset = 0f;

        towerNameText = CreateText("TowerName", new Vector2(0, 1 - 0.15f - yOffset), new Vector2(1, 0.85f - yOffset), 14, Color.cyan);
        yOffset += 0.2f;

        damageText = CreateText("Damage", new Vector2(0.1f, 0.85f - yOffset), new Vector2(0.9f, 0.65f - yOffset), 12, Color.red);
        yOffset += 0.18f;

        attackSpeedText = CreateText("AttackSpeed", new Vector2(0.1f, 0.85f - yOffset), new Vector2(0.9f, 0.65f - yOffset), 12, Color.yellow);
        yOffset += 0.18f;

        attackRangeText = CreateText("AttackRange", new Vector2(0.1f, 0.85f - yOffset), new Vector2(0.9f, 0.65f - yOffset), 12, Color.green);
        yOffset += 0.18f;

        levelText = CreateText("Level", new Vector2(0.1f, 0.85f - yOffset), new Vector2(0.9f, 0.65f - yOffset), 12, Color.blue);
    }

    private Text CreateText(string name, Vector2 anchorMin, Vector2 anchorMax, int fontSize, Color color)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(infoPanel.transform, false);

        RectTransform rect = textObj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.sizeDelta = Vector2.zero;

        Text text = textObj.AddComponent<Text>();
        text.SetFont();
        text.fontSize = fontSize;
        text.alignment = TextAnchor.MiddleLeft;
        text.color = color;

        return text;
    }

    public void Show(Tower tower)
    {
        if (tower == null || infoPanel == null) return;

        towerNameText.text = $"<b>{tower.towerName}</b>";
        damageText.text = $"伤害: <b>{tower.attack}</b>";
        attackSpeedText.text = $"攻速: <b>{tower.attackSpeed:F1}/s</b>";
        attackRangeText.text = $"范围: <b>{tower.attackRange}</b>";
        levelText.text = $"等级: <b>{tower.level}</b>";

        infoPanel.SetActive(true);
        UpdatePosition();
        Debug.Log($"[TowerInfoUI] Show called for {tower.towerName}, position={infoPanel.GetComponent<RectTransform>().position}");
    }

    public void ShowAtPosition(Tower tower, Vector2 screenPosition)
    {
        Show(tower);
        if (infoPanel != null)
        {
            RectTransform rect = infoPanel.GetComponent<RectTransform>();
            rect.position = screenPosition;
        }
    }

    public void Hide()
    {
        if (infoPanel != null)
        {
            infoPanel.SetActive(false);
            RectTransform rect = infoPanel.GetComponent<RectTransform>();
            rect.position = new Vector3(-1000, -1000, 0);
            Debug.Log("[TowerInfoUI] Hide called");
        }
    }

    public void UpdatePosition()
    {
        if (infoPanel == null) return;

        RectTransform rect = infoPanel.GetComponent<RectTransform>();
        rect.position = Input.mousePosition + new Vector3(15, -15, 0);
    }

    void Update()
    {
        if (infoPanel != null && infoPanel.activeSelf)
        {
            UpdatePosition();
        }
    }

    void OnDestroy()
    {
        if (infoPanel != null)
        {
            Destroy(infoPanel);
        }
    }
}
