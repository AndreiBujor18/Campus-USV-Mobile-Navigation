using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[Serializable]
public class MapWaypoint
{
    public string id;
    public Vector2 map01;
    public string[] neighbors;

    [Header("Accessibility")]
    public bool easyAccessible = true;
}

public class MapRouteController : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] RectTransform mapRect;
    [SerializeField] RectTransform routeRoot;
    [SerializeField] RectTransform segmentPrefab;
    [SerializeField] MapUserLocationTracker userTracker;

    [Header("Waypoints")]
    [SerializeField] MapWaypoint[] waypoints;

    public MapWaypoint[] Waypoints => waypoints;

    [Header("Style")]
    [SerializeField] float segmentThickness = 10f;
    [SerializeField] float pointSpacing = 32f;

    [Header("Route Arrow Polish")]
    [SerializeField] float arrowLength = 14f;
    [SerializeField] float arrowHeight = 14f;
    [SerializeField] float arrowRotationOffset = 0f;

    [Header("Debug")]
    [SerializeField] bool debugRouteLogs = true;
    [SerializeField] bool debugOnlyWhenDestinationChanges = false;

    [Header("Accessibility Routing")]
    [SerializeField] bool useAccessibleRouting = false;
    [SerializeField] bool fallbackToStandardRouteIfNoAccessiblePath = true;

    [Header("Accessibility UI")]
    [SerializeField] TMP_Text routeStatusText;
    [SerializeField] float routeStatusVisibleSeconds = 4f;

    Coroutine routeStatusCoroutine;

    readonly Dictionary<string, MapWaypoint> byId = new();
    readonly List<RectTransform> spawnedSegments = new();

    bool hasDestination = false;
    Vector2 destinationMap01;
    Vector2 lastUserMap01;
    Vector2 lastDestMap01;

    readonly List<Vector2> currentPolyline = new();
    public IReadOnlyList<Vector2> CurrentPolyline => currentPolyline;

    void Awake()
    {
        BuildIndex();
    }

    void Update()
    {
        if (userTracker == null) return;
        if (!userTracker.HasFix) return;
        if (!hasDestination) return;

        Vector2 userMap01 = userTracker.CurrentMap01;

        bool changedEnough =
            Vector2.Distance(userMap01, lastUserMap01) > 0.003f ||
            Vector2.Distance(destinationMap01, lastDestMap01) > 0.0001f;

        if (!changedEnough) return;

        lastUserMap01 = userMap01;
        lastDestMap01 = destinationMap01;

        RebuildRoute(userMap01, destinationMap01);
    }

    void BuildIndex()
    {
        byId.Clear();

        if (waypoints == null) return;

        foreach (var wp in waypoints)
        {
            if (wp == null) continue;
            if (string.IsNullOrWhiteSpace(wp.id)) continue;
            if (byId.ContainsKey(wp.id)) continue;

            byId.Add(wp.id, wp);
        }
    }

    string BuildPathText(List<MapWaypoint> path)
    {
        if (path == null) return "(null)";
        if (path.Count == 0) return "(empty)";

        string s = "";
        for (int i = 0; i < path.Count; i++)
        {
            if (i > 0) s += " -> ";
            s += path[i] != null ? path[i].id : "(null)";
        }
        return s;
    }

    string destinationAccessWaypointId;

    public void SetDestination(Vector2 map01, string accessWaypointId = null)
    {
        destinationMap01 = map01;
        destinationAccessWaypointId = accessWaypointId;
        hasDestination = true;

        //if (debugRouteLogs)
        //Debug.Log($"[Route] SetDestination map01=({map01.x:F3}, {map01.y:F3}) accessWp={accessWaypointId}");

        if (userTracker != null && userTracker.HasFix)
        {
            lastUserMap01 = new Vector2(-999f, -999f);
            lastDestMap01 = new Vector2(-999f, -999f);
            RebuildRoute(userTracker.CurrentMap01, destinationMap01);
        }
    }

    public void ClearRoute()
    {
        hasDestination = false;
        currentPolyline.Clear();
        ClearSegments();
    }

    void RebuildRoute(Vector2 userMap01, Vector2 destMap01)
    {
        ClearSegments();

        MapWaypoint start = FindNearestWaypoint(userMap01);
        //MapWaypoint goal = FindNearestWaypoint(destMap01);
        MapWaypoint goal = null;

        if (!string.IsNullOrWhiteSpace(destinationAccessWaypointId) &&
            byId.TryGetValue(destinationAccessWaypointId, out var forcedGoal))
        {
            goal = forcedGoal;
        }
        else
        {
            goal = FindNearestWaypoint(destMap01);
        }

        if (start == null || goal == null)
        {
            DrawPolyline(new List<Vector2> { userMap01, destMap01 });
            return;
        }

        List<MapWaypoint> path = FindPath(start.id, goal.id, useAccessibleRouting);
        //if (useAccessibleRouting)
        //path = null;

        bool usedAccessibleFallback = false;

        if ((path == null || path.Count == 0) && useAccessibleRouting && fallbackToStandardRouteIfNoAccessiblePath)
        {
            usedAccessibleFallback = true;

            if (debugRouteLogs)
                Debug.LogWarning("[Route] Nu există rută accesibilă completă. Folosesc ruta standard ca fallback.");

            path = FindPath(start.id, goal.id, false);
        }

        if (usedAccessibleFallback)
        {
            ShowRouteStatus(MapTexts.AccessibleRouteFallback);
        }
        else
        {
            ClearRouteStatus();
        }

        if (debugRouteLogs)
        {
            string startId = start != null ? start.id : "(null)";
            string goalId = goal != null ? goal.id : "(null)";
            string pathText = BuildPathText(path);

            //Debug.Log(
            //$"[Route] user=({userMap01.x:F3},{userMap01.y:F3}) " +
            //$"dest=({destMap01.x:F3},{destMap01.y:F3}) " +
            //$"start={startId} goal={goalId} path={pathText}"
            //);
        }

        List<Vector2> polyline = new();

        polyline.Add(userMap01);

        if (path != null && path.Count > 0)
        {
            foreach (var wp in path)
                polyline.Add(wp.map01);
        }

        polyline.Add(destMap01);
        currentPolyline.Clear();
        currentPolyline.AddRange(polyline);
        DrawPolyline(polyline);
    }

    MapWaypoint FindNearestWaypoint(Vector2 map01)
    {
        MapWaypoint best = null;
        float bestDist = float.MaxValue;

        foreach (var wp in byId.Values)
        {
            float d = Vector2.Distance(map01, wp.map01);
            if (d < bestDist)
            {
                bestDist = d;
                best = wp;
            }
        }

        return best;
    }

    List<MapWaypoint> FindPath(string startId, string goalId, bool accessibleOnly)
    {
        if (!byId.ContainsKey(startId) || !byId.ContainsKey(goalId))
            return null;

        Dictionary<string, float> dist = new();
        Dictionary<string, string> prev = new();
        HashSet<string> visited = new();

        foreach (var kv in byId)
            dist[kv.Key] = float.PositiveInfinity;

        dist[startId] = 0f;

        while (true)
        {
            string current = null;
            float currentDist = float.PositiveInfinity;

            foreach (var kv in dist)
            {
                if (visited.Contains(kv.Key)) continue;
                if (kv.Value < currentDist)
                {
                    currentDist = kv.Value;
                    current = kv.Key;
                }
            }

            if (current == null) break;
            if (current == goalId) break;

            visited.Add(current);

            var wp = byId[current];
            if (wp.neighbors == null) continue;

            foreach (var neighborId in wp.neighbors)
            {
                if (string.IsNullOrWhiteSpace(neighborId)) continue;
                if (!byId.ContainsKey(neighborId)) continue;

                MapWaypoint neighbor = byId[neighborId];

                if (accessibleOnly &&
                    neighborId != startId &&
                    neighborId != goalId &&
                    !neighbor.easyAccessible)
                {
                    continue;
                }

                float edgeCost = Vector2.Distance(wp.map01, neighbor.map01);
                float alt = dist[current] + edgeCost;

                if (alt < dist[neighborId])
                {
                    dist[neighborId] = alt;
                    prev[neighborId] = current;
                }
            }
        }

        if (startId != goalId && !prev.ContainsKey(goalId))
        {
            if (accessibleOnly)
                return null;

            return new List<MapWaypoint> { byId[startId], byId[goalId] };
        }

        List<MapWaypoint> result = new();
        string step = goalId;

        result.Add(byId[step]);

        while (prev.ContainsKey(step))
        {
            step = prev[step];
            result.Add(byId[step]);
        }

        result.Reverse();
        return result;
    }

    void DrawPolyline(List<Vector2> points01)
    {
        if (points01 == null || points01.Count < 2) return;

        for (int i = 0; i < points01.Count - 1; i++)
        {
            Vector2 a = Map01ToAnchored(points01[i]);
            Vector2 b = Map01ToAnchored(points01[i + 1]);

            bool skipFirstDot = i > 0;
            DrawDottedSegment(a, b, skipFirstDot);
        }
    }

    void DrawDottedSegment(Vector2 a, Vector2 b, bool skipFirstDot)
    {
        Vector2 delta = b - a;
        float length = delta.magnitude;
        if (length < 0.001f) return;

        Vector2 dir = delta.normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        int count = Mathf.Max(1, Mathf.FloorToInt(length / pointSpacing));
        int startIndex = skipFirstDot ? 1 : 0;

        for (int i = startIndex; i <= count; i++)
        {
            float t = count == 0 ? 0f : (float)i / count;
            Vector2 pos = Vector2.Lerp(a, b, t);

            RectTransform seg = Instantiate(segmentPrefab, routeRoot);
            seg.anchorMin = seg.anchorMax = new Vector2(0.5f, 0.5f);
            seg.pivot = new Vector2(0.5f, 0.5f);
            seg.anchoredPosition = pos;

            // Pentru sprite orientat implicit spre dreapta, offset-ul rămâne 0.
            seg.localRotation = Quaternion.Euler(0f, 0f, angle + arrowRotationOffset);

            // Dimensiuni controlabile din Inspector.
            seg.sizeDelta = new Vector2(arrowLength, arrowHeight);

            spawnedSegments.Add(seg);
        }
    }

    Vector2 Map01ToAnchored(Vector2 map01)
    {
        float x = (map01.x - 0.5f) * mapRect.rect.width;
        float y = (map01.y - 0.5f) * mapRect.rect.height;
        return new Vector2(x, y);
    }

    void ClearSegments()
    {
        foreach (var seg in spawnedSegments)
        {
            if (seg != null)
                Destroy(seg.gameObject);
        }

        spawnedSegments.Clear();
    }

    public void SetAccessibleRouting(bool enabled)
    {
        useAccessibleRouting = enabled;

        if (hasDestination && userTracker != null && userTracker.HasFix)
        {
            lastUserMap01 = new Vector2(-999f, -999f);
            lastDestMap01 = new Vector2(-999f, -999f);
            RebuildRoute(userTracker.CurrentMap01, destinationMap01);
        }
    }

    void OnEnable()
    {
        AccessibleRoutePreference.OnChanged += HandleAccessibleRoutePreferenceChanged;
        AppLanguagePreference.OnChanged += HandleLanguageChanged;
    }

    void OnDisable()
    {
        AccessibleRoutePreference.OnChanged -= HandleAccessibleRoutePreferenceChanged;
        AppLanguagePreference.OnChanged -= HandleLanguageChanged;
    }

    void HandleLanguageChanged(AppLanguage language)
    {
        if (routeStatusText != null && routeStatusText.gameObject.activeSelf)
            routeStatusText.text = MapTexts.AccessibleRouteFallback;
    }

    void Start()
    {
        SetAccessibleRouting(AccessibleRoutePreference.IsEnabled());
    }

    void HandleAccessibleRoutePreferenceChanged(bool enabled)
    {
        SetAccessibleRouting(enabled);
    }

    void ShowRouteStatus(string message)
    {
        if (routeStatusText == null)
            return;

        routeStatusText.text = message;
        routeStatusText.gameObject.SetActive(true);

        if (routeStatusCoroutine != null)
            StopCoroutine(routeStatusCoroutine);

        routeStatusCoroutine = StartCoroutine(HideRouteStatusAfterDelay());
    }

    System.Collections.IEnumerator HideRouteStatusAfterDelay()
    {
        yield return new WaitForSeconds(routeStatusVisibleSeconds);

        if (routeStatusText != null)
            routeStatusText.gameObject.SetActive(false);

        routeStatusCoroutine = null;
    }

    void ClearRouteStatus()
    {
        if (routeStatusCoroutine != null)
        {
            StopCoroutine(routeStatusCoroutine);
            routeStatusCoroutine = null;
        }

        if (routeStatusText != null)
        {
            routeStatusText.text = string.Empty;
            routeStatusText.gameObject.SetActive(false);
        }
    }
}