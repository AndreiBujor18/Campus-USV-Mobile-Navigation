using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InputClearButtonController : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] TMP_InputField inputField;
    [SerializeField] Button clearButton;
    [SerializeField] CanvasGroup clearButtonCanvasGroup;
    [SerializeField] RectTransform clearButtonRect;

    [Header("Animation")]
    [SerializeField] float fadeSpeed = 12f;
    [SerializeField] float scaleLerpSpeed = 12f;
    [SerializeField] float hiddenScale = 0.9f;
    [SerializeField] float shownScale = 1f;

    bool visible = false;

    void Awake()
    {
        if (inputField == null)
            inputField = GetComponentInChildren<TMP_InputField>(true);

        if (clearButton != null)
            clearButton.onClick.AddListener(ClearInput);

        if (clearButtonCanvasGroup != null)
        {
            clearButtonCanvasGroup.alpha = 0f;
            clearButtonCanvasGroup.interactable = false;
            clearButtonCanvasGroup.blocksRaycasts = false;
        }

        if (clearButtonRect != null)
            clearButtonRect.localScale = Vector3.one * hiddenScale;
    }

    void OnEnable()
    {
        if (inputField != null)
            inputField.onValueChanged.AddListener(OnInputChanged);

        UpdateVisibilityImmediate();
    }

    void OnDisable()
    {
        if (inputField != null)
            inputField.onValueChanged.RemoveListener(OnInputChanged);
    }

    void Update()
    {
        // Important for restored/programmatic input text.
        // SetTextWithoutNotify does not trigger onValueChanged, so the clear X must
        // also follow the current TMP_InputField text each frame.
        RefreshDesiredVisibilityFromInput();

        if (clearButtonCanvasGroup != null)
        {
            float targetAlpha = visible ? 1f : 0f;

            clearButtonCanvasGroup.alpha = Mathf.Lerp(
                clearButtonCanvasGroup.alpha,
                targetAlpha,
                Time.unscaledDeltaTime * fadeSpeed
            );

            bool visibleEnough = clearButtonCanvasGroup.alpha > 0.05f;
            clearButtonCanvasGroup.interactable = visibleEnough;
            clearButtonCanvasGroup.blocksRaycasts = visibleEnough;
        }

        if (clearButtonRect != null)
        {
            float targetScale = visible ? shownScale : hiddenScale;
            float nextScale = Mathf.Lerp(
                clearButtonRect.localScale.x,
                targetScale,
                Time.unscaledDeltaTime * scaleLerpSpeed
            );

            clearButtonRect.localScale = Vector3.one * nextScale;
        }
    }

    void OnInputChanged(string value)
    {
        visible = !string.IsNullOrEmpty(value);
    }

    void RefreshDesiredVisibilityFromInput()
    {
        visible = inputField != null && !string.IsNullOrEmpty(inputField.text);
    }

    public void UpdateVisibilityImmediate()
    {
        RefreshDesiredVisibilityFromInput();

        if (clearButtonCanvasGroup != null)
        {
            clearButtonCanvasGroup.alpha = visible ? 1f : 0f;
            clearButtonCanvasGroup.interactable = visible;
            clearButtonCanvasGroup.blocksRaycasts = visible;
        }

        if (clearButtonRect != null)
            clearButtonRect.localScale = Vector3.one * (visible ? shownScale : hiddenScale);
    }

    public void ClearInput()
    {
        if (inputField == null)
            return;

        inputField.SetTextWithoutNotify("");
        inputField.onValueChanged?.Invoke("");
        UpdateVisibilityImmediate();
        inputField.ActivateInputField();
        inputField.Select();
    }
}
