using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Graphic))]
public class ThemedGraphic : MonoBehaviour
{
    [SerializeField] ThemeColorRole colorRole;
    [SerializeField] bool preserveAlpha = true;

    Graphic graphic;

    void Awake()
    {
        graphic = GetComponent<Graphic>();
    }

    void OnEnable()
    {
        ThemeManager.ThemeChanged += ApplyTheme;
        ApplyTheme();
    }

    void OnDisable()
    {
        ThemeManager.ThemeChanged -= ApplyTheme;
    }

    public void ApplyTheme()
    {
        if (graphic == null)
            graphic = GetComponent<Graphic>();

        if (ThemeManager.Instance == null || graphic == null)
            return;

        Color target = ThemeManager.Instance.GetColor(colorRole);

        if (preserveAlpha)
            target.a = graphic.color.a;

        graphic.color = target;
    }
}