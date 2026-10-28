using UnityEngine;
using UnityEngine.UI;

public class FloatingText : MonoBehaviour
{
    public float moveSpeed = 80f;
    public float fadeDuration = 1.2f;
    public float popDuration = 0.15f;
    public float randomOffsetRange = 15f;

    private Text textComponent;
    private RectTransform rectTransform;
    private Vector3 worldPosition;
    private float timer;
    private Color originalColor;
    private bool isInitialized = false;
    private float popTimer = 0f;
    private bool popDone = false;
    private float randomXOffset;

    public void Initialize(string text, Vector3 worldPos, Color color, float duration = 1.2f)
    {
        this.worldPosition = worldPos;
        this.timer = 0f;
        this.fadeDuration = duration;
        this.isInitialized = true;
        this.popTimer = 0f;
        this.popDone = false;
        this.randomXOffset = Random.Range(-randomOffsetRange, randomOffsetRange);

        if (textComponent == null)
            textComponent = GetComponent<Text>();
        if (rectTransform == null)
            rectTransform = GetComponent<RectTransform>();

        if (textComponent != null)
        {
            textComponent.text = text;
            textComponent.color = color;
            originalColor = color;
        }

        if (rectTransform != null)
        {
            rectTransform.localScale = new Vector3(0.3f, 0.3f, 1f);
        }
    }

    void Update()
    {
        if (!isInitialized || textComponent == null || rectTransform == null) return;

        timer += Time.deltaTime;

        // 弹出动画
        if (!popDone)
        {
            popTimer += Time.deltaTime;
            float popProgress = Mathf.Clamp01(popTimer / popDuration);
            float scale = Mathf.Lerp(0.3f, 1.15f, Mathf.SmoothStep(0, 1, popProgress));
            if (popProgress >= 1f)
            {
                scale = 1f;
                popDone = true;
            }
            rectTransform.localScale = new Vector3(scale, scale, 1f);
        }

        // 上升移动
        worldPosition += Vector3.up * moveSpeed * Time.deltaTime;

        Camera cam = Camera.main;
        if (cam != null)
        {
            Vector3 screenPos = cam.WorldToScreenPoint(worldPosition);
            if (screenPos.z > 0)
            {
                rectTransform.position = screenPos + new Vector3(randomXOffset, 0, 0);
            }
        }

        // 淡出
        float alpha = Mathf.Lerp(originalColor.a, 0f, timer / fadeDuration);
        textComponent.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);

        if (timer >= fadeDuration)
        {
            isInitialized = false;
            if (FloatingTextManager.Instance != null)
            {
                FloatingTextManager.Instance.ReturnToPool(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}