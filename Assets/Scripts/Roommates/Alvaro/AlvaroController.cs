using UnityEngine;

public class AlvaroController : RoommateController
{
    [SerializeField] private Fridge fridge;
    [SerializeField] private Transform fridgeTarget;
    [SerializeField] private Transform computerSeat;
    [SerializeField] private Computer studyComputer;
    [SerializeField] private Transform apartmentExit;
    [SerializeField] private Vector2 studyInterval = new Vector2(30f, 60f);
    [SerializeField, Min(1)] private float studyDuration = 10f;

    public Fridge Fridge => fridge;
    public Transform ComputerSeat => computerSeat;
    public float StudyDuration => studyDuration;
    public override bool IsComputerOccupied => studying != null && studying.IsUsingComputer;
    public override string DisplayName => "Álvaro";

    private GoingOutsideState university;
    private EatingState eating;
    private StudyingState studying;
    private StudySchedule schedule;
    private bool hungerLow;

    protected override void Awake()
    {
        base.Awake();
        university = new GoingOutsideState(this, apartmentExit);
        eating = new EatingState(this);
        studying = new StudyingState(this, studyComputer);
        schedule = new StudySchedule(studyInterval);
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        if (!enabled) return;
        if (!apartmentExit || !fridge || !fridgeTarget || !computerSeat)
        {
            Debug.LogError("Faltan referencias de Álvaro.", this);
            enabled = false;
            return;
        }
        playerNeeds.OnNeedsChanged += CheckHunger;
        schedule.StudyRequested += StartStudying;
    }

    protected override void OnDisable()
    {
        if (playerNeeds) playerNeeds.OnNeedsChanged -= CheckHunger;
        schedule.StudyRequested -= StartStudying;
        base.OnDisable();
    }

    protected override void OnHourChanged(int hour)
    {
        if (hour >= TimeManager.LastHour || hour < TimeManager.Morning)
            ChangeTo(sleeping);
        else if (GoingOutsideState.IsUniversityTime(hour))
            ChangeTo(university);
        else if (machine.CurrentState == sleeping || machine.CurrentState == university || machine.CurrentState == null)
        {
            ReturnToIdle();
            CheckHunger();
        }
    }

    public override void FinishSpeaking()
    {
        base.FinishSpeaking();
        CheckHunger();
    }

    protected override void Update()
    {
        base.Update();
        if (!clock.IsChangingDay && machine.CurrentState == idle) schedule.Tick(Time.deltaTime);
    }

    public void MoveToFridge() => MoveTo(fridgeTarget.position);

    private void CheckHunger()
    {
        // Solo una visita por bajada de 40, aunque Needs avise cada frame.
        if (machine.CurrentState == speaking || machine.CurrentState == sleeping ||
            machine.CurrentState == university || machine.CurrentState == null) return;
        bool low = playerNeeds.hunger < 40f;
        if (low == hungerLow) return;
        hungerLow = low;
        if (low && fridge.HasFood() && machine.CurrentState != eating)
            machine.ChangeState(eating);
    }

    private void StartStudying()
    {
        if (!studyComputer || studyComputer.IsStudying) return;
        machine.ChangeState(studying);
    }

    protected override (string question, string answer)[] CreateTopics() => new (string, string)[]
    {
        ("¿Qué tal el día?", "He salido a correr por primera vez en meses. He vuelto andando y con dos cruasanes. Uno es para ti."),
        ("¿Has visto mi táper de pasta?", "Sí... y estaba buenísima. Te debo una cena. ¿El jueves te viene bien?"),
        ("¿Seguimos con la serie esta noche?", "Sí, pero volvemos al capítulo de ayer. Me dormí en el sofá y ahora resulta que el vecino tiene un gemelo."),
        ("¿Te apetece salir un rato?", "Venga, vamos a dar una vuelta. Han abierto una heladería en la plaza y quiero probar el de pistacho."),
        ("¿Necesitas algo del súper?", "Leche y café, porfa. Y si quedan mandarinas de las buenas, pilla una malla. Luego te hago un bizum."),
        ("¿Qué hacemos de cena?", "Tortilla. Tú dale la vuelta, que la última vez tuve que despegar media patata del suelo."),
        ("¿Has oído ese ruido esta noche?", "Era yo intentando abrir una bolsa de patatas sin despertarte. Por lo que veo, fatal."),
        ("¿Cómo se llama el gato del patio?", "La vecina lo llama Paco. Yo llevo dos meses llamándolo Manolo y también me hace caso."),
        ("¿Qué echas de menos de casa?", "Los domingos con mis hermanos. Siempre acabábamos discutiendo por quién se quedaba la última croqueta."),
        ("¿Tienes planes para el sábado?", "Quería ir a la sierra. He encontrado una ruta que acaba en un pueblo donde hacen unas migas increíbles. ¿Te apuntas?"),
        ("¿De quién son las tazas del escritorio?", "Mías. Pensaba que eran dos hasta que he levantado los apuntes. Ahora las friego."),
        ("¿Dónde has puesto las llaves de repuesto?", "En el cuenco de la entrada, debajo de los recibos. Algún día vaciaremos ese cuenco y encontraremos un tesoro.")
    };
}
