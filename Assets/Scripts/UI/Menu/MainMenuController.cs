using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene names")]
    public string gameplaySceneName = "SolarSystem";
    public string enemyTestSceneName = "EnemyMovement_Test";
    public string enemyStressTestSceneName = "SampleScene";

    [Header("Appearance")]
    [Tooltip("Use the supplied button lettering. Disable to use editable TextMesh Pro labels.")]
    public bool useArtworkLabels = true;

    private const string ResourceRoot = "CommandConsole/";
    private RectTransform composition;
    private GameObject dialog;
    private readonly List<Sprite> generatedSprites = new List<Sprite>();
    private readonly List<Selectable> menuItems = new List<Selectable>();
    private CanvasGroup menuGroup;
    private CanvasScaler canvasScaler;
    private RectTransform sweep;
    private readonly List<RawImage> contacts = new List<RawImage>();
    private bool reduceMotion;

    void Awake()
    {
        reduceMotion = PlayerPrefs.GetInt("CommandConsole.ReduceMotion", 0) != 0;
        Canvas legacyCanvas = FindAnyObjectByType<Canvas>();
        if (legacyCanvas != null) legacyCanvas.enabled = false;

        if (FindAnyObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        GameObject canvasObject = new GameObject("CommandConsole", typeof(RectTransform),
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 150;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        canvasScaler = scaler;
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        UpdateCanvasScale();

        GameObject backdrop = new GameObject("Space", typeof(RectTransform), typeof(Image));
        backdrop.transform.SetParent(canvasObject.transform, false);
        RectTransform backdropRect = backdrop.GetComponent<RectTransform>();
        backdropRect.anchorMin = Vector2.zero;
        backdropRect.anchorMax = Vector2.one;
        backdropRect.offsetMin = backdropRect.offsetMax = Vector2.zero;
        backdrop.GetComponent<Image>().color = GameUITheme.Space;
        backdrop.GetComponent<Image>().raycastTarget = false;

        GameObject root = new GameObject("16 by 9 composition", typeof(RectTransform), typeof(CanvasGroup));
        composition = root.GetComponent<RectTransform>();
        composition.SetParent(canvasObject.transform, false);
        composition.anchorMin = composition.anchorMax = new Vector2(0.5f, 0.5f);
        composition.pivot = new Vector2(0.5f, 0.5f);
        composition.anchoredPosition = Vector2.zero;
        composition.sizeDelta = new Vector2(1920, 1080);
        menuGroup = root.GetComponent<CanvasGroup>();

        AddLayer("Layers/Background_Grid", 0, 0, 1920, 1080);
        AddOrbitalMap();
        AddLayer("Layers/HUD_Telemetry", 0, 0, 1920, 1080);
        AddLayer("Layers/Game_Title", 92, 151, 570, 145);

        AddMenuButton("01_Story", "INICIAR HISTÓRIA", 350, OnStoryModeClicked, true);
        AddMenuButton("02_Skirmish", "DECLARAR GUERRA", 440, OpenSkirmish, false);
        AddMenuButton("03_Almanac", "ALMANAQUE", 530, () => OpenInfo("ALMANAQUE",
            "NETUNO / SETOR EXTERIOR\n\nA Voyager 2 é a referência da primeira missão. Investigue o último sinal recebido perto de Netuno."), false);
        AddMenuButton("04_Settings", "CONFIGURAÇÕES", 620, OpenSettings, false);
        AddMenuButton("05_Manual", "MANUAL", 710, () => OpenInfo("MANUAL",
            "MENU\nUse as setas para navegar e Enter para selecionar. Esc fecha os painéis.\n\nCAMPANHA\nEspaço ou Enter avança os cartões do prólogo."), false);
        AddMenuButton("06_Credits", "CRÉDITOS", 800, () => OpenInfo("CRÉDITOS",
            "ERNEMETH\nO jogo do comandante\n\nÍcones do menu: Lucide. Licença incluída nos arquivos do projeto."), false);

        Button tools = AddTextButton(composition, "TESTES DE DESENVOLVIMENTO", 670, 1004, 350, 48, OpenDevelopment);
        menuItems.Add(tools);
        Button quit = AddTextButton(composition, "ENCERRAR", 1040, 1004, 155, 48, OnQuitClicked);
        menuItems.Add(quit);
        LinkVertical(menuItems);
        EventSystem.current?.SetSelectedGameObject(menuItems[0].gameObject);
    }

    void Update()
    {
        UpdateCanvasScale();
        if (!reduceMotion && sweep != null)
        {
            sweep.localRotation = Quaternion.Euler(0, 0, -Time.unscaledTime * (360f / 26f));
            for (int i = 0; i < contacts.Count; i++)
            {
                Color color = Color.white;
                color.a = 0.88f + 0.12f * Mathf.Sin(Time.unscaledTime * 1.5f + i * 2f);
                contacts[i].color = color;
            }
        }
        if (dialog != null && Input.GetKeyDown(KeyCode.Escape)) CloseDialog();
    }

    void UpdateCanvasScale()
    {
        if (canvasScaler == null) return;
        float aspect = (float)Screen.width / Mathf.Max(1, Screen.height);
        canvasScaler.matchWidthOrHeight = aspect < 16f / 9f ? 0f : 1f;
    }

    RawImage AddLayer(string path, float x, float y, float width, float height)
    {
        Texture2D texture = Resources.Load<Texture2D>(ResourceRoot + path);
        if (texture == null)
        {
            Debug.LogWarning("Missing command console layer: " + path, this);
            return null;
        }
        RectTransform rect = Place(path, composition, x, y, width, height, typeof(RawImage));
        RawImage image = rect.GetComponent<RawImage>();
        image.texture = texture;
        image.raycastTarget = false;
        return image;
    }

    void AddOrbitalMap()
    {
        string[] names = { "Orbits", "Sweep", "Scale", "Neptune", "Triton", "Nereid",
            "Azimuth", "Neptune_Label", "Human_Fleet", "Swarm_01", "Swarm_02", "Swarm_03" };
        foreach (string name in names)
        {
            if (Resources.Load<Texture2D>(ResourceRoot + "Orbit/" + name) != null) continue;
            AddLayer("Layers/Orbital_Map", 0, 0, 1920, 1080);
            return;
        }

        AddLayer("Orbit/Orbits", 786, 37, 948, 948);
        RawImage sweepImage = AddLayer("Orbit/Sweep", 844, 95, 832, 832);
        sweep = sweepImage.rectTransform;
        sweep.pivot = new Vector2(0.5f, 0.5f);
        sweep.anchoredPosition += new Vector2(416, -416);
        sweepImage.color = new Color(1, 1, 1, 0.7f);
        AddLayer("Orbit/Scale", 834, 85, 852, 852);
        AddLayer("Orbit/Neptune", 1072, 323, 376, 376);
        AddLayer("Orbit/Triton", 1030.66f, 302.31f, 120, 56);
        AddLayer("Orbit/Nereid", 1307.65f, 816.68f, 120, 56);
        AddLayer("Orbit/Azimuth", 0, 0, 1920, 1080);
        AddLayer("Orbit/Neptune_Label", 1346, 607, 294, 87);
        AddLayer("Orbit/Human_Fleet", 794, 599, 360, 215);
        contacts.Add(AddLayer("Orbit/Swarm_01", 1360, 138, 472, 345));
        contacts.Add(AddLayer("Orbit/Swarm_02", 856, 289, 175, 226));
        contacts.Add(AddLayer("Orbit/Swarm_03", 1464, 408, 175, 161));
    }

    void AddMenuButton(string folder, string label, float y, Action action, bool darkText)
    {
        RectTransform rect = Place(label, composition, 96, y, 554, 76, typeof(Image), typeof(CommandMenuButton));
        Image image = rect.GetComponent<Image>();
        string path = ResourceRoot + "Buttons/" + folder + "/";
        string suffix = useArtworkLabels ? "" : "_NoText";
        image.sprite = LoadButtonSprite(path + "Normal" + suffix);
        CommandMenuButton button = rect.GetComponent<CommandMenuButton>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.SpriteSwap;
        Sprite hover = LoadButtonSprite(path + "Hover" + suffix);
        SpriteState states = button.spriteState;
        states.highlightedSprite = hover;
        states.selectedSprite = hover;
        states.pressedSprite = LoadButtonSprite(path + "Pressed" + suffix);
        button.spriteState = states;
        button.onClick.AddListener(() => action());
        if (!useArtworkLabels)
        {
            TextMeshProUGUI text = AddText(rect, label, 104, 0, 430, 76, 24,
                darkText ? GameUITheme.Ink : GameUITheme.Foreground);
            text.fontStyle = FontStyles.Bold;
            text.characterSpacing = 2;
            button.SetLabel(text, darkText);
        }
        menuItems.Add(button);
    }

    Sprite LoadButtonSprite(string path)
    {
        Texture2D texture = Resources.Load<Texture2D>(path);
        if (texture == null)
        {
            Debug.LogWarning("Missing command console button: " + path, this);
            return null;
        }
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
        generatedSprites.Add(sprite);
        return sprite;
    }

    static RectTransform Place(string name, Transform parent, float x, float y, float width, float height, params Type[] components)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        foreach (Type component in components) obj.AddComponent(component);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(width, height);
        return rect;
    }

    static TextMeshProUGUI AddText(Transform parent, string value, float x, float y, float width, float height, float size, Color color)
    {
        RectTransform rect = Place("Label", parent, x, y, width, height, typeof(TextMeshProUGUI));
        TextMeshProUGUI text = rect.GetComponent<TextMeshProUGUI>();
        text.font = TMP_Settings.defaultFontAsset;
        text.text = value;
        text.fontSize = size;
        text.color = color;
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.raycastTarget = false;
        return text;
    }

    static Button AddTextButton(Transform parent, string label, float x, float y, float width, float height, Action action)
    {
        RectTransform rect = Place(label, parent, x, y, width, height, typeof(Image), typeof(Button));
        Image image = rect.GetComponent<Image>();
        image.color = Color.white;
        Button button = rect.GetComponent<Button>();
        button.targetGraphic = image;
        ColorBlock colors = button.colors;
        colors.normalColor = GameUITheme.Panel;
        colors.highlightedColor = new Color32(34, 72, 94, 255);
        colors.selectedColor = colors.highlightedColor;
        colors.pressedColor = new Color32(45, 92, 117, 255);
        button.colors = colors;
        button.onClick.AddListener(() => action());
        AddText(rect, label, 12, 0, width - 24, height, 16, GameUITheme.Foreground);
        return button;
    }

    static void LinkVertical(List<Selectable> items)
    {
        for (int i = 0; i < items.Count; i++)
        {
            Navigation nav = items[i].navigation;
            nav.mode = Navigation.Mode.Explicit;
            nav.selectOnUp = items[(i + items.Count - 1) % items.Count];
            nav.selectOnDown = items[(i + 1) % items.Count];
            items[i].navigation = nav;
        }
    }

    RectTransform OpenDialog(string title)
    {
        if (dialog != null) CloseDialog();
        menuGroup.interactable = false;
        menuGroup.blocksRaycasts = false;
        RectTransform overlay = Place("Dialog", composition.parent, 0, 0, 1920, 1080, typeof(Image));
        overlay.anchorMin = overlay.anchorMax = new Vector2(0.5f, 0.5f);
        overlay.pivot = new Vector2(0.5f, 0.5f);
        overlay.anchoredPosition = Vector2.zero;
        dialog = overlay.gameObject;
        overlay.GetComponent<Image>().color = new Color32(3, 8, 14, 215);
        RectTransform panel = Place("Panel", overlay, 510, 270, 900, 540, typeof(Image));
        panel.GetComponent<Image>().color = GameUITheme.Panel;
        RectTransform rule = Place("Rule", panel, 0, 0, 900, 2, typeof(Image));
        rule.GetComponent<Image>().color = GameUITheme.Accent;
        AddText(panel, title, 42, 26, 810, 62, 28, GameUITheme.Accent);
        return panel;
    }

    void OpenInfo(string title, string body)
    {
        RectTransform panel = OpenDialog(title);
        AddText(panel, body, 42, 102, 810, 300, 22, GameUITheme.Foreground);
        Button back = AddTextButton(panel, "VOLTAR", 42, 440, 220, 58, CloseDialog);
        back.Select();
    }

    void OpenSettings()
    {
        RectTransform panel = OpenDialog("CONFIGURAÇÕES");
        AddText(panel, "MODO DE EXIBIÇÃO", 42, 100, 810, 55, 20, GameUITheme.Muted);
        Button display = AddTextButton(panel, Screen.fullScreen ? "TELA CHEIA" : "JANELA", 42, 170, 320, 58, () =>
        {
            Screen.fullScreen = !Screen.fullScreen;
            OpenSettings();
        });
        Button motion = AddTextButton(panel, reduceMotion ? "ANIMAÇÃO REDUZIDA / ATIVA" : "ANIMAÇÃO REDUZIDA / INATIVA",
            42, 250, 430, 58, () =>
            {
                reduceMotion = !reduceMotion;
                if (reduceMotion)
                {
                    if (sweep != null) sweep.localRotation = Quaternion.identity;
                    foreach (RawImage contact in contacts) contact.color = Color.white;
                }
                PlayerPrefs.SetInt("CommandConsole.ReduceMotion", reduceMotion ? 1 : 0);
                PlayerPrefs.Save();
                OpenSettings();
            });
        Button back = AddTextButton(panel, "VOLTAR", 42, 440, 220, 58, CloseDialog);
        LinkVertical(new List<Selectable> { display, motion, back });
        display.Select();
    }

    void OpenSkirmish()
    {
        RectTransform panel = OpenDialog("DECLARAR GUERRA");
        AddText(panel, "A configuração de escaramuça ainda está em desenvolvimento. O Modo Livre abre o mapa do Sistema Solar.",
            42, 102, 810, 125, 22, GameUITheme.Foreground);
        Button free = AddTextButton(panel, "ABRIR MODO LIVRE", 42, 260, 320, 58, OnSandboxClicked);
        Button back = AddTextButton(panel, "VOLTAR", 42, 440, 220, 58, CloseDialog);
        LinkVertical(new List<Selectable> { free, back });
        free.Select();
    }

    void OpenDevelopment()
    {
        RectTransform panel = OpenDialog("CENÁRIOS DE DESENVOLVIMENTO");
        Button small = AddTextButton(panel, "PERSEGUIÇÃO / 3.000", 42, 110, 380, 64, () => LoadDevelopmentScene(enemyTestSceneName));
        Button large = AddTextButton(panel, "ESCALA / 30.000", 42, 198, 380, 64, () => LoadDevelopmentScene(enemyStressTestSceneName));
        Button back = AddTextButton(panel, "VOLTAR", 42, 440, 220, 58, CloseDialog);
        LinkVertical(new List<Selectable> { small, large, back });
        small.Select();
    }

    void CloseDialog()
    {
        if (dialog != null) Destroy(dialog);
        dialog = null;
        menuGroup.interactable = true;
        menuGroup.blocksRaycasts = true;
        if (EventSystem.current != null && menuItems.Count > 0) menuItems[0].Select();
    }

    public void OnStoryModeClicked()
    {
        GameLaunchContext.Mode = GameLaunchMode.Story;
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void OnSandboxClicked()
    {
        GameLaunchContext.Mode = GameLaunchMode.Sandbox;
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void OnOptionsClicked() => OpenSettings();
    public void OnEnemyTestClicked() => OpenDevelopment();

    void LoadDevelopmentScene(string sceneName)
    {
        GameLaunchContext.Mode = GameLaunchMode.Development;
        SceneManager.LoadScene(sceneName);
    }

    public void OnQuitClicked()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    void OnDestroy()
    {
        foreach (Sprite sprite in generatedSprites)
            if (sprite != null) Destroy(sprite);
    }
}
