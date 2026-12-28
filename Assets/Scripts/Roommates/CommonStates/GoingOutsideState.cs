using UnityEngine;

// State that manages the roommate leaving the apartment.
public class GoingOutsideState : IState
{
    private readonly RoommateController roommate;
    private readonly Transform exit;
    private bool outside;

    public GoingOutsideState(RoommateController roommate, Transform exit)
    {
        this.roommate = roommate;
        this.exit = exit;
    }
    public static bool IsUniversityTime(int hour) => hour >= 9 && hour < 13;

    public void Enter()
    {
        // Move the roommate towards the apartment exit.
        roommate.MoveTo(exit.position);
    }

    public void Execute()
    {
        // No additional actions are required while the roommate is outside.
        if (outside)
        {
            return;
        }

        // Wait until the roommate reaches the exit or navigation fails.
        if (!roommate.TripFailed && !roommate.HasArrived())
        {
            return;
        }

        if (roommate.TripFailed)
        {
            Debug.LogWarning("Álvaro no ha encontrado un camino hasta la salida.", roommate);
        }
            

        // Stop movement and hide the roommate.
        roommate.StopMoving();
        SetOutside(true);
    }

    public void Exit()
    {
        // Stop any remaining movement.
        roommate.StopMoving();

        // Make the roommate visible again when returning to the apartment.
        if (outside) SetOutside(false);
    }

    // Control the visibility of the roommate without disabling its controller.
    private void SetOutside(bool value)
    {
        outside = value;

        // Hide or show all the visual components of the avatar.
        foreach (var part in roommate.GetComponentsInChildren<Renderer>(true))
            part.forceRenderingOff = outside;
    }
}