using System.Collections;
using UnityEngine;

public class HomePanelFader : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] CanvasGroup homePanel;
    [SerializeField] CanvasGroup settingsPanel;
    [SerializeField] CanvasGroup aboutPanel;
    [SerializeField] CanvasGroup aiPanel;

    [Header("Fade")]
    [SerializeField] float fadeDuration = 0.25f;

    [Header("Top Bar")]
    [SerializeField] GameObject topBackButton;

    CanvasGroup currentPanel;
    Coroutine transitionRoutine;

    void Start()
    {
        bool reopenAI = CampusAIReturnStateStore.ConsumeReturnToAIFlag();

        currentPanel = reopenAI ? aiPanel : homePanel;

        SetupPanel(homePanel, !reopenAI);
        SetupPanel(settingsPanel, false);
        SetupPanel(aboutPanel, false);
        SetupPanel(aiPanel, reopenAI);

        UpdateTopBarState(currentPanel);
    }

    void SetupPanel(CanvasGroup panel, bool visible)
    {
        if (panel == null) return;

        panel.gameObject.SetActive(true);
        panel.alpha = visible ? 1f : 0f;
        panel.interactable = visible;
        panel.blocksRaycasts = visible;
    }

    void UpdateTopBarState(CanvasGroup targetPanel)
    {
        if (topBackButton != null)
            topBackButton.SetActive(targetPanel != homePanel);
    }

    public void ShowHome()
    {
        FadeToPanel(homePanel);
    }

    public void ShowSettings()
    {
        FadeToPanel(settingsPanel);
    }

    public void ShowAbout()
    {
        FadeToPanel(aboutPanel);
    }

    public void ShowAI()
    {
        FadeToPanel(aiPanel);
    }

    public void HandleTopBackButton()
    {
        FadeToPanel(homePanel);
    }

    void FadeToPanel(CanvasGroup targetPanel)
    {
        if (targetPanel == null) return;
        if (targetPanel == currentPanel) return;

        if (transitionRoutine != null)
            StopCoroutine(transitionRoutine);

        transitionRoutine = StartCoroutine(FadePanels(currentPanel, targetPanel));
    }

    IEnumerator FadePanels(CanvasGroup from, CanvasGroup to)
    {
        to.gameObject.SetActive(true);
        to.alpha = 0f;
        to.interactable = false;
        to.blocksRaycasts = false;

        if (from != null)
        {
            from.interactable = false;
            from.blocksRaycasts = false;
        }

        float t = 0f;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float k = fadeDuration <= 0f ? 1f : t / fadeDuration;

            if (from != null)
                from.alpha = Mathf.Lerp(1f, 0f, k);

            to.alpha = Mathf.Lerp(0f, 1f, k);

            yield return null;
        }

        if (from != null)
        {
            from.alpha = 0f;
            from.interactable = false;
            from.blocksRaycasts = false;
        }

        to.alpha = 1f;
        to.interactable = true;
        to.blocksRaycasts = true;

        currentPanel = to;
        UpdateTopBarState(currentPanel);
        transitionRoutine = null;
    }
}