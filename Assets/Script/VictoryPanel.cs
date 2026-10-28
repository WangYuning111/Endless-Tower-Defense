using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class VictoryPanel : MonoBehaviour
{
    public static VictoryPanel Instance { get; private set; }

    private GameObject overlay;
    private GameObject panel;
    private Text scoreText;
    private Text timeText;
    private Text killsText;
    private Text hpText;
    private Text rewardText;
    private Text starRewardText;
    private Text[] starTexts = new Text[3];
    private Button nextButton;
    private Button restartButton;
    private Button menuButton;

    private bool isShowing = false;
    private bool uiBuilt = false;
    private Font font;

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

        BuildUI();
        gameObject.SetActive(false);
    }

    private void BuildUI()
    {
        if (uiBuilt) return;
        uiBuilt = true;

        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // --- 使用场景 Canvas（照用 PauseMenu） ---
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("[VictoryPanel] Canvas not found!");
            return;
        }

        // --- 全屏遮罩（照用 PauseMenu） ---
        overlay = new GameObject("VictoryOverlay");
        overlay.transform.SetParent(canvas.transform, false);
        RectTransform overlayRect = overlay.AddComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.sizeDelta = Vector2.zero;
        Image overlayBg = overlay.AddComponent<Image>();
        overlayBg.color = new Color(0.02f, 0.03f, 0.06f, 0.85f);
        overlay.SetActive(false);

        // --- 主面板（照用 PauseMenu 的 CreateStylishPanel） ---
        panel = CreateStylishPanel(overlay.transform, "VictoryMainPanel",
            new Vector2(0.30f, 0.12f), new Vector2(0.70f, 0.88f),
            "胜 利 ！", true);

        // --- 内容容器（独立于装饰元素，避免 LayoutGroup 冲突） ---
        GameObject contentContainer = new GameObject("ContentContainer");
        contentContainer.transform.SetParent(panel.transform, false);
        RectTransform contentRect = contentContainer.AddComponent<RectTransform>();
        contentRect.anchorMin = Vector2.zero;
        contentRect.anchorMax = Vector2.one;
        contentRect.sizeDelta = Vector2.zero;

        VerticalLayoutGroup contentLayout = contentContainer.AddComponent<VerticalLayoutGroup>();
        contentLayout.spacing = 8;
        contentLayout.padding = new RectOffset(36, 36, 80, 30);
        contentLayout.childAlignment = TextAnchor.MiddleCenter;
        contentLayout.childControlWidth = true;
        contentLayout.childControlHeight = true;
        contentLayout.childForceExpandWidth = true;
        contentLayout.childForceExpandHeight = false;

        // --- 星星行 ---
        CreateStarsRow(contentContainer.transform);

        // --- 间距 ---
        CreateSpacer(contentContainer.transform, 12);

        // --- 统计行：得分明细 ---
        CreateStatRow(contentContainer.transform, "击杀分", ref killsText, new Color(0.85f, 0.55f, 0.50f));
        CreateStatRow(contentContainer.transform, "血量加成", ref hpText, new Color(0.40f, 0.85f, 0.55f));
        CreateStatRow(contentContainer.transform, "时间奖励", ref timeText, new Color(0.60f, 0.85f, 1.0f));
        CreateStatRow(contentContainer.transform, "星级奖励", ref starRewardText, new Color(1.0f, 0.80f, 0.20f));

        // --- 分隔线 ---
        CreateSeparator(contentContainer.transform);

        // --- 总得分（更突出） ---
        CreateTotalScoreRow(contentContainer.transform, ref scoreText);

        // --- 金币 ---
        CreateStatRow(contentContainer.transform, "金币", ref rewardText, new Color(1.0f, 0.65f, 0.15f));

        // --- 按钮 ---
        CreateButtonRow(contentContainer.transform);

        // 确保遮罩渲染在最顶层
        overlay.transform.SetAsLastSibling();

        Debug.Log("[VictoryPanel] UI 构建完成");
    }

    // ========== 照用 PauseMenu.CreateStylishPanel ==========
    private GameObject CreateStylishPanel(Transform parent, string name,
        Vector2 anchorMin, Vector2 anchorMax, string title, bool isMainPanel)
    {
        GameObject panelObj = new GameObject(name);
        panelObj.transform.SetParent(parent, false);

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
        titleText.font = font;

        Shadow shadow = titleObj.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0.3f, 0.6f, 0.8f);
        shadow.effectDistance = new Vector2(2, -2);

        if (isMainPanel)
        {
            // 面板自身仅作容器，LayoutGroup 由外部 contentContainer 管理
        }

        return panelObj;
    }

    private void CreateCornerDecoration(Transform parent, string name, Vector2 anchorDir, Vector2 sizeDir, float size, float thickness, Color color)
    {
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

    // ========== 星星行 ==========
    private void CreateStarsRow(Transform parent)
    {
        GameObject starsRow = new GameObject("StarsRow");
        starsRow.transform.SetParent(parent, false);

        RectTransform starsRowRect = starsRow.AddComponent<RectTransform>();
        starsRowRect.sizeDelta = new Vector2(0, 80);

        LayoutElement starsLE = starsRow.AddComponent<LayoutElement>();
        starsLE.preferredHeight = 80;
        starsLE.flexibleWidth = 1;

        HorizontalLayoutGroup starsLayout = starsRow.AddComponent<HorizontalLayoutGroup>();
        starsLayout.spacing = 24;
        starsLayout.childAlignment = TextAnchor.MiddleCenter;
        starsLayout.childControlWidth = true;
        starsLayout.childControlHeight = true;
        starsLayout.childForceExpandWidth = false;
        starsLayout.childForceExpandHeight = false;

        for (int i = 0; i < 3; i++)
        {
            GameObject starObj = new GameObject($"Star{i + 1}");
            starObj.transform.SetParent(starsRow.transform, false);
            RectTransform starRect = starObj.AddComponent<RectTransform>();
            starRect.sizeDelta = new Vector2(70, 70);
            LayoutElement starLE = starObj.AddComponent<LayoutElement>();
            starLE.preferredWidth = 70;
            starLE.preferredHeight = 70;

            // 金色星星文字（子物体，确保填充父容器）
            GameObject starTextObj = new GameObject("StarText");
            starTextObj.transform.SetParent(starObj.transform, false);
            RectTransform starTextRect = starTextObj.AddComponent<RectTransform>();
            starTextRect.anchorMin = Vector2.zero;
            starTextRect.anchorMax = Vector2.one;
            starTextRect.sizeDelta = Vector2.zero;

            Text starText = starTextObj.AddComponent<Text>();
            starText.text = "★";
            starText.fontSize = 56;
            starText.color = new Color(1.0f, 0.80f, 0.05f);
            starText.alignment = TextAnchor.MiddleCenter;
            starText.font = font;
            starText.raycastTarget = false;

            // 金色发光阴影
            Shadow starShadow = starTextObj.AddComponent<Shadow>();
            starShadow.effectColor = new Color(1.0f, 0.65f, 0.0f, 0.8f);
            starShadow.effectDistance = new Vector2(2, -2);

            // 外层光晕
            Outline starOutline = starTextObj.AddComponent<Outline>();
            starOutline.effectColor = new Color(1.0f, 0.55f, 0.0f, 0.4f);
            starOutline.effectDistance = new Vector2(3, 3);

            starTexts[i] = starText;
        }
    }

    // ========== 统计行 ==========
    private void CreateStatRow(Transform parent, string label, ref Text valueText, Color valueColor)
    {
        GameObject row = new GameObject($"Row_{label}");
        row.transform.SetParent(parent, false);

        RectTransform rowRect = row.AddComponent<RectTransform>();
        rowRect.sizeDelta = new Vector2(0, 36);

        LayoutElement rowLE = row.AddComponent<LayoutElement>();
        rowLE.preferredHeight = 36;
        rowLE.flexibleWidth = 1;

        HorizontalLayoutGroup rowLayout = row.AddComponent<HorizontalLayoutGroup>();
        rowLayout.spacing = 10;
        rowLayout.childAlignment = TextAnchor.MiddleCenter;
        rowLayout.childControlWidth = true;
        rowLayout.childControlHeight = true;
        rowLayout.childForceExpandWidth = false;
        rowLayout.childForceExpandHeight = true;

        // 标签（固定宽度，右对齐）
        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(row.transform, false);
        LayoutElement labelLE = labelObj.AddComponent<LayoutElement>();
        labelLE.preferredWidth = 100;
        labelLE.minWidth = 100;
        labelLE.flexibleWidth = 0;
        Text labelText = labelObj.AddComponent<Text>();
        labelText.text = label;
        labelText.fontSize = 22;
        labelText.color = new Color(0.70f, 0.80f, 0.88f);
        labelText.alignment = TextAnchor.MiddleRight;
        labelText.font = font;

        // 值（填充剩余空间，左对齐）
        GameObject valueObj = new GameObject("Value");
        valueObj.transform.SetParent(row.transform, false);
        LayoutElement valueLE = valueObj.AddComponent<LayoutElement>();
        valueLE.flexibleWidth = 1;
        valueText = valueObj.AddComponent<Text>();
        valueText.text = "0";
        valueText.fontSize = 24;
        valueText.fontStyle = FontStyle.Bold;
        valueText.color = valueColor;
        valueText.alignment = TextAnchor.MiddleLeft;
        valueText.font = font;
    }

    // ========== 间距 ==========
    private void CreateSpacer(Transform parent, float height)
    {
        GameObject spacer = new GameObject("Spacer");
        spacer.transform.SetParent(parent, false);
        RectTransform spacerRect = spacer.AddComponent<RectTransform>();
        spacerRect.sizeDelta = new Vector2(0, height);
        LayoutElement spacerLE = spacer.AddComponent<LayoutElement>();
        spacerLE.preferredHeight = height;
        spacerLE.flexibleWidth = 1;
    }

    // ========== 分隔线 ==========
    private void CreateSeparator(Transform parent)
    {
        GameObject sep = new GameObject("Separator");
        sep.transform.SetParent(parent, false);

        RectTransform sepRect = sep.AddComponent<RectTransform>();
        sepRect.sizeDelta = new Vector2(0, 8);

        LayoutElement sepLE = sep.AddComponent<LayoutElement>();
        sepLE.preferredHeight = 8;
        sepLE.flexibleWidth = 1;

        GameObject line = new GameObject("Line");
        line.transform.SetParent(sep.transform, false);
        RectTransform lineRect = line.AddComponent<RectTransform>();
        lineRect.anchorMin = new Vector2(0.15f, 0.5f);
        lineRect.anchorMax = new Vector2(0.85f, 0.5f);
        lineRect.sizeDelta = new Vector2(0, 2);
        Image lineImg = line.AddComponent<Image>();
        lineImg.color = new Color(0.20f, 0.45f, 0.75f, 0.5f);
    }

    // ========== 总得分行（更突出） ==========
    private void CreateTotalScoreRow(Transform parent, ref Text valueText)
    {
        GameObject row = new GameObject("Row_TotalScore");
        row.transform.SetParent(parent, false);

        RectTransform rowRect = row.AddComponent<RectTransform>();
        rowRect.sizeDelta = new Vector2(0, 44);

        LayoutElement rowLE = row.AddComponent<LayoutElement>();
        rowLE.preferredHeight = 44;
        rowLE.flexibleWidth = 1;

        HorizontalLayoutGroup rowLayout = row.AddComponent<HorizontalLayoutGroup>();
        rowLayout.spacing = 10;
        rowLayout.childAlignment = TextAnchor.MiddleCenter;
        rowLayout.childControlWidth = true;
        rowLayout.childControlHeight = true;
        rowLayout.childForceExpandWidth = false;
        rowLayout.childForceExpandHeight = true;

        // 标签（固定宽度，右对齐）
        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(row.transform, false);
        LayoutElement labelLE = labelObj.AddComponent<LayoutElement>();
        labelLE.preferredWidth = 100;
        labelLE.minWidth = 100;
        labelLE.flexibleWidth = 0;
        Text labelText = labelObj.AddComponent<Text>();
        labelText.text = "总得分";
        labelText.fontSize = 26;
        labelText.color = new Color(0.30f, 0.70f, 1.0f);
        labelText.alignment = TextAnchor.MiddleRight;
        labelText.font = font;

        Shadow labelShadow = labelObj.AddComponent<Shadow>();
        labelShadow.effectColor = new Color(0f, 0.3f, 0.6f, 0.5f);
        labelShadow.effectDistance = new Vector2(1, -1);

        // 值（填充剩余空间，左对齐）
        GameObject valueObj = new GameObject("Value");
        valueObj.transform.SetParent(row.transform, false);
        LayoutElement valueLE = valueObj.AddComponent<LayoutElement>();
        valueLE.flexibleWidth = 1;
        valueText = valueObj.AddComponent<Text>();
        valueText.text = "0";
        valueText.fontSize = 30;
        valueText.fontStyle = FontStyle.Bold;
        valueText.color = new Color(0.30f, 0.70f, 1.0f);
        valueText.alignment = TextAnchor.MiddleLeft;
        valueText.font = font;
    }

    // ========== 按钮（照用 PauseMenu 垂直堆叠布局） ==========
    private void CreateButtonRow(Transform parent)
    {
        nextButton = CreateStylishButton(parent, "NextLevelButton",
            "▶ 下一关", new Color(0.20f, 0.75f, 0.35f));
        nextButton.onClick.AddListener(OnNextLevel);

        restartButton = CreateStylishButton(parent, "RestartButton",
            "↻ 重新开始", new Color(0.25f, 0.55f, 0.85f));
        restartButton.onClick.AddListener(OnRestart);

        menuButton = CreateStylishButton(parent, "MenuButton",
            "⌂ 返回菜单", new Color(0.75f, 0.55f, 0.25f));
        menuButton.onClick.AddListener(OnReturnToMenu);
    }

    // ========== 照用 PauseMenu.CreateStylishButton ==========
    private Button CreateStylishButton(Transform parent, string name, string text, Color accentColor)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);

        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0, 0.5f);
        btnRect.anchorMax = new Vector2(1, 0.5f);
        btnRect.sizeDelta = new Vector2(0, 48);

        LayoutElement layoutElement = btnObj.AddComponent<LayoutElement>();
        layoutElement.preferredHeight = 48;
        layoutElement.flexibleWidth = 1;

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

        // 文字
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(btnObj.transform, false);
        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;

        Text btnText = textObj.AddComponent<Text>();
        btnText.text = text;
        btnText.fontSize = 22;
        btnText.color = new Color(0.90f, 0.95f, 1.0f);
        btnText.alignment = TextAnchor.MiddleCenter;
        btnText.font = font;

        Shadow textShadow = textObj.AddComponent<Shadow>();
        textShadow.effectColor = new Color(0f, 0.2f, 0.4f, 0.6f);
        textShadow.effectDistance = new Vector2(1, -1);

        return btn;
    }

    // ========== 显示逻辑 ==========
    public void ShowResult()
    {
        if (isShowing)
        {
            Debug.LogWarning("[VictoryPanel] ShowResult: 已经在显示中");
            return;
        }

        if (overlay == null)
        {
            Debug.LogError("[VictoryPanel] overlay 为 null，重建UI");
            RebuildUI();
            if (overlay == null) return;
        }

        isShowing = true;
        Time.timeScale = 0f;

        float totalScore = CalculateScore(out int stars, out float killScore, out float hpBonus, out float timeBonus, out float starReward);

        if (killsText != null)
            killsText.text = $"<b>{Mathf.CeilToInt(killScore)}</b> 分";
        if (hpText != null)
            hpText.text = $"<b>{Mathf.CeilToInt(hpBonus)}</b> 分";
        if (timeText != null)
            timeText.text = $"<b>{Mathf.CeilToInt(timeBonus)}</b> 分";
        if (starRewardText != null)
            starRewardText.text = $"<b>{Mathf.CeilToInt(starReward)}</b> 分";
        if (scoreText != null)
            scoreText.text = $"<b>{Mathf.CeilToInt(totalScore)}</b> 分";

        int reward = 100 + GameData.levelId * 50;
        GameData.coins += reward;
        if (rewardText != null)
            rewardText.text = $"+<b>{reward}</b> 金币";

        SaveManager.SaveLevelProgress(GameData.levelId, Mathf.CeilToInt(totalScore), stars);

        if (nextButton != null)
            nextButton.interactable = GameData.levelId < 5;

        for (int i = 0; i < starTexts.Length; i++)
        {
            if (starTexts[i] != null)
            {
                starTexts[i].transform.localScale = Vector3.zero;
                starTexts[i].color = new Color(0.25f, 0.25f, 0.30f);
            }
        }

        gameObject.SetActive(true);
        overlay.SetActive(true);
        if (panel != null)
            panel.transform.localScale = new Vector3(0.85f, 0.85f, 1f);

        StartCoroutine(ShowAnimation(stars));
    }

    private void RebuildUI()
    {
        uiBuilt = false;
        foreach (Transform child in transform)
            Destroy(child.gameObject);
        panel = null;
        overlay = null;
        scoreText = timeText = killsText = hpText = rewardText = starRewardText = null;
        nextButton = restartButton = menuButton = null;
        starTexts = new Text[3];
        BuildUI();
    }

    private float CalculateScore(out int stars, out float killScore, out float hpBonus, out float timeBonus, out float starReward)
    {
        float hpRatio = GameData.homeHP / GameData.maxHomeHP;
        stars = CalculateStars();
        killScore = GameData.killCount * 50;
        hpBonus = hpRatio * 1000;
        timeBonus = Mathf.Max(0, 1000 - GameData.time * 2);
        starReward = stars * 300;
        return killScore + hpBonus + timeBonus + starReward;
    }

    private int CalculateStars()
    {
        float hpRatio = GameData.homeHP / GameData.maxHomeHP;
        if (hpRatio > 0.8f) return 3;
        if (hpRatio > 0.4f) return 2;
        return 1;
    }

    // ========== 星星弹出动画（旋转+缩放弹跳） ==========
    private System.Collections.IEnumerator ShowAnimation(int stars)
    {
        if (panel == null) yield break;

        // 面板缩放弹入
        float t = 0f;
        while (t < 0.12f)
        {
            t += Time.unscaledDeltaTime;
            float s = Mathf.Lerp(0.85f, 1f, Mathf.SmoothStep(0, 1, t / 0.12f));
            panel.transform.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
        panel.transform.localScale = Vector3.one;

        yield return new WaitForSecondsRealtime(0.1f);

        // 星星逐个弹出：旋转 + 缩放弹跳
        for (int i = 0; i < stars && i < starTexts.Length; i++)
        {
            if (starTexts[i] == null) continue;

            Text starText = starTexts[i];
            starText.transform.localScale = Vector3.zero;
            starText.transform.localRotation = Quaternion.Euler(0, 0, -30f);

            // 阶段1：旋转弹出 0 → 1.3x
            float starT = 0f;
            float duration1 = 0.30f;
            while (starT < duration1)
            {
                starT += Time.unscaledDeltaTime;
                float progress = Mathf.SmoothStep(0, 1, starT / duration1);
                float s = Mathf.Lerp(0f, 1.3f, progress);
                float r = Mathf.Lerp(-30f, 15f, progress);
                starText.transform.localScale = new Vector3(s, s, 1f);
                starText.transform.localRotation = Quaternion.Euler(0, 0, r);
                starText.color = Color.Lerp(new Color(0.25f, 0.25f, 0.30f),
                    new Color(1.0f, 0.85f, 0.15f), progress);
                yield return null;
            }

            // 阶段2：回弹 1.3x → 0.9x
            starT = 0f;
            float duration2 = 0.10f;
            while (starT < duration2)
            {
                starT += Time.unscaledDeltaTime;
                float progress = starT / duration2;
                float s = Mathf.Lerp(1.3f, 0.9f, progress);
                float r = Mathf.Lerp(15f, -5f, progress);
                starText.transform.localScale = new Vector3(s, s, 1f);
                starText.transform.localRotation = Quaternion.Euler(0, 0, r);
                yield return null;
            }

            // 阶段3：稳定到 1.0x
            starT = 0f;
            float duration3 = 0.08f;
            while (starT < duration3)
            {
                starT += Time.unscaledDeltaTime;
                float progress = starT / duration3;
                float s = Mathf.Lerp(0.9f, 1.0f, progress);
                float r = Mathf.Lerp(-5f, 0f, progress);
                starText.transform.localScale = new Vector3(s, s, 1f);
                starText.transform.localRotation = Quaternion.Euler(0, 0, r);
                yield return null;
            }

            starText.transform.localScale = Vector3.one;
            starText.transform.localRotation = Quaternion.identity;
            starText.color = new Color(1.0f, 0.80f, 0.05f);

            yield return new WaitForSecondsRealtime(0.12f);
        }
    }

    private void OnNextLevel()
    {
        Time.timeScale = 1f;
        Hide();
        GameData.levelId++;

        UIManager ui = FindObjectOfType<UIManager>();
        if (ui != null)
        {
            ui.RestartGame();
        }
        else
        {
            GameData.SetLevelData(GameData.levelId);
            GameData.EnterGameDirectly = true;
            SceneManager.LoadScene("Game");
        }
    }

    private void OnRestart()
    {
        Time.timeScale = 1f;
        Hide();
        UIManager ui = FindObjectOfType<UIManager>();
        if (ui != null)
        {
            ui.RestartGame();
        }
        else
        {
            SceneManager.LoadScene("Game");
        }
    }

    private void OnReturnToMenu()
    {
        Time.timeScale = 1f;
        Hide();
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

    public void Hide()
    {
        isShowing = false;
        if (overlay != null) overlay.SetActive(false);
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}