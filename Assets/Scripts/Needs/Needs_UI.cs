using TMPro;
using UnityEngine;
using UnityEngine.UI;

//shows the needs and the study points in the bars of the screen
public class NeedsUI : MonoBehaviour
{
    public Needs playerNeeds;

    //we define the slider of each need
    public Slider hungerSlider;
    public Slider energySlider;
    public Slider hygieneSlider;
    public Slider socialSlider;
    public Slider studySlider;

    //start listening to the changes of the needs
    void OnEnable()
    {
        studySlider.maxValue = Needs.StudyGoal;
        if (playerNeeds != null)
        {
            playerNeeds.OnNeedsChanged += UpdateUI;
        }
    }

    //give each bar its name and its colour
    void Start()
    {
        StyleBar(hungerSlider, "Hunger", new Color32(239, 167, 146, 255));
        StyleBar(energySlider, "Energy", ApartmentUi.Gold);
        StyleBar(hygieneSlider, "Hygiene", new Color32(160, 197, 226, 255));
        StyleBar(socialSlider, "Social", new Color32(215, 177, 224, 255));
        StyleBar(studySlider, "Study", ApartmentUi.Mint);
        UpdateUI();
    }

    //change the colour and the text of one bar
    private static void StyleBar(Slider slider, string name, Color accent)
    {
        //colour of the part that is filled
        if (slider.fillRect && slider.fillRect.TryGetComponent<Image>(out Image fill))
        {
            fill.color = accent;
        }

        //name of the bar
        TextMeshProUGUI label = slider.GetComponentInChildren<TextMeshProUGUI>();
        if (!label)
        {
            return;
        }
        label.text = name;
        ApartmentUi.StyleText(label, ApartmentUi.Paper, true);
    }

    //stop listening to the changes of the needs
    void OnDisable()
    {
        if (playerNeeds != null)
        {
            playerNeeds.OnNeedsChanged -= UpdateUI;
        }
    }

    //put the current value of each need in its bar
    void UpdateUI()
    {
        if (playerNeeds == null)
        {
            return;
        }

        hungerSlider.value = (float)playerNeeds.hunger;
        energySlider.value = (float)playerNeeds.energy;
        hygieneSlider.value = (float)playerNeeds.hygiene;
        socialSlider.value = (float)playerNeeds.social;
        studySlider.value = (float)playerNeeds.study;
    }
}