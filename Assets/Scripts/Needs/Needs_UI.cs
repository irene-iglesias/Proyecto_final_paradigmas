
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NeedsUI : MonoBehaviour
{
    // We define the values of the sliders 
    public Needs playerNeeds;

    public Slider hungerSlider;
    public Slider energySlider;
    public Slider hygieneSlider;
    public Slider socialSlider;
    public Slider studySlider;


    void OnEnable()
    {
        studySlider.maxValue = Needs.StudyGoal;
        if (playerNeeds != null)
            playerNeeds.OnNeedsChanged += UpdateUI;
    }

    void Start()
    {
        StyleBar(hungerSlider, "Hambre", new Color32(239, 167, 146, 255));
        StyleBar(energySlider, "Energía", ApartmentUi.Gold);
        StyleBar(hygieneSlider, "Higiene", new Color32(160, 197, 226, 255));
        StyleBar(socialSlider, "Social", new Color32(215, 177, 224, 255));
        StyleBar(studySlider, "Estudio", ApartmentUi.Mint);
        UpdateUI();
    }

    private static void StyleBar(Slider slider, string name, Color accent)
    {
        if (slider.fillRect && slider.fillRect.TryGetComponent<Image>(out var fill))
            fill.color = accent;

        var label = slider.GetComponentInChildren<TextMeshProUGUI>();
        if (!label) return;
        label.text = name;
        ApartmentUi.StyleText(label, ApartmentUi.Paper, true);
    }

    void OnDisable()
    {
        if (playerNeeds != null)
            playerNeeds.OnNeedsChanged -= UpdateUI;
    }


    void UpdateUI()
    {
        if (playerNeeds == null) return;

        hungerSlider.value = (float)playerNeeds.hunger;
        energySlider.value = (float)playerNeeds.energy;
        hygieneSlider.value = (float)playerNeeds.hygiene;
        socialSlider.value = (float)playerNeeds.social;
        studySlider.value = (float)playerNeeds.study;
    }
}
