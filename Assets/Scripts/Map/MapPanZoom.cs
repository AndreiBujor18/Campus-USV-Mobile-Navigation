using UnityEngine;
using UnityEngine.EventSystems;

public class MapPanZoom : MonoBehaviour, IBeginDragHandler, IDragHandler
{
    [Header("Refs")]
    [SerializeField] RectTransform target;      // MapImage
    [SerializeField] RectTransform viewport;    // MapViewport
    [SerializeField] Canvas canvas;
    [SerializeField] GameObject gestureHint;

    [Header("Zoom")]
    [SerializeField] float minScale = 1f;
    [SerializeField] float maxScale = 4f;
    [SerializeField] float pinchZoomSpeed = 0.006f;
    [SerializeField] float wheelZoomSpeed = 0.10f;

    [Header("Pan")]
    [SerializeField] float oneFingerPanSpeed = 1.35f;
    [SerializeField] float pinchPanSpeed = 1f;

    [Header("Smooth Focus")]
    [SerializeField] float focusLerpSpeed = 8f;

    [Header("Editor Debug Zoom")]
    [SerializeField] bool showEditorDebugButtons = false;
    [SerializeField] bool enableEditorKeyboardZoom = true;
    [SerializeField] float editorDebugZoomStep = 0.15f;

    float currentScale = 1f;
    float targetScaleValue = 1f;

    Vector2 desiredAnchoredPosition;
    bool hintHidden = false;

    void Awake()
    {
        if (target == null)
            target = GetComponent<RectTransform>();

        if (canvas == null)
            canvas = GetComponentInParent<Canvas>();

        desiredAnchoredPosition = target.anchoredPosition;
        targetScaleValue = currentScale;
    }

    public void RegisterInteraction()
    {
        HideHint();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        HideHint();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (Input.touchCount > 1)
            return;

        HideHint();

        float scaleFactor = canvas != null ? canvas.scaleFactor : 1f;
        desiredAnchoredPosition += (eventData.delta / scaleFactor) * oneFingerPanSpeed;
        ClampState();
    }

    void Update()
    {
        if (Input.touchCount == 2)
        {
            HideHint();

            Touch t0 = Input.GetTouch(0);
            Touch t1 = Input.GetTouch(1);

            Vector2 t0Prev = t0.position - t0.deltaPosition;
            Vector2 t1Prev = t1.position - t1.deltaPosition;

            float prevDist = Vector2.Distance(t0Prev, t1Prev);
            float currDist = Vector2.Distance(t0.position, t1.position);
            float delta = currDist - prevDist;

            Zoom(delta * pinchZoomSpeed);

            // Permite mutarea hărții în același timp cu gestul de zoom.
            // Folosim deplasarea punctului de mijloc dintre cele două degete.
            Vector2 prevMid = (t0Prev + t1Prev) * 0.5f;
            Vector2 currMid = (t0.position + t1.position) * 0.5f;
            Vector2 midDelta = currMid - prevMid;

            float scaleFactor = canvas != null ? canvas.scaleFactor : 1f;
            desiredAnchoredPosition += (midDelta / scaleFactor) * pinchPanSpeed;
            ClampState();
        }

#if UNITY_EDITOR
        if (enableEditorKeyboardZoom)
        {
            if (Input.GetKey(KeyCode.E))
                Zoom(editorDebugZoomStep);

            if (Input.GetKey(KeyCode.Q))
                Zoom(-editorDebugZoomStep);
        }
#endif

        float wheel = Input.mouseScrollDelta.y;
        if (Mathf.Abs(wheel) > 0.01f)
        {
            HideHint();
            Zoom(wheel * wheelZoomSpeed);
        }

        currentScale = Mathf.Lerp(currentScale, targetScaleValue, Time.deltaTime * focusLerpSpeed);

        if (target != null)
            target.localScale = Vector3.one * currentScale;

        if (target != null)
        {
            target.anchoredPosition = Vector2.Lerp(
                target.anchoredPosition,
                desiredAnchoredPosition,
                Time.deltaTime * focusLerpSpeed
            );
        }

        ClampVisualOnly();
    }

#if UNITY_EDITOR
    void OnGUI()
    {
        if (!showEditorDebugButtons)
            return;

        GUI.Box(new Rect(20, 20, 170, 140), "MapPanZoom Debug");

        if (GUI.Button(new Rect(35, 50, 140, 30), "Zoom +"))
            Zoom(editorDebugZoomStep);

        if (GUI.Button(new Rect(35, 85, 140, 30), "Zoom -"))
            Zoom(-editorDebugZoomStep);

        GUI.Label(new Rect(35, 120, 150, 25), $"Current: {currentScale:0.00}");
        GUI.Label(new Rect(35, 140, 150, 25), $"Target: {targetScaleValue:0.00}");
    }
#endif

    void Zoom(float delta)
    {
        HideHint();

        targetScaleValue = Mathf.Clamp(targetScaleValue + delta, minScale, maxScale);
        ClampState();
    }

    public void FocusOnRect(RectTransform rectToFocus, float zoomScale = 1.8f)
    {
        if (rectToFocus == null || target == null || viewport == null)
            return;

        HideHint();

        targetScaleValue = Mathf.Clamp(zoomScale, minScale, maxScale);

        Vector3[] corners = new Vector3[4];
        rectToFocus.GetWorldCorners(corners);
        Vector3 worldCenter = (corners[0] + corners[2]) * 0.5f;

        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            target,
            RectTransformUtility.WorldToScreenPoint(null, worldCenter),
            null,
            out localPoint
        );

        desiredAnchoredPosition = -localPoint * targetScaleValue;

        ClampState();
    }

    void ClampState()
    {
        desiredAnchoredPosition = ClampPosition(desiredAnchoredPosition, targetScaleValue);
    }

    void ClampVisualOnly()
    {
        if (target == null)
            return;

        target.anchoredPosition = ClampPosition(target.anchoredPosition, currentScale);
    }

    Vector2 ClampPosition(Vector2 pos, float scale)
    {
        if (viewport == null || target == null)
            return pos;

        Vector2 viewportSize = viewport.rect.size;
        Vector2 contentSize = Vector2.Scale(target.rect.size, Vector2.one * scale);

        float limitX = Mathf.Max(0f, (contentSize.x - viewportSize.x) * 0.5f);
        float limitY = Mathf.Max(0f, (contentSize.y - viewportSize.y) * 0.5f);

        pos.x = Mathf.Clamp(pos.x, -limitX, limitX);
        pos.y = Mathf.Clamp(pos.y, -limitY, limitY);

        if (contentSize.x <= viewportSize.x)
            pos.x = 0f;

        if (contentSize.y <= viewportSize.y)
            pos.y = 0f;

        return pos;
    }

    void HideHint()
    {
        if (hintHidden)
            return;

        if (gestureHint != null)
            gestureHint.SetActive(false);

        hintHidden = true;
    }

    public void ResetView()
    {
        currentScale = 1f;
        targetScaleValue = 1f;
        desiredAnchoredPosition = Vector2.zero;

        if (target != null)
        {
            target.localScale = Vector3.one;
            target.anchoredPosition = Vector2.zero;
        }
    }
}