using UnityEngine;
using TMPro;

public class ArrowController : MonoBehaviour
{
    [SerializeField] RectTransform arrow;     // Drag aici obiectul "▲"
    [Header("Destination (lat/lon)")]
    [SerializeField] double destLat;
    [SerializeField] double destLon;

    [Header("Tuning")]
    [SerializeField] float rotationOffset = 0f;      // pune 90 sau 180 dacă "▲" e întoarsă
    [SerializeField] TMP_Text debugLabel;            // opțional: text pentru debug

    // ultimele valori primite / citite
    double lastLat, lastLon;
    float lastHeading;
    float smoothed;

    void Start()
    {
        // ia ținta setată din Harta2D
        if (DestinationStore.HasValue)
        {
            destLat = DestinationStore.Lat;
            destLon = DestinationStore.Lon;
        }

        // pornește busola (în caz că nu e pornită deja)
        Input.compass.enabled = true;

        // dacă nu ai primit încă nimic, folosește ultima locație disponibilă
        if (Input.location.status == LocationServiceStatus.Running)
        {
            var ld = Input.location.lastData;
            lastLat = ld.latitude;
            lastLon = ld.longitude;
        }
    }

    // dacă ai LocationReader + AppWiring, asta va fi chemată automat
    public void OnLocation(double lat, double lon, float acc, float heading)
    {
        if (acc <= 0 || acc > 100f) return; // aruncă update-urile foarte proaste
        lastLat = lat;
        lastLon = lon;
        lastHeading = heading > 0 ? heading : Input.compass.magneticHeading;
    }

    void Update()
    {
        // fallback: citește heading direct dacă evenimentul nu vine
        float heading = Input.compass.trueHeading > 0 ? Input.compass.trueHeading : Input.compass.magneticHeading;
        if (heading > 0) lastHeading = heading;

        // fallback: dacă n-ai primit încă lat/lon prin event, ia-le direct
        if (Input.location.status == LocationServiceStatus.Running && (lastLat == 0 && lastLon == 0))
        {
            var ld = Input.location.lastData;
            lastLat = ld.latitude;
            lastLon = ld.longitude;
        }

        // dacă încă nu ai date minime, ieși
        if (lastLat == 0 && lastLon == 0) return;

        float brg = GeoUtils.Bearing(lastLat, lastLon, destLat, destLon);
        float delta = Mathf.DeltaAngle(lastHeading, brg);

        // netezire anti-jitter și rotație Z (HUD)
        smoothed = Mathf.LerpAngle(smoothed, -delta, 10f * Time.deltaTime);
        arrow.localRotation = Quaternion.Euler(0, 0, smoothed + rotationOffset);

        if (debugLabel)
            debugLabel.text = $"head={lastHeading:F1}°  brg={brg:F1}°  Δ={delta:F1}°";
    }
}
