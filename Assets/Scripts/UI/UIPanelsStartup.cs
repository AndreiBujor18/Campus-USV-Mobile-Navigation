using UnityEngine;

public class UIPanelsStartup : MonoBehaviour
{
    public GameObject homePanel;
    public GameObject settingsPanel;
    public GameObject aboutPanel;
    public GameObject aiPanel;

    void Awake()
    {
        if (homePanel != null) homePanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (aboutPanel != null) aboutPanel.SetActive(false);
        if (aiPanel != null) aiPanel.SetActive(false);
    }
}