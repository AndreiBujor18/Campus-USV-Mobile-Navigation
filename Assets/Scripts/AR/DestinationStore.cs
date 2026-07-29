using UnityEngine;

public static class DestinationStore
{
    public static double Lat;
    public static double Lon;
    public static bool HasValue;
    public static string DisplayName;

    public static void Set(double lat, double lon, string displayName)
    {
        Lat = lat;
        Lon = lon;
        DisplayName = displayName;
        HasValue = true;

        //Debug.Log($"[DestinationStore] Set(lat, lon, displayName) -> '{displayName}'");
    }

    //public static void Set(double lat, double lon)
    //{
        //Debug.Log("[DestinationStore] Set(lat, lon) called -> fallback 'Destinație'");
        //Set(lat, lon, "Destinație");
    //}

    public static void Clear()
    {
        Lat = 0;
        Lon = 0;
        DisplayName = "";
        HasValue = false;
    }
}