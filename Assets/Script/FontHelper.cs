using UnityEngine;
using UnityEngine.UI;

public static class FontHelper
{
    private static Font cachedFont;

    public static Font GetDefaultFont()
    {
        if (cachedFont != null)
            return cachedFont;

        Font font = null;

        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font != null)
        {
            Debug.Log("[FontHelper] Loaded font: LegacyRuntime.ttf");
            cachedFont = font;
            return font;
        }

        font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        if (font != null)
        {
            Debug.Log("[FontHelper] Loaded font: Arial.ttf");
            cachedFont = font;
            return font;
        }

        font = Font.CreateDynamicFontFromOSFont("Arial", 14);
        if (font != null)
        {
            Debug.Log("[FontHelper] Created dynamic font from OS: Arial");
            cachedFont = font;
            return font;
        }

        font = Font.CreateDynamicFontFromOSFont("SimHei", 14);
        if (font != null)
        {
            Debug.Log("[FontHelper] Created dynamic font from OS: SimHei");
            cachedFont = font;
            return font;
        }

        font = Font.CreateDynamicFontFromOSFont("Microsoft YaHei", 14);
        if (font != null)
        {
            Debug.Log("[FontHelper] Created dynamic font from OS: Microsoft YaHei");
            cachedFont = font;
            return font;
        }

        Debug.LogError("[FontHelper] Failed to load any font! Text will not display.");
        return null;
    }

    public static void SetFont(this Text text)
    {
        if (text == null) return;
        text.font = GetDefaultFont();
    }

    private static Sprite cachedWhiteSprite;

    public static Sprite GetWhiteSprite()
    {
        if (cachedWhiteSprite != null)
            return cachedWhiteSprite;

        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        cachedWhiteSprite = Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f));
        Debug.Log("[FontHelper] Created cached white sprite");
        return cachedWhiteSprite;
    }
}