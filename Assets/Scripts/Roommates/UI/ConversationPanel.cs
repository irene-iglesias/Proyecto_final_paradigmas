using TMPro;
using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.UI;

public class ConversationPanel
{
    private readonly GameObject root;
    private readonly TextMeshProUGUI header;
    private RectTransform progressFill;
    private readonly TextMeshProUGUI body;
    private readonly TextMeshProUGUI footer;

    // Manages the visual representation of the conversation interface
    public ConversationPanel(string speaker)
    {
        // Create the canvas and configure its rendering order
        root = new GameObject("Conversación", typeof(Canvas), typeof(CanvasScaler));
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;

        // Create the conversation panel background
        var card = new GameObject("Diálogo", typeof(Image)).GetComponent<Image>();
        ApartmentUi.Round(card, ApartmentUi.Panel);

        // Set the panel as a child of the canvas and define its position and size
        var rect = card.rectTransform;
        rect.SetParent(root.transform, false);
        rect.anchorMin = new Vector2(0.14f, 0.045f);
        rect.anchorMax = new Vector2(0.86f, 0.365f);
        rect.offsetMin = rect.offsetMax = Vector2.zero;

        header = Label(rect, 0.75f, 0.97f, 22);
        ApartmentUi.StyleText(header, ApartmentUi.Mint, true);
        header.text = speaker;
        body = Label(rect, 0.23f, 0.75f, 26);
        footer = Label(rect, 0.025f, 0.22f, 19);
        footer.color = ApartmentUi.Muted;
    }

    // Helper method to create and configure text elements
    private static TextMeshProUGUI Label(RectTransform parent, float bottom, float top, int size)
    {
        var label = new GameObject("Texto", typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        var rect = label.rectTransform;

        // Define the position and dimensions of the text element
        rect.SetParent(parent, false);
        rect.anchorMin = new Vector2(0.04f, bottom);
        rect.anchorMax = new Vector2(0.96f, top);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        label.alignment = TextAlignmentOptions.MidlineLeft;
        label.enableAutoSizing = true;
        label.fontSizeMin = 12;
        label.fontSizeMax = size;
        ApartmentUi.StyleText(label, ApartmentUi.Paper);
        return label;
    }

    public void ShowChoices(string first, string second, string third, string hint = null)
    {
        body.text = $"<color=#FFD28C>[1]</color>  {first}\n<color=#FFD28C>[2]</color>  {second}\n<color=#FFD28C>[3]</color>  {third}";
        footer.text = hint ?? "Elige una pregunta con 1, 2 o 3      ·      Esc para salir";
    }

    // Read the player's selected conversation option using the keyboard
    public static int ReadChoice(Keyboard keys)
    {
        if (keys.digit1Key.wasPressedThisFrame) return 0;
        if (keys.digit2Key.wasPressedThisFrame) return 1;
        if (keys.digit3Key.wasPressedThisFrame) return 2;
        return -1; // Return -1 if no valid option has been selected
    }

    // Display a message with instructions to close the conversation
    public void ShowMessage(string message, string hint = "Intro para terminar")
    {
        body.text = message;
        footer.text = hint;
    }

    // Display the roommate's answer and the social points gaineds
    public void ShowAnswer(string answer, float gain)
    {
        body.text = answer;
        string result = gain > 0 ? $"+{gain:0.##} Social" : "Social al máximo";
        footer.text = $"<color=#85E6D0>{result}</color>      ·      Intro para terminar";
    }

    // Create the progress interface for the player's participation in the party
    public void StartProgress(string title)
    {
        header.text = "<b><color=#FFA6DF>Fiesta de Vega</color></b>";
        body.text = title;
        footer.text = "";
        var track = new GameObject("Progreso", typeof(Image)).GetComponent<Image>();
        track.color = new Color(0.22f, 0.22f, 0.34f);
        var rect = track.rectTransform;
        rect.SetParent(body.transform.parent, false);
        rect.anchorMin = new Vector2(0.04f, 0.26f);
        rect.anchorMax = new Vector2(0.96f, 0.30f);
        rect.offsetMin = rect.offsetMax = Vector2.zero;

        var fill = new GameObject("Tiempo", typeof(Image)).GetComponent<Image>();
        fill.color = new Color(1f, 0.55f, 0.83f);
        progressFill = fill.rectTransform;
        progressFill.SetParent(rect, false);
        progressFill.anchorMin = Vector2.zero;
        progressFill.anchorMax = Vector2.up;
        progressFill.offsetMin = progressFill.offsetMax = Vector2.zero;
    }

    public void UpdateProgress(float progress, string time)
    {
        progressFill.anchorMax = new Vector2(progress, 1f);
        footer.text = time;
    }

    public void Close() => Object.Destroy(root);
}
