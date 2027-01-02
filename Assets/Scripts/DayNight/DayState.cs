
using UnityEngine;
using System; 

public class DayState : TimeState
{
    public override TimeState ManageTime(double hour)
    {
        // Night lighting applies from 18:00 until 06:00.
        if (hour >= 18f || hour < 6f)
        {
            return new NightState();
        }

        return this;
    }

    public override void OnStateEnter(TimeManager manager)
    {
        if (manager.sun != null)
        {
            manager.sun.enabled = true;
        }

        Debug.Log("Ha empezado el dia");
    }

    public override void OnStateExit(TimeManager manager)
    {
        
        Debug.Log("Ha terminado el dia");
    }

    public override void UpdateState(TimeManager manager)
    {

        double hour = manager.hour;
        

        // Sunlight peaks at noon and fades to zero at sunrise and sunset.
        double intensity = Math.Sin(Math.PI * (hour - 6) / 12);

        manager.sun.intensity = (float)Math.Max(0, intensity);

        Color morningColor = new Color(1f, 0.75f, 0.5f);
        Color noonColor = Color.white;

        // Use warmer light near sunrise and sunset and white light at noon.
        double transition = Math.Clamp(1.0 - Math.Abs(hour - 12.0) / 6.0,0.0,1.0);

        manager.sun.color = Color.Lerp(morningColor,noonColor,(float)transition);
    }
}
