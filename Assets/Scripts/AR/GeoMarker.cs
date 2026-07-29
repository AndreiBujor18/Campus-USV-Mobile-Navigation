using UnityEngine;
using TMPro;
// (opțional) dacă vrei și plane snap cu collider: using UnityEngine.XR.ARFoundation;

public class GeoMarker : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] Transform arCam;              // tragi AR Camera aici
    [SerializeField] GameObject markerPrefab;      // LollipopMarker.prefab
    [SerializeField] TMP_Text debugLabel;          // opțional

    [Header("Target (lat/lon)")]
    [SerializeField] double destLat;
    [SerializeField] double destLon;

    [Header("Placement & Feel")]
    [SerializeField] float heightOffset = -0.2f;   // puțin sub ochi
    [SerializeField] bool billboard = true;        // să „privească” mereu camera
    [SerializeField] bool scaleWithDistance = true;
    [SerializeField] float minScale = 0.6f;
    [SerializeField] float maxScale = 2.5f;
    [SerializeField] float smooth = 8f;

    GameObject marker;
    double lastLat, lastLon;
    float lastHeading;


    bool originSet = false;
    double originLat, originLon;
    Vector3 originWorldPos;
    float northYaw; // maparea Nordului pe axa Z a lumii Unity (o singură dată)

    void TryInitOrigin()
    {
        if (originSet || arCam == null) return;
        if (Input.location.status != LocationServiceStatus.Running) return;

        var d = Input.location.lastData;
        // așteaptă un fix rezonabil și un heading valid
        if (d.horizontalAccuracy > 0 && d.horizontalAccuracy <= 20f)
        {
            float heading = Input.compass.trueHeading > 0 ? Input.compass.trueHeading
                                                          : Input.compass.magneticHeading;
            if (heading > 0f)
            {
                originSet = true;
                originLat = d.latitude;
                originLon = d.longitude;
                originWorldPos = arCam.position;
                // „îngheață” orientarea: cum se mapează Nordul geografic în lumea AR
                northYaw = arCam.eulerAngles.y - heading;
                // opțional: Debug.Log($"Origin set @ {originLat},{originLon}  northYaw={northYaw:F1}");
            }
        }
    }


    void Start()
    {
        if (RouteStore.HasRoute)
        {
            Debug.Log("GeoMarker: disabled because route breadcrumbs are active.");
            gameObject.SetActive(false);
            return;
        }

        if (!arCam) arCam = Camera.main ? Camera.main.transform : null;
        if (DestinationStore.HasValue)
        {
            destLat = DestinationStore.Lat;
            destLon = DestinationStore.Lon;
        }

        Input.compass.enabled = true;

        if (markerPrefab)
        {
            marker = Instantiate(markerPrefab);
            marker.transform.localScale = Vector3.one;
        }
        else
        {
            Debug.LogWarning("GeoMarker: markerPrefab lipsă.");
        }
    }

    // primește update-uri de la LocationReader (prin AppWiring)
    public void OnLocation(double lat, double lon, float acc, float heading)
    {
        if (acc > 0 && acc < 500f) { lastLat = lat; lastLon = lon; }
        if (heading > 0) lastHeading = heading;
    }

    void LateUpdate()
    {
        TryInitOrigin();
        if (!originSet) return; // așteaptă până se setează originea o dată


        if (!marker || !arCam || (lastLat == 0 && lastLon == 0)) return;

        /*
        // 1) Offset geografic în METRI (E, N)
        double metersNorth = (destLat - lastLat) * 111320.0;
        double metersEast = (destLon - lastLon) * 111320.0 * Mathf.Cos((float)lastLat * Mathf.Deg2Rad);

        // 2) Transformă în spațiul Unity folosind yaw-ul camerei și heading-ul busolei
        //    (arCam.yaw - heading) = rotația care mapează "Nordul geografic" pe "Z+ mondial"
        float yawFromNorth = arCam.eulerAngles.y - lastHeading;
        Vector3 geoOffset = new Vector3((float)metersEast, 0f, (float)metersNorth); // X=Est, Z=Nord
        Vector3 worldOffset = Quaternion.Euler(0f, yawFromNorth, 0f) * geoOffset;

        // 3) Poziție: relativ la cameră, la înălțime confortabilă
        Vector3 targetPos = arCam.position + worldOffset;
        targetPos.y = arCam.position.y + heightOffset;

        marker.transform.position = Vector3.Lerp(marker.transform.position, targetPos, smooth * Time.deltaTime);

        // 4) Opțional: billboard
        if (billboard)
            marker.transform.rotation = Quaternion.LookRotation(marker.transform.position - arCam.position, Vector3.up);

        // 5) Opțional: scalare cu distanța (să fie vizibilă de departe)
        float dist = worldOffset.magnitude;
        if (scaleWithDistance)
        {
            float s = Mathf.Clamp(dist / 4f, minScale, maxScale);
            marker.transform.localScale = Vector3.Lerp(marker.transform.localScale, Vector3.one * s, smooth * Time.deltaTime);
        }

        if (debugLabel)
            debugLabel.text = $"Marker ≈ {dist:F1} m";
        */
        // offset-ul geografic de la ORIGINĂ la ȚINTĂ, în METRI (E, N)
        double metersNorth = (destLat - originLat) * 111320.0;
        double metersEast = (destLon - originLon) * 111320.0 * Mathf.Cos((float)originLat * Mathf.Deg2Rad);

        // transformă din (Est, Nord) în (X, Z) al lumii Unity folosind northYaw „înghețat”
        Vector3 geoOffset = new Vector3((float)metersEast, 0f, (float)metersNorth); // X=E, Z=N
        Vector3 worldOffset = Quaternion.Euler(0f, northYaw, 0f) * geoOffset;

        // poziția „statică” în lume: relativ la poziția camerei la momentul originii
        Vector3 targetPos = originWorldPos + worldOffset;
        // (opțional) înălțime confort: puțin sub nivelul ochilor
        targetPos.y = originWorldPos.y + heightOffset;

        marker.transform.position = Vector3.Lerp(marker.transform.position, targetPos, smooth * Time.deltaTime);

        // billboard/scalare (poți păstra exact cum aveai)
        if (billboard)
            marker.transform.rotation = Quaternion.LookRotation(marker.transform.position - arCam.position, Vector3.up);

        if (scaleWithDistance)
        {
            float dist = worldOffset.magnitude;
            float s = Mathf.Clamp(dist / 4f, minScale, maxScale);
            marker.transform.localScale = Vector3.Lerp(marker.transform.localScale, Vector3.one * s, smooth * Time.deltaTime);
        }

    }
}
