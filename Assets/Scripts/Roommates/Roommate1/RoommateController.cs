using UnityEngine;
using UnityEngine.AI;
using Sunbox.Avatars;

[RequireComponent(typeof(NavMeshAgent))]
public class RoommateController : MonoBehaviour, IInteractable
{
    [SerializeField] private Needs playerNeeds;
    [SerializeField] private Fridge fridge;
    [SerializeField] private Transform fridgeTarget;
    [SerializeField] private Transform[] idleSeats;
    [SerializeField] private Transform computerSeat;
    [SerializeField] private Transform tableSeat;
    [SerializeField] private Transform diningChair;
    [SerializeField] private Vector3 diningHipOffset = new Vector3(0f, 0.11f, 0.015f);
    [SerializeField] private Vector2 studyInterval = new Vector2(30f, 60f);
    [SerializeField, Min(1)] private float studyDuration = 10f;

    public Fridge Fridge => fridge;
    public Transform ComputerSeat => computerSeat;
    public float StudyDuration => studyDuration;
    public bool IsComputerOccupied => studying != null && studying.IsUsingComputer;

    private static readonly int MoveX = Animator.StringToHash("MoveX");
    private static readonly int MoveY = Animator.StringToHash("MoveY");
    private readonly StateMachine machine = new StateMachine();
    private IdleState idle;
    private EatingState eating;
    private StudyingState studying;
    [SerializeField, Range(0, 100)] private int socialReward = 20;
    private SpeakingState speaking;
    private CapsuleCollider conversationTarget;
    private StudySchedule schedule;
    private bool hungerLow;
    private NavMeshAgent agent;
    private Animator animator;
    private Transform currentSeat;
    private bool moving;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        ResolveDiningChair();
        speaking = new SpeakingState(this, playerNeeds, socialReward);
        idle = new IdleState(this);
        eating = new EatingState(this);
        studying = new StudyingState(this);
        schedule = new StudySchedule(studyInterval);
    }

    // Tambi�n admite escenas abiertas antes de a�adir las referencias a la silla.
    private void ResolveDiningChair()
    {
        if (!tableSeat && idleSeats != null)
            tableSeat = System.Array.Find(idleSeats, seat => seat && seat.name == "TableSeat");
        if (!tableSeat || diningChair || !tableSeat.parent) return;

        float closest = 1f;
        foreach (Transform item in tableSeat.parent)
        {
            if (!item.name.StartsWith("chairCushion")) continue;
            float distance = Vector3.Distance(item.position, tableSeat.position);
            if (distance >= closest) continue;
            diningChair = item;
            closest = distance;
        }
    }

    private Vector3 DiningHipPosition()
    {
        // Centro del coj�n en las coordenadas del FBX chairCushion.
        Vector3 cushion = diningChair.TransformPoint(new Vector3(1f, 2.4f, 1f));
        return cushion + diningChair.rotation * diningHipOffset;
    }

    private void OnEnable()
    {
        if (!playerNeeds || !fridge || !fridgeTarget || !computerSeat || idleSeats == null || idleSeats.Length == 0)
        {
            Debug.LogError("Faltan referencias del compa�ero en el Inspector.", this);
            enabled = false;
            return;
        }
        playerNeeds.OnNeedsChanged += CheckHunger;
        schedule.StudyRequested += StartStudying;
    }

    private void OnDisable()
    {
        if (playerNeeds) playerNeeds.OnNeedsChanged -= CheckHunger;
        schedule.StudyRequested -= StartStudying;
        machine.ChangeState(null);
        if (conversationTarget) conversationTarget.enabled = false;
    }

    private void Start()
    {
        if (TryGetComponent<AvatarCustomization>(out var avatar))
        {
            animator = avatar.Animator;
            if (animator) animator.applyRootMotion = false;
        }
    }

    public bool CanInteract() => isActiveAndEnabled && currentSeat &&
        (machine.CurrentState == idle || machine.CurrentState == studying);

    public string GetInteractionText() => CanInteract() ? "Pulsa E para hablar con Álvaro" : "";

    public void Interact(Needs characterNeeds)
    {
        if (CanInteract() && characterNeeds == playerNeeds)
            machine.PauseFor(speaking);
    }

    public void FinishSpeaking()
    {
        machine.Resume();
        CheckHunger();
    }

    private void CheckHunger()
    {
        // Solo una visita por bajada de 40, aunque Needs avise cada frame.
        if (machine.CurrentState == speaking) return;
        bool low = playerNeeds.hunger < 40f;
        if (low == hungerLow) return;
        hungerLow = low;
        if (low && fridge.HasFood() && machine.CurrentState != eating)
            machine.ChangeState(eating);
    }

    private void StartStudying()
    {
        machine.ChangeState(studying);
    }

    public void ReturnToIdle() => machine.ChangeState(idle);

    private void Update()
    {
        if (machine.CurrentState == null)
        {
            ReturnToIdle();
            CheckHunger();
        }
        if (machine.CurrentState == idle) schedule.Tick(Time.deltaTime);
        machine.Update();

        if (animator == null || animator.runtimeAnimatorController == null)
        {
            return;
        }

        Vector3 localVelocity = transform.InverseTransformDirection(agent.velocity);
        Vector2 movement = agent.speed > 0f
            ? Vector2.ClampMagnitude(new Vector2(localVelocity.x, localVelocity.z) / agent.speed, 1f)
            : Vector2.zero;

        animator.SetFloat(MoveX, movement.x);
        animator.SetFloat(MoveY, movement.y);
    }
    public Transform ChooseSeat() => idleSeats[Random.Range(0, idleSeats.Length)];

    public void MoveToSeat(Transform seat)
    {
        if (!seat) return;
        // Al sof� se llega por delante y a las sillas por detr�s.
        float offset = seat == idleSeats[0] ? 0.85f : -0.85f;
        Vector3 target = seat == tableSeat && diningChair ? DiningHipPosition() : seat.position;
        MoveTo(target + seat.forward * offset);
    }

    public void MoveToFridge() => MoveTo(fridgeTarget.position);

    private void MoveTo(Vector3 point)
    {
        moving = agent.isOnNavMesh &&
            NavMesh.SamplePosition(point, out var hit, 1.25f, agent.areaMask) &&
            agent.SetDestination(hit.position);
        if (!moving) Debug.LogWarning("Destino fuera del NavMesh.", this);
    }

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
        // El agente se queda en el pasillo. El rayo debe detectar el torso sentado.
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
        conversationTarget.transform.position = seat.position + Vector3.up * 0.38f;
        transform.rotation = seat.rotation;
    }

    public void StandUp()
    {
        currentSeat = null;
        if (conversationTarget) conversationTarget.enabled = false;
    }

    // El agente queda en el pasillo. Solo se coloca el esqueleto en el asiento.
    private void LateUpdate()
    {
        if (!currentSeat || !animator || !animator.isHuman) return;
        Transform hips = animator.GetBoneTransform(HumanBodyBones.Hips);
        if (currentSeat == tableSeat && diningChair)
        {
            // El pivote de Hips puede estar desplazado respecto al apoyo real.
            Vector3 left = animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg).position;
            Vector3 right = animator.GetBoneTransform(HumanBodyBones.RightUpperLeg).position;
            hips.position += DiningHipPosition() - (left + right) * 0.5f;
        }
        else
        {
            hips.position = currentSeat.position;
        }
        conversationTarget.transform.position = hips.position + Vector3.up * 0.38f;
        bool atComputer = currentSeat == computerSeat;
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

        // Codos adelantados al escribir y manos sobre los muslos en reposo.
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
        Quaternion rotation = ankle.rotation;
        hip.rotation = Quaternion.FromToRotation(knee.position - hip.position, currentSeat.forward) * hip.rotation;
        knee.rotation = Quaternion.FromToRotation(ankle.position - knee.position, Vector3.down) * knee.rotation;
        ankle.rotation = rotation;
    }
}
