using UnityEngine;

public class SettingsUIController : MonoBehaviour
{
    [Header("Checkmarks")]
    [SerializeField] GameObject darkModeCheckmark;
    [SerializeField] GameObject directARCheckmark;

    bool darkModeEnabled = false;
    bool directAREnabled = false;

    void Start()
    {
        UpdateVisuals();
    }

    public void ToggleDarkMode()
    {
        darkModeEnabled = !darkModeEnabled;
        UpdateVisuals();
    }

    public void ToggleDirectAR()
    {
        directAREnabled = !directAREnabled;
        UpdateVisuals();
    }

    void UpdateVisuals()
    {
        if (darkModeCheckmark != null)
            darkModeCheckmark.SetActive(darkModeEnabled);

        if (directARCheckmark != null)
            directARCheckmark.SetActive(directAREnabled);
    }
}