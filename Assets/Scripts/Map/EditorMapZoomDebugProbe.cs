using UnityEngine;

public class EditorMapZoomDebugProbe : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] RectTransform mapContent;
    [SerializeField] RectTransform viewport;

    [Header("Zoom")]
    [SerializeField] float zoomStep = 0.15f;
    [SerializeField] float minZoom = 0.6f;
    [SerializeField] float maxZoom = 3f;

    [Header("Debug UI")]
    [SerializeField] bool showDebugButtons = true;

    void Awake()
    {
        if (mapContent == null)
            mapContent = GetComponent<RectTransform>();

        if (viewport == null && mapContent != null && mapContent.parent != null)
            viewport = mapContent.parent as RectTransform;

        Debug.Log(
            $"[ZoomDebug] Awake. mapContent={(mapContent ? mapContent.name : "NULL")}, " +
            $"viewport={(viewport ? viewport.name : "NULL")}"
        );
    }

#if UNITY_EDITOR
    void OnGUI()
    {
        if (!showDebugButtons || mapContent == null)
            return;

        GUI.Box(new Rect(20, 20, 150, 120), "Map Zoom Debug");

        if (GUI.Button(new Rect(35, 50, 120, 30), "Zoom +"))
        {
            Debug.Log("[ZoomDebug] Buton Zoom + apăsat.");
            ApplyZoom(1f);
        }

        if (GUI.Button(new Rect(35, 85, 120, 30), "Zoom -"))
        {
            Debug.Log("[ZoomDebug] Buton Zoom - apăsat.");
            ApplyZoom(-1f);
        }

        GUI.Label(new Rect(35, 115, 120, 25), $"Zoom: {mapContent.localScale.x:0.00}");
    }
#endif

    void ApplyZoom(float direction)
    {
        if (mapContent == null)
        {
            Debug.LogWarning("[ZoomDebug] mapContent este NULL.");
            return;
        }

        float oldZoom = mapContent.localScale.x;
        float zoomFactor = 1f + direction * zoomStep;
        float newZoom = Mathf.Clamp(oldZoom * zoomFactor, minZoom, maxZoom);

        Debug.Log($"[ZoomDebug] ApplyZoom old={oldZoom:0.00}, new={newZoom:0.00}");

        if (Mathf.Approximately(oldZoom, newZoom))
            return;

        Vector2 centerPoint = GetViewportCenterLocalPoint();

        Vector2 pivotToCenter = centerPoint - mapContent.anchoredPosition;
        float ratio = newZoom / oldZoom;

        mapContent.anchoredPosition = centerPoint - pivotToCenter * ratio;
        mapContent.localScale = Vector3.one * newZoom;

        Debug.Log(
            $"[ZoomDebug] După zoom: scale={mapContent.localScale.x:0.00}, " +
            $"anchoredPosition={mapContent.anchoredPosition}"
        );
    }

    Vector2 GetViewportCenterLocalPoint()
    {
        RectTransform reference = viewport != null ? viewport : mapContent.parent as RectTransform;

        if (reference == null)
            return Vector2.zero;

        return reference.rect.center;
    }
}