
using System;
using UnityEngine;

public class Needs : MonoBehaviour
{
    [SerializeField] private TimeManager clock;
    public bool IsChangingDay => clock && clock.IsChangingDay;
    public bool IsGameOver => clock && clock.IsGameOver;

    private void OnEnable()
    {
        if (clock) clock.OnNewDay += ApplyNight;
    }

    private void OnDisable()
    {
        if (clock) clock.OnNewDay -= ApplyNight;
    }

    private void ApplyNight(int day)
    {
        energy = Math.Min(100f, energy + 80f);
        hunger = Math.Max(0f, hunger - 15f);
        hygiene = Math.Max(0f, hygiene - 10f);
        OnNeedsChanged?.Invoke();
    }

    // We define each need and how much it decreases over time 
    [Header("Necesidades (0-100)")]
    [Range(0, 100)] public double hunger = 100f;
    [Range(0, 100)] public double energy = 100f;
    [Range(0, 100)] public double hygiene = 100f;
    [Range(0, 100)] public double social = 100f;
    [Header("Estudio")]
    [Range(0, StudyGoal)] public double study = 0f;
    public const int StudyGoal = 140;
    public bool IsPreparedForExam => study >= StudyGoal;

    [Header("Reducción por segundo")]
    public double hungerDecay = 0.5f;
    public double energyDecay = 0.3f;
    public double hygieneDecay = 0.2f;
    public double socialDecay = 0.2f;

    // It multiplies how fast the needs go down (it is 2 while studying)
    public double decayMultiplier = 1f;

    [Header("Habitación sucia")]
    // While the room is dirty the hygiene goes down faster and cannot be restored above the limit
    public double dirtyHygieneMultiplier = 2f;
    [Range(0, 100)] public double dirtyHygieneLimit = 50f;
    public bool IsRoomDirty { get; set; }
    public double MaxHygiene => IsRoomDirty ? dirtyHygieneLimit : 100f;

    // It serves to indicate that needs have changed 
    public event Action OnNeedsChanged;

    // With this function we update the needs as time goes by 
    void Update()
    {
        if (IsChangingDay || IsGameOver || Time.timeScale == 0f) return;
        hunger = Math.Max(0, hunger - hungerDecay * decayMultiplier * Time.deltaTime);
        energy = Math.Max(0, energy - energyDecay * decayMultiplier * Time.deltaTime);
        double dirtMultiplier = IsRoomDirty ? dirtyHygieneMultiplier : 1f;
        hygiene = Math.Max(0, hygiene - hygieneDecay * decayMultiplier * dirtMultiplier * Time.deltaTime);
        social = Math.Max(0, social - socialDecay * decayMultiplier * Time.deltaTime);

        OnNeedsChanged?.Invoke();
    }

    // When the character eats, showers, etc. We add up a certain amount 
    public void RestoreHunger(double amount)
    {
        hunger = Math.Clamp(hunger + amount, 0, 100);
        OnNeedsChanged?.Invoke();
    }

    public void RestoreEnergy(double amount)
    {
        energy = Math.Clamp(energy + amount, 0, 100);
        OnNeedsChanged?.Invoke();
    }

    public void RestoreHygiene(double amount)
    {
        // If the hygiene was already above the limit it doesn't go down, it just can't go up
        hygiene = Math.Clamp(hygiene + amount, 0, Math.Max(hygiene, MaxHygiene));
        OnNeedsChanged?.Invoke();
    }

    public void RestoreSocial(double amount)
    {
        social = Math.Clamp(social + amount, 0, 100);
        OnNeedsChanged?.Invoke();
    }

    // When the character wins a minigame the study bar goes up
    public void AddStudy(double amount)
    {
        if (IsPreparedForExam || IsGameOver) return;
        study = Math.Clamp(study + amount, 0, StudyGoal);
        OnNeedsChanged?.Invoke();
    }
}
