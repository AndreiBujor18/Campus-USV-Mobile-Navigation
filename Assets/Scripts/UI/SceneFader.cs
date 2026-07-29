using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFader : MonoBehaviour
{
    public static SceneFader Instance { get; private set; }

    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] float fadeInDuration = 0.25f;
    [SerializeField] float fadeOutDuration = 0.25f;

    bool isTransitioning = false;

    void Awake()
    {
        Instance = this;

        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();
    }

    void Start()
    {
        StartCoroutine(FadeInRoutine());
    }

    public void FadeToScene(string sceneName)
    {
        if (isTransitioning) return;
        StartCoroutine(FadeToSceneRoutine(sceneName));
    }

    IEnumerator FadeInRoutine()
    {
        if (canvasGroup == null) yield break;

        canvasGroup.blocksRaycasts = true;
        canvasGroup.interactable = false;
        canvasGroup.alpha = 1f;

        float t = 0f;
        while (t < fadeInDuration)
        {
            t += Time.deltaTime;
            float k = fadeInDuration <= 0f ? 1f : t / fadeInDuration;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, k);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
    }

    IEnumerator FadeToSceneRoutine(string sceneName)
    {
        if (canvasGroup == null) yield break;

        isTransitioning = true;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.interactable = false;

        float startAlpha = canvasGroup.alpha;
        float t = 0f;

        while (t < fadeOutDuration)
        {
            t += Time.deltaTime;
            float k = fadeOutDuration <= 0f ? 1f : t / fadeOutDuration;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 1f, k);
            yield return null;
        }

        canvasGroup.alpha = 1f;
        SceneManager.LoadScene(sceneName);
    }
}