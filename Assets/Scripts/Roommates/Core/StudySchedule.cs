using System;
using UnityEngine;

// Schedules study requests at random time intervals.
public class StudySchedule
{
    // Event raised when it is time to study.
    public event Action StudyRequested;
    private readonly Vector2 interval;
    private float remaining;

    public StudySchedule(Vector2 interval)
    {
        this.interval = interval;
        ResetTimer();
    }

    public void Tick(float seconds)
    {
        // Decrease the remaining time.
        remaining -= seconds;

        // Wait until the timer has expired.
        if (remaining > 0f)
        {
            return;
        }

        // Reset the timer and notify all subscribers.
        ResetTimer();
        StudyRequested?.Invoke();
    }

    // Generate a new random time interval.
    private void ResetTimer()
    {
        remaining = UnityEngine.Random.Range(interval.x, interval.y);
    }
}