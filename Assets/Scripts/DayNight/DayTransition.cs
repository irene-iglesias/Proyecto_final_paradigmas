using System;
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

    public void ShowIntroduction(Action play)
    {
        ShowPanel(
            "<color=#85E6D0>Piso compartido</color>\n" +
            $"<size=54%>Consigue <b>{Needs.StudyGoal} puntos de estudio</b> en {TimeManager.LastDay} días para aprobar el examen.\n\n" +
            "Estudia en un ordenador libre. Cada acierto suma 1 punto y cada fallo resta 1. " +
            "Álvaro puede ocupar un ordenador y la música de Vega interrumpe el estudio.\n\n" +
            "Cuida tu hambre, energía, higiene y vida social. Si alguna de esas barras llega a cero, pierdes.\n\n" +
            "<color=#FFD28C><b>WASD</b></color> para moverte · <color=#FFD28C><b>Ratón</b></color> para mirar\n" +
            "<color=#FFD28C><b>E</b></color> para interactuar · <color=#FFD28C><b>Esc</b></color> para dejar de estudiar</size>");
        Stretch(label.rectTransform, new Vector2(0.13f, 0.30f), new Vector2(0.87f, 0.89f));
        AddButton("Jugar", 0f, play, 0.21f);
    }

    public void ShowResult(bool passed, double study, string depletedNeed, Action restart)
    {
        string title = passed ? "¡Has aprobado!" : "No has aprobado";
        string detail = depletedNeed == null
            ? ""
            : $"\n<size=54%>{depletedNeed} llegó a cero.</size>";
        ShowPanel($"<size=48%><color=#FFD28C>FIN DE LA PARTIDA</color></size>\n{title}{detail}\n<size=54%>Preparación para el examen: {Math.Floor(study)} de {Needs.StudyGoal} puntos</size>");
        AddButton("Volver a jugar", 0f, restart);
    }

    public void ShowStudyGoalReached(Action finish, Action keepPlaying)
    {
        ShowPanel($"¡Ya estás preparado para el examen!\n<size=54%>Has conseguido los {Needs.StudyGoal} puntos de estudio.</size>");
        AddButton("Terminar partida", -140f, finish);
        AddButton("Seguir jugando", 140f, keepPlaying);
    }

    public void Close()
    {
        group.gameObject.SetActive(false);
        UnityEngine.Object.Destroy(group.gameObject);
    }

    private void ShowPanel(string message)
    {
        group.alpha = 1;
        group.blocksRaycasts = true;
        group.GetComponent<Canvas>().sortingOrder = 600;
        group.gameObject.AddComponent<GraphicRaycaster>();
        Stretch(background.rectTransform, Vector2.zero, Vector2.one);
        Stretch(label.rectTransform, new Vector2(0.1f, 0.46f), new Vector2(0.9f, 0.76f));
        label.fontSizeMax = 54;
        label.text = message;
    }

    private void AddButton(string text, float offset, Action action, float height = 0.36f)
    {
        var image = new GameObject(text, typeof(Image), typeof(Button)).GetComponent<Image>();
        image.rectTransform.SetParent(background.transform, false);
        image.rectTransform.anchorMin = image.rectTransform.anchorMax = new Vector2(0.5f, height);
        image.rectTransform.anchoredPosition = new Vector2(offset, 0f);
        image.rectTransform.sizeDelta = new Vector2(260, 56);
        image.color = new Color(0.52f, 0.9f, 0.82f);

        var button = image.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(() => action());

        var buttonLabel = new GameObject("Texto", typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
        buttonLabel.rectTransform.SetParent(image.transform, false);
        Stretch(buttonLabel.rectTransform, Vector2.zero, Vector2.one);
        buttonLabel.raycastTarget = false;
        buttonLabel.alignment = TextAlignmentOptions.Center;
        buttonLabel.fontSize = 25;
        buttonLabel.color = background.color;
        buttonLabel.text = text;
    }

    public void SetOpacity(float alpha) => group.alpha = alpha;
}
