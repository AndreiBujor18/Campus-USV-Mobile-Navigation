using UnityEngine;

[System.Serializable]
public class SearchLocationData
{
    public string displayLabel;          // ex: Sala C204, Corp C
    public string buildingId;            // ex: C
    public string preferredEntranceId;   // ex: C_MAIN
    public string[] aliases;             // ex: c204, 204, sala c204
}