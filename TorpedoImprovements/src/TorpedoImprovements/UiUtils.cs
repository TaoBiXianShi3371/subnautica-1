using UnityEngine;
using UnityEngine.UI;

namespace TorpedoImprovements;

internal static class UiUtils
{
    private static Font defaultFont;

    private static Font DefaultFont
    {
        get
        {
            if (defaultFont == null)
            {
                try
                {
                    defaultFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
                }
                catch
                {
                    defaultFont = null;
                }

                if (defaultFont == null)
                {
                    try
                    {
                        defaultFont = Font.CreateDynamicFontFromOSFont(new[] { "Arial", "Segoe UI", "Microsoft YaHei" }, 16);
                    }
                    catch
                    {
                        defaultFont = null;
                    }
                }
            }
            return defaultFont;
        }
    }

    public static Text CreateText(string name, Transform parent, int fontSize, TextAnchor alignment, Color color)
    {
        Text text = new GameObject(name, typeof(RectTransform)).AddComponent<Text>();
        RectTransformExtensions.SetParams(text.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), parent);
        text.font = DefaultFont;
        text.color = color;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.raycastTarget = false;
        text.gameObject.AddComponent<Outline>();
        text.gameObject.AddComponent<Shadow>();
        return text;
    }
}
