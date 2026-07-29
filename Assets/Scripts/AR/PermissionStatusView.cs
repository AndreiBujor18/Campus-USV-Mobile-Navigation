using System.Collections;
using TMPro;
using UnityEngine;

public class PermissionStatusView : MonoBehaviour
{
    [SerializeField] TMP_Text cameraStatusText;
    [SerializeField] TMP_Text locationStatusText;

    Coroutine delayedRefreshCoroutine;

    void OnEnable()
    {
        ThemeManager.ThemeChanged += Refresh;
        AppLanguagePreference.OnChanged += HandleLanguageChanged;

        Refresh();
        RefreshDelayed();
    }

    void OnDisable()
    {
        ThemeManager.ThemeChanged -= Refresh;
        AppLanguagePreference.OnChanged -= HandleLanguageChanged;

        if (delayedRefreshCoroutine != null)
        {
            StopCoroutine(delayedRefreshCoroutine);
            delayedRefreshCoroutine = null;
        }
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus)
        {
            Refresh();
            RefreshDelayed();
        }
    }

    void OnApplicationPause(bool paused)
    {
        if (!paused)
        {
            Refresh();
            RefreshDelayed();
        }
    }

    void HandleLanguageChanged(AppLanguage language)
    {
        Refresh();
    }

    public void Refresh()
    {
        bool cam = PermissionUtils.HasCameraPermission();
        bool loc = PermissionUtils.HasLocationPermission();

        Color permis = GetThemeColor(ThemeColorRole.Permis, Color.green);
        Color nepermis = GetThemeColor(ThemeColorRole.Nepermis, Color.red);

        bool english = AppLanguagePreference.IsEnglish;

        if (cameraStatusText != null)
        {
            cameraStatusText.text = english
                ? (cam ? "Camera: allowed" : "Camera: not allowed")
                : (cam ? "Cameră: permisă" : "Cameră: nepermisă");

            cameraStatusText.color = cam ? permis : nepermis;
        }

        if (locationStatusText != null)
        {
            locationStatusText.text = english
                ? (loc ? "Location: allowed" : "Location: not allowed")
                : (loc ? "Locație: permisă" : "Locație: nepermisă");

            locationStatusText.color = loc ? permis : nepermis;
        }
    }

    void RefreshDelayed()
    {
        if (delayedRefreshCoroutine != null)
            StopCoroutine(delayedRefreshCoroutine);

        delayedRefreshCoroutine = StartCoroutine(RefreshDelayedRoutine());
    }

    IEnumerator RefreshDelayedRoutine()
    {
        yield return null;
        Refresh();

        yield return new WaitForSeconds(0.25f);
        Refresh();

        delayedRefreshCoroutine = null;
    }

    Color GetThemeColor(ThemeColorRole role, Color fallback)
    {
        if (ThemeManager.Instance == null)
            return fallback;

        return ThemeManager.Instance.GetColor(role);
    }

    public void OpenAppSettings()
    {
        PermissionUtils.OpenAppSettings();
    }
}