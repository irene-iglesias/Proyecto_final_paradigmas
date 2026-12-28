using UnityEngine;

public class StudyingState : IState
{
    private readonly AlvaroController roommate;
    private float elapsed;
    public bool IsUsingComputer { get; private set; }

    public StudyingState(AlvaroController roommate)
    {
        this.roommate = roommate;
    }

    public void Enter()
    {
        elapsed = 0f;
        roommate.MoveToSeat(roommate.ComputerSeat);
    }

    public void Execute()
    {
        if (!IsUsingComputer)
        {
            if (roommate.TripFailed)
            {
                roommate.ReturnToIdle();
                return;
            }
            if (!roommate.HasArrived()) return;

            roommate.Sit(roommate.ComputerSeat);
            IsUsingComputer = true;
        }

        elapsed += Time.deltaTime;
        if (elapsed >= roommate.StudyDuration) roommate.ReturnToIdle();
    }

    public void Exit()
    {
        IsUsingComputer = false;
        roommate.StandUp();
        roommate.StopMoving();
    }
}
