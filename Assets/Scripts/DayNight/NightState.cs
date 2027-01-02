
using System;
using UnityEngine;

public class NightState : TimeState
{
    public override TimeState ManageTime(double hour)
    {
        // Daylight starts at 06:00 and lasts until 18:00.
        if (hour >=  6 && hour < 18)
        {
            return new DayState();
        }

        return this;
    }

    public override void OnStateEnter(TimeManager manager)
    {
 
        Debug.Log("Ha empezado la noche");
    }

    public override void OnStateExit(TimeManager manager)
    {
        Debug.Log("Ha terminado la noche");
    }

    public override void UpdateState(TimeManager manager)
    {
        if (manager.sun == null) return;

        double hour = manager.hour;

        // Treat the hours after midnight as hours 24 to 30 to keep the curve continuous.
        if (hour < 6.0)
        {
            hour += 24.0;
        }

        // Light fades until midnight and brightens again towards dawn.
        double intensity = 0.05 * (1.0 - Math.Sin(Math.PI * (hour - 18.0) / 12.0));

        manager.sun.intensity = (float)Math.Max(0.0, intensity);

        Color sunsetColor = new Color(1f, 0.75f, 0.5f);
        Color nightColor = new Color(0.25f, 0.35f, 0.6f);

        double transition = Math.Clamp(1.0 - Math.Abs(hour - 24.0) / 6.0,0.0,1.0);

        manager.sun.color = Color.Lerp(sunsetColor,nightColor,(float)transition);
    }
}
