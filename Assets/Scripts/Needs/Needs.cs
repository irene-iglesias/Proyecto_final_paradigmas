using System;
using UnityEngine;

//needs of the player: they go down over time and go up when we eat, sleep, shower or talk
public class Needs : MonoBehaviour
{
    [SerializeField] private TimeManager clock;

    //we define each need, from 0 to 100
    [Range(0, 100)] public double hunger = 100f;
    [Range(0, 100)] public double energy = 100f;
    [Range(0, 100)] public double hygiene = 100f;
    [Range(0, 100)] public double social = 100f;

    //study points and how many we need to win
    public const int StudyGoal = 140;
    [Range(0, StudyGoal)] public double study = 0f;

    //how much each need goes down per second
    public double hungerDecay = 0.5f;
    public double energyDecay = 0.3f;
    public double hygieneDecay = 0.2f;
    public double socialDecay = 0.2f;

    //it multiplies how fast the needs go down (it is 2 while studying)
    public double decayMultiplier = 1f;

    //while the room is dirty the hygiene goes down faster and cannot be restored above the limit
    public double dirtyHygieneMultiplier = 2f;
    [Range(0, 100)] public double dirtyHygieneLimit = 50f;
    public bool IsRoomDirty { get; set; }

    //it tells other scripts that the needs have changed
    public event Action OnNeedsChanged;

    public bool IsChangingDay
    {
        get { return clock && clock.IsChangingDay; }
    }

    public bool IsGameOver
    {
        get { return clock && clock.IsGameOver; }
    }

    public bool IsPreparedForExam
    {
        get { return study >= StudyGoal; }
    }

    //maximum hygiene that we can restore
    public double MaxHygiene
    {
        get
        {
            if (IsRoomDirty)
            {
                return dirtyHygieneLimit;
            }
            else
            {
                return 100f;
            }
        }
    }

    //start listening to the change of day
    private void OnEnable()
    {
        if (clock)
        {
            clock.OnNewDay += ApplyNight;
        }
    }

    //stop listening to the change of day
    private void OnDisable()
    {
        if (clock)
        {
            clock.OnNewDay -= ApplyNight;
        }
    }

    //at night we recover energy, but we lose hunger and hygiene
    private void ApplyNight(int day)
    {
        energy = Math.Min(100f, energy + 80f);
        hunger = Math.Max(0f, hunger - 15f);
        hygiene = Math.Max(0f, hygiene - 10f);
        OnNeedsChanged?.Invoke();
    }

    //update the needs as time goes by
    void Update()
    {
        if (IsChangingDay || IsGameOver || Time.timeScale == 0f)
        {
            return;
        }

        //the hygiene goes down faster if the room is dirty
        double dirtMultiplier = 1f;
        if (IsRoomDirty)
        {
            dirtMultiplier = dirtyHygieneMultiplier;
        }

        hunger = Math.Max(0, hunger - hungerDecay * decayMultiplier * Time.deltaTime);
        energy = Math.Max(0, energy - energyDecay * decayMultiplier * Time.deltaTime);
        hygiene = Math.Max(0, hygiene - hygieneDecay * decayMultiplier * dirtMultiplier * Time.deltaTime);
        social = Math.Max(0, social - socialDecay * decayMultiplier * Time.deltaTime);

        OnNeedsChanged?.Invoke();
    }

    //when the character eats, showers, etc. we add up a certain amount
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
        //if the hygiene was already above the limit it doesn't go down, it just can't go up
        hygiene = Math.Clamp(hygiene + amount, 0, Math.Max(hygiene, MaxHygiene));
        OnNeedsChanged?.Invoke();
    }

    public void RestoreSocial(double amount)
    {
        social = Math.Clamp(social + amount, 0, 100);
        OnNeedsChanged?.Invoke();
    }

    //when the character wins a minigame the study bar goes up
    public void AddStudy(double amount)
    {
        if (IsPreparedForExam || IsGameOver)
        {
            return;
        }

        study = Math.Clamp(study + amount, 0, StudyGoal);
        OnNeedsChanged?.Invoke();
    }
}