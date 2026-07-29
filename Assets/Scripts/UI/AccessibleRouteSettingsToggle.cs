using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AccessibleRouteSettingsToggle : MonoBehaviour
{
    [SerializeField] Toggle toggle;
    [SerializeField] TMP_Text statusText;

    void Awake()
    {
        if (toggle == null)
            toggle = GetComponent<Toggle>();
    }

    void OnEnable()
    {
        Refresh();

        if (toggle != null)
            toggle.onValueChanged.AddListener(OnToggleChanged);

        AppLanguagePreference.OnChanged += HandleLanguageChanged;
    }

    void OnDisable()
    {
        if (toggle != null)
            toggle.onValueChanged.RemoveListener(OnToggleChanged);

        AppLanguagePreference.OnChanged -= HandleLanguageChanged;
    }

    void HandleLanguageChanged(AppLanguage language)
    {
        Refresh();
    }

    void Refresh()
    {
        bool enabled = AccessibleRoutePreference.IsEnabled();

        if (toggle != null)
            toggle.SetIsOnWithoutNotify(enabled);

        if (statusText != null)
        {
            if (AppLanguagePreference.IsEnglish)
                statusText.text = enabled ? "Enabled" : "Disabled";
            else
                statusText.text = enabled ? "Activat" : "Dezactivat";
        }
    }

    void OnToggleChanged(bool enabled)
    {
        AccessibleRoutePreference.SetEnabled(enabled);
        Refresh();
    }
}