using System;
using UnityEngine;

public static class AccessibleRoutePreference
{
    const string Key = "campus_accessible_routes_enabled";

    public static event Action<bool> OnChanged;

    public static bool IsEnabled()
    {
        return PlayerPrefs.GetInt(Key, 0) == 1;
    }

    public static void SetEnabled(bool enabled)
    {
        PlayerPrefs.SetInt(Key, enabled ? 1 : 0);
        PlayerPrefs.Save();

        OnChanged?.Invoke(enabled);

        Debug.Log($"[AccessibleRoutePreference] Traseu accesibil: {(enabled ? "activat" : "dezactivat")}");
    }
}