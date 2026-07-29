using TMPro;
using UnityEngine;

public class SearchResultItem : MonoBehaviour
{
    [SerializeField] TMP_Text label;

    SearchLocationData locationData;
    Map2DController controller;

    void OnEnable()
    {
        AppLanguagePreference.OnChanged += HandleLanguageChanged;
    }

    void OnDisable()
    {
        AppLanguagePreference.OnChanged -= HandleLanguageChanged;
    }

    public void Setup(SearchLocationData data, Map2DController owner)
    {
        locationData = data;
        controller = owner;
        RefreshLabel();
    }

    void HandleLanguageChanged(AppLanguage language)
    {
        RefreshLabel();
    }

    void RefreshLabel()
    {
        if (label != null && locationData != null)
            label.text = MapTexts.LocationLabel(locationData.displayLabel);
    }

    public void OnClick()
    {
        if (controller != null && locationData != null)
            controller.SelectSearchLocation(locationData);
    }
}
