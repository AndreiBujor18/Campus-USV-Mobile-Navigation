using TMPro;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.SceneManagement;

public class ARPermissionGate : MonoBehaviour
{
    [Header("Fallback Panel")]
    [SerializeField] GameObject panelRoot;
    [SerializeField] TMP_Text infoText;

    [Header("Scene")]
    [SerializeField] string arSceneName = "AR";

    [Header("Debug")]
    [SerializeField] bool bypassPermissionsInEditor = true;

    bool requestInProgress = false;
    PermissionCallbacks currentCallbacks;

    void Start()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    public void TryOpenAR()
    {
        if (requestInProgress)
            return;

        Debug.Log(
            $"[ARPermissionGate] TryOpenAR. UNITY_EDITOR={Application.isEditor}, " +
            $"HasRoute={RouteStore.HasRoute}, DestinationHasValue={DestinationStore.HasValue}, " +
            $"bypassPermissionsInEditor={bypassPermissionsInEditor}"
        );

#if UNITY_EDITOR
        if (bypassPermissionsInEditor)
        {
            Debug.Log("[ARPermissionGate] Editor debug: bypass permissions and open AR.");
            OpenAR();
            return;
        }
#endif

        if (PermissionUtils.HasAllARPermissions())
        {
            OpenAR();
            return;
        }

        if (panelRoot != null)
            panelRoot.SetActive(false);

        RequestNextMissingPermission();
    }

    void RequestNextMissingPermission()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (PermissionUtils.HasAllARPermissions())
        {
            requestInProgress = false;
            OpenAR();
            return;
        }

        requestInProgress = true;

        if (!PermissionUtils.HasCameraPermission())
        {
            RequestPermission(Permission.Camera);
            return;
        }

        if (!PermissionUtils.HasLocationPermission())
        {
            RequestPermission(Permission.FineLocation);
            return;
        }
#else
        Debug.Log("[ARPermissionGate] Non-Android or Editor: skip permission request.");
        OpenAR();
#endif
    }

    void RequestPermission(string permissionName)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        currentCallbacks = new PermissionCallbacks();

        currentCallbacks.PermissionGranted += OnPermissionGranted;
        currentCallbacks.PermissionDenied += OnPermissionDenied;
        currentCallbacks.PermissionDeniedAndDontAskAgain += OnPermissionDeniedAndDontAskAgain;

        Permission.RequestUserPermission(permissionName, currentCallbacks);
#else
        Debug.Log($"[ARPermissionGate] Permission request skipped outside Android build: {permissionName}");
#endif
    }

    void OnPermissionGranted(string permissionName)
    {
        Debug.Log($"[ARPermissionGate] Permission granted: {permissionName}");
        RequestNextMissingPermission();
    }

    void OnPermissionDenied(string permissionName)
    {
        requestInProgress = false;

        Debug.LogWarning($"[ARPermissionGate] Permission denied: {permissionName}");

        ShowFallbackPanel(GetRequiredPermissionsMessage());
    }

    void OnPermissionDeniedAndDontAskAgain(string permissionName)
    {
        requestInProgress = false;

        Debug.LogWarning($"[ARPermissionGate] Permission denied and don't ask again: {permissionName}");

        ShowFallbackPanel(GetDeniedDontAskAgainMessage());
    }

    void ShowFallbackPanel(string message)
    {
        if (panelRoot != null)
            panelRoot.SetActive(true);

        if (infoText != null)
            infoText.text = message;
    }

    string GetRequiredPermissionsMessage()
    {
        return ARTexts.ARPermissionsRequired;
    }

    string GetDeniedDontAskAgainMessage()
    {
        return ARTexts.ARPermissionsDenied;
    }

    public void RetryPermissions()
    {
        TryOpenAR();
    }

    public void OpenAppSettings()
    {
        PermissionUtils.OpenAppSettings();
    }

    public void ClosePanel()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    void OpenAR()
    {
        requestInProgress = false;

        if (panelRoot != null)
            panelRoot.SetActive(false);

        SceneManager.LoadScene(arSceneName);
    }
}