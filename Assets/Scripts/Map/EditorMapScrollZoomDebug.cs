using UnityEngine;

public class EditorMapScrollZoomDebug : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] RectTransform mapContent;
    [SerializeField] RectTransform viewport;

    [Header("Zoom")]
    [SerializeField] bool enableInEditor = true;
    [SerializeField] float zoomStep = 0.15f;
    [SerializeField] float minZoom = 0.6f;
    [SerializeField] float maxZoom = 3.0f;

    void Awake()
    {
        if (mapContent == null)
            mapContent = transform as RectTransform;

        if (viewport == null && mapContent != null && mapContent.parent != null)
            viewport = mapContent.parent as RectTransform;
    }

    void Update()
    {
#if UNITY_EDITOR
        if (!enableInEditor || mapContent == null)
            return;

        float scroll = Input.mouseScrollDelta.y;
        if (Mathf.Abs(scroll) < 0.01f)
            return;

        ApplyScrollZoom(scroll);
#endif
    }

    void ApplyScrollZoom(float scroll)
    {
        float oldZoom = mapContent.localScale.x;
        float zoomFactor = 1f + scroll * zoomStep;
        float newZoom = Mathf.Clamp(oldZoom * zoomFactor, minZoom, maxZoom);

        if (Mathf.Approximately(oldZoom, newZoom))
            return;

        Vector2 mouseLocal;

        RectTransform referenceRect = viewport != null ? viewport : mapContent.parent as RectTransform;

        if (referenceRect != null &&
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                referenceRect,
                Input.mousePosition,
                null,
                out mouseLocal))
        {
            Vector2 pivotToMouse = mouseLocal - mapContent.anchoredPosition;
            float ratio = newZoom / oldZoom;

            mapContent.anchoredPosition = mouseLocal - pivotToMouse * ratio;
        }

        mapContent.localScale = Vector3.one * newZoom;
    }
}