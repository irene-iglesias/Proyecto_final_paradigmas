using UnityEngine;

public class EatingState : IState
{
    private readonly RoommateController roommate;
    private bool eating;
    private float elapsed;

    public EatingState(RoommateController roommate)
    {
        this.roommate = roommate;
    }

    public void Enter()
    {
        eating = false;
        elapsed = 0f;
        roommate.MoveToFridge();
    }

    public void Execute()
    {
        if (!eating)
        {
            if (roommate.TripFailed)
            {
                roommate.ReturnToIdle();
                return;
            }
            if (!roommate.HasArrived())
            {
                return; 
            }

            roommate.StopMoving();
            if (!roommate.Fridge.TakeFood())
            {
                roommate.ReturnToIdle();
                return;
            }
            eating = true;
            Debug.Log($"Álvaro ha robado una ración. Quedan {roommate.Fridge.currentFood}.");
        }

        elapsed += Time.deltaTime;
        if (elapsed >= 5f)
        {
            roommate.ReturnToIdle();
        }
            
    }

    public void Exit()
    {
        roommate.StopMoving();
    }
}
