using UnityEngine;
using System.Globalization;

public class SetDestinationAndGo : MonoBehaviour
{
    [Header("Coordonate țintă (cu . zecimal)")]
    [SerializeField] string destLatStr = "47.647810";
    [SerializeField] string destLonStr = "26.242430";

    [Header("AR")]
    [SerializeField] ARPermissionGate arPermissionGate;

    public void GoToAR()
    {
        double lat = double.Parse(destLatStr, CultureInfo.InvariantCulture);
        double lon = double.Parse(destLonStr, CultureInfo.InvariantCulture);

        DestinationStore.Set(lat, lon, MapTexts.PrimaryEntrance);

        if (arPermissionGate != null)
        {
            arPermissionGate.TryOpenAR();
        }
        else
        {
            Debug.LogError("[SetDestinationAndGo] ARPermissionGate nu este legat în Inspector.");
        }
    }

    public void SetDestination(double lat, double lon)
    {
        destLatStr = lat.ToString("F6", CultureInfo.InvariantCulture);
        destLonStr = lon.ToString("F6", CultureInfo.InvariantCulture);
    }
}