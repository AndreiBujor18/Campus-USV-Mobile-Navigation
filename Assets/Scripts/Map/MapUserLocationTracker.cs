using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Android;

[Serializable]
public class MapGeoReference
{
    public string name;
    public float lat;
    public float lon;
    public Vector2 map01;
}

public class MapUserLocationTracker : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] RectTransform mapRect;
    [SerializeField] RectTransform userMarkerRect;
    [SerializeField] CanvasGroup userMarkerCanvasGroup;

    [Header("Calibration (main campus only)")]
    [SerializeField] MapGeoReference[] references;

    [Header("Tracking")]
    [SerializeField] float markerLerpSpeed = 10f;
    [SerializeField] bool clampInsideMap = true;

    [Header("Debug")]
    [SerializeField] bool useDebugLocation = false;
    [SerializeField] float debugLat = 47.641200f;
    [SerializeField] float debugLon = 26.245445f;

    bool hasCalibration = false;
    bool hasFix = false;
    double lastTimestamp = -1;

    Vector2 targetAnchoredPos;

    double originLat;
    double originLon;

    double axEast, axNorth, axConst;
    double ayEast, ayNorth, ayConst;

    public bool HasFix => hasFix;
    public Vector2 CurrentMap01 { get; private set; }

    void Start()
    {
        if (userMarkerCanvasGroup != null)
        {
            userMarkerCanvasGroup.alpha = 0f;
            userMarkerCanvasGroup.interactable = false;
            userMarkerCanvasGroup.blocksRaycasts = false;
        }

        hasCalibration = BuildCalibration();

        if (!hasCalibration)
        {
            Debug.LogWarning("[MapUserLocationTracker] Nu am suficiente puncte de referință pentru calibrare.");
            return;
        }

        StartCoroutine(InitLocation());
    }

    IEnumerator InitLocation()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Permission.RequestUserPermission(Permission.FineLocation);

            float t = 0f;
            while (!Permission.HasUserAuthorizedPermission(Permission.FineLocation) && t < 8f)
            {
                t += Time.deltaTime;
                yield return null;
            }
        }

        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Debug.LogWarning("[MapUserLocationTracker] Permisiunea de locație a fost refuzată.");
            yield break;
        }
#endif

        if (!Input.location.isEnabledByUser)
        {
            Debug.LogWarning("[MapUserLocationTracker] GPS-ul este oprit la nivel de sistem.");
            yield break;
        }

        Input.location.Start(1f, 0.5f);

        int maxWait = 20;
        while (Input.location.status == LocationServiceStatus.Initializing && maxWait-- > 0)
        {
            yield return new WaitForSeconds(1f);
        }

        if (Input.location.status != LocationServiceStatus.Running)
        {
            Debug.LogWarning("[MapUserLocationTracker] Nu s-a putut porni serviciul de locație.");
            yield break;
        }

        //Debug.Log("[MapUserLocationTracker] Locația a pornit.");
    }

    void Update()
    {
        if (!hasCalibration) return;

#if UNITY_EDITOR
        if (useDebugLocation)
        {
            UpdateMarkerFromGeo(debugLat, debugLon);
            hasFix = true;
        }
        else
#endif
        if (Input.location.status == LocationServiceStatus.Running)
        {
            var d = Input.location.lastData;

            if (Math.Abs(d.timestamp - lastTimestamp) > double.Epsilon)
            {
                lastTimestamp = d.timestamp;
                UpdateMarkerFromGeo(d.latitude, d.longitude);
            }
        }

        if (hasFix && userMarkerRect != null)
        {
            userMarkerRect.anchoredPosition = Vector2.Lerp(
                userMarkerRect.anchoredPosition,
                targetAnchoredPos,
                Time.deltaTime * markerLerpSpeed
            );
        }

        if (userMarkerCanvasGroup != null)
        {
            float targetAlpha = hasFix ? 1f : 0f;
            userMarkerCanvasGroup.alpha = Mathf.Lerp(
                userMarkerCanvasGroup.alpha,
                targetAlpha,
                Time.deltaTime * 8f
            );
        }
    }

    void UpdateMarkerFromGeo(float lat, float lon)
    {
        GeoToLocalMeters(lat, lon, out double east, out double north);

        float x01 = (float)(axEast * east + axNorth * north + axConst);
        float y01 = (float)(ayEast * east + ayNorth * north + ayConst);

        if (clampInsideMap)
        {
            x01 = Mathf.Clamp01(x01);
            y01 = Mathf.Clamp01(y01);
        }

        CurrentMap01 = new Vector2(x01, y01);
        targetAnchoredPos = Map01ToAnchored(x01, y01);
        hasFix = true;
    }

    Vector2 Map01ToAnchored(float x01, float y01)
    {
        float x = (x01 - 0.5f) * mapRect.rect.width;
        float y = (y01 - 0.5f) * mapRect.rect.height;
        return new Vector2(x, y);
    }

    void GeoToLocalMeters(double lat, double lon, out double east, out double north)
    {
        const double metersPerDegLat = 111320.0;
        double metersPerDegLon = 111320.0 * Math.Cos(originLat * Mathf.Deg2Rad);

        east = (lon - originLon) * metersPerDegLon;
        north = (lat - originLat) * metersPerDegLat;
    }

    bool BuildCalibration()
    {
        if (references == null || references.Length < 3)
            return false;

        int count = 0;
        double sumLat = 0.0;
        double sumLon = 0.0;

        foreach (var r in references)
        {
            if (r == null) continue;
            sumLat += r.lat;
            sumLon += r.lon;
            count++;
        }

        if (count < 3) return false;

        originLat = sumLat / count;
        originLon = sumLon / count;

        double[,] A = new double[3, 3];
        double[] Bx = new double[3];
        double[] By = new double[3];

        foreach (var r in references)
        {
            if (r == null) continue;

            GeoToLocalMeters(r.lat, r.lon, out double east, out double north);

            double x = r.map01.x;
            double y = r.map01.y;

            A[0, 0] += east * east;
            A[0, 1] += east * north;
            A[0, 2] += east;

            A[1, 0] += east * north;
            A[1, 1] += north * north;
            A[1, 2] += north;

            A[2, 0] += east;
            A[2, 1] += north;
            A[2, 2] += 1.0;

            Bx[0] += east * x;
            Bx[1] += north * x;
            Bx[2] += x;

            By[0] += east * y;
            By[1] += north * y;
            By[2] += y;
        }

        if (!Solve3x3(A, Bx, out double[] solX)) return false;
        if (!Solve3x3(A, By, out double[] solY)) return false;

        axEast = solX[0];
        axNorth = solX[1];
        axConst = solX[2];

        ayEast = solY[0];
        ayNorth = solY[1];
        ayConst = solY[2];

        //Debug.Log("[MapUserLocationTracker] Calibrare construită cu succes.");
        return true;
    }

    bool Solve3x3(double[,] A, double[] B, out double[] result)
    {
        result = new double[3];

        double[,] m = new double[3, 4]
        {
        { A[0,0], A[0,1], A[0,2], B[0] },
        { A[1,0], A[1,1], A[1,2], B[1] },
        { A[2,0], A[2,1], A[2,2], B[2] }
        };

        for (int col = 0; col < 3; col++)
        {
            int pivot = col;

            for (int row = col + 1; row < 3; row++)
            {
                if (Math.Abs(m[row, col]) > Math.Abs(m[pivot, col]))
                    pivot = row;
            }

            if (Math.Abs(m[pivot, col]) < 1e-12)
                return false;

            if (pivot != col)
            {
                for (int k = 0; k < 4; k++)
                {
                    double tmp = m[col, k];
                    m[col, k] = m[pivot, k];
                    m[pivot, k] = tmp;
                }
            }

            double div = m[col, col];
            for (int k = col; k < 4; k++)
                m[col, k] /= div;

            for (int row = 0; row < 3; row++)
            {
                if (row == col) continue;

                double factor = m[row, col];
                for (int k = col; k < 4; k++)
                    m[row, k] -= factor * m[col, k];
            }
        }

        result[0] = m[0, 3];
        result[1] = m[1, 3];
        result[2] = m[2, 3];
        return true;
    }

    public bool TryGetCalibrationSnapshot(out MapCalibrationSnapshot snapshot)
    {
        snapshot = null;

        if (!hasCalibration)
            return false;

        snapshot = new MapCalibrationSnapshot
        {
            originLat = originLat,
            originLon = originLon,
            axEast = axEast,
            axNorth = axNorth,
            axConst = axConst,
            ayEast = ayEast,
            ayNorth = ayNorth,
            ayConst = ayConst
        };

        return true;
    }
}