using UnityEngine;
using UnityEngine.EventSystems;

public class EditorMapWheelZoom : MonoBehaviour, IScrollHandler
{
    [Header("Refs")]
    [SerializeField] RectTransform mapContent;
    [SerializeField] RectTransform viewport;

    [Header("Editor Debug Zoom")]
    [SerializeField] bool enableInEditor = true;
    [SerializeField] float zoomStep = 0.12f;
    [SerializeField] float minZoom = 0.6f;
    [SerializeField] float maxZoom = 3f;

    void Awake()
    {
        if (mapContent == null)
            mapContent = GetComponent<RectTransform>();

        if (viewport == null && mapContent != null && mapContent.parent != null)
            viewport = mapContent.parent as RectTransform;
    }

    public void OnScroll(PointerEventData eventData)
    {
#if UNITY_EDITOR
        if (!enableInEditor)
            return;

        if (mapContent == null)
            return;

        float scroll = eventData.scrollDelta.y;

        if (Mathf.Abs(scroll) < 0.01f)
            return;

        ZoomAtScreenPoint(scroll, eventData.position);
#endif
    }

    void ZoomAtScreenPoint(float scroll, Vector2 screenPoint)
    {
        float oldZoom = mapContent.localScale.x;
        float zoomFactor = 1f + scroll * zoomStep;
        float newZoom = Mathf.Clamp(oldZoom * zoomFactor, minZoom, maxZoom);

        if (Mathf.Approximately(oldZoom, newZoom))
            return;

        RectTransform referenceRect = viewport != null ? viewport : mapContent.parent as RectTransform;

        Vector2 localPoint;
        if (referenceRect != null &&
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                referenceRect,
                screenPoint,
                null,
                out localPoint))
        {
            Vector2 pivotToMouse = localPoint - mapContent.anchoredPosition;
            float ratio = newZoom / oldZoom;
            mapContent.anchoredPosition = localPoint - pivotToMouse * ratio;
        }

        mapContent.localScale = Vector3.one * newZoom;

        Debug.Log($"[EditorMapWheelZoom] Zoom = {newZoom:0.00}");
    }
}