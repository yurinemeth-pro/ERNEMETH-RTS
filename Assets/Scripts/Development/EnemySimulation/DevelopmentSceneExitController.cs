using UnityEngine;
using UnityEngine.SceneManagement;

public class DevelopmentSceneExitController : MonoBehaviour
{
    public string mainMenuSceneName = "MainMenu";

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        GameLaunchContext.Mode = GameLaunchMode.None;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    void OnGUI()
    {
        Rect panel = new Rect(Screen.width - 250f, 16f, 234f, 32f);
        GameUITheme.DrawPanel(panel);
        GUI.Label(new Rect(panel.x + 10f, panel.y + 3f, panel.width - 20f, 26f), "ESC  //  VOLTAR AO MENU", GameUITheme.MutedStyle);
    }
}
