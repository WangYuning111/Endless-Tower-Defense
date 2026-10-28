using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Enemy))]
public class EnemyHealthBar : MonoBehaviour
{
    private Enemy enemy;
    private GameObject healthBarInstance;
    private Image healthFill;
    private Camera mainCamera;

    private float maxHealth;
    private float currentHealth;

    void Awake()
    {
        enemy = GetComponent<Enemy>();
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            mainCamera = FindObjectOfType<Camera>();
            if (mainCamera != null)
            {
                Debug.Log("[EnemyHealthBar] Camera.main is null, using FindObjectOfType<Camera> instead");
            }
            else
            {
                Debug.LogError("[EnemyHealthBar] No camera found in scene! Health bar will not display.");
            }
        }
        Debug.Log($"[EnemyHealthBar] Awake completed. enemy={enemy != null}, camera={mainCamera != null}");
    }

    void Start()
    {
        CreateHealthBar();
    }

    private void CreateHealthBar()
    {
        if (healthBarInstance != null) return;

        GameObject canvasObj = FindOrCreateCanvas();
        if (canvasObj == null)
        {
            Debug.LogError("[EnemyHealthBar] CreateHealthBar failed: canvas is null");
            return;
        }

        Sprite whiteSprite = FontHelper.GetWhiteSprite();

        // 外容器
        healthBarInstance = new GameObject("HealthBar");
        healthBarInstance.transform.SetParent(canvasObj.transform, false);

        RectTransform rectTransform = healthBarInstance.AddComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(56, 10);
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);

        // 外边框发光
        GameObject glowObj = new GameObject("Glow");
        glowObj.transform.SetParent(healthBarInstance.transform, false);
        RectTransform glowRect = glowObj.AddComponent<RectTransform>();
        glowRect.anchorMin = Vector2.zero;
        glowRect.anchorMax = Vector2.one;
        glowRect.sizeDelta = new Vector2(5, 5);
        Image glowImage = glowObj.AddComponent<Image>();
        glowImage.sprite = whiteSprite;
        glowImage.color = new Color(0.12f, 0.12f, 0.18f, 0.5f);

        // 背景
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(healthBarInstance.transform, false);
        RectTransform bgRect = bgObj.AddComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = new Vector2(-3, -3);
        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.sprite = whiteSprite;
        bgImage.color = new Color(0.10f, 0.10f, 0.14f, 0.95f);

        // 背景边框
        GameObject bgBorder = new GameObject("BgBorder");
        bgBorder.transform.SetParent(bgObj.transform, false);
        RectTransform bgBorderRect = bgBorder.AddComponent<RectTransform>();
        bgBorderRect.anchorMin = Vector2.zero;
        bgBorderRect.anchorMax = Vector2.one;
        bgBorderRect.sizeDelta = new Vector2(2, 2);
        Image bgBorderImg = bgBorder.AddComponent<Image>();
        bgBorderImg.sprite = whiteSprite;
        bgBorderImg.color = new Color(0.15f, 0.25f, 0.40f, 0.5f);
        bgBorderImg.raycastTarget = false;

        // 填充容器
        GameObject fillContainer = new GameObject("FillContainer");
        fillContainer.transform.SetParent(healthBarInstance.transform, false);
        RectTransform containerRect = fillContainer.AddComponent<RectTransform>();
        containerRect.anchorMin = Vector2.zero;
        containerRect.anchorMax = Vector2.one;
        containerRect.sizeDelta = new Vector2(-5, -5);

        // 填充
        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(fillContainer.transform, false);
        RectTransform fillRect = fillObj.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = new Vector2(1, 1);
        fillRect.sizeDelta = Vector2.zero;
        fillRect.pivot = new Vector2(0, 0.5f);

        healthFill = fillObj.AddComponent<Image>();
        healthFill.sprite = whiteSprite;
        healthFill.color = new Color(0.25f, 0.82f, 0.35f);

        // 填充发光
        GameObject fillGlow = new GameObject("FillGlow");
        fillGlow.transform.SetParent(fillObj.transform, false);
        RectTransform fillGlowRect = fillGlow.AddComponent<RectTransform>();
        fillGlowRect.anchorMin = Vector2.zero;
        fillGlowRect.anchorMax = Vector2.one;
        fillGlowRect.sizeDelta = new Vector2(0, 3);
        fillGlowRect.anchoredPosition = new Vector2(0, 1);
        Image fillGlowImg = fillGlow.AddComponent<Image>();
        fillGlowImg.sprite = whiteSprite;
        fillGlowImg.color = new Color(0.5f, 1f, 0.5f, 0.2f);
        fillGlowImg.raycastTarget = false;

        Debug.Log($"[EnemyHealthBar] CreateHealthBar completed.");
    }

    private GameObject FindOrCreateCanvas()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas != null)
        {
            return canvas.gameObject;
        }

        GameObject canvasObj = new GameObject("Canvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        return canvasObj;
    }

    void Update()
    {
        if (healthBarInstance == null || enemy == null) return;

        if (enemy.hp <= 0 || !enemy.IsAlive())
        {
            healthBarInstance.SetActive(false);
            return;
        }

        if (mainCamera == null)
        {
            mainCamera = Camera.main ?? FindObjectOfType<Camera>();
            if (mainCamera == null)
                return;
        }

        Vector3 screenPos = mainCamera.WorldToScreenPoint(transform.position + Vector3.up * 1.5f);

        if (screenPos.z > 0)
        {
            healthBarInstance.SetActive(true);
            RectTransform rect = healthBarInstance.GetComponent<RectTransform>();
            rect.position = screenPos;
        }
        else
        {
            healthBarInstance.SetActive(false);
        }

        if (enemy.hp > 0 && maxHealth > 0)
        {
            float healthPercent = enemy.hp / maxHealth;
            UpdateHealthBar(healthPercent);
        }
    }

    public void Initialize(float maxHP)
    {
        this.maxHealth = maxHP;
        this.currentHealth = maxHP;
        UpdateHealthBar(1f);
    }

    public void UpdateHealth(float newHealth)
    {
        this.currentHealth = newHealth;
        if (maxHealth > 0)
        {
            UpdateHealthBar(currentHealth / maxHealth);
        }
    }

    private void UpdateHealthBar(float percent)
    {
        if (healthFill == null) return;

        percent = Mathf.Clamp01(percent);

        RectTransform fillRect = healthFill.GetComponent<RectTransform>();
        fillRect.anchorMax = new Vector2(percent, 1);

        // 平滑颜色渐变
        if (percent > 0.6f)
        {
            healthFill.color = new Color(0.25f, 0.82f, 0.35f);
        }
        else if (percent > 0.3f)
        {
            float t = (percent - 0.3f) / 0.3f;
            healthFill.color = Color.Lerp(new Color(1f, 0.5f, 0.1f), new Color(0.25f, 0.82f, 0.35f), t);
        }
        else
        {
            float t = percent / 0.3f;
            healthFill.color = Color.Lerp(new Color(1f, 0.15f, 0.1f), new Color(1f, 0.5f, 0.1f), t);
        }

        // 低血量时填充发光脉冲
        if (percent <= 0.3f && percent > 0)
        {
            Transform fillGlow = healthFill.transform.Find("FillGlow");
            if (fillGlow != null)
            {
                Image glowImg = fillGlow.GetComponent<Image>();
                if (glowImg != null)
                {
                    float pulse = Mathf.PingPong(Time.unscaledTime * 4f, 1f);
                    glowImg.color = new Color(1f, 0.3f, 0.2f, 0.25f + pulse * 0.2f);
                }
            }
        }
    }

    public void SetMaxHealth(float maxHP)
    {
        this.maxHealth = maxHP;
    }

    void OnDestroy()
    {
        if (healthBarInstance != null)
        {
            Destroy(healthBarInstance);
        }
    }
}
