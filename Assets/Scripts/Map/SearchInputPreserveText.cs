using TMPro;
using UnityEngine;
using System.Collections;

public class SearchInputPreserveText : MonoBehaviour
{
    [SerializeField] TMP_InputField inputField;

    string focusStartText = "";
    string lastTypedText = "";
    bool hadMeaningfulEditThisFocus = false;

    bool wasFocusedLastFrame = false;
    Coroutine restoreCoroutine;

    void Awake()
    {
        if (inputField == null)
            inputField = GetComponent<TMP_InputField>();
    }

    void OnEnable()
    {
        if (inputField == null) return;

        inputField.onValueChanged.AddListener(CacheText);
        inputField.onTouchScreenKeyboardStatusChanged.AddListener(OnKeyboardStatusChanged);
    }

    void OnDisable()
    {
        if (inputField == null) return;

        inputField.onValueChanged.RemoveListener(CacheText);
        inputField.onTouchScreenKeyboardStatusChanged.RemoveListener(OnKeyboardStatusChanged);
    }

    void Update()
    {
        if (inputField == null) return;

        // Detectăm începutul unei sesiuni noi de editare
        if (inputField.isFocused && !wasFocusedLastFrame)
        {
            wasFocusedLastFrame = true;

            focusStartText = inputField.text;
            lastTypedText = focusStartText;
            hadMeaningfulEditThisFocus = false;

            //Debug.Log($"[SearchPreserve] FocusStart='{focusStartText}'");
        }
        else if (!inputField.isFocused && wasFocusedLastFrame)
        {
            wasFocusedLastFrame = false;
        }
    }

    void CacheText(string value)
    {
        if (value != focusStartText)
        {
            hadMeaningfulEditThisFocus = true;
            lastTypedText = value;
        }

        //Debug.Log($"[SearchPreserve] CacheText value='{value}' | focusStart='{focusStartText}' | lastTyped='{lastTypedText}' | edited={hadMeaningfulEditThisFocus}");
    }

    void OnKeyboardStatusChanged(TouchScreenKeyboard.Status status)
    {
        //Debug.Log($"[SearchPreserve] Keyboard status={status} | current='{inputField.text}' | focusStart='{focusStartText}' | lastTyped='{lastTypedText}' | edited={hadMeaningfulEditThisFocus}");

        if (status == TouchScreenKeyboard.Status.Canceled ||
            status == TouchScreenKeyboard.Status.Done ||
            status == TouchScreenKeyboard.Status.LostFocus)
        {
            if (restoreCoroutine != null)
                StopCoroutine(restoreCoroutine);

            restoreCoroutine = StartCoroutine(RestoreAfterKeyboardClose(status));
        }
    }

    IEnumerator RestoreAfterKeyboardClose(TouchScreenKeyboard.Status status)
    {
        //yield return new WaitForEndOfFrame();
        yield return null;

        if (inputField == null) yield break;

        //Debug.Log($"[SearchPreserve] After wait status={status} | current='{inputField.text}' | focusStart='{focusStartText}' | lastTyped='{lastTypedText}' | edited={hadMeaningfulEditThisFocus}");

        if (!hadMeaningfulEditThisFocus)
        {
            restoreCoroutine = null;
            yield break;
        }

        bool gotCleared = string.IsNullOrEmpty(inputField.text);
        bool revertedToFocusStart = inputField.text == focusStartText;

        if ((gotCleared || revertedToFocusStart) &&
            !string.IsNullOrEmpty(lastTypedText) &&
            inputField.text != lastTypedText)
        {
            inputField.text = lastTypedText;
            inputField.ForceLabelUpdate();
            inputField.onValueChanged?.Invoke(lastTypedText);

            //Debug.Log($"[SearchPreserve] Restored to '{lastTypedText}'");
        }

        restoreCoroutine = null;
    }
}