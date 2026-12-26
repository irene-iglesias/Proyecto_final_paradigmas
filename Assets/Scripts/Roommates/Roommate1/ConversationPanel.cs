using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ConversationPanel
{
    private readonly GameObject root;
    private readonly TextMeshProUGUI body;
    private readonly TextMeshProUGUI footer;

    public ConversationPanel()
    {
        root = new GameObject("Conversación", typeof(Canvas), typeof(CanvasScaler));
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;

        var card = new GameObject("Diálogo", typeof(Image)).GetComponent<Image>();
        card.color = new Color(0.055f, 0.08f, 0.14f, 0.96f);
        var rect = card.rectTransform;
        rect.SetParent(root.transform, false);
        rect.anchorMin = new Vector2(0.14f, 0.045f);
        rect.anchorMax = new Vector2(0.86f, 0.365f);
        rect.offsetMin = rect.offsetMax = Vector2.zero;

        Label(rect, 0.75f, 0.97f, 22).text = "<b><color=#85E6D0>Álvaro</color></b>";
        body = Label(rect, 0.23f, 0.75f, 26);
        footer = Label(rect, 0.025f, 0.22f, 19);
        footer.color = new Color(0.8f, 0.85f, 0.95f);
    }

    private static TextMeshProUGUI Label(RectTransform parent, float bottom, float top, int size)
    {
        var label = new GameObject("Texto", typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        var rect = label.rectTransform;
        rect.SetParent(parent, false);
        rect.anchorMin = new Vector2(0.04f, bottom);
        rect.anchorMax = new Vector2(0.96f, top);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        label.alignment = TextAlignmentOptions.MidlineLeft;
        label.enableAutoSizing = true;
        label.fontSizeMin = 12;
        label.fontSizeMax = size;
        return label;
    }

    public void ShowChoices(string first, string second, string third)
    {
        body.text = $"<color=#FFD28C>[1]</color>  {first}\n<color=#FFD28C>[2]</color>  {second}\n<color=#FFD28C>[3]</color>  {third}";
        footer.text = "Elige una pregunta con 1, 2 o 3      ·      Esc para salir";
    }

    public void ShowAnswer(string answer, float gain)
    {
        body.text = answer;
        string result = gain > 0 ? $"+{gain:0.##} Social" : "Social al máximo";
        footer.text = $"<color=#85E6D0>{result}</color>      ·      Intro para terminar";
    }

    public void Close() => Object.Destroy(root);
}
