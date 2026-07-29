using UnityEngine;

[System.Serializable]
public class EntranceData
{
    public string id;
    public string displayName;

    [Header("Coordonate GPS pentru AR")]
    public double lat;
    public double lon;

    [Header("Poziție pe hartă (0..1)")]
    public Vector2 map01;

    public string accessWaypointId;
}