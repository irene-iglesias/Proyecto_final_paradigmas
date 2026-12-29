using UnityEngine;

// State that manages Álvaro studying at the computer.
public class StudyingState : IState
{
    private readonly AlvaroController roommate;
    private readonly Computer computer;
    private float elapsed;
    public bool IsUsingComputer { get; private set; }

    public StudyingState(AlvaroController roommate, Computer computer)
    {
        this.roommate = roommate;
        this.computer = computer;
    }

    public void Enter()
    { 
        elapsed = 0f;
        computer.IsReservedByAlvaro = true;
        // Move Álvaro towards the computer seat.
        roommate.MoveToSeat(roommate.ComputerSeat);
    }

    public void Execute()
    {
        // Check whether Álvaro has reached the computer.
        if (!IsUsingComputer)
        {
            // Return to the Idle state if navigation fails.
            if (roommate.TripFailed)
            {
                roommate.ReturnToIdle();
                return;
            }

            // Wait until Álvaro reaches the computer seat.
            if (!roommate.HasArrived())
            {
                return;
            }

            // Sit down and mark the computer as occupied.
            roommate.Sit(roommate.ComputerSeat);
            IsUsingComputer = true;
        }

        elapsed += Time.deltaTime;

        // Return to the Idle state when the study duration is reached.
        if (elapsed >= roommate.StudyDuration) roommate.ReturnToIdle();
    }

    public void Exit()
    {
        // Release the computer and return Álvaro to a standing position.
        if (computer) computer.IsReservedByAlvaro = false;
        IsUsingComputer = false;
        roommate.StandUp();
        roommate.StopMoving();
    }
}
