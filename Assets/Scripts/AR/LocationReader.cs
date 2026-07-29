using UnityEngine;
using System;

public class LocationReader : MonoBehaviour
{
    public Action<double, double, float, float> OnLocationTick;
    double lastTs;

    void Update()
    {
        if (Input.location.status != LocationServiceStatus.Running) return;

        var d = Input.location.lastData;

        // emite doar când OS-ul dă un fix nou
        if (Math.Abs(d.timestamp - lastTs) < double.Epsilon) return;
        lastTs = d.timestamp;

        float heading = Input.compass.trueHeading > 0
            ? Input.compass.trueHeading
            : Input.compass.magneticHeading;

        OnLocationTick?.Invoke(d.latitude, d.longitude, d.horizontalAccuracy, heading);
    }
}