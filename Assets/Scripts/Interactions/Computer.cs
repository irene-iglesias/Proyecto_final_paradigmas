using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using TMPro;

public class Computer : MonoBehaviour, IInteractable
{
    //minimum of all the needs to start studying and to keep studying
    public double minNeedsToStart = 60f;
    public double minNeedsToKeepStudying = 20f;

    //how much the study bar goes up with each minigame won, how much it goes down with each one lost and how fast the needs go down while studying
    public double studyPerGame = 1f;
    public double studyLostPerGame = 1f;
    public double decayWhileStudying = 2f;

    [SerializeField] private VegaController vega;

    private bool isStudying = false;
    internal bool IsReservedByAlvaro { get; set; }
    private bool IsVegaPlayingMusic => vega && vega.IsPlayingMusic;
    private const string MusicBlockedMessage = "No puedes estudiar mientras suena la música de Vega.";

    //elements of the study screen
    private GameObject studyCanvas;
    private Transform screen;
    private TextMeshProUGUI titleText;
    private RectTransform timerFill;

    //InteractionController use it to know if you are studying
    public bool IsStudying
    {
        get { return isStudying; }
    }

    //check if all the needs are at least the minimum
    public bool HasMinimum(Needs characterNeeds, double minimum)
    {
        if (characterNeeds.hunger < minimum || characterNeeds.energy < minimum ||
            characterNeeds.hygiene < minimum || characterNeeds.social < minimum)
        {
            return false;
        }
        return true;
    }

    public string GetInteractionText()
    {
        if (isStudying) return "";
        if (IsReservedByAlvaro) return "Álvaro ha reservado este ordenador.";
        if (IsVegaPlayingMusic) return MusicBlockedMessage;
        return "Pulsa E para estudiar";
    }

    public bool CanInteract()
    {
        return !isStudying && !IsReservedByAlvaro && !IsVegaPlayingMusic;
    }

    public void Interact(Needs characterNeeds)
    {
        if (characterNeeds == null || characterNeeds.IsChangingDay ||
            characterNeeds.IsPreparedForExam || !CanInteract())
            return;

        //you can only start studying if all the needs are high enough
        if (HasMinimum(characterNeeds, minNeedsToStart))
        {
            StartCoroutine(Study(characterNeeds));
        }
    }

    //choose one of the minigames randomly
    Minigame CreateRandomGame()
    {
        return Random.Range(0, 9) switch
        {
            0 => new ArrowsGame(),
            1 => new OddColorGame(),
            2 => new GreenZoneGame(),
            3 => new CirclesGame(),
            4 => new MemoryGame(),
            5 => new OddWordGame(),
            6 => new MentalMathGame(),
            7 => new NumberOrderGame(),
            _ => new LetterCountGame()
        };
    }

    //the character plays minigames until he leaves, the needs are too low or the study bar is full
    IEnumerator Study(Needs characterNeeds)
    {
        isStudying = true;

        //create the study screen if it doesn't exist yet and we show it
        if (studyCanvas == null)
        {
            CreateStudyUI();
        }
        studyCanvas.SetActive(true);

        //block the movement and show the mouse to click the buttons
        PlayerController controller = characterNeeds.GetComponent<PlayerController>();
        if (controller != null)
        {
            controller.enabled = false;
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        //the needs go down faster while studying
        characterNeeds.decayMultiplier = decayWhileStudying;

        bool keepStudying = true;

        while (keepStudying && !IsVegaPlayingMusic && !characterNeeds.IsChangingDay && !characterNeeds.IsGameOver)
        {
            Minigame minigame = CreateRandomGame();
            minigame.StartGame(screen);
            double elapsed = 0f;

            //we wait until the minigame is won or lost
            while (minigame.result == 0 && !IsVegaPlayingMusic && !characterNeeds.IsChangingDay && !characterNeeds.IsGameOver)
            {
                elapsed += Time.deltaTime;

                //with Escape you stop studying
                if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                {
                    keepStudying = false;
                    break;
                }

                //if a need is too low you have to stop studying
                if (!HasMinimum(characterNeeds, minNeedsToKeepStudying))
                {
                    minigame.EndGame();
                    titleText.text = "¡Tienes que ocuparte de tus necesidades!";
                    float warningEndsAt = Time.time + 2f;
                    yield return new WaitUntil(() => characterNeeds.IsChangingDay ||
                        characterNeeds.IsGameOver || IsVegaPlayingMusic || Time.time >= warningEndsAt);
                    keepStudying = false;
                    break;
                }

                minigame.UpdateGame();
                titleText.text = minigame.title;

                //if the time is over you lose the minigame
                if (minigame.result == 0 && elapsed >= minigame.timeLimit)
                {
                    minigame.result = -1;
                }

                //the timer bar gets smaller with the time
                timerFill.anchorMax = new Vector2(Mathf.Clamp01(1f - (float)(elapsed / minigame.timeLimit)), 1f);

                yield return null; //we wait until the next frame
            }

            //we delete the elements of the minigame
            minigame.EndGame();

            if (!keepStudying || IsVegaPlayingMusic || characterNeeds.IsGameOver || minigame.result == 0)
                break;

            if (minigame.result == 1)
            {
                double reward = studyPerGame * Random.Range(1, 3);
                characterNeeds.AddStudy(reward);
                titleText.text = "¡Bien! +" + reward;
            }
            else
            {
                characterNeeds.AddStudy(-studyLostPerGame);
                titleText.text = "¡Fallado! -" + studyLostPerGame;
            }

            if (characterNeeds.IsPreparedForExam) break;

            float feedbackEndsAt = Time.time + 1f;
            yield return new WaitUntil(() => characterNeeds.IsChangingDay ||
                characterNeeds.IsGameOver || IsVegaPlayingMusic || Time.time >= feedbackEndsAt);
        }

        //the character stops studying: we hide the screen and he can move again
        studyCanvas.SetActive(false);

        if (controller != null)
        {
            controller.enabled = true;
        }
        if (Time.timeScale > 0f && !characterNeeds.IsGameOver)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        characterNeeds.decayMultiplier = 1f;
        isStudying = false;

        if (IsVegaPlayingMusic && characterNeeds.TryGetComponent<InteractionController>(out var interactions))
        {
            interactions.ShowTemporaryMessage(MusicBlockedMessage);
        }
    }

    //create the computer screen, the texts and the timer bar
    void CreateStudyUI()
    {
        //the buttons need an EventSystem to work
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<InputSystemUIInputModule>();
        }

        studyCanvas = new GameObject("StudyCanvas");
        Canvas canvas = studyCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -1; //behind the needs bars, so we can see them while studying

        //the study screen changes its size with the window, like the needs bars, so it doesn't cover them
        CanvasScaler scaler = studyCanvas.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1400f, 788f); 
        studyCanvas.AddComponent<GraphicRaycaster>(); //it lets us click the buttons

        //dark screen behind the computer
        Image dark = CreateImage("Dark", studyCanvas.transform, new Color(0.05f, 0.09f, 0.09f, 0.74f));
        dark.rectTransform.anchorMin = Vector2.zero;
        dark.rectTransform.anchorMax = Vector2.one;
        dark.rectTransform.offsetMin = Vector2.zero;
        dark.rectTransform.offsetMax = Vector2.zero;

        //computer screen, the minigames are created inside it
        Image screenImage = CreateImage("Screen", studyCanvas.transform, ApartmentUi.Panel);
        ApartmentUi.Round(screenImage, ApartmentUi.Panel);
        screenImage.rectTransform.sizeDelta = new Vector2(700f, 450f);
        screen = screenImage.transform;

        //texts
        titleText = CreateText("Title", screen, "", 36, new Vector2(0f, 160f));
        ApartmentUi.StyleText(titleText, ApartmentUi.Paper, true);
        var hint = CreateText("Info", screen, "<b>Esc</b>  Dejar de estudiar", 17, new Vector2(0f, -198f));
        ApartmentUi.StyleText(hint, ApartmentUi.Muted);

        //timer bar
        Image barBackground = CreateImage("TimerBar", screen, ApartmentUi.Ink);
        barBackground.rectTransform.sizeDelta = new Vector2(600f, 8f);
        barBackground.rectTransform.anchoredPosition = new Vector2(0f, -170f);

        //the fill of the bar starts full and gets smaller from right to left
        Image fill = CreateImage("Fill", barBackground.transform, ApartmentUi.Mint);
        timerFill = fill.rectTransform;
        timerFill.anchorMin = Vector2.zero;
        timerFill.anchorMax = Vector2.one;
        timerFill.offsetMin = Vector2.zero;
        timerFill.offsetMax = Vector2.zero;

        studyCanvas.SetActive(false);
    }

    //create a coloured image inside the canvas
    Image CreateImage(string name, Transform parent, Color color)
    {
        GameObject imageObject = new GameObject(name, typeof(RectTransform));
        imageObject.transform.SetParent(parent, false);
        Image image = imageObject.AddComponent<Image>();
        image.color = color;
        return image;
    }

    //create a white text inside the canvas
    TextMeshProUGUI CreateText(string name, Transform parent, string content, double size, Vector2 position)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform));
        textObject.transform.SetParent(parent, false);
        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = (float)size;
        text.alignment = TextAlignmentOptions.Center;
        ApartmentUi.StyleText(text, ApartmentUi.Paper);
        text.rectTransform.sizeDelta = new Vector2(680f, 100f);
        text.rectTransform.anchoredPosition = position;
        return text;
    }
}
