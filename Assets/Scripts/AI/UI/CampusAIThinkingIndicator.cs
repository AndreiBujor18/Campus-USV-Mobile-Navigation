using System.Collections;
using UnityEngine;

public class CampusAIThinkingIndicator : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] GameObject root;
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] RectTransform dot1;
    [SerializeField] RectTransform dot2;
    [SerializeField] RectTransform dot3;

    [Header("Animation")]
    [SerializeField] float activeScale = 1.55f;
    [SerializeField] float dotMoveSpeed = 10f;
    [SerializeField] float stepDelay = 0.10f;

    Coroutine animationRoutine;

    void Awake()
    {
        if (root == null)
            root = gameObject;

        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        HideInstant();
    }

    public void Show()
    {
        if (root != null)
            root.SetActive(true);

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        if (animationRoutine != null)
            StopCoroutine(animationRoutine);

        animationRoutine = StartCoroutine(AnimateDots());

        Debug.Log("[CampusAIThinkingIndicator] Show");
    }

    public void Hide()
    {
        if (animationRoutine != null)
        {
            StopCoroutine(animationRoutine);
            animationRoutine = null;
        }

        ResetDots();

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        if (root != null)
            root.SetActive(false);

        Debug.Log("[CampusAIThinkingIndicator] Hide");
    }

    void HideInstant()
    {
        ResetDots();

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        if (root != null)
            root.SetActive(false);
    }

    IEnumerator AnimateDots()
    {
        while (true)
        {
            yield return PulseDot(dot1);
            yield return new WaitForSeconds(stepDelay);

            yield return PulseDot(dot2);
            yield return new WaitForSeconds(stepDelay);

            yield return PulseDot(dot3);
            yield return new WaitForSeconds(stepDelay);
        }
    }

    IEnumerator PulseDot(RectTransform dot)
    {
        if (dot == null)
            yield break;

        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * dotMoveSpeed;
            float scale = Mathf.Lerp(1f, activeScale, t);
            dot.localScale = Vector3.one * scale;
            yield return null;
        }

        t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * dotMoveSpeed;
            float scale = Mathf.Lerp(activeScale, 1f, t);
            dot.localScale = Vector3.one * scale;
            yield return null;
        }
    }

    void ResetDots()
    {
        if (dot1 != null) dot1.localScale = Vector3.one;
        if (dot2 != null) dot2.localScale = Vector3.one;
        if (dot3 != null) dot3.localScale = Vector3.one;
    }
}