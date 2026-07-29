using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ThemeToggleView : MonoBehaviour
{
    [SerializeField] Toggle toggle;
    [SerializeField] TMP_Text stateLabelTMP;
    [SerializeField] Text stateLabelLegacy;

    bool suppressCallback = false;

    void Awake()
    {
        if (toggle == null)
            toggle = GetComponent<Toggle>();
    }

    void OnEnable()
    {
        ThemeManager.ThemeChanged += RefreshUI;
        AppLanguagePreference.OnChanged += HandleLanguageChanged;

        RefreshUI();
    }

    void OnDisable()
    {
        ThemeManager.ThemeChanged -= RefreshUI;
        AppLanguagePreference.OnChanged -= HandleLanguageChanged;
    }

    public void OnToggleChanged(bool isOn)
    {
        if (suppressCallback)
            return;

        if (ThemeManager.Instance == null)
            return;

        ThemeManager.Instance.SetDarkMode(isOn);
    }

    void HandleLanguageChanged(AppLanguage language)
    {
        RefreshUI();
    }

    void RefreshUI()
    {
        if (ThemeManager.Instance == null)
            return;

        bool isDark = ThemeManager.Instance.IsDarkMode;

        suppressCallback = true;

        if (toggle != null)
            toggle.SetIsOnWithoutNotify(isDark);

        string stateText;

        if (AppLanguagePreference.IsEnglish)
            stateText = isDark ? "Enabled" : "Disabled";
        else
            stateText = isDark ? "Activat" : "Dezactivat";

        if (stateLabelTMP != null)
            stateLabelTMP.text = stateText;

        if (stateLabelLegacy != null)
            stateLabelLegacy.text = stateText;

        suppressCallback = false;
    }
}