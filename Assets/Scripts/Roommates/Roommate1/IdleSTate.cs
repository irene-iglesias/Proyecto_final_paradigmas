using UnityEngine;

public class IdleState : IState
{
    private readonly RoommateController roommate;
    private Transform seat;

    public IdleState(RoommateController roommate)
    {
        this.roommate = roommate;
    }

    public void Enter()
    {
        seat = roommate.ChooseSeat();
        roommate.MoveToSeat(seat);
    }

    public void Execute()
    {
        if (seat != null && roommate.HasArrived())
        {
            roommate.Sit(seat);
            seat = null;
        }
    }

    public void Exit()
    {
        roommate.StandUp();
        roommate.StopMoving();
    }
}
