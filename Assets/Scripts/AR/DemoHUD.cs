using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.XR.ARFoundation;

public class DemoHUD : MonoBehaviour
{
    public TMP_Text label;
    public Arrow3D arrow;

    void Update()
    {
        var st = Input.location.status;
        var d = Input.location.lastData;
        float heading = Input.compass.trueHeading > 0
            ? Input.compass.trueHeading
            : Input.compass.magneticHeading;

        string arState = ARSession.state.ToString();

        string dist = "-";
        string radius = "-";
        string timer = "-";
        string bearing = "-";
        string delta = "-";


        float trueH = Input.compass.trueHeading;
        float magH = Input.compass.magneticHeading;
        Vector3 raw = Input.compass.rawVector;


        if (arrow != null)
        {
            dist = arrow.DebugDist.ToString("F1");
            radius = arrow.DebugRadius.ToString("F1");
            timer = arrow.DebugTimer.ToString("F1");
            bearing = arrow.DebugBearing.ToString("F0");
            delta = arrow.DebugDelta.ToString("F0");
        }

        label.text =
            $"AR: {arState}\n" +
            $"GPS: {st}\n" +
            $"Lat/Lon: {d.latitude:F6}, {d.longitude:F6}\n" +
            $"Acc: {d.horizontalAccuracy:F0} m\n" +
            $"Head: {heading:F0}°\n" +
            $"Bearing: {bearing}°\n" +
            $"Delta: {delta}°\n" +
            $"Dist: {dist} m\n" +
            $"Radius: {radius} m\n" +
            $"t: {timer}s\n" + //
            $"True: {trueH:F0}° | Mag: {magH:F0}°\n" +
            $"Raw: {raw}\n" +
            $"Compass enabled: {Input.compass.enabled}\n";
    }
}