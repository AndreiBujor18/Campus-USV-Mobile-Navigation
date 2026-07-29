using System;
using System.Collections.Generic;
using UnityEngine;

public class ARRouteBreadcrumbs : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] Transform arCam;
    [SerializeField] ARRouteFollower routeFollower;
    [SerializeField] Transform breadcrumbPrefab;
    [SerializeField] Transform breadcrumbsRoot;

    [Header("Look & Feel")]
    [SerializeField] int maxBreadcrumbs = 14;
    [SerializeField] float breadcrumbSpacingMeters = 1.8f;
    [SerializeField] float breadcrumbHeight = -0.45f;
    [SerializeField] float maxRenderDistanceMeters = 22f;
    [SerializeField] float lateralClampMeters = 6f;
    [SerializeField] float smooth = 10f;

    [SerializeField] float firstBreadcrumbOffsetMeters = 2.4f;

    [Header("Visibility Filters")]
    [SerializeField] float minBreadcrumbDistanceMeters = 2.2f;
    [SerializeField] float minForwardMeters = 0.7f;
    [SerializeField] float maxOffAxisAngle = 78f;

    [Header("Heading Stability")]
    [SerializeField] bool smoothHeading = true;
    [SerializeField] float headingDeadzoneDegrees = 2.5f;
    [SerializeField] float headingSmoothSpeed = 6f;

    [Header("Debug Replay Visual Polish")]
    [SerializeField] bool polishDebugReplayBreadcrumbs = true;
    [SerializeField] bool debugReplayUseArrowHeading = true;
    [SerializeField] float debugReplayLateralClampMeters = 1.0f;
    [SerializeField] bool debugReplayOnlyCurrentSegment = false;

    readonly List<Transform> pool = new();

    MapCalibrationSnapshot calibration;
    bool hasSmoothedHeading = false;
    float smoothedHeading;

    void Start()
    {
        if (!arCam)
            arCam = Camera.main ? Camera.main.transform : null;

        if (!routeFollower)
            routeFollower = FindFirstObjectByType<ARRouteFollower>();

        calibration = RouteStore.Calibration;

        EnsurePool();
        HideAll();
    }

    void LateUpdate()
    {
        if (!arCam)
            arCam = Camera.main ? Camera.main.transform : null;

        if (!arCam || !routeFollower || !routeFollower.HasActiveRoute || !routeFollower.HasUserMap01 || breadcrumbPrefab == null)
        {
            HideAll();
            return;
        }

        if (calibration == null)
            calibration = RouteStore.Calibration;

        if (calibration == null)
        {
            HideAll();
            return;
        }

        EnsurePool();

        Vector2 userMap01 = routeFollower.CurrentUserMap01;
        float currentHeading = GetCurrentHeading();

        bool isDebugReplay = routeFollower != null && routeFollower.IsDebugRouteReplayActive;

        if (isDebugReplay && polishDebugReplayBreadcrumbs && debugReplayUseArrowHeading)
        {
            currentHeading = routeFollower.FallbackHeading;
        }

        List<Vector2> dots = BuildDotsAhead(
    userMap01,
    routeFollower.RoutePoints,
    routeFollower.CurrentRouteIndex,
    maxBreadcrumbs,
    breadcrumbSpacingMeters,
    isDebugReplay && polishDebugReplayBreadcrumbs && debugReplayOnlyCurrentSegment
);

        if (dots.Count == 0)
        {
            HideAll();
            return;
        }

        Vector3 flatForward = Vector3.ProjectOnPlane(arCam.forward, Vector3.up).normalized;
        if (flatForward.sqrMagnitude < 0.0001f)
            flatForward = arCam.forward.normalized;

        Vector3 flatRight = Vector3.Cross(Vector3.up, flatForward).normalized;

        int visible = 0;

        for (int i = 0; i < dots.Count && visible < pool.Count; i++)
        {
            Vector2 p = dots[i];

            float bearing = BearingFromMap01(userMap01, p);
            float dist = EstimateMeters(userMap01, p);

            if (dist < minBreadcrumbDistanceMeters)
                continue;

            if (dist > maxRenderDistanceMeters)
                continue;

            float relDeg = Mathf.DeltaAngle(currentHeading, bearing);
            float absRelDeg = Mathf.Abs(relDeg);

            if (absRelDeg > maxOffAxisAngle)
                continue;

            float relRad = relDeg * Mathf.Deg2Rad;

            float x = Mathf.Sin(relRad) * dist;
            float z = Mathf.Cos(relRad) * dist;

            if (Mathf.Abs(x) < 0.2f && z < 2.8f)
                continue;

            if (z < minForwardMeters)
                continue;

            float activeLateralClamp = lateralClampMeters;

            if (isDebugReplay && polishDebugReplayBreadcrumbs)
            {
                activeLateralClamp = Mathf.Min(lateralClampMeters, debugReplayLateralClampMeters);
            }

            x = Mathf.Clamp(x, -activeLateralClamp, activeLateralClamp);

            Vector3 targetPos =
                arCam.position +
                flatRight * x +
                flatForward * z +
                Vector3.up * breadcrumbHeight;

            Transform t = pool[visible];
            bool wasInactive = !t.gameObject.activeSelf;
            t.gameObject.SetActive(true);

            if (wasInactive)
                t.position = targetPos;
            else
                t.position = Vector3.Lerp(t.position, targetPos, Time.deltaTime * smooth);

            Vector3 lookDir = Vector3.ProjectOnPlane(targetPos - arCam.position, Vector3.up);
            if (lookDir.sqrMagnitude > 0.0001f)
                t.rotation = Quaternion.LookRotation(lookDir.normalized, Vector3.up);

            visible++;
        }

        for (int i = visible; i < pool.Count; i++)
        {
            if (pool[i] != null)
                pool[i].gameObject.SetActive(false);
        }
    }

    float GetCurrentHeading()
    {
        float h = Input.compass.trueHeading > 0f
            ? Input.compass.trueHeading
            : Input.compass.magneticHeading;

        if (h <= 0f)
            h = routeFollower != null ? routeFollower.FallbackHeading : 0f;

        if (!smoothHeading)
            return h;

        if (!hasSmoothedHeading)
        {
            smoothedHeading = h;
            hasSmoothedHeading = true;
            return smoothedHeading;
        }

        float delta = Mathf.DeltaAngle(smoothedHeading, h);
        if (Mathf.Abs(delta) <= headingDeadzoneDegrees)
            return smoothedHeading;

        float t = 1f - Mathf.Exp(-Mathf.Max(0.01f, headingSmoothSpeed) * Time.deltaTime);
        smoothedHeading = Mathf.LerpAngle(smoothedHeading, h, t);

        return smoothedHeading;
    }

    void EnsurePool()
    {
        if (breadcrumbPrefab == null)
            return;

        while (pool.Count < maxBreadcrumbs)
        {
            Transform t = Instantiate(
                breadcrumbPrefab,
                breadcrumbsRoot != null ? breadcrumbsRoot : transform
            );

            t.gameObject.SetActive(false);
            pool.Add(t);
        }
    }

    void HideAll()
    {
        for (int i = 0; i < pool.Count; i++)
        {
            if (pool[i] != null)
                pool[i].gameObject.SetActive(false);
        }
    }

    List<Vector2> BuildDotsAhead(
    Vector2 userMap01,
    IReadOnlyList<Vector2> routePoints,
    int startIndex,
    int maxDots,
    float spacingMeters,
    bool onlyCurrentSegment
)

    {
        List<Vector2> result = new();

        if (routePoints == null || routePoints.Count == 0)
            return result;

        Vector2 cursor = userMap01;
        int dotsLeft = maxDots;
        bool firstSegment = true;

        for (int i = Mathf.Clamp(startIndex, 0, routePoints.Count - 1); i < routePoints.Count && dotsLeft > 0; i++)
        {
            Vector2 target = routePoints[i];
            float segLen = EstimateMeters(cursor, target);

            if (segLen < 0.001f)
            {
                cursor = target;
                continue;
            }

            int count = Mathf.Max(1, Mathf.FloorToInt(segLen / spacingMeters));

            for (int k = 1; k <= count && dotsLeft > 0; k++)
            {
                float metersAlong;

                if (firstSegment && k == 1)
                    metersAlong = Mathf.Min(firstBreadcrumbOffsetMeters, segLen);
                else
                    metersAlong = Mathf.Min(k * spacingMeters, segLen);

                float t = segLen <= 0.001f ? 1f : metersAlong / segLen;
                result.Add(Vector2.Lerp(cursor, target, t));
                dotsLeft--;
            }

            firstSegment = false;
            cursor = target;

            if (onlyCurrentSegment)
                break;
        }

        return result;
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
}
