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
    private Font font;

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
        font = FontHelper.GetDefaultFont();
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

        // 主面板 - 稍大以提高可读性
        infoPanel = new GameObject("TowerInfoPanel");
        infoPanel.transform.SetParent(canvasObj.transform, false);

        RectTransform panelRect = infoPanel.AddComponent<RectTransform>();
        panelRect.sizeDelta = new Vector2(200, 150);
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.zero;
        panelRect.pivot = new Vector2(0, 1);

        // 外发光边框
        GameObject glowBorder = new GameObject("GlowBorder");
        glowBorder.transform.SetParent(infoPanel.transform, false);
        RectTransform glowRect = glowBorder.AddComponent<RectTransform>();
        glowRect.anchorMin = Vector2.zero;
        glowRect.anchorMax = Vector2.one;
        glowRect.sizeDelta = Vector2.zero;
        Image glowImage = glowBorder.AddComponent<Image>();
        glowImage.sprite = whiteSprite;
        glowImage.color = new Color(0.20f, 0.55f, 0.95f, 0.5f);

        // 主边框
        GameObject borderObj = new GameObject("Border");
        borderObj.transform.SetParent(infoPanel.transform, false);
        RectTransform borderRect = borderObj.AddComponent<RectTransform>();
        borderRect.anchorMin = Vector2.zero;
        borderRect.anchorMax = Vector2.one;
        borderRect.sizeDelta = new Vector2(-6, -6);
        Image borderImage = borderObj.AddComponent<Image>();
        borderImage.sprite = whiteSprite;
        borderImage.color = new Color(0.10f, 0.25f, 0.45f, 0.8f);

        // 背景
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(infoPanel.transform, false);
        RectTransform bgRect = bgObj.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = new Vector2(-12, -12);
        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.sprite = whiteSprite;
        bgImage.color = new Color(0.04f, 0.06f, 0.12f, 0.95f);

        // 四角装饰（小尺寸）
        float cornerSize = 14f;
        float cornerThick = 1.8f;
        Color cornerColor = new Color(0.30f, 0.60f, 0.95f, 0.5f);
        CreateCornerDecoration(infoPanel.transform, "CornerTL", new Vector2(0, 1), new Vector2(1, -1), cornerSize, cornerThick, cornerColor);
        CreateCornerDecoration(infoPanel.transform, "CornerTR", new Vector2(1, 1), new Vector2(-1, -1), cornerSize, cornerThick, cornerColor);
        CreateCornerDecoration(infoPanel.transform, "CornerBL", new Vector2(0, 0), new Vector2(1, 1), cornerSize, cornerThick, cornerColor);
        CreateCornerDecoration(infoPanel.transform, "CornerBR", new Vector2(1, 0), new Vector2(-1, 1), cornerSize, cornerThick, cornerColor);

        // 内容容器
        GameObject contentObj = new GameObject("Content");
        contentObj.transform.SetParent(infoPanel.transform, false);
        RectTransform contentRect = contentObj.AddComponent<RectTransform>();
        contentRect.anchorMin = Vector2.zero;
        contentRect.anchorMax = Vector2.one;
        contentRect.sizeDelta = new Vector2(-20, -16);
        contentRect.anchoredPosition = new Vector2(0, -4);

        VerticalLayoutGroup layout = contentObj.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 5;
        layout.padding = new RectOffset(12, 12, 12, 10);
        layout.childAlignment = TextAnchor.UpperLeft;
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        // 塔名
        towerNameText = CreateInfoText(contentObj.transform, "", 16, new Color(0.35f, 0.75f, 1.0f), FontStyle.Bold, 24);
        // 分隔线
        CreateInfoSeparator(contentObj.transform);
        // 属性
        damageText = CreateInfoText(contentObj.transform, "", 14, new Color(1.0f, 0.55f, 0.40f), FontStyle.Normal, 20);
        attackSpeedText = CreateInfoText(contentObj.transform, "", 14, new Color(1.0f, 0.85f, 0.25f), FontStyle.Normal, 20);
        attackRangeText = CreateInfoText(contentObj.transform, "", 14, new Color(0.40f, 0.85f, 0.55f), FontStyle.Normal, 20);
        levelText = CreateInfoText(contentObj.transform, "", 14, new Color(0.65f, 0.70f, 0.90f), FontStyle.Normal, 20);
    }

    private void CreateCornerDecoration(Transform parent, string name, Vector2 anchorDir, Vector2 sizeDir, float size, float thickness, Color color)
    {
        GameObject hLine = new GameObject(name + "_H");
        hLine.transform.SetParent(parent, false);
        RectTransform hRect = hLine.AddComponent<RectTransform>();
        hRect.anchorMin = new Vector2(anchorDir.x, anchorDir.y);
        hRect.anchorMax = new Vector2(anchorDir.x, anchorDir.y);
        hRect.pivot = new Vector2(anchorDir.x > 0.5f ? 1 : 0, 0.5f);
        hRect.anchoredPosition = new Vector2(sizeDir.x * 8f, sizeDir.y * 8f);
        hRect.sizeDelta = new Vector2(size, thickness);
        Image hImg = hLine.AddComponent<Image>();
        hImg.sprite = FontHelper.GetWhiteSprite();
        hImg.color = color;
        hImg.raycastTarget = false;

        GameObject vLine = new GameObject(name + "_V");
        vLine.transform.SetParent(parent, false);
        RectTransform vRect = vLine.AddComponent<RectTransform>();
        vRect.anchorMin = new Vector2(anchorDir.x, anchorDir.y);
        vRect.anchorMax = new Vector2(anchorDir.x, anchorDir.y);
        vRect.pivot = new Vector2(0.5f, anchorDir.y > 0.5f ? 1 : 0);
        vRect.anchoredPosition = new Vector2(sizeDir.x * 8f, sizeDir.y * 8f);
        vRect.sizeDelta = new Vector2(thickness, size);
        Image vImg = vLine.AddComponent<Image>();
        vImg.sprite = FontHelper.GetWhiteSprite();
        vImg.color = color;
        vImg.raycastTarget = false;
    }

    private Text CreateInfoText(Transform parent, string text, int fontSize, Color color, FontStyle style, float height)
    {
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(parent, false);

        LayoutElement le = textObj.AddComponent<LayoutElement>();
        le.preferredHeight = height;
        le.flexibleWidth = 1;

        Text txt = textObj.AddComponent<Text>();
        txt.text = text;
        txt.font = font;
        txt.fontSize = fontSize;
        txt.fontStyle = style;
        txt.alignment = TextAnchor.MiddleLeft;
        txt.color = color;

        Shadow shadow = textObj.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0.15f, 0.3f, 0.6f);
        shadow.effectDistance = new Vector2(1, -1);

        return txt;
    }

    private void CreateInfoSeparator(Transform parent)
    {
        GameObject sepObj = new GameObject("Separator", typeof(RectTransform));
        sepObj.transform.SetParent(parent, false);

        LayoutElement le = sepObj.AddComponent<LayoutElement>();
        le.preferredHeight = 4;
        le.flexibleWidth = 1;

        RectTransform sepRect = sepObj.GetComponent<RectTransform>();
        sepRect.anchorMin = new Vector2(0.1f, 0.5f);
        sepRect.anchorMax = new Vector2(0.9f, 0.5f);
        sepRect.sizeDelta = new Vector2(0, 1);

        Image sepImage = sepObj.AddComponent<Image>();
        sepImage.sprite = FontHelper.GetWhiteSprite();
        sepImage.color = new Color(0.20f, 0.45f, 0.75f, 0.4f);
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
        }
    }

    public void UpdatePosition()
    {
        if (infoPanel == null) return;
        RectTransform rect = infoPanel.GetComponent<RectTransform>();
        rect.position = Input.mousePosition + new Vector3(20, -20, 0);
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