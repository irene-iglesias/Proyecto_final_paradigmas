using UnityEngine;

// State that manages Álvaro taking food from the fridge and eating.
public class EatingState : IState
{
    private readonly AlvaroController roommate;
    private bool eating;
    private float elapsed;

    public EatingState(AlvaroController roommate)
    {
        this.roommate = roommate;
    }

    public void Enter()
    {
        // Reset the state variables.
        eating = false;
        elapsed = 0f;

        // Move Álvaro towards the fridge.
        roommate.MoveToFridge();
    }

    public void Execute()
    {
        if (!eating)
        {
            // Return to the Idle state if navigation fails.
            if (roommate.TripFailed)
            {
                roommate.ReturnToIdle();
                return;
            }

            // Wait until Álvaro reaches the fridge.
            if (!roommate.HasArrived())
            {
                return;
            }

            roommate.StopMoving();

            // Attempt to take food from the fridge.
            // Return to the Idle state if no food is available.
            if (!roommate.Fridge.TakeFood())
            {
                roommate.ReturnToIdle();
                return;
            }

            // Start eating after successfully taking food.
            eating = true;

            Debug.Log($"Álvaro ha robado una ración. Quedan {roommate.Fridge.currentFood}.");
        }

        // Calculate the time spent eating.
        elapsed += Time.deltaTime;

        // Return to the Idle state after five seconds.
        if (elapsed >= 5f)
        {
            roommate.ReturnToIdle();
        }
    }

    public void Exit()
    {
        // Ensure that Álvaro stops moving when leaving the state.
        roommate.StopMoving();
    }
}