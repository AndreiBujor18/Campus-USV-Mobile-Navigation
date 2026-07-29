using UnityEngine;

public class AppWiring : MonoBehaviour
{
    void Start()
    {
        bool hasNavigationTarget = RouteStore.HasRoute || DestinationStore.HasValue;

        var reader = FindFirstObjectByType<LocationReader>();
        var arrow3D = FindFirstObjectByType<Arrow3D>();

        if (reader && arrow3D && hasNavigationTarget)
        {
            reader.OnLocationTick += arrow3D.OnLocation;
            Debug.Log("AppWiring: subscribed OnLocationTick -> Arrow3D");
        }
        else if (!hasNavigationTarget)
        {
            Debug.LogWarning("AppWiring: no navigation target selected. Arrow3D subscription skipped.");

            if (arrow3D != null)
                arrow3D.ClearExternalGuidance();
        }
        else
        {
            Debug.LogWarning("AppWiring: reader/arrow3D missing");
        }

        var geoMark = FindFirstObjectByType<GeoMarker>();

        if (RouteStore.HasRoute || !hasNavigationTarget)
        {
            if (geoMark)
            {
                geoMark.gameObject.SetActive(false);
                Debug.Log("AppWiring: GeoMarker disabled because route exists or no navigation target is selected");
            }
        }
        else
        {
            if (reader && geoMark)
            {
                reader.OnLocationTick += geoMark.OnLocation;
                Debug.Log("AppWiring: subscribed OnLocationTick -> GeoMarker");
            }
        }
    }

    void OnDisable()
    {
        var reader = FindFirstObjectByType<LocationReader>();
        if (!reader)
            return;

        var arrow3D = FindFirstObjectByType<Arrow3D>();
        if (arrow3D)
            reader.OnLocationTick -= arrow3D.OnLocation;

        var geoMark = FindFirstObjectByType<GeoMarker>();
        if (geoMark)
            reader.OnLocationTick -= geoMark.OnLocation;
    }
}