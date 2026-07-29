using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ARNoDestinationInlineMessage : MonoBehaviour
{
    [Header("Texts")]
    [SerializeField] TMP_Text distanceText;
    [SerializeField] TMP_Text destinationTitleText;
    [SerializeField] TMP_Text statusText;

    [Header("Optional button")]
    [SerializeField] Button openMapButton;
    [SerializeField] string mapSceneName = "Harta2D";

    [Header("Optional objects")]
    [SerializeField] GameObject arrowObject;
    [SerializeField] GameObject breadcrumbsRoot;

    [Header("Text sizes")]
    [SerializeField] float noDestinationDistanceFontSize = 24f;
    [SerializeField] float noDestinationTitleFontSize = 24f;
    [SerializeField] float noDestinationStatusFontSize = 18f;

    void Start()
    {
        SetupOpenMapButton();

        bool hasTarget = RouteStore.HasRoute || DestinationStore.HasValue;

        if (hasTarget)
            return;

        ShowNoDestinationMessage();
    }

    void SetupOpenMapButton()
    {
        if (openMapButton == null)
            return;

        openMapButton.gameObject.SetActive(true);
        openMapButton.onClick.RemoveAllListeners();
        openMapButton.onClick.AddListener(OpenMap);
    }

    void ShowNoDestinationMessage()
    {
        if (distanceText != null)
        {
            distanceText.text = ARTexts.SelectDestinationForNavigation;
            distanceText.fontSize = noDestinationDistanceFontSize;
        }

        if (destinationTitleText != null)
        {
            destinationTitleText.text = ARTexts.NoDestinationSelected;
            destinationTitleText.fontSize = noDestinationTitleFontSize;
        }

        if (statusText != null)
        {
            statusText.text = ARTexts.ChooseLocationMapOrAI;
            statusText.fontSize = noDestinationStatusFontSize;
        }

        if (arrowObject != null)
            arrowObject.SetActive(false);

        if (breadcrumbsRoot != null)
            breadcrumbsRoot.SetActive(false);

        Arrow3D arrow = FindFirstObjectByType<Arrow3D>();
        if (arrow != null)
            arrow.ClearExternalGuidance();

        SetupOpenMapButton();
    }

    public void OpenMap()
    {
        SceneManager.LoadScene(mapSceneName);
    }
}