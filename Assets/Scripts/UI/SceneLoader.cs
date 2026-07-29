using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadHome()
    {
        RouteStore.Clear();
        LoadSceneWithFade("Home");
    }

    public void LoadHarta2D()
    {
        LoadSceneWithFade("Harta2D");
    }

    public void LoadAR()
    {
        LoadSceneWithFade("AR");
    }

    public void LoadSettings()
    {
        LoadSceneWithFade("Settings");
    }

    public void LoadAbout()
    {
        LoadSceneWithFade("About");
    }

    void LoadSceneWithFade(string sceneName)
    {
        if (SceneFader.Instance != null)
            SceneFader.Instance.FadeToScene(sceneName);
        else
            SceneManager.LoadScene(sceneName);
    }
}