using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class FloatingTextManager : MonoBehaviour
{
    public static FloatingTextManager Instance { get; private set; }

    public GameObject floatingTextPrefab;

    private Queue<GameObject> textPool = new Queue<GameObject>();
    private Canvas cachedCanvas;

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

    private Canvas GetCanvas()
    {
        if (cachedCanvas == null)
        {
            cachedCanvas = FindObjectOfType<Canvas>();
        }
        return cachedCanvas;
    }

    public void ShowFloatingText(string text, Vector3 worldPosition, Color color, float duration = 1.5f)
    {
        GameObject textObj = GetFromPool();
        Canvas canvas = GetCanvas();
        if (canvas == null) return;

        textObj.transform.SetParent(canvas.transform, false);

        FloatingText floatingText = textObj.GetComponent<FloatingText>();
        if (floatingText == null)
        {
            floatingText = textObj.AddComponent<FloatingText>();
        }

        floatingText.Initialize(text, worldPosition, color, duration);
        textObj.SetActive(true);
    }

    public void ShowDamage(float damage, Vector3 worldPosition)
    {
        ShowFloatingText(damage.ToString("F0"), worldPosition, new Color(1f, 0.85f, 0.3f), 1.5f);
    }

    public void ShowHeal(float amount, Vector3 worldPosition)
    {
        ShowFloatingText($"+{amount:F0}", worldPosition, new Color(0.3f, 1f, 0.4f), 1.5f);
    }

    private GameObject GetFromPool()
    {
        if (textPool.Count > 0)
        {
            GameObject pooled = textPool.Dequeue();
            pooled.SetActive(true);
            return pooled;
        }

        if (floatingTextPrefab != null)
        {
            GameObject prefabObj = Instantiate(floatingTextPrefab);
            prefabObj.SetActive(false);
            return prefabObj;
        }

        GameObject newObj = new GameObject("FloatingText");
        Text text = newObj.AddComponent<Text>();
        text.SetFont();
        text.fontSize = 28;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;

        Outline outline = newObj.AddComponent<Outline>();
        outline.effectColor = new Color(0.1f, 0.1f, 0.15f, 0.9f);
        outline.effectDistance = new Vector2(2, 2);

        Shadow shadow = newObj.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.5f);
        shadow.effectDistance = new Vector2(1, -1);

        RectTransform rect = newObj.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(140, 45);

        newObj.AddComponent<FloatingText>();
        newObj.SetActive(false);
        return newObj;
    }

    public void ReturnToPool(GameObject obj)
    {
        if (obj == null) return;
        obj.SetActive(false);
        textPool.Enqueue(obj);
    }
}
