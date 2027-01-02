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

    [SerializeField] private RectTransform composition;
    [SerializeField] private Button[] commands;
    [SerializeField] private TextMeshProUGUI keyboardHint;
    [SerializeField] private TextMeshProUGUI title, subtitle;
    [SerializeField] private MenuPalette palette = new MenuPalette();
    [SerializeField] private MenuConsole console = new MenuConsole();
    private GameObject selected;
    private CanvasGroup menuGroup;
    private GameObject dialog;
    private GameObject returnFocus;

    void Awake()
    {
        menuGroup = composition.gameObject.AddComponent<CanvasGroup>();
        LinkVertical(new List<Selectable>(commands));
        for (int i=0; i<commands.Length; i++)
            commands[i].gameObject.AddComponent<CommandMenuButton>().Bind(commands[i],palette,i==1);
        selected = commands[0].gameObject;
        title.color = palette.neutral;
        subtitle.color = palette.active;
        console.Build(composition, palette, keyboardHint);
        GetComponent<MenuRadar>().Build(composition, palette);
    }

    void Update()
    {
        if (dialog != null && Input.GetKeyDown(KeyCode.Escape)) CloseDialog();
        console.Pulse(Time.unscaledTime);
        if (dialog != null || !EventSystem.current) return;
        var current = EventSystem.current.currentSelectedGameObject;
        if (!current) EventSystem.current.SetSelectedGameObject(selected);
        else if (current != selected && current.TryGetComponent<CommandMenuButton>(out _)) selected = current;
    }

    public void InspectContact() => OpenInfo("OBJETO NÃO IDENTIFICADO", "Origem e intenção desconhecidas.");
    public void InspectShip() => OpenInfo("NAVE 01", "Uma interceptadora humana segue para o último contato em Netuno.");
    public void InspectDebris() => OpenInfo("DESTROÇOS / VOYAGER", "Local do último sinal da Voyager 2.");
    public void OpenAlmanac() => OpenInfo("ALMANAQUE", "NETUNO\n\nO último sinal da Voyager 2 veio das proximidades de Netuno.");
    public void OpenManual() => OpenInfo("MANUAL", "Use as setas e Enter para navegar. Selecione um marcador para inspecioná-lo. Esc fecha o painel.\n\nNo prólogo, Espaço ou Enter avança a transmissão.");
    public void OpenCredits() => OpenInfo("CRÉDITOS", "ERNEMETH\no jogo do comandante");
    internal static RectTransform Place(string name, Transform parent, float x, float y, float width, float height, params Type[] components)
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

    internal static TextMeshProUGUI AddText(Transform parent, string value, float x, float y, float width, float height, float size, Color color)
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
        returnFocus = selected;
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
        Button display = null;
        display = AddTextButton(panel, Screen.fullScreen ? "TELA CHEIA" : "JANELA", 42, 170, 320, 58, () =>
        {
            bool fullscreen = !Screen.fullScreen;
            Screen.fullScreen = fullscreen;
            display.GetComponentInChildren<TextMeshProUGUI>().text = fullscreen ? "TELA CHEIA" : "JANELA";
        });
        Button back = AddTextButton(panel, "VOLTAR", 42, 440, 220, 58, CloseDialog);
        LinkVertical(new List<Selectable> { display, back });
        display.Select();
    }

    public void OpenSkirmish()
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
        EventSystem.current?.SetSelectedGameObject(returnFocus);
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

}
