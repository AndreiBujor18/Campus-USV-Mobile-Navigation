using System;
using UnityEngine;

public enum ThemeColorRole
{
    Background,

    Bar,
    BarText,
    BarButton,
    BarButtonText,

    TextMain,
    TextSecond,
    ButtonMain,
    ButtonMainText,
    ButtonSecond,
    ButtonSecondText,

    Card,
    CardTextMain,
    CardTextSecond,
    CardButton,
    CardButtonText,

    Toggle,

    InfoCard,
    InfoCardText,

    GestureHint,
    Map,

    NoResultsText,

    Permis,
    Nepermis
}

[Serializable]
public class ThemePalette
{
    public Color background = Color.white;

    public Color bar = Color.white;
    public Color barText = Color.white;
    public Color barButton = Color.white;
    public Color barButtonText = Color.white;

    public Color textMain = Color.white;
    public Color textSecond = Color.white;
    public Color buttonMain = Color.white;
    public Color buttonMainText = Color.white;
    public Color buttonSecond = Color.white;
    public Color buttonSecondText = Color.white;

    public Color card = Color.white;
    public Color cardTextMain = Color.white;
    public Color cardTextSecond = Color.white;
    public Color cardButton = Color.white;
    public Color cardButtonText = Color.white;

    public Color toggle = Color.white;

    public Color infoCard = Color.white;
    public Color infoCardText = Color.white;

    public Color gestureHint = Color.white;
    public Color map = Color.white;

    public Color noResultsText = Color.white;

    public Color permis = Color.green;
    public Color nepermis = Color.red;

    public Color GetColor(ThemeColorRole role)
    {
        return role switch
        {    
            ThemeColorRole.Background => background,

            ThemeColorRole.Bar => bar,
            ThemeColorRole.BarText => barText,
            ThemeColorRole.BarButton => barButton,
            ThemeColorRole.BarButtonText => barButtonText,

            ThemeColorRole.TextMain => textMain,
            ThemeColorRole.TextSecond => textSecond,
            ThemeColorRole.ButtonMain => buttonMain,
            ThemeColorRole.ButtonMainText => buttonMainText,
            ThemeColorRole.ButtonSecond => buttonSecond,
            ThemeColorRole.ButtonSecondText => buttonSecondText,

            ThemeColorRole.Card => card,
            ThemeColorRole.CardTextMain => cardTextMain,
            ThemeColorRole.CardTextSecond => cardTextSecond,
            ThemeColorRole.CardButton => cardButton,
            ThemeColorRole.CardButtonText => cardButtonText,

            ThemeColorRole.Toggle => toggle,

            ThemeColorRole.InfoCard => infoCard,
            ThemeColorRole.InfoCardText => infoCardText,

            ThemeColorRole.GestureHint => gestureHint,
            ThemeColorRole.Map => map,

            ThemeColorRole.NoResultsText => noResultsText,

            ThemeColorRole.Permis => permis,
            ThemeColorRole.Nepermis => nepermis,
            _ => Color.white
        };
    }
}

public class ThemeManager : MonoBehaviour
{
    public static ThemeManager Instance { get; private set; }
    public static event Action ThemeChanged;

    const string ThemeKey = "theme_dark_mode";

    [Header("Themes")]
    [SerializeField] ThemePalette lightTheme = new ThemePalette();
    [SerializeField] ThemePalette darkTheme = new ThemePalette();

    [Header("State")]
    [SerializeField] bool startInDarkMode = false;

    bool isDarkMode;

    public bool IsDarkMode => isDarkMode;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        //DontDestroyOnLoad(gameObject);

        isDarkMode = PlayerPrefs.GetInt(ThemeKey, startInDarkMode ? 1 : 0) == 1;
        ApplyTheme();
    }

    public void ToggleTheme()
    {
        SetDarkMode(!isDarkMode);
    }

    public void SetDarkMode(bool value)
    {
        if (isDarkMode == value) return;

        isDarkMode = value;
        PlayerPrefs.SetInt(ThemeKey, isDarkMode ? 1 : 0);
        PlayerPrefs.Save();

        ApplyTheme();
    }

    public Color GetColor(ThemeColorRole role)
    {
        return (isDarkMode ? darkTheme : lightTheme).GetColor(role);
    }

    void ApplyTheme()
    {
        ThemeChanged?.Invoke();
    }
}