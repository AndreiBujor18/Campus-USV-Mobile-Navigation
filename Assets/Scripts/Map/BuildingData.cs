using UnityEngine;

[System.Serializable]
public class BuildingData
{
    public string id;
    public string displayName;

    [TextArea(2, 4)]
    public string description;

    [Header("Coordonate GPS pentru AR")]
    public double lat;
    public double lon;

    [Header("Poziție pe hartă (0..1)")]
    public Vector2 map01;
}