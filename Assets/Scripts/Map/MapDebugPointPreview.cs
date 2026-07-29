using UnityEngine;

[ExecuteAlways]
public class MapDebugPointPreview : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] RectTransform mapRect;
    [SerializeField] RectTransform previewMarkerRect;

    [Header("Point in map01")]
    [Range(0f, 1f)]
    [SerializeField] float x01 = 0.5f;

    [Range(0f, 1f)]
    [SerializeField] float y01 = 0.5f;

    [SerializeField] bool clamp01 = true;

    void OnEnable()
    {
        Refresh();
    }

    void OnValidate()
    {
        Refresh();
    }

    void Update()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
            Refresh();
#endif
    }

    public void SetPoint(float x, float y)
    {
        x01 = x;
        y01 = y;
        Refresh();
    }

    void Refresh()
    {
        if (mapRect == null || previewMarkerRect == null)
            return;

        float x = clamp01 ? Mathf.Clamp01(x01) : x01;
        float y = clamp01 ? Mathf.Clamp01(y01) : y01;

        previewMarkerRect.anchorMin = previewMarkerRect.anchorMax = new Vector2(0.5f, 0.5f);
        previewMarkerRect.pivot = new Vector2(0.5f, 0.5f);

        float anchoredX = (x - 0.5f) * mapRect.rect.width;
        float anchoredY = (y - 0.5f) * mapRect.rect.height;

        previewMarkerRect.anchoredPosition = new Vector2(anchoredX, anchoredY);

        if (!previewMarkerRect.gameObject.activeSelf)
            previewMarkerRect.gameObject.SetActive(true);
    }
}