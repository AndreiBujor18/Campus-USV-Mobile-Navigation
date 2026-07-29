using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class BuildingHotspot : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler
{
    [Header("Refs")]
    [SerializeField] Image overlay;
    [SerializeField] Map2DController controller;
    [SerializeField] MapPanZoom mapPanZoom;

    [Header("Building")]
    [SerializeField] string buildingId;
    [SerializeField] string displayName;
    [TextArea(2, 4)]
    [SerializeField] string description;
    [SerializeField] EntranceData[] entrances;

    [Header("Search")]
    [SerializeField] string[] searchTerms;

    public string BuildingId => buildingId;
    public string DisplayName => displayName;
    public string Description => description;
    public EntranceData[] Entrances => entrances;
    public string[] SearchTerms => searchTerms;

    void Awake()
    {
        MakeOverlayInvisible();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        mapPanZoom?.RegisterInteraction();

        if (controller != null)
            controller.SelectBuilding(this);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        mapPanZoom?.OnBeginDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        mapPanZoom?.OnDrag(eventData);
    }

    public void SetSelected(bool selected)
    {
        MakeOverlayInvisible();
    }

    void MakeOverlayInvisible()
    {
        if (overlay == null) return;

        Color c = overlay.color;
        c.a = 0f;
        overlay.color = c;

        // Important: zona rămâne apăsabilă, chiar dacă este invizibilă.
        overlay.raycastTarget = true;
    }
}