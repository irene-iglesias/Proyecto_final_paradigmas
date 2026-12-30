using UnityEngine;

//state that manages alvaro going to the player's bedroom and leaving it dirty
public class MessingState : IState
{
    private const float Duration = 3f;

    private AlvaroController roommate;
    private MessyRoom room;
    private bool arrived;
    private float elapsed;

    public MessingState(AlvaroController roommate, MessyRoom room)
    {
        this.roommate = roommate;
        this.room = room;
    }

    public void Enter()
    {
        arrived = false;
        elapsed = 0f;

        //move Álvaro to the players bedroom
        roommate.MoveTo(room.MessSpot);
    }

    public void Execute()
    {
        if (!arrived)
        {
            //give up until the next day if navigation fails
            if (roommate.TripFailed)
            {
                roommate.FinishMess();
                return;
            }

            //wait until alvaro reaches the bedroom
            if (!roommate.HasArrived())
            {
                return;
            }

            roommate.StopMoving();
            arrived = true;
        }

        //alvaro needs a few seconds to leave everything on the floor
        elapsed += Time.deltaTime;
        if (elapsed < Duration)
        {
            return;
        }

        room.MakeMess();
        roommate.FinishMess();
    }

    public void Exit()
    {
        //ensure that Álvaro stops moving when leaving the state
        roommate.StopMoving();
    }
}
