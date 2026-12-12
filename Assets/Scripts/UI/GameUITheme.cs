using UnityEngine;

/// <summary>
/// Shared colors and IMGUI styles for temporary prototype overlays.
/// The palette is derived from the supplied portfolio reference; final UI art remains open.
/// </summary>
public static class GameUITheme
{
    public static readonly Color Background = new Color32(5, 7, 10, 242);
    public static readonly Color Foreground = new Color32(215, 230, 226, 255);
    public static readonly Color Accent = new Color32(109, 227, 201, 255);
    public static readonly Color Muted = new Color32(143, 168, 162, 255);
    public static readonly Color Dim = new Color32(58, 74, 72, 255);
    public static readonly Color Blue = new Color32(125, 179, 232, 255);

    private static GUIStyle headingStyle;
    private static GUIStyle bodyStyle;
    private static GUIStyle mutedStyle;
    private static GUIStyle buttonStyle;
    private static Font monoFont;

    public static GUIStyle HeadingStyle
    {
        get
        {
            EnsureStyles();
            return headingStyle;
        }
    }

    public static GUIStyle BodyStyle
    {
        get
        {
            EnsureStyles();
            return bodyStyle;
        }
    }

    public static GUIStyle MutedStyle
    {
        get
        {
            EnsureStyles();
            return mutedStyle;
        }
    }

    public static void DrawPanel(Rect rect)
    {
        Color previousColor = GUI.color;
        GUI.color = Background;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = Accent;
        GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, 2f), Texture2D.whiteTexture);
        GUI.color = previousColor;
    }

    public static bool Button(Rect rect, string label)
    {
        EnsureStyles();
        Color previousBackground = GUI.backgroundColor;
        Color previousContent = GUI.contentColor;
        GUI.backgroundColor = new Color32(18, 29, 31, 255);
        GUI.contentColor = Foreground;
        bool pressed = GUI.Button(rect, label, buttonStyle);
        GUI.backgroundColor = previousBackground;
        GUI.contentColor = previousContent;
        return pressed;
    }

    public static void DrawHealthBar(Rect rect, float ratio)
    {
        DrawProgressBar(rect, ratio, Accent);
    }

    public static void DrawProgressBar(Rect rect, float ratio, Color fillColor)
    {
        Color previousColor = GUI.color;
        GUI.color = Dim;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = fillColor;
        GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width * Mathf.Clamp01(ratio), rect.height), Texture2D.whiteTexture);
        GUI.color = previousColor;
    }

    private static void EnsureStyles()
    {
        if (headingStyle != null) return;

        monoFont = Font.CreateDynamicFontFromOSFont(new[] { "Courier New", "Consolas" }, 14);

        headingStyle = new GUIStyle(GUI.skin.label)
        {
            font = monoFont,
            fontSize = 15,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleLeft,
            wordWrap = false
        };
        headingStyle.normal.textColor = Accent;

        bodyStyle = new GUIStyle(GUI.skin.label)
        {
            font = monoFont,
            fontSize = 13,
            alignment = TextAnchor.MiddleLeft,
            wordWrap = true
        };
        bodyStyle.normal.textColor = Foreground;

        mutedStyle = new GUIStyle(bodyStyle);
        mutedStyle.normal.textColor = Muted;

        buttonStyle = new GUIStyle(GUI.skin.button)
        {
            font = monoFont,
            fontSize = 13,
            alignment = TextAnchor.MiddleLeft,
            padding = new RectOffset(12, 12, 7, 7)
        };
        buttonStyle.normal.textColor = Foreground;
        buttonStyle.hover.textColor = Accent;
        buttonStyle.active.textColor = Accent;
    }
}
