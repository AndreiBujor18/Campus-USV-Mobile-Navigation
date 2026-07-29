using System.Collections.Generic;
using UnityEngine;

public class EntranceAccessValidator : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] RectTransform hotspotsRoot;
    [SerializeField] MapRouteController routeController;

    [Header("Behavior")]
    [SerializeField] bool validateOnStart = true;

    [Header("Checks")]
    [SerializeField] bool requireAccessWaypointId = true;
    [SerializeField] float maxEntranceToAccessDistance01 = 0.12f;

    void Start()
    {
        if (validateOnStart)
            ValidateEntrances();
    }

    [ContextMenu("Validate Entrances")]
    public void ValidateEntrances()
    {
        if (hotspotsRoot == null)
        {
            Debug.LogError("[EntranceAccessValidator] hotspotsRoot este NULL.");
            return;
        }

        if (routeController == null)
        {
            Debug.LogError("[EntranceAccessValidator] routeController este NULL.");
            return;
        }

        var waypoints = routeController.Waypoints;
        if (waypoints == null || waypoints.Length == 0)
        {
            Debug.LogError("[EntranceAccessValidator] Nu există waypoint-uri în MapRouteController.");
            return;
        }

        Dictionary<string, MapWaypoint> waypointById = new();
        foreach (var wp in waypoints)
        {
            if (wp == null || string.IsNullOrWhiteSpace(wp.id))
                continue;

            if (!waypointById.ContainsKey(wp.id))
                waypointById.Add(wp.id, wp);
        }

        var allHotspots = hotspotsRoot.GetComponentsInChildren<BuildingHotspot>(true);
        if (allHotspots == null || allHotspots.Length == 0)
        {
            Debug.LogWarning("[EntranceAccessValidator] Nu am găsit BuildingHotspot sub hotspotsRoot.");
            return;
        }

        Dictionary<string, BuildingHotspot> uniqueBuildings = new();
        foreach (var hotspot in allHotspots)
        {
            if (hotspot == null) continue;

            string key = string.IsNullOrWhiteSpace(hotspot.BuildingId)
                ? hotspot.gameObject.name
                : hotspot.BuildingId;

            if (!uniqueBuildings.ContainsKey(key))
                uniqueBuildings.Add(key, hotspot);
        }

        var hotspots = new List<BuildingHotspot>(uniqueBuildings.Values);

        int errorCount = 0;
        int warningCount = 0;
        int totalEntrances = 0;

        HashSet<string> entranceIds = new();
        HashSet<string> usedAccessWaypointIds = new();

        foreach (var hotspot in hotspots)
        {
            if (hotspot == null)
                continue;

            var entrances = hotspot.Entrances;

            if (entrances == null || entrances.Length == 0)
            {
                Debug.LogWarning($"[EntranceAccessValidator] Building '{hotspot.BuildingId}' nu are intrări definite.");
                warningCount++;
                continue;
            }

            foreach (var entrance in entrances)
            {
                totalEntrances++;

                if (entrance == null)
                {
                    Debug.LogError($"[EntranceAccessValidator] Building '{hotspot.BuildingId}' are o intrare NULL.");
                    errorCount++;
                    continue;
                }

                if (string.IsNullOrWhiteSpace(entrance.id))
                {
                    Debug.LogError($"[EntranceAccessValidator] Building '{hotspot.BuildingId}' are o intrare cu id gol.");
                    errorCount++;
                }
                else if (!entranceIds.Add(entrance.id))
                {
                    Debug.LogError($"[EntranceAccessValidator] ID duplicat de intrare: {entrance.id}");
                    errorCount++;
                }

                if (entrance.map01.x < 0f || entrance.map01.x > 1f ||
                    entrance.map01.y < 0f || entrance.map01.y > 1f)
                {
                    Debug.LogWarning(
                        $"[EntranceAccessValidator] Intrarea '{entrance.id}' are map01 în afara [0..1]: {entrance.map01}");
                    warningCount++;
                }

                if (requireAccessWaypointId && string.IsNullOrWhiteSpace(entrance.accessWaypointId))
                {
                    Debug.LogWarning(
                        $"[EntranceAccessValidator] Intrarea '{entrance.id}' din '{hotspot.BuildingId}' nu are accessWaypointId.");
                    warningCount++;
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(entrance.accessWaypointId))
                {
                    usedAccessWaypointIds.Add(entrance.accessWaypointId);

                    if (!waypointById.TryGetValue(entrance.accessWaypointId, out var accessWp))
                    {
                        Debug.LogError(
                            $"[EntranceAccessValidator] Intrarea '{entrance.id}' are accessWaypointId inexistent: '{entrance.accessWaypointId}'");
                        errorCount++;
                        continue;
                    }

                    float d01 = Vector2.Distance(entrance.map01, accessWp.map01);
                    if (d01 > maxEntranceToAccessDistance01)
                    {
                        Debug.LogWarning(
                            $"[EntranceAccessValidator] Intrarea '{entrance.id}' este cam departe de access waypoint '{entrance.accessWaypointId}' (d01={d01:F3}).");
                        warningCount++;
                    }
                }
            }
        }

        ValidateAccessWaypointConnectivity(waypointById, usedAccessWaypointIds, ref warningCount);

        //Debug.Log(
            //$"[EntranceAccessValidator] Validare terminată. Buildings={hotspots.Length}, Entrances={totalEntrances}, Errors={errorCount}, Warnings={warningCount}");
        //Debug.Log(
    //$"[EntranceAccessValidator] Validare terminată. UniqueBuildings={hotspots.Count}, RawHotspots={allHotspots.Length}, Entrances={totalEntrances}, Errors={errorCount}, Warnings={warningCount}");
    }

    void ValidateAccessWaypointConnectivity(
        Dictionary<string, MapWaypoint> waypointById,
        HashSet<string> usedAccessWaypointIds,
        ref int warningCount)
    {
        if (usedAccessWaypointIds.Count == 0)
        {
            Debug.LogWarning("[EntranceAccessValidator] Nu există accessWaypointId folosite pentru verificarea conectivității.");
            warningCount++;
            return;
        }

        string first = null;
        foreach (var id in usedAccessWaypointIds)
        {
            if (waypointById.ContainsKey(id))
            {
                first = id;
                break;
            }
        }

        if (string.IsNullOrWhiteSpace(first))
            return;

        HashSet<string> visited = new();
        Queue<string> q = new();
        q.Enqueue(first);
        visited.Add(first);

        while (q.Count > 0)
        {
            string current = q.Dequeue();
            if (!waypointById.TryGetValue(current, out var wp) || wp.neighbors == null)
                continue;

            foreach (var n in wp.neighbors)
            {
                if (string.IsNullOrWhiteSpace(n)) continue;
                if (!waypointById.ContainsKey(n)) continue;
                if (visited.Add(n))
                    q.Enqueue(n);
            }
        }

        foreach (var accessId in usedAccessWaypointIds)
        {
            if (!visited.Contains(accessId))
            {
                Debug.LogWarning(
                    $"[EntranceAccessValidator] accessWaypointId '{accessId}' nu este conectat în aceeași componentă cu restul.");
                warningCount++;
            }
        }
    }
}