using System;
using UnityEngine;
using TMPro;

public class TimeManager : MonoBehaviour
{
    public const int Morning = 8;
    public const int LastHour = 22;
    public const int ClosingTime = 23;
    public const int LastDay = 7;

    public double hour = Morning;
    public int day = 1;
    public double secondsPerGameHour = 20.0;
    public Light sun;
    public TextMeshProUGUI clockText;

    public event Action<int> HourChanged;
    public event Action<int> OnDayEnding;
    public event Action<int> OnNewDay;
    public event Action OnWeekFinished;
    public bool IsChangingDay { get; private set; }
    public bool IsGameOver { get; private set; }
    public bool IsFastForwarding { get; set; }

    private int lastHour = -1;
    private TimeState currentState;
    private DayTransition overlay;
    private float elapsed;
    private bool morningStarted;
    private const float FadeDuration = 0.75f;
    private const float MorningAt = FadeDuration + 0.8f;
    private const float FadeOutAt = MorningAt + 1f;

    void Start()
    {
        overlay = new DayTransition(transform);
        if (clockText)
        {
            var parent = clockText.transform.parent;
            var panel = ApartmentUi.HudPanel(parent, "ClockPanel", true, new Vector2(136, 88));
            var rect = clockText.rectTransform;
            rect.SetParent(panel.transform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            clockText.alignment = TextAlignmentOptions.Center;
            clockText.fontSize = 28;
            ApartmentUi.StyleText(clockText, ApartmentUi.Paper, true);
        }
        hour = Math.Clamp(hour, Morning, ClosingTime);
        currentState = hour < 18 ? new DayState() : new NightState();
        currentState.OnStateEnter(this);
        AdvanceHours(0);
        RefreshScene();
    }

    void Update()
    {
        if (IsGameOver || Time.timeScale == 0f) return;

        if (IsChangingDay)
        {
            UpdateTransition(Time.deltaTime);
            return;
        }

        // During fast-forward, the current activity advances the clock.
        if (!IsFastForwarding && secondsPerGameHour > 0)
            AdvanceHours(Time.deltaTime / secondsPerGameHour);
        overlay.UpdateWarning(Time.deltaTime);
        RefreshScene();
    }

    public void AdvanceHours(double hours)
    {
        if (IsGameOver || IsChangingDay || hours < 0 || double.IsNaN(hours)) return;
        // An activity cannot use up time from the next day.
        hour = Math.Clamp(hour + hours, Morning, ClosingTime);
        if (hour >= ClosingTime)
        {
            IsChangingDay = true;
            morningStarted = false;
            elapsed = 0;
            overlay.ShowEvening(day);
            NotifyHour();
            OnDayEnding?.Invoke(day);
            return;
        }
        NotifyHour();
    }

    private void NotifyHour()
    {
        // Notify subscribers only when the displayed hour changes.
        if (lastHour == (int)hour) return;
        lastHour = (int)hour;
        if (lastHour == LastHour) overlay.ShowWarning();
        HourChanged?.Invoke(lastHour);
    }

    private void UpdateTransition(float delta)
    {
        elapsed += delta;
        // Switch days while the screen is fully opaque to hide the change in lighting.
        if (!morningStarted && elapsed >= MorningAt)
        {
            if (day >= LastDay)
            {
                EndGame();
                OnWeekFinished?.Invoke();
                return;
            }

            morningStarted = true;
            day++;
            hour = Morning;
            RefreshScene();
            overlay.ShowMorning(day);
            OnNewDay?.Invoke(day);
            NotifyHour();
        }

        float opacity = Mathf.Min(elapsed / FadeDuration, 1f - (elapsed - FadeOutAt) / FadeDuration);
        overlay.SetOpacity(Mathf.Clamp01(opacity));
        if (elapsed >= FadeOutAt + FadeDuration) IsChangingDay = false;
    }

    internal void EndGame()
    {
        IsGameOver = true;
        overlay?.SetOpacity(0);
    }

    private void RefreshScene()
    {
        TimeState nextState = currentState.ManageTime(hour);
        if (nextState != currentState)
        {
            currentState.OnStateExit(this);
            currentState = nextState;
            currentState.OnStateEnter(this);
        }

        if (sun != null)
        {
            currentState.UpdateState(this);
            float angle = (float)(hour / 24.0 * 360.0 - 90.0);
            sun.transform.rotation = Quaternion.Euler(angle, -30f, 0);
        }

        if (clockText != null)
            clockText.text = $"<size=70%><color=#F6CA8D>Día {day}</color></size>\n{(int)hour:00}:{(int)((hour - (int)hour) * 60):00}";
    }
}
