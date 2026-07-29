using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LanguageSettingsToggle : MonoBehaviour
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
    }

    void OnDisable()
    {
        if (toggle != null)
            toggle.onValueChanged.RemoveListener(OnToggleChanged);
    }

    void Refresh()
    {
        bool isEnglish = AppLanguagePreference.Current == AppLanguage.English;

        if (toggle != null)
            toggle.SetIsOnWithoutNotify(isEnglish);

        if (statusText != null)
            statusText.text = isEnglish ? "English" : "Română";
    }

    void OnToggleChanged(bool enabled)
    {
        AppLanguagePreference.SetLanguage(enabled ? AppLanguage.English : AppLanguage.Romanian);
        Refresh();
    }
}