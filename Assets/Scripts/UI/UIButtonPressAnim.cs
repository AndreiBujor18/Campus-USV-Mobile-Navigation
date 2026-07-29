using UnityEngine;
using UnityEngine.EventSystems;

public class UIButtonPressAnim : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] RectTransform target;
    [SerializeField] float normalScale = 1f;
    [SerializeField] float pressedScale = 0.92f;
    [SerializeField] float speed = 14f;

    float currentTargetScale;

    void Awake()
    {
        if (target == null)
            target = transform as RectTransform;

        currentTargetScale = normalScale;

        if (target != null)
            target.localScale = Vector3.one * normalScale;
    }

    void Update()
    {
        if (target == null) return;

        float current = target.localScale.x;
        float next = Mathf.Lerp(current, currentTargetScale, Time.deltaTime * speed);
        target.localScale = Vector3.one * next;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        currentTargetScale = pressedScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        currentTargetScale = normalScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        currentTargetScale = normalScale;
    }
}