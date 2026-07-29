using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MapEntranceMarker : MonoBehaviour
{
    public EntranceData data;
    public Map2DController controller;

    [Header("Refs")]
    public Image circle;
    public Image triangle;
    public Image arrow;
    [SerializeField] CanvasGroup canvasGroup;

    [Header("Scale")]
    [SerializeField] float baseScale = 1f;
    [SerializeField] float selectedScaleMultiplier = 1.12f;

    [Header("Spawn Animation")]
    [SerializeField] float spawnDuration = 0.18f;
    [SerializeField] float spawnStartScale = 0.72f;

    bool isSelected = false;
    Coroutine spawnRoutine;

    void Awake()
    {
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void Init(EntranceData entrance, Map2DController mapController)
    {
        data = entrance;
        controller = mapController;

        isSelected = false;
        SetColors(false);

        if (spawnRoutine != null)
            StopCoroutine(spawnRoutine);

        spawnRoutine = StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        float t = 0f;

        if (canvasGroup != null)
            canvasGroup.alpha = 0f;

        transform.localScale = Vector3.one * spawnStartScale;

        while (t < spawnDuration)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / spawnDuration);

            // ease out
            float eased = 1f - Mathf.Pow(1f - k, 3f);

            float targetScale = GetTargetScale();
            float currentScale = Mathf.Lerp(spawnStartScale, targetScale, eased);

            transform.localScale = Vector3.one * currentScale;

            if (canvasGroup != null)
                canvasGroup.alpha = eased;

            yield return null;
        }

        transform.localScale = Vector3.one * GetTargetScale();

        if (canvasGroup != null)
            canvasGroup.alpha = 1f;

        spawnRoutine = null;
    }

    public void OnClick()
    {
        if (controller != null)
            controller.SelectEntrance(this);
    }

    public void SetSelected(bool selected)
    {
        isSelected = selected;
        SetColors(selected);

        if (spawnRoutine == null)
            transform.localScale = Vector3.one * GetTargetScale();
    }

    void SetColors(bool selected)
    {
        Color normal = new Color32(47, 100, 184, 255);
        Color active = new Color32(255, 196, 55, 255);
        Color arrowColor = new Color32(60, 60, 60, 255);

        Color c = selected ? active : normal;

        if (circle != null) circle.color = c;
        if (triangle != null) triangle.color = c;
        if (arrow != null) arrow.color = arrowColor;
    }

    float GetTargetScale()
    {
        return isSelected ? baseScale * selectedScaleMultiplier : baseScale;
    }
}