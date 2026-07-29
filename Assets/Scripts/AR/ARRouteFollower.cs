using System;
using System.Collections.Generic;
using UnityEngine;

public class ARRouteFollower : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] Arrow3D arrow3D;

    [Header("Route")]
    [Tooltip("Legacy value kept for inspector compatibility. The new thresholds below are used first.")]
    [SerializeField] float advanceThresholdMeters = 15f;
    [SerializeField] float intermediateAdvanceThresholdMeters = 8f;
    [SerializeField] float finalRoutePointAdvanceThresholdMeters = 5f;
    [SerializeField] bool debugLogs = true;

    [Header("GPS Stability")]
    [SerializeField] bool smoothUserMapPosition = true;
    [SerializeField] bool ignorePoorAccuracyUpdates = true;
    [SerializeField] float maxGpsAccuracyForRouteMeters = 35f;
    [SerializeField] float gpsMovementDeadzoneMeters = 1.2f;
    [SerializeField] float gpsSmoothingSpeed = 4.5f;

    [Header("Editor Debug Replay")]
    [SerializeField] bool useDebugRouteReplay = false;
    [SerializeField] float debugReplaySpeedMeters = 4f;
    [SerializeField] bool debugLoopReplay = false;
    [SerializeField] int debugStartPointIndex = 0;
    [SerializeField] bool debugPauseReplay = false;

    [SerializeField] float waypointAdvanceCooldown = 0.35f;
    float nextAdvanceAllowedTime = 0f;

    [SerializeField] bool showRouteProgressInStatus = false;
    [SerializeField] int finalSegmentCount = 2;

    [Header("Forward Resync / Missed Waypoint")]
    [SerializeField] bool enableForwardResync = true;
    [SerializeField] int resyncLookaheadPoints = 5;
    [SerializeField] float resyncSnapDistanceMeters = 8f;
    [SerializeField] float resyncAdvantageMeters = 2f;
    [SerializeField] bool enablePassedWaypointSkip = true;
    [SerializeField] float passedWaypointMaxNextDistanceMeters = 18f;
    [SerializeField] float passedWaypointAdvantageMeters = 4f;

    readonly List<Vector2> routePoints = new();

    int currentIndex = 0;
    MapCalibrationSnapshot calibration;

    bool debugReplayInitialized = false;
    Vector2 debugUserMap01;

    bool hasStableUserMap01 = false;
    Vector2 stableUserMap01;
    Vector2 targetUserMap01;

    public bool HasActiveRoute => calibration != null && routePoints.Count > 0;
    public int CurrentRouteIndex => currentIndex;
    public IReadOnlyList<Vector2> RoutePoints => routePoints;
    public Vector2 CurrentUserMap01 { get; private set; }
    public bool HasUserMap01 { get; private set; }
    public float FallbackHeading { get; private set; }

    void Start()
    {
        if (arrow3D == null)
            arrow3D = FindFirstObjectByType<Arrow3D>();

        if (!RouteStore.HasRoute)
        {
            if (debugLogs)
                Debug.Log("[ARRouteFollower] Nu există rută salvată. Fallback la destinația normală.");
            return;
        }

        calibration = RouteStore.Calibration;
        routePoints.Clear();

        foreach (var p in RouteStore.Points)
            routePoints.Add(p);

        currentIndex = 0;
        hasStableUserMap01 = false;

#if UNITY_EDITOR
        if (useDebugRouteReplay)
            InitDebugReplay();
#endif
    }

    void Update()
    {
        if (arrow3D == null) return;
        if (calibration == null) return;
        if (routePoints.Count == 0) return;

#if UNITY_EDITOR
        if (useDebugRouteReplay)
        {
            UpdateDebugReplay();
            return;
        }
#endif

        UpdateFromRealGPS();
    }

    void UpdateFromRealGPS()
    {
        if (Input.location.status != LocationServiceStatus.Running)
            return;

        var d = Input.location.lastData;
        Vector2 rawUserMap01 = GeoToMap01(d.latitude, d.longitude);
        Vector2 userMap01 = GetStableUserMap01(rawUserMap01, d.horizontalAccuracy);

        CurrentUserMap01 = userMap01;
        HasUserMap01 = true;

        TryResyncForward(userMap01);
        TryAdvanceRoute(userMap01);

        if (currentIndex >= routePoints.Count)
        {
            arrow3D.ClearExternalGuidance();

            if (debugLogs)
                Debug.Log("[ARRouteFollower] Ruta s-a terminat. Revin la destinația finală.");

            return;
        }

        Vector2 next = routePoints[currentIndex];
        float bearing = BearingFromMap01(userMap01, next);
        float distanceMeters = EstimateMeters(userMap01, next);

        FallbackHeading = bearing;

        arrow3D.SetExternalGuidance(
            bearing,
            distanceMeters,
            BuildRouteStatusText()
        );
    }

    Vector2 GetStableUserMap01(Vector2 rawUserMap01, float horizontalAccuracy)
    {
        if (!smoothUserMapPosition)
            return rawUserMap01;

        bool poorAccuracy = horizontalAccuracy > 0f && horizontalAccuracy > maxGpsAccuracyForRouteMeters;

        if (ignorePoorAccuracyUpdates && poorAccuracy && hasStableUserMap01)
            return stableUserMap01;

        if (!hasStableUserMap01)
        {
            stableUserMap01 = rawUserMap01;
            targetUserMap01 = rawUserMap01;
            hasStableUserMap01 = true;
            return stableUserMap01;
        }

        float rawDeltaMeters = EstimateMeters(stableUserMap01, rawUserMap01);

        if (rawDeltaMeters >= gpsMovementDeadzoneMeters)
            targetUserMap01 = rawUserMap01;

        float t = 1f - Mathf.Exp(-Mathf.Max(0.01f, gpsSmoothingSpeed) * Time.deltaTime);
        stableUserMap01 = Vector2.Lerp(stableUserMap01, targetUserMap01, t);

        return stableUserMap01;
    }

#if UNITY_EDITOR
    void InitDebugReplay()
    {
        if (routePoints.Count == 0)
            return;

        int startIdx = Mathf.Clamp(debugStartPointIndex, 0, routePoints.Count - 1);

        debugUserMap01 = routePoints[startIdx];
        currentIndex = Mathf.Min(startIdx + 1, routePoints.Count);
        hasStableUserMap01 = true;
        stableUserMap01 = debugUserMap01;
        targetUserMap01 = debugUserMap01;

        debugReplayInitialized = true;
    }

    void UpdateDebugReplay()
    {
        if (!debugReplayInitialized)
            InitDebugReplay();

        if (routePoints.Count == 0)
            return;

        if (currentIndex >= routePoints.Count)
        {
            arrow3D.ClearExternalGuidance();

            if (debugLoopReplay)
            {
                InitDebugReplay();
                return;
            }

            if (debugLogs)
                Debug.Log("[ARRouteFollower] Debug replay finished. Revin la destinația finală.");

            return;
        }

        Vector2 next = routePoints[currentIndex];
        float distanceMeters = EstimateMeters(debugUserMap01, next);

        if (!debugPauseReplay && distanceMeters > 0.001f)
        {
            float stepMeters = debugReplaySpeedMeters * Time.deltaTime;
            float t = Mathf.Clamp01(stepMeters / distanceMeters);
            debugUserMap01 = Vector2.Lerp(debugUserMap01, next, t);
            CurrentUserMap01 = debugUserMap01;
            HasUserMap01 = true;
            TryResyncForward(debugUserMap01);
        }

        TryAdvanceRoute(debugUserMap01);

        if (currentIndex >= routePoints.Count)
        {
            arrow3D.ClearExternalGuidance();

            if (debugLogs)
                Debug.Log("[ARRouteFollower] Debug replay finished. Revin la destinația finală.");

            return;
        }

        next = routePoints[currentIndex];
        distanceMeters = EstimateMeters(debugUserMap01, next);

        float bearing = BearingFromMap01(debugUserMap01, next);

        FallbackHeading = bearing;

        arrow3D.SetExternalGuidance(
            bearing,
            distanceMeters,
            BuildRouteStatusText()
        );
    }

    [ContextMenu("Restart Debug Replay")]
    public void RestartDebugReplay()
    {
        debugReplayInitialized = false;
        InitDebugReplay();
    }
#endif

    Vector2 GeoToMap01(double lat, double lon)
    {
        const double metersPerDegLat = 111320.0;
        double metersPerDegLon = 111320.0 * Math.Cos(calibration.originLat * Mathf.Deg2Rad);

        double east = (lon - calibration.originLon) * metersPerDegLon;
        double north = (lat - calibration.originLat) * metersPerDegLat;

        float x01 = (float)(calibration.axEast * east + calibration.axNorth * north + calibration.axConst);
        float y01 = (float)(calibration.ayEast * east + calibration.ayNorth * north + calibration.ayConst);

        return new Vector2(x01, y01);
    }

    float EstimateMeters(Vector2 fromMap01, Vector2 toMap01)
    {
        double dx = toMap01.x - fromMap01.x;
        double dy = toMap01.y - fromMap01.y;

        double det = calibration.axEast * calibration.ayNorth - calibration.axNorth * calibration.ayEast;
        if (Math.Abs(det) < 1e-12)
            return 0f;

        double east = (dx * calibration.ayNorth - dy * calibration.axNorth) / det;
        double north = (dy * calibration.axEast - dx * calibration.ayEast) / det;

        return (float)Math.Sqrt(east * east + north * north);
    }

    float BearingFromMap01(Vector2 fromMap01, Vector2 toMap01)
    {
        double dx = toMap01.x - fromMap01.x;
        double dy = toMap01.y - fromMap01.y;

        double det = calibration.axEast * calibration.ayNorth - calibration.axNorth * calibration.ayEast;
        if (Math.Abs(det) < 1e-12)
            return 0f;

        double east = (dx * calibration.ayNorth - dy * calibration.axNorth) / det;
        double north = (dy * calibration.axEast - dx * calibration.ayEast) / det;

        float bearing = Mathf.Atan2((float)east, (float)north) * Mathf.Rad2Deg;
        if (bearing < 0f) bearing += 360f;

        return bearing;
    }

    void TryAdvanceRoute(Vector2 userMap01)
    {
        while (currentIndex < routePoints.Count)
        {
            if (Time.time < nextAdvanceAllowedTime)
                break;

            float metersToPoint = EstimateMeters(userMap01, routePoints[currentIndex]);
            float threshold = GetAdvanceThresholdForIndex(currentIndex);

            if (metersToPoint <= threshold)
            {
                currentIndex++;
                nextAdvanceAllowedTime = Time.time + waypointAdvanceCooldown;
            }
            else
            {
                break;
            }
        }
    }

    float GetAdvanceThresholdForIndex(int index)
    {
        bool isFinalRoutePoint = index >= routePoints.Count - 1;

        float fallback = Mathf.Max(0.5f, advanceThresholdMeters);
        float configured = isFinalRoutePoint
            ? finalRoutePointAdvanceThresholdMeters
            : intermediateAdvanceThresholdMeters;

        return configured > 0f ? configured : fallback;
    }

    void TryResyncForward(Vector2 userMap01)
    {
        if (!enableForwardResync) return;
        if (routePoints == null || routePoints.Count == 0) return;
        if (currentIndex < 0 || currentIndex >= routePoints.Count) return;
        if (Time.time < nextAdvanceAllowedTime) return;

        int from = currentIndex;
        int to = Mathf.Min(routePoints.Count - 1, currentIndex + Mathf.Max(1, resyncLookaheadPoints));

        float currentDist = EstimateMeters(userMap01, routePoints[currentIndex]);

        int bestIndex = currentIndex;
        float bestDist = currentDist;

        for (int i = from + 1; i <= to; i++)
        {
            float d = EstimateMeters(userMap01, routePoints[i]);

            if (d < bestDist)
            {
                bestDist = d;
                bestIndex = i;
            }
        }

        bool foundCloseForwardPoint =
            bestIndex > currentIndex &&
            bestDist <= resyncSnapDistanceMeters &&
            bestDist + resyncAdvantageMeters < currentDist;

        bool appearsWaypointWasPassed =
            enablePassedWaypointSkip &&
            bestIndex > currentIndex &&
            bestDist <= passedWaypointMaxNextDistanceMeters &&
            bestDist + passedWaypointAdvantageMeters < currentDist;

        if (foundCloseForwardPoint || appearsWaypointWasPassed)
        {
            if (debugLogs)
            {
                string reason = foundCloseForwardPoint ? "close-forward" : "passed-waypoint";
                Debug.Log(
                    $"[ARRouteFollower] Resync forward ({reason}): {currentIndex} -> {bestIndex} " +
                    $"(currentDist={currentDist:F1}m, bestDist={bestDist:F1}m)");
            }

            currentIndex = bestIndex;
            nextAdvanceAllowedTime = Time.time + waypointAdvanceCooldown * 0.5f;
        }
    }

    string BuildRouteStatusText()
    {
        bool onFinalPart = currentIndex >= Mathf.Max(0, routePoints.Count - finalSegmentCount);

        if (showRouteProgressInStatus)
        {
            return onFinalPart
                ? $"{ARTexts.LastSegment} ({currentIndex + 1}/{routePoints.Count})"
                : $"{ARTexts.FollowRoute} ({currentIndex + 1}/{routePoints.Count})";
        }

        return onFinalPart ? ARTexts.LastSegment : ARTexts.FollowRoute;
    }

    public bool IsDebugRouteReplayActive
    {
        get
        {
#if UNITY_EDITOR
        return useDebugRouteReplay;
#else
            return false;
#endif
        }
    }
}
