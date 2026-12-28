using System;
using UnityEngine;

public class StudySchedule
{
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
        remaining -= seconds;
        if (remaining > 0f) return;

        ResetTimer();
        StudyRequested?.Invoke();
    }

    private void ResetTimer()
    {
        remaining = UnityEngine.Random.Range(interval.x, interval.y);
    }
}
