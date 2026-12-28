using UnityEngine;

public class SleepingState : IState
{
    private readonly RoommateController roommate;
    private readonly Bed bed;
    public bool StartInBed { get; set; }
    private bool atBedside;
    private float retryAt;
    private int approach;
    public bool InBed { get; private set; }

    // We use this state for both roommates, each sleep in a different bed
    public SleepingState(RoommateController roommate, Bed bed)
    {
        this.roommate = roommate;
        this.bed = bed;
    }

    public void Enter()
    {
        atBedside = StartInBed && roommate.PlaceAtBedside(bed.transform.TransformPoint(new Vector3(11.5f, 0, 6f)));
        approach = 0;
        if (atBedside)
        {
            Execute(); 
        }
        else
        {
            WalkToBed(); 
        }
    }

    private void WalkToBed()
    {
        // Local positions of the bed.
        Vector3 point = approach == 0 ? new Vector3(11.5f, 0, 6f) :
                        approach == 1 ? new Vector3(4.8f, 0, -2f) :
                                        new Vector3(-2f, 0, 6f);
        roommate.MoveTo(bed.transform.TransformPoint(point));
        retryAt = Time.time + 2f;
        approach = (approach + 1) % 3;
    }

    public void Execute()
    {
        if (InBed)
        {
            return; 
        }
        if (!atBedside)
        {
            if (roommate.TripFailed)
            {
                if (Time.time >= retryAt) WalkToBed();
                return;
            }
            if (!roommate.HasArrived()) return;
            roommate.StopMoving();
            atBedside = true;
        }

        // Wait until the bed is available
        if (!bed.TryOccupy(roommate.DisplayName))
        {
            return;
        }
        InBed = true;
        roommate.transform.rotation = Quaternion.LookRotation(-bed.transform.forward);
    }

    // Adjust the roommate's position in the bed
    public void ApplyPose(Animator animator)
    {
        Transform hips = animator.GetBoneTransform(HumanBodyBones.Hips);
        hips.position = bed.transform.TransformPoint(new Vector3(6.7f, 2.95f, 6.35f));
        hips.rotation = Quaternion.AngleAxis(90f, bed.transform.right) * hips.rotation;
    }

    public void Exit()
    {
        if (InBed && bed)
        {
            bed.Release();
        }
        InBed = false;
        roommate.StopMoving();
    }
}
