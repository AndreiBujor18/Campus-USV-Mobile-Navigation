using UnityEngine;
using UnityEngine.Android;

public static class PermissionUtils
{
    public static bool HasCameraPermission()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        return Permission.HasUserAuthorizedPermission(Permission.Camera);
#else
        return true;
#endif
    }

    public static bool HasLocationPermission()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        return Permission.HasUserAuthorizedPermission(Permission.FineLocation);
#else
        return true;
#endif
    }

    public static bool HasAllARPermissions()
    {
        return HasCameraPermission() && HasLocationPermission();
    }

    public static void OpenAppSettings()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        AndroidJavaClass uriClass = new AndroidJavaClass("android.net.Uri");
        AndroidJavaObject intent = new AndroidJavaObject("android.content.Intent", "android.settings.APPLICATION_DETAILS_SETTINGS");

        string packageName = currentActivity.Call<string>("getPackageName");
        AndroidJavaObject uri = uriClass.CallStatic<AndroidJavaObject>("fromParts", "package", packageName, null);

        intent.Call<AndroidJavaObject>("setData", uri);
        currentActivity.Call("startActivity", intent);
#endif
    }
}