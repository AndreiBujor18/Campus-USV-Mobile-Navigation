using System.Collections.Generic;
using UnityEngine;

public class WaypointGraphValidator : MonoBehaviour
{
    [SerializeField] MapRouteController routeController;
    [SerializeField] bool validateOnStart = true;

    void Start()
    {
        if (validateOnStart)
            ValidateGraph();
    }

    [ContextMenu("Validate Graph")]
    public void ValidateGraph()
    {
        if (routeController == null)
        {
            Debug.LogError("[WaypointGraphValidator] routeController este NULL.");
            return;
        }

        var waypoints = routeController.Waypoints;

        if (waypoints == null || waypoints.Length == 0)
        {
            Debug.LogWarning("[WaypointGraphValidator] Nu există waypoint-uri.");
            return;
        }

        Dictionary<string, MapWaypoint> byId = new();
        int errorCount = 0;
        int warningCount = 0;

        // 1. ID-uri goale / duplicate
        foreach (var wp in waypoints)
        {
            if (wp == null)
            {
                Debug.LogWarning("[WaypointGraphValidator] Există un waypoint NULL în listă.");
                warningCount++;
                continue;
            }

            if (string.IsNullOrWhiteSpace(wp.id))
            {
                Debug.LogError("[WaypointGraphValidator] Există un waypoint cu id gol.");
                errorCount++;
                continue;
            }

            if (byId.ContainsKey(wp.id))
            {
                Debug.LogError($"[WaypointGraphValidator] ID duplicat: {wp.id}");
                errorCount++;
                continue;
            }

            byId.Add(wp.id, wp);
        }

        // 2. Vecini lipsă / self-neighbor / vecini duplicați
        foreach (var wp in waypoints)
        {
            if (wp == null || string.IsNullOrWhiteSpace(wp.id))
                continue;

            if (wp.neighbors == null || wp.neighbors.Length == 0)
            {
                Debug.LogWarning($"[WaypointGraphValidator] {wp.id} nu are vecini.");
                warningCount++;
                continue;
            }

            HashSet<string> localSeen = new();

            foreach (var neighborId in wp.neighbors)
            {
                if (string.IsNullOrWhiteSpace(neighborId))
                {
                    Debug.LogWarning($"[WaypointGraphValidator] {wp.id} are un vecin gol.");
                    warningCount++;
                    continue;
                }

                if (neighborId == wp.id)
                {
                    Debug.LogWarning($"[WaypointGraphValidator] {wp.id} se referă la el însuși.");
                    warningCount++;
                }

                if (!localSeen.Add(neighborId))
                {
                    Debug.LogWarning($"[WaypointGraphValidator] {wp.id} are vecin duplicat: {neighborId}");
                    warningCount++;
                }

                if (!byId.ContainsKey(neighborId))
                {
                    Debug.LogError($"[WaypointGraphValidator] {wp.id} are vecin inexistent: {neighborId}");
                    errorCount++;
                }
            }
        }

        // 3. Verificare bidirecționalitate
        foreach (var wp in waypoints)
        {
            if (wp == null || string.IsNullOrWhiteSpace(wp.id) || wp.neighbors == null)
                continue;

            foreach (var neighborId in wp.neighbors)
            {
                if (string.IsNullOrWhiteSpace(neighborId)) continue;
                if (!byId.TryGetValue(neighborId, out var neighborWp)) continue;
                if (neighborWp.neighbors == null)
                {
                    Debug.LogWarning($"[WaypointGraphValidator] {neighborId} nu are listă de vecini, dar este vecin pentru {wp.id}");
                    warningCount++;
                    continue;
                }

                bool backLinkFound = false;
                foreach (var back in neighborWp.neighbors)
                {
                    if (back == wp.id)
                    {
                        backLinkFound = true;
                        break;
                    }
                }

                if (!backLinkFound)
                {
                    Debug.LogWarning($"[WaypointGraphValidator] Legătură nesimetrică: {wp.id} -> {neighborId}, dar nu și invers.");
                    warningCount++;
                }
            }
        }

        // 4. Puncte izolate complet
        foreach (var wp in waypoints)
        {
            if (wp == null || string.IsNullOrWhiteSpace(wp.id))
                continue;

            bool hasOutgoing = wp.neighbors != null && wp.neighbors.Length > 0;
            bool hasIncoming = false;

            foreach (var other in waypoints)
            {
                if (other == null || other.neighbors == null) continue;

                foreach (var n in other.neighbors)
                {
                    if (n == wp.id)
                    {
                        hasIncoming = true;
                        break;
                    }
                }

                if (hasIncoming) break;
            }

            if (!hasOutgoing && !hasIncoming)
            {
                Debug.LogWarning($"[WaypointGraphValidator] Waypoint izolat complet: {wp.id}");
                warningCount++;
            }
        }

        //Debug.Log($"[WaypointGraphValidator] Validare terminată. Errors={errorCount}, Warnings={warningCount}, TotalWaypoints={waypoints.Length}");
    }
}