using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Nome exato da cena do Sistema Solar (Build Settings)")]
    public string gameplaySceneName = "SolarSystem";

    [Header("Cena do teste de inimigos")]
    public string enemyTestSceneName = "EnemyMovement_Test";
    public string enemyStressTestSceneName = "SampleScene";
    private bool showEnemyTestChooser;
    private CanvasGroup menuCanvasGroup;

    void Awake()
    {
        Canvas menuCanvas = FindFirstObjectByType<Canvas>();
        if (menuCanvas != null)
        {
            CanvasGroup legacyGroup = menuCanvas.GetComponent<CanvasGroup>();
            if (legacyGroup == null) legacyGroup = menuCanvas.gameObject.AddComponent<CanvasGroup>();
            legacyGroup.alpha = 0f;
            legacyGroup.interactable = false;
            legacyGroup.blocksRaycasts = false;
            menuCanvas.enabled = false;
        }

        BuildPortfolioMenu();
    }

    void BuildPortfolioMenu()
    {
        GameObject canvasObject = new GameObject("PortfolioMainMenu", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));
        Canvas portfolioCanvas = canvasObject.GetComponent<Canvas>();
        portfolioCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        portfolioCanvas.sortingOrder = 150;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        menuCanvasGroup = canvasObject.GetComponent<CanvasGroup>();

        Image background = CreateImage("Space", canvasObject.transform,
            new Vector2(0f, 0f), new Vector2(1f, 1f), GameUITheme.Background);
        background.raycastTarget = false;
        Image leftPanel = CreateImage("CommandPanel", canvasObject.transform,
            new Vector2(0.055f, 0.12f), new Vector2(0.55f, 0.84f), new Color32(9, 14, 17, 255));
        leftPanel.raycastTarget = false;
        Image rightPanel = CreateImage("BriefingPanel", canvasObject.transform,
            new Vector2(0.60f, 0.12f), new Vector2(0.945f, 0.84f), new Color32(8, 13, 16, 255));
        rightPanel.raycastTarget = false;

        CreateImage("TopRule", canvasObject.transform, new Vector2(0.055f, 0.87f),
            new Vector2(0.945f, 0.872f), GameUITheme.Dim).raycastTarget = false;
        CreateImage("PanelAccent", canvasObject.transform, new Vector2(0.055f, 0.838f),
            new Vector2(0.55f, 0.842f), GameUITheme.Accent).raycastTarget = false;
        CreateImage("BriefingAccent", canvasObject.transform, new Vector2(0.60f, 0.838f),
            new Vector2(0.945f, 0.842f), GameUITheme.Blue).raycastTarget = false;

        CreateText("Identity", canvasObject.transform, new Vector2(0.06f, 0.89f),
            new Vector2(0.55f, 0.96f), 18f, GameUITheme.Foreground,
            "ERNEMETH  //  REDE DE DEFESA ORBITAL", TextAlignmentOptions.MidlineLeft, 1.2f);
        CreateText("BuildLabel", canvasObject.transform, new Vector2(0.70f, 0.89f),
            new Vector2(0.94f, 0.96f), 14f, GameUITheme.Muted,
            "PROTOCOLO 01   •   V2 / 1989", TextAlignmentOptions.MidlineRight, 0.6f);

        CreateText("Title", canvasObject.transform, new Vector2(0.085f, 0.675f),
            new Vector2(0.52f, 0.79f), 68f, GameUITheme.Foreground,
            "ERNEMETH", TextAlignmentOptions.MidlineLeft, 1.8f);
        CreateText("Subtitle", canvasObject.transform, new Vector2(0.09f, 0.625f),
            new Vector2(0.52f, 0.68f), 17f, GameUITheme.Accent,
            "SISTEMA DE COMANDO  /  CAMPANHA SOLAR", TextAlignmentOptions.MidlineLeft, 0.8f);
        CreateText("CommandLabel", canvasObject.transform, new Vector2(0.09f, 0.55f),
            new Vector2(0.50f, 0.60f), 13f, GameUITheme.Muted,
            "SELECIONE UMA OPERAÇÃO", TextAlignmentOptions.MidlineLeft, 1f);

        CreateMenuButton(canvasObject.transform, new Vector2(0.085f, 0.445f), new Vector2(0.52f, 0.525f),
            "01   /   MODO HISTÓRIA", "VOYAGER 2  •  NETUNO", OnStoryModeClicked, GameUITheme.Accent);
        CreateMenuButton(canvasObject.transform, new Vector2(0.085f, 0.345f), new Vector2(0.52f, 0.425f),
            "02   /   MODO LIVRE", "SISTEMA SOLAR  •  LIVRE", OnSandboxClicked, GameUITheme.Blue);
        CreateMenuButton(canvasObject.transform, new Vector2(0.085f, 0.245f), new Vector2(0.52f, 0.325f),
            "03   /   TESTES DE INIMIGOS", "PERSEGUIÇÃO  •  ESCALA", OnEnemyTestClicked, GameUITheme.Muted);
        CreateMenuButton(canvasObject.transform, new Vector2(0.085f, 0.145f), new Vector2(0.52f, 0.225f),
            "04   /   ENCERRAR", "FECHAR A SESSÃO", OnQuitClicked, GameUITheme.Dim);

        CreateText("TelemetryLabel", canvasObject.transform, new Vector2(0.625f, 0.765f),
            new Vector2(0.92f, 0.81f), 13f, GameUITheme.Muted,
            "TELEMETRIA  //  SINAL DE LONGO ALCANCE", TextAlignmentOptions.MidlineLeft, 0.8f);
        CreateText("LocationTitle", canvasObject.transform, new Vector2(0.625f, 0.665f),
            new Vector2(0.92f, 0.75f), 40f, GameUITheme.Foreground,
            "NETUNO", TextAlignmentOptions.MidlineLeft, 1.6f);
        CreateText("LocationSubtitle", canvasObject.transform, new Vector2(0.625f, 0.61f),
            new Vector2(0.92f, 0.665f), 15f, GameUITheme.Blue,
            "SETOR EXTERIOR  /  30.1 UA", TextAlignmentOptions.MidlineLeft, 0.7f);
        CreateSignalTrace(canvasObject.transform);
        CreateImage("Divider", canvasObject.transform, new Vector2(0.625f, 0.35f),
            new Vector2(0.92f, 0.352f), GameUITheme.Dim).raycastTarget = false;
        CreateText("AlertLabel", canvasObject.transform, new Vector2(0.625f, 0.285f),
            new Vector2(0.92f, 0.335f), 13f, GameUITheme.Accent,
            "ANOMALIA  /  PRIORIDADE ALTA", TextAlignmentOptions.MidlineLeft, 0.8f);
        CreateText("AlertBody", canvasObject.transform, new Vector2(0.625f, 0.17f),
            new Vector2(0.92f, 0.28f), 18f, GameUITheme.Foreground,
            "Telemetria fragmentada detectada perto da trajetória da Voyager 2.", TextAlignmentOptions.TopLeft, 0.25f);

        CreateText("Footer", canvasObject.transform, new Vector2(0.06f, 0.035f),
            new Vector2(0.94f, 0.085f), 12f, GameUITheme.Muted,
            "ERNEMETH RTS   //   CONTROLE DE MISSÃO   •   SISTEMA DE PROTÓTIPO", TextAlignmentOptions.MidlineLeft, 0.8f);
    }

    void CreateSignalTrace(Transform parent)
    {
        float[] heights = { 0.11f, 0.16f, 0.09f, 0.23f, 0.15f, 0.36f, 0.22f, 0.13f, 0.29f, 0.18f,
            0.44f, 0.19f, 0.13f, 0.31f, 0.16f, 0.25f, 0.12f, 0.38f, 0.21f, 0.14f,
            0.28f, 0.18f, 0.41f, 0.17f, 0.10f, 0.32f, 0.20f, 0.13f, 0.26f, 0.16f };
        for (int i = 0; i < heights.Length; i++)
        {
            float xMin = 0.625f + i * 0.0094f;
            float barWidth = 0.0024f;
            float yCenter = 0.46f;
            float halfHeight = heights[i] * 0.25f;
            Color color = i % 5 == 0 ? GameUITheme.Accent : new Color32(65, 144, 142, 190);
            CreateImage("SignalBar", parent, new Vector2(xMin, yCenter - halfHeight),
                new Vector2(xMin + barWidth, yCenter + halfHeight), color).raycastTarget = false;
        }
    }

    Image CreateImage(string objectName, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Color color)
    {
        GameObject imageObject = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        imageObject.transform.SetParent(parent, false);
        RectTransform rect = imageObject.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Image image = imageObject.GetComponent<Image>();
        image.color = color;
        return image;
    }

    TextMeshProUGUI CreateText(string objectName, Transform parent, Vector2 anchorMin, Vector2 anchorMax,
        float fontSize, Color color, string value, TextAlignmentOptions alignment, float characterSpacing)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.font = TMP_Settings.defaultFontAsset;
        text.fontSize = fontSize;
        text.color = color;
        text.text = value;
        text.alignment = alignment;
        text.characterSpacing = characterSpacing;
        text.enableWordWrapping = true;
        text.raycastTarget = false;
        return text;
    }

    void CreateMenuButton(Transform parent, Vector2 anchorMin, Vector2 anchorMax,
        string title, string detail, Action action, Color accent)
    {
        Image image = CreateImage(title, parent, anchorMin, anchorMax, new Color32(13, 21, 23, 255));
        image.raycastTarget = true;
        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        ColorBlock colors = button.colors;
        colors.normalColor = new Color32(13, 21, 23, 255);
        colors.highlightedColor = new Color32(22, 35, 36, 255);
        colors.pressedColor = new Color32(28, 49, 47, 255);
        colors.selectedColor = colors.highlightedColor;
        colors.fadeDuration = 0.12f;
        button.colors = colors;
        button.onClick.AddListener(() => action());

        Image accentBar = CreateImage("ActiveMark", image.transform,
            new Vector2(0f, 0f), new Vector2(0.008f, 1f), accent);
        accentBar.raycastTarget = false;
        CreateText("Command", image.transform, new Vector2(0.035f, 0.38f),
            new Vector2(0.96f, 0.92f), 20f, GameUITheme.Foreground, title,
            TextAlignmentOptions.MidlineLeft, 0.5f);
        CreateText("Detail", image.transform, new Vector2(0.035f, 0.08f),
            new Vector2(0.96f, 0.38f), 11f, GameUITheme.Muted, detail,
            TextAlignmentOptions.MidlineLeft, 0.7f);
    }

    public void OnStoryModeClicked()
    {
        GameLaunchContext.Mode = GameLaunchMode.Story;
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void OnSandboxClicked()
    {
        GameLaunchContext.Mode = GameLaunchMode.Sandbox;
        // Placeholder por enquanto — mesma cena, sem parâmetros de sandbox ainda
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void OnOptionsClicked()
    {
        Debug.Log("Opções — ainda não implementado");
    }

    public void OnEnemyTestClicked()
    {
        showEnemyTestChooser = true;
        SetMenuCanvasInteractable(false);
    }

    void OnGUI()
    {
        if (!showEnemyTestChooser) return;

        const float width = 460f;
        const float height = 252f;
        Rect panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
        GameUITheme.DrawPanel(panel);
        GUI.Label(new Rect(panel.x + 20f, panel.y + 15f, width - 40f, 26f), "SELEÇÃO DE CENÁRIO // INIMIGOS", GameUITheme.HeadingStyle);
        GUI.Label(new Rect(panel.x + 20f, panel.y + 48f, width - 40f, 36f), "Escolha entre combate com alvo e teste de escala.", GameUITheme.MutedStyle);

        if (GameUITheme.Button(new Rect(panel.x + 20f, panel.y + 96f, width - 40f, 42f), "01  Perseguição e ataque — 3.000 inimigos"))
        {
            LoadDevelopmentScene(enemyTestSceneName);
            return;
        }

        if (GameUITheme.Button(new Rect(panel.x + 20f, panel.y + 146f, width - 40f, 42f), "02  Teste de escala — 30.000 inimigos"))
        {
            LoadDevelopmentScene(enemyStressTestSceneName);
            return;
        }

        if (GameUITheme.Button(new Rect(panel.x + 20f, panel.y + 202f, width - 40f, 32f), "Voltar ao menu"))
        {
            showEnemyTestChooser = false;
            SetMenuCanvasInteractable(true);
        }
    }

    void LoadDevelopmentScene(string sceneName)
    {
        GameLaunchContext.Mode = GameLaunchMode.Development;
        SceneManager.LoadScene(sceneName);
    }

    void SetMenuCanvasInteractable(bool interactable)
    {
        if (menuCanvasGroup == null) return;
        menuCanvasGroup.alpha = interactable ? 1f : 0.24f;
        menuCanvasGroup.interactable = interactable;
        menuCanvasGroup.blocksRaycasts = interactable;
    }

    public void OnQuitClicked()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
