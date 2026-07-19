using UnityEngine;
using UnityEngine.UI;

public class FloatingText : MonoBehaviour
{
    public float moveSpeed = 80f;
    public float fadeDuration = 1.2f;

    private Text textComponent;
    private RectTransform rectTransform;
    private Vector3 worldPosition;
    private float timer;
    private Color originalColor;
    private bool isInitialized = false;

    public void Initialize(string text, Vector3 worldPos, Color color, float duration = 1.2f)
    {
        this.worldPosition = worldPos;
        this.timer = 0f;
        this.fadeDuration = duration;
        this.isInitialized = true;

        if (textComponent == null)
        {
            textComponent = GetComponent<Text>();
        }
        if (rectTransform == null)
        {
            rectTransform = GetComponent<RectTransform>();
        }

        if (textComponent != null)
        {
            textComponent.text = text;
            textComponent.color = color;
            originalColor = color;
        }
    }

    void Update()
    {
        if (!isInitialized || textComponent == null || rectTransform == null) return;

        timer += Time.deltaTime;

        worldPosition += Vector3.up * moveSpeed * Time.deltaTime;

        Camera cam = Camera.main;
        if (cam != null)
        {
            Vector3 screenPos = cam.WorldToScreenPoint(worldPosition);
            if (screenPos.z > 0)
            {
                rectTransform.position = screenPos;
            }
        }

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
