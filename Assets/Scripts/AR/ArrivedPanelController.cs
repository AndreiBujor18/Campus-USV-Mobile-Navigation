using System.Collections;
using UnityEngine;

public class ArrivedPanelController : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] GameObject panelRoot;
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] RectTransform card;

    [Header("Animation")]
    [SerializeField] float fadeSpeed = 10f;
    [SerializeField] float scaleSpeed = 12f;
    [SerializeField] float hiddenScale = 0.9f;

    [Header("Debug")]
    [SerializeField] bool showOnPlayMode = false;
    [SerializeField] bool keepVisibleInPlayMode = false;

    bool visible = false;

    void Awake()
    {
        if (panelRoot == null)
            panelRoot = gameObject;

        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        if (card == null)
            card = transform as RectTransform;

        HideInstant();
    }

    void Start()
    {
#if UNITY_EDITOR
        if (showOnPlayMode)
        {
            StartCoroutine(ShowDebugAfterFrame());
        }
#endif
    }

#if UNITY_EDITOR
    IEnumerator ShowDebugAfterFrame()
    {
        yield return null;
        ShowInstant();
        Debug.Log("[ArrivedPanelController] Debug ShowOnPlayMode activ: ArrivalPanel afișat.");
    }
#endif

    void Update()
    {
#if UNITY_EDITOR
        if (showOnPlayMode && keepVisibleInPlayMode && !visible)
            ShowInstant();
#endif

        if (canvasGroup != null)
        {
            float targetAlpha = visible ? 1f : 0f;
            canvasGroup.alpha = Mathf.Lerp(canvasGroup.alpha, targetAlpha, Time.deltaTime * fadeSpeed);

            bool canInteract = canvasGroup.alpha > 0.05f;
            canvasGroup.interactable = canInteract;
            canvasGroup.blocksRaycasts = canInteract;
        }

        if (card != null)
        {
            float targetScale = visible ? 1f : hiddenScale;
            float next = Mathf.Lerp(card.localScale.x, targetScale, Time.deltaTime * scaleSpeed);
            card.localScale = Vector3.one * next;
        }
    }

    public void Show()
    {
        if (panelRoot != null)
            panelRoot.SetActive(true);

        visible = true;
    }

    public void Hide()
    {
        visible = false;
    }

    public void HideInstant()
    {
        visible = false;

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        if (card != null)
            card.localScale = Vector3.one * hiddenScale;
    }

    public void ShowInstant()
    {
        if (panelRoot != null)
            panelRoot.SetActive(true);

        visible = true;

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }

        if (card != null)
            card.localScale = Vector3.one;
    }
}