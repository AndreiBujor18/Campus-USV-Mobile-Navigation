using System;
using UnityEngine;

public enum AppLanguage
{
    Romanian = 0,
    English = 1
}

public static class AppLanguagePreference
{
    const string Key = "campus_app_language";

    public static event Action<AppLanguage> OnChanged;

    public static AppLanguage Current
    {
        get
        {
            int value = PlayerPrefs.GetInt(Key, (int)AppLanguage.Romanian);
            return value == (int)AppLanguage.English
                ? AppLanguage.English
                : AppLanguage.Romanian;
        }
    }

    public static bool IsEnglish => Current == AppLanguage.English;
    public static bool IsRomanian => Current == AppLanguage.Romanian;

    public static void SetLanguage(AppLanguage language)
    {
        if (Current == language)
            return;

        PlayerPrefs.SetInt(Key, (int)language);
        PlayerPrefs.Save();

        OnChanged?.Invoke(language);

        Debug.Log($"[AppLanguagePreference] Language set to: {language}");
    }

    public static string CurrentCode()
    {
        return Current == AppLanguage.English ? "en" : "ro";
    }
}