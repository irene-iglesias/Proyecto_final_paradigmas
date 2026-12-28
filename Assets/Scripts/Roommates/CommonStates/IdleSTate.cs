using System.Collections.Generic;
using UnityEngine;

public class IdleState : IState
{
    // We try to controll that both rommates do not seat in the same place
    private static readonly HashSet<Transform> reserved = new HashSet<Transform>();
    private readonly RoommateController roommate;
    private Transform seat;
    private bool seated;
    private float retryAt;

    // We can use this state for both roommates
    public IdleState(RoommateController roommate)
    {
        this.roommate = roommate;
    }

    public void Enter() => ChangeSeat();

    public void ChangeSeat()
    {
        Transform[] seats = roommate.IdleSeats;  // Seats where roommates can place
        int start = Random.Range(0, seats.Length);
        // Obtain the available seats and select one randomly
        for (int i = 0; i < seats.Length; i++)
        {
            Transform next = seats[(start + i) % seats.Length];
            if (!next || !reserved.Add(next))
            {
                continue;
            }

            if (seat)
            {
                reserved.Remove(seat);
            }
            roommate.StandUp();
            seat = next;
            seated = false;
            roommate.MoveToSeat(seat);
            return;
        }
        retryAt = Time.time + 2f;
    }

    public void Execute()
    {
        if (seated) // If the character is seated it doesn't have to do anything
        {
            return; 
        }
        if (!seat) 
        {
            if (Time.time >= retryAt)
            {
                ChangeSeat();
            }
            return;
        }
        if (roommate.TripFailed)
        {
            Exit();
            retryAt = Time.time + 2f;
            return;
        }
        if (!roommate.HasArrived())
        {
            return; 
        }
        roommate.Sit(seat);
        seated = true;
    }

    public void Exit()
    {
        // Release the reserved seat and reset the state variables
        reserved.Remove(seat);
        seat = null;
        seated = false;

        // Return the roommate to a standing position and stop movement
        roommate.StandUp();
        roommate.StopMoving();
    }
}
