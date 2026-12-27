using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DayTransition
{
    private readonly CanvasGroup group;
    private readonly Image background;
    private readonly TextMeshProUGUI label;
    private float warningLeft;

    public DayTransition(Transform owner)
    {
        var root = new GameObject("Cambio de día", typeof(Canvas), typeof(CanvasScaler), typeof(CanvasGroup));
        root.transform.SetParent(owner, false);
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;
        group = root.GetComponent<CanvasGroup>();
        group.alpha = 0;
        group.blocksRaycasts = false;

        background = new GameObject("Fondo", typeof(Image)).GetComponent<Image>();
        background.rectTransform.SetParent(root.transform, false);
        background.color = new Color(0.035f, 0.05f, 0.10f);
        label = new GameObject("Mensaje", typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        label.rectTransform.SetParent(background.transform, false);
        Stretch(label.rectTransform, Vector2.zero, Vector2.one);
        label.alignment = TextAlignmentOptions.Center;
        label.enableAutoSizing = true;
        label.fontSizeMin = 12;
    }

    private static void Stretch(RectTransform rect, Vector2 min, Vector2 max)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    public void ShowWarning()
    {
        Stretch(background.rectTransform, new Vector2(0.22f, 0.83f), new Vector2(0.78f, 0.92f));
        label.fontSizeMax = 24;
        label.text = "El día termina a las <color=#FFD28C>23:00</color>";
        group.alpha = 1;
        warningLeft = 4;
    }

    public void UpdateWarning(float delta)
    {
        if (warningLeft <= 0) return;
        warningLeft -= delta;
        group.alpha = Mathf.Clamp01(warningLeft * 2);
    }

    public void ShowEvening(int day)
    {
        warningLeft = 0;
        group.alpha = 0;
        Stretch(background.rectTransform, Vector2.zero, Vector2.one);
        label.fontSizeMax = 54;
        label.text = $"<size=52%><color=#FFD28C>23:00</color></size>\nFin del día {day}";
    }

    public void ShowMorning(int day)
    {
        label.text = $"<size=52%><color=#85E6D0>08:00</color></size>\nDía {day}";
    }

    public void SetOpacity(float alpha) => group.alpha = alpha;
}
