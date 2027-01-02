using UnityEngine;
using UnityEngine.AI;
using Sunbox.Avatars;

[RequireComponent(typeof(NavMeshAgent))]
// Base controller that defines the common behaviour of all roommates
public abstract class RoommateController : MonoBehaviour, IInteractable
{
    // References to the player, furniture and game clock
    [SerializeField] protected Needs playerNeeds;
    [SerializeField] private Transform[] idleSeats;
    [SerializeField] private Transform tableSeat;
    [SerializeField] private Transform diningChair;
    [SerializeField] private Vector3 diningHipOffset = new Vector3(0f, 0.11f, 0.015f);
    [SerializeField] protected TimeManager clock;
    [SerializeField] private Bed assignedBed;

    // Social points gained by the player during a conversation
    [SerializeField, Range(0, 100)] private int socialReward = 20;

    public abstract string DisplayName { get; }
    public virtual bool IsComputerOccupied => false;
    protected abstract (string question, string answer)[] CreateTopics();
    protected abstract void OnHourChanged(int hour);

    // State machine and common roommate states
    protected readonly StateMachine machine = new StateMachine();
    protected SleepingState sleeping;
    protected IdleState idle;
    protected SpeakingState speaking;
    private CapsuleCollider conversationTarget;
    private static readonly int MoveX = Animator.StringToHash("MoveX");
    private static readonly int MoveY = Animator.StringToHash("MoveY");
    private NavMeshAgent agent;
    protected Animator animator;
    private Transform currentSeat;
    private bool moving;

    protected virtual void Awake()
    {
        // Initialize the navigation component.
        agent = GetComponent<NavMeshAgent>();
        ResolveDiningChair();
        speaking = new SpeakingState(this, playerNeeds, socialReward, CreateTopics());
        sleeping = new SleepingState(this, assignedBed);
        idle = new IdleState(this);
    }

    // Find the dining chair associated with the table seat
    private void ResolveDiningChair()
    {
        if (!tableSeat && idleSeats != null)
        {
            tableSeat = System.Array.Find(idleSeats, seat => seat && seat.name == "TableSeat");
        }
            
        if (!tableSeat || diningChair || !tableSeat.parent)
        {
            return;
        }

        float closest = 1f;
        foreach (Transform item in tableSeat.parent)
        {
            if (!item.name.StartsWith("chairCushion"))
            {
                continue;
            }
            float distance = Vector3.Distance(item.position, tableSeat.position);
            if (distance >= closest)
            {
                continue;
            }
            diningChair = item;
            closest = distance;
        }
    }

    // Calculate the correct hip position when sitting on the dining chair
    private Vector3 DiningHipPosition()
    {
        Vector3 cushion = diningChair.TransformPoint(new Vector3(1f, 2.4f, 1f));
        return cushion + diningChair.rotation * diningHipOffset;
    }

    protected virtual void OnEnable()
    {
        if (!clock || !assignedBed || !playerNeeds || idleSeats == null || idleSeats.Length == 0)
        {
            Debug.LogError("Faltan referencias del compañero en el Inspector.", this);
            enabled = false;
            return;
        }
        clock.HourChanged += OnHourChanged; // Subscribe to the clock event to update the roommate's daily routine
    }

    protected virtual void OnDisable()
    {
        // Unsubscribe from the clock event when the roommate is disabled
        if (clock) clock.HourChanged -= OnHourChanged;
        machine.ChangeState(null); // Exit the current state
        if (conversationTarget) conversationTarget.enabled = false;
    }

    protected void Start()
    {
        // Obtain the Animator from the avatar customization component
        if (TryGetComponent<AvatarCustomization>(out var avatar))
        {
            animator = avatar.Animator;
            if (animator)
            {
                // Let the NavMeshAgent control movement so the walk animation does not move the roommate twice.
                animator.applyRootMotion = false;
            }
        }
    }

    protected virtual bool AllowsInteraction => machine.CurrentState == idle || IsComputerOccupied;

    public bool CanInteract() => isActiveAndEnabled && !clock.IsChangingDay && conversationTarget && conversationTarget.enabled && AllowsInteraction;
    
    //If the character can interact we display the text
    public virtual string GetInteractionText() => CanInteract() ? $"Pulsa E para hablar con {DisplayName}" : "";

    public virtual void Interact(Needs characterNeeds)
    {
        // Temporarily pause the current state to start a conversation.
        if (CanInteract() && characterNeeds == playerNeeds)
            machine.PauseFor(speaking);
    }

    public virtual void FinishSpeaking() => machine.Resume(); //Resume to the previous state

    protected void ChangeTo(IState state)
    {
        if (machine.CurrentState != state) machine.ChangeState(state);
    }

    public void ReturnToIdle() => machine.ChangeState(idle); 

    protected virtual void Update()
    {
        if (clock.IsChangingDay)
        {
            return;
        }
        // Use the current hour to pick a routine without waiting for the next clock event.
        if (machine.CurrentState == null)
        {
            OnHourChanged((int)clock.hour);
        }
        machine.Update(); //Execute the current state

        if (animator == null || animator.runtimeAnimatorController == null)
        {
            return;
        }

        // Update the animator parameters according to the movement direction
        Vector3 localVelocity = transform.InverseTransformDirection(agent.velocity);
        Vector2 movement = agent.speed > 0f ? Vector2.ClampMagnitude(new Vector2(localVelocity.x, localVelocity.z) / agent.speed, 1f) : Vector2.zero;

        animator.SetFloat(MoveX, movement.x);
        animator.SetFloat(MoveY, movement.y);
    }

    public Transform[] IdleSeats => idleSeats;

    // The bedside marker may be outside the walkable area, so use the nearest point on the NavMesh.
    public bool PlaceAtBedside(Vector3 point)
    {
        return agent.isOnNavMesh && NavMesh.SamplePosition(point, out var hit, 1.25f, agent.areaMask) && agent.Warp(hit.position);
    }

    public void MoveToSeat(Transform seat)
    {
        if (!seat)
        {
            return;
        }
        // Keep the walking target in front of the deep sofa cushion.
        float offset = seat == idleSeats[0] ? 1.8f : -0.85f;
        Vector3 target = seat == tableSeat && diningChair ? DiningHipPosition() : seat.position;
        MoveTo(target + seat.forward * offset);
    }


    public void MoveTo(Vector3 point)
    {
        moving = agent.isOnNavMesh &&
            NavMesh.SamplePosition(point, out var hit, 1.25f, agent.areaMask) &&
            agent.SetDestination(hit.position);
        if (!moving) Debug.LogWarning("Destino fuera del NavMesh.", this);
    }

    // Wait for the path calculation before treating a partial route as a failed trip.
    public bool TripFailed => !moving || !agent.isOnNavMesh ||
        (!agent.pathPending && agent.pathStatus != NavMeshPathStatus.PathComplete);

    public bool HasArrived() => !TripFailed && !agent.pathPending &&
        agent.remainingDistance <= agent.stoppingDistance + 0.05f && agent.velocity.sqrMagnitude < 0.01f;

    public void StopMoving()
    {
        moving = false;
        if (agent.isOnNavMesh) agent.ResetPath();
    }

    public void Sit(Transform seat)
    {
        StopMoving();
        currentSeat = seat;
        transform.rotation = seat.rotation;
        EnableInteraction(seat.position + Vector3.up * 0.38f);
    }

    // Keep the interaction trigger on the visible avatar even when the agent stands away from the seat.
    protected void EnableInteraction(Vector3 position)
    {
        if (!conversationTarget)
        {
            var target = new GameObject("ConversationTarget");
            target.transform.SetParent(transform, false);
            conversationTarget = target.AddComponent<CapsuleCollider>();
            conversationTarget.isTrigger = true;
            conversationTarget.radius = 0.24f;
            conversationTarget.height = 0.9f;
        }
        conversationTarget.enabled = true;
        conversationTarget.transform.position = position;
    }

    public void StandUp()
    {
        currentSeat = null;
        if (conversationTarget) conversationTarget.enabled = false;
    }

    protected virtual void LateUpdate()
    {
        if (!animator || !animator.isHuman) return;
        if (sleeping.InBed)
        {
            sleeping.ApplyPose(animator);
            return;
        }
        if (!currentSeat) return;
        Transform hips = animator.GetBoneTransform(HumanBodyBones.Hips);
        bool atDiningChair = currentSeat == tableSeat && diningChair;
        if (atDiningChair || currentSeat == idleSeats[0])
        {
            Vector3 left = animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg).position;
            Vector3 right = animator.GetBoneTransform(HumanBodyBones.RightUpperLeg).position;
            Vector3 support = atDiningChair ? DiningHipPosition() : currentSeat.position;
            hips.position += support - (left + right) * 0.5f;
        }
        else
        {
            hips.position = currentSeat.position;
        }
        conversationTarget.transform.position = hips.position + Vector3.up * 0.38f;
        bool atComputer = IsComputerOccupied;
        if (atComputer)
        {
            Transform spine = animator.GetBoneTransform(HumanBodyBones.Spine);
            spine.rotation = Quaternion.AngleAxis(12f, currentSeat.right) * spine.rotation;
        }

        PoseArm(HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, -1f, atComputer);
        PoseArm(HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, 1f, atComputer);
        BendLeg(HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot);
        BendLeg(HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot);
    }

    private void PoseArm(HumanBodyBones upper, HumanBodyBones lower, HumanBodyBones hand, float side, bool typing)
    {
        Transform shoulder = animator.GetBoneTransform(upper);
        Transform elbow = animator.GetBoneTransform(lower);
        Transform wrist = animator.GetBoneTransform(hand);

        Vector3 upperDirection = currentSeat.TransformDirection(side * 0.06f, -1f, typing ? 0.65f : 0.12f);
        Vector3 lowerDirection = currentSeat.TransformDirection(-side * 0.32f, typing ? -0.15f : -0.65f, 1f);
        shoulder.rotation = Quaternion.FromToRotation(elbow.position - shoulder.position, upperDirection) * shoulder.rotation;
        elbow.rotation = Quaternion.FromToRotation(wrist.position - elbow.position, lowerDirection) * elbow.rotation;
    }

    private void BendLeg(HumanBodyBones thigh, HumanBodyBones shin, HumanBodyBones foot)
    {
        Transform hip = animator.GetBoneTransform(thigh);
        Transform knee = animator.GetBoneTransform(shin);
        Transform ankle = animator.GetBoneTransform(foot);
        // Preserve the foot orientation as rotating the hip and knee also rotates the ankle.
        Quaternion rotation = ankle.rotation;
        hip.rotation = Quaternion.FromToRotation(knee.position - hip.position, currentSeat.forward) * hip.rotation;
        knee.rotation = Quaternion.FromToRotation(ankle.position - knee.position, Vector3.down) * knee.rotation;
        ankle.rotation = rotation;
    }
}
