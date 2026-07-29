using UnityEngine;
using UnityEngine.Android;
using System.Collections;

public class LocationBootstrap : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(InitLocation());
    }

    public IEnumerator InitLocation()
    {
        if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
        {
            Debug.LogWarning("Permisiunea de locație nu este acordată.");
            yield break;
        }

        if (!Input.location.isEnabledByUser)
        {
            Debug.LogWarning("GPS-ul este oprit la nivel de sistem.");
            yield break;
        }

        Input.compass.enabled = true;
        Input.location.Start(1f, 0f);

        int maxWait = 20;
        while (Input.location.status == LocationServiceStatus.Initializing && maxWait-- > 0)
        {
            yield return new WaitForSeconds(1);
        }

        if (Input.location.status != LocationServiceStatus.Running)
        {
            Debug.LogWarning("Nu s-a putut porni serviciul de locație.");
            yield break;
        }

        Debug.Log("Locația a pornit cu succes.");
    }
}