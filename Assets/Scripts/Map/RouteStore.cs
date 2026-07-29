using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MapCalibrationSnapshot
{
    public double originLat;
    public double originLon;

    public double axEast;
    public double axNorth;
    public double axConst;

    public double ayEast;
    public double ayNorth;
    public double ayConst;
}

public static class RouteStore
{
    static readonly List<Vector2> points = new();

    public static IReadOnlyList<Vector2> Points => points;
    public static bool HasRoute => points.Count > 0 && Calibration != null;

    public static MapCalibrationSnapshot Calibration { get; private set; }

    public static void SetRoute(IReadOnlyList<Vector2> routePoints, MapCalibrationSnapshot calibration)
    {
        points.Clear();

        if (routePoints != null)
        {
            for (int i = 0; i < routePoints.Count; i++)
                points.Add(routePoints[i]);
        }

        Calibration = calibration;
    }

    public static void Clear()
    {
        points.Clear();
        Calibration = null;
    }
}