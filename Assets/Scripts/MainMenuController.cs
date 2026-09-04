using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Nome exato da cena do Sistema Solar (Build Settings)")]
    public string gameplaySceneName = "SolarSystem_Test";

    public void OnStoryModeClicked()
    {
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void OnSandboxClicked()
    {
        // Placeholder por enquanto — mesma cena, sem parâmetros de sandbox ainda
        SceneManager.LoadScene(gameplaySceneName);
    }

    public void OnOptionsClicked()
    {
        Debug.Log("Opções — ainda não implementado");
    }

    public void OnCreditsClicked()
    {
        Debug.Log("Créditos — ainda não implementado");
    }

    public void OnQuitClicked()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}