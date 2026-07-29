using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ARNoDestinationGuard : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] GameObject panelRoot;
    [SerializeField] TMP_Text messageText;
    [SerializeField] Button openMapButton;

    [Header("Scene")]
    [SerializeField] string mapSceneName = "Harta2D";

    [Header("Optional objects to hide when no target")]
    [SerializeField] GameObject bottomInfoCard;
    [SerializeField] GameObject distanceTextObject;
    [SerializeField] GameObject destinationTitleObject;

    void Start()
    {
        bool hasTarget = RouteStore.HasRoute || DestinationStore.HasValue;

        if (hasTarget)
        {
            if (panelRoot != null)
                panelRoot.SetActive(false);

            return;
        }

        ShowNoDestinationState();
    }

    void ShowNoDestinationState()
    {
        if (panelRoot != null)
            panelRoot.SetActive(true);

        if (messageText != null)
        {
            messageText.text = ARTexts.NoDestinationLong;
        }

        if (openMapButton != null)
        {
            openMapButton.onClick.RemoveAllListeners();
            openMapButton.onClick.AddListener(OpenMap);
        }

        if (bottomInfoCard != null)
            bottomInfoCard.SetActive(false);

        if (distanceTextObject != null)
            distanceTextObject.SetActive(false);

        if (destinationTitleObject != null)
            destinationTitleObject.SetActive(false);

        Arrow3D arrow = FindFirstObjectByType<Arrow3D>();
        if (arrow != null)
            arrow.ClearExternalGuidance();
    }

    public void OpenMap()
    {
        SceneManager.LoadScene(mapSceneName);
    }
}