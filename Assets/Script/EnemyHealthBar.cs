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

        healthBarInstance = new GameObject("HealthBar");
        healthBarInstance.transform.SetParent(canvasObj.transform, false);

        RectTransform rectTransform = healthBarInstance.AddComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(50, 5);
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);

        Image background = healthBarInstance.AddComponent<Image>();
        background.sprite = whiteSprite;
        background.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);

        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(healthBarInstance.transform, false);

        RectTransform fillRect = fillObj.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = new Vector2(1, 1);
        fillRect.sizeDelta = Vector2.zero;
        fillRect.pivot = new Vector2(0, 0.5f);

        healthFill = fillObj.AddComponent<Image>();
        healthFill.sprite = whiteSprite;
        healthFill.color = Color.green;

        Debug.Log($"[EnemyHealthBar] CreateHealthBar completed. healthBarInstance={healthBarInstance != null}, healthFill={healthFill != null}, sprite={whiteSprite != null}");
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

        if (percent > 0.6f)
        {
            healthFill.color = Color.green;
        }
        else if (percent > 0.3f)
        {
            healthFill.color = Color.yellow;
        }
        else
        {
            healthFill.color = Color.red;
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
