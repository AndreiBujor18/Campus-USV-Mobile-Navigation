using UnityEngine;
using TMPro;
using UnityEngine.XR.ARFoundation;

public class Arrow3D : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] Transform arCam;
    [SerializeField] TMP_Text destinationTitleLabel;
    [SerializeField] TMP_Text statusLabel;
    [SerializeField] TMP_Text distanceLabel;
    [SerializeField] TMP_Text debugLabel;   // optional
    [SerializeField] TMP_Text coordsLabel;  // optional

    [Header("Target (lat/lon)")]
    [SerializeField] double destLat;
    [SerializeField] double destLon;

    [Header("Placement & Feel")]
    [SerializeField] float distance = 1.6f;
    [SerializeField] float heightOffset = -0.2f;
    [SerializeField] float smooth = 6f; //8f
    [SerializeField] float rotationOffset = 0f;

    [Header("Arrival settings")]
    [SerializeField] float arrivalThresholdMeters = 8f;
    [SerializeField] float maxAccuracyMeters = 15f;
    [SerializeField] float maxDynamicArrivalRadiusMeters = 11f;
    [SerializeField] float arrivalHoldSeconds = 0.8f;

    [SerializeField] float headingLerp = 0.12f; //0.2f

    [SerializeField] ArrivedPanelController arrivedPanelController;
    [SerializeField] GameObject bottomInfoCard;

    double lastLat, lastLon;
    float lastAcc;
    float filteredHeading;
    float smoothedYaw;

    bool hasArrived = false;
    float insideTimer = 0f;

    public float DebugDist { get; private set; }
    public float DebugRadius { get; private set; }
    public float DebugTimer { get; private set; }
    public float DebugBearing { get; private set; }
    public float DebugDelta { get; private set; }

    bool useExternalGuidance = false;
    float externalBearing;
    float externalDistanceMeters;
    string externalStatusText;

    void Start()
    {
        if (DestinationStore.HasValue)
        {
            destLat = DestinationStore.Lat;
            destLon = DestinationStore.Lon;
        }

        if (!arCam)
            arCam = Camera.main ? Camera.main.transform : null;

        Input.compass.enabled = true;

        if (arrivedPanelController)
            arrivedPanelController.HideInstant();

        hasArrived = false;
        insideTimer = 0f;

        if (destinationTitleLabel)
        {
            string finalTitle = !string.IsNullOrWhiteSpace(DestinationStore.DisplayName)
                ? DestinationStore.DisplayName
                : ARTexts.MainEntrance;

            destinationTitleLabel.text = finalTitle;
        }

        UpdateStatus(null);
    }

    public void OnLocation(double lat, double lon, float acc, float heading)
    {
        if (acc > 0 && acc < 500f)
        {
            lastLat = lat;
            lastLon = lon;
            lastAcc = acc;
        }

        if (heading > 0)
            filteredHeading = Mathf.LerpAngle(filteredHeading, heading, headingLerp);
    }

    void LateUpdate()
    {
        if (!arCam)
            arCam = Camera.main ? Camera.main.transform : null;

        float h = Input.compass.trueHeading > 0f
            ? Input.compass.trueHeading
            : Input.compass.magneticHeading;

        if (h > 0f)
            filteredHeading = Mathf.LerpAngle(filteredHeading, h, headingLerp);

        if (Input.location.status == LocationServiceStatus.Running && Time.frameCount % 10 == 0)
        {
            var d = Input.location.lastData;
            if (d.horizontalAccuracy > 0f && d.horizontalAccuracy < 500f)
            {
                lastLat = d.latitude;
                lastLon = d.longitude;
                lastAcc = d.horizontalAccuracy;
            }
        }

        if (coordsLabel)
        {
            if (lastLat != 0 || lastLon != 0)
                coordsLabel.text = $"Lat: {lastLat:F6}\nLon: {lastLon:F6}\nAcc: {lastAcc:F0} m";
            else
                coordsLabel.text = "GPS: waiting fix…";
        }

        bool hasRealFix = !(lastLat == 0 && lastLon == 0);

        if (!arCam)
        {
            if (distanceLabel)
                distanceLabel.text = "--";

            UpdateStatus(null);
            return;
        }

        if (!useExternalGuidance && !hasRealFix)
        {
            if (distanceLabel)
                distanceLabel.text = "--";

            UpdateStatus(null);
            return;
        }

        Vector3 fwdXZ = Vector3.ProjectOnPlane(arCam.forward, Vector3.up).normalized;
        Vector3 targetPos = arCam.position + fwdXZ * distance + Vector3.up * heightOffset;
        transform.position = Vector3.Lerp(transform.position, targetPos, smooth * Time.deltaTime);

        float brg;
        double dist;

        if (useExternalGuidance)
        {
            brg = externalBearing;
            dist = externalDistanceMeters;
        }
        else
        {
            brg = GeoUtils.Bearing(lastLat, lastLon, destLat, destLon);
            dist = GeoUtils.HaversineMeters(lastLat, lastLon, destLat, destLon);
        }

        float effectiveHeading = filteredHeading;

        bool hasCompassHeading =
            (Input.compass.trueHeading > 0f || Input.compass.magneticHeading > 0f);

        if (!hasCompassHeading && useExternalGuidance)
        {
            // în editor / debug replay nu avem heading real,
            // deci considerăm că utilizatorul e orientat pe direcția traseului
            effectiveHeading = externalBearing;
        }

        float delta = Mathf.DeltaAngle(effectiveHeading, brg);

        DebugBearing = brg;
        DebugDelta = delta;

        float camYaw = arCam.eulerAngles.y;
        float targetYaw = camYaw + delta + rotationOffset;
        smoothedYaw = Mathf.LerpAngle(smoothedYaw, targetYaw, smooth * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0f, smoothedYaw, 0f);

        float dynamicRadius = BuildDynamicArrivalRadius();

        DebugDist = (float)dist;
        DebugRadius = dynamicRadius;
        DebugTimer = insideTimer;

        if (distanceLabel)
        {
            if (dist < 20.0)
                distanceLabel.text = $"{dist:F1} m";
            else if (dist < 1000.0)
                distanceLabel.text = $"{dist:F0} m";
            else
                distanceLabel.text = $"{dist / 1000.0:F2} km";
        }

        if (debugLabel)
        {
            string mode = useExternalGuidance ? "ROUTE" : "FINAL";
            debugLabel.text = $"[{mode}] head={filteredHeading:F0}° brg={brg:F0}° Δ={delta:F0}°";
        }

        UpdateStatus(dist);

        if (!hasArrived && !useExternalGuidance)
        {
            bool confident = (lastAcc > 0f && lastAcc <= maxAccuracyMeters);

            if (dist <= dynamicRadius && confident)
                insideTimer += Time.deltaTime;
            else
                insideTimer = Mathf.Max(0f, insideTimer - Time.deltaTime * 0.5f);

            if (insideTimer >= arrivalHoldSeconds)
            {
                hasArrived = true;
                Handheld.Vibrate();

                if (bottomInfoCard)
                    bottomInfoCard.SetActive(false);

                if (arrivedPanelController)
                    arrivedPanelController.Show();

                UpdateStatus(dist);

                if (debugLabel)
                    debugLabel.text += ARTexts.ArrivedDebug;
            }
        }
    }


    float BuildDynamicArrivalRadius()
    {
        float minRadius = Mathf.Max(0.5f, arrivalThresholdMeters);
        float maxRadius = Mathf.Max(minRadius, maxDynamicArrivalRadiusMeters);

        if (lastAcc <= 0f)
            return minRadius;

        return Mathf.Clamp(Mathf.Max(minRadius, lastAcc), minRadius, maxRadius);
    }

    void UpdateStatus(double? distMeters)
    {
        if (statusLabel == null)
            return;

        if (useExternalGuidance)
        {
            statusLabel.text = string.IsNullOrWhiteSpace(externalStatusText)
                ? ARTexts.FollowRoute
                : externalStatusText;
            return;
        }

        if (hasArrived)
        {
            statusLabel.text = ARTexts.Arrived;
            return;
        }

        if (Input.location.status != LocationServiceStatus.Running || (lastLat == 0 && lastLon == 0))
        {
            statusLabel.text = ARTexts.SearchingGps;
            return;
        }

        if (lastAcc <= 0f || lastAcc > maxAccuracyMeters)
        {
            statusLabel.text = ARTexts.LowGpsAccuracy(lastAcc);
            return;
        }

#if UNITY_EDITOR
        if (distMeters.HasValue)
        {
            if (distMeters.Value < 15f)
                statusLabel.text = ARTexts.ApproachingDestination;
            else
                statusLabel.text = ARTexts.FollowArrow;
        }
        else
        {
            statusLabel.text = ARTexts.FollowArrow;
        }
        return;
#endif

        if (ARSession.state == ARSessionState.None ||
            ARSession.state == ARSessionState.CheckingAvailability ||
            ARSession.state == ARSessionState.Installing ||
            ARSession.state == ARSessionState.NeedsInstall ||
            ARSession.state == ARSessionState.Ready ||
            ARSession.state == ARSessionState.SessionInitializing)
        {
            statusLabel.text = ARTexts.InitializingAR;
            return;
        }

        if (distMeters.HasValue)
        {
            if (distMeters.Value < 15f)
                statusLabel.text = ARTexts.ApproachingDestination;
            else
                statusLabel.text = ARTexts.FollowArrow;
        }
        else
        {
            statusLabel.text = ARTexts.FollowArrow;
        }
    }

    public void HideArrivedPanel()
    {
        if (arrivedPanelController)
            arrivedPanelController.Hide();

        if (bottomInfoCard)
            bottomInfoCard.SetActive(true);
    }

    public void SetExternalGuidance(float bearing, float distanceMeters, string statusText = null)
    {
        useExternalGuidance = true;
        externalBearing = bearing;
        externalDistanceMeters = distanceMeters;
        externalStatusText = statusText;

        //Debug.Log($"[Arrow3D] External guidance ON brg={bearing:F1} dist={distanceMeters:F1} text={statusText}");
    }

    public void ClearExternalGuidance()
    {
        useExternalGuidance = false;
        externalStatusText = null;

        //Debug.Log("[Arrow3D] External guidance OFF");
    }
}