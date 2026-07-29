using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    [TextArea(1, 4)]
    [SerializeField] string romanianText;

    [TextArea(1, 4)]
    [SerializeField] string englishText;

    TMP_Text text;

    void Awake()
    {
        text = GetComponent<TMP_Text>();

        if (string.IsNullOrWhiteSpace(romanianText) && text != null)
            romanianText = text.text;
    }

    void OnEnable()
    {
        AppLanguagePreference.OnChanged += HandleLanguageChanged;
        Apply();
    }

    void OnDisable()
    {
        AppLanguagePreference.OnChanged -= HandleLanguageChanged;
    }

    void HandleLanguageChanged(AppLanguage language)
    {
        Apply();
    }

    public void Apply()
    {
        if (text == null)
            text = GetComponent<TMP_Text>();

        if (text == null)
            return;

        if (AppLanguagePreference.IsEnglish)
        {
            text.text = string.IsNullOrWhiteSpace(englishText)
                ? romanianText
                : englishText;
        }
        else
        {
            text.text = romanianText;
        }
    }
}