using UnityEngine;

public class PanelToggle : MonoBehaviour
{
    public GameObject homePanel;
    public GameObject settingsPanel;
    public GameObject aboutPanel;
    public GameObject aiPanel;

    public void ShowSettings()
    {
        SetOnly(settingsPanel);
    }

    public void ShowAbout()
    {
        SetOnly(aboutPanel);
    }

    public void ShowAI()
    {
        SetOnly(aiPanel);
    }

    public void BackToHome()
    {
        SetOnly(homePanel);
    }

    void SetOnly(GameObject target)
    {
        if (homePanel != null) homePanel.SetActive(target == homePanel);
        if (settingsPanel != null) settingsPanel.SetActive(target == settingsPanel);
        if (aboutPanel != null) aboutPanel.SetActive(target == aboutPanel);
        if (aiPanel != null) aiPanel.SetActive(target == aiPanel);
    }
}