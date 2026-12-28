using UnityEngine;

public class VegaController : RoommateController
{
    public override string DisplayName => "Vega";

    [SerializeField] private AudioClip musicClip;
    [SerializeField] private Transform danceFloor;
    private PartyDance dance;
    private AnimatorCullingMode previousCulling;
    private PlayingMusicState playingMusic;
    private PartyingState party;
    private bool partyPending;
    private int lastPartyRoll = -1;
    private int partyWeek;
    private int partiesThisWeek;
    private int musicHour;
    private bool musicPending;

    public bool IsPlayingMusic { get; private set; }
    public event System.Action<bool> MusicChanged;

    protected override void Awake()
    {
        base.Awake();
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 0f;
        source.volume = 0.65f;
        source.clip = musicClip;
        dance = new PartyDance(danceFloor, source);
        playingMusic = new PlayingMusicState(this, source);
        party = new PartyingState(this, playingMusic, playerNeeds, clock);
        musicHour = Random.Range(14, 19);
    }

    [ContextMenu("Probar música")]
    private void RequestMusic()
    {
        if (Application.isPlaying && !IsPlayingMusic) musicPending = true;
    }

    internal void NotifyMusic(bool playing)
    {
        IsPlayingMusic = playing;
        MusicChanged?.Invoke(playing);
    }

    protected override bool AllowsInteraction => IsPlayingMusic || base.AllowsInteraction;

    public override string GetInteractionText()
    {
        if (machine.CurrentState == party && CanInteract()) return "Pulsa E para hablar con Vega en la fiesta";
        if (IsPlayingMusic && CanInteract()) return "Pulsa E para pedirle a Vega que baje la música";
        return base.GetInteractionText();
    }

    public override void Interact(Needs characterNeeds)
    {
        if (!IsPlayingMusic)
        {
            base.Interact(characterNeeds);
            return;
        }

        if (!CanInteract() || characterNeeds != playerNeeds) return;
        if (machine.CurrentState == party) party.OpenInvitation();
        else machine.Resume();
    }

    internal void GoToDanceFloor()
    {
        MoveTo(danceFloor.position);
    }

    internal void StartDancing()
    {
        StopMoving();
        // El Animator debe renovar la pose aunque el jugador mire hacia otro lado.
        if (animator)
        {
            previousCulling = animator.cullingMode;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        }
        transform.rotation = danceFloor.rotation * Quaternion.Euler(0, 205f, 0);
        EnableInteraction(transform.position + Vector3.up * 1.15f);
        dance.SetActive(true);
    }

    internal void StopDancing()
    {
        if (dance.Active && animator) animator.cullingMode = previousCulling;
        dance.SetActive(false);
        StopMoving();
        StandUp();
    }

    protected override void LateUpdate()
    {
        base.LateUpdate();
        if (dance.Active) dance.Animate(animator, transform);
    }

    internal void EndParty()
    {
        if (machine.CurrentState == party) ReturnToIdle();
    }

    [ContextMenu("Probar fiesta")]
    private void RequestParty()
    {
        if (Application.isPlaying && clock.hour >= 11 && !clock.IsChangingDay && machine.CurrentState != party)
        {
            lastPartyRoll = clock.day;
            partyPending = true;
        }
    }

    // Un único sorteo por tarde, incluso si el reloj se salta las 19:00.
    private void PlanParty()
    {
        if (lastPartyRoll == clock.day) return;
        lastPartyRoll = clock.day;
        int week = (clock.day - 1) / 7;
        if (week != partyWeek)
        {
            partyWeek = week;
            partiesThisWeek = 0;
        }
        partyPending = partiesThisWeek < 3 && Random.value < 0.35f;
    }

    protected override void Update()
    {
        base.Update();
        if (partyPending && CanInteract() && (machine.CurrentState == idle || machine.CurrentState == playingMusic))
        {
            partyPending = false;
            musicPending = false;
            partiesThisWeek++;
            // Salir de Idle libera la silla para Álvaro.
            machine.ChangeState(party);
            return;
        }
        // Espera a que termine el diálogo o el trayecto hasta el asiento.
        if (musicPending && machine.CurrentState == idle && CanInteract())
        {
            musicPending = false;
            if (musicClip) machine.PauseFor(playingMusic);
        }
    }

    protected override void OnHourChanged(int hour)
    {
        if (hour == musicHour && machine.CurrentState != party) RequestMusic();
        if (hour >= 19 && hour < TimeManager.ClosingTime)
        {
            musicPending = false;
            PlanParty();
        }

        if (hour >= TimeManager.ClosingTime)
        {
            partyPending = false;
            musicPending = false;
            // Cierra también el diálogo antes del fundido de fin de día.
            machine.ChangeState(null);
            musicHour = Random.Range(14, 19);
        }
        else if (hour < 11)
        {
            sleeping.StartInBed = true;
            ChangeTo(sleeping);
        }
        else if (machine.CurrentState == null || machine.CurrentState == sleeping)
        {
            ReturnToIdle();
        }
        else if (!partyPending && !musicPending && machine.CurrentState == idle && hour % 2 == 1)
        {
            // Si el otro sitio está libre, cambia de ambiente cada dos horas.
            idle.ChangeSeat();
        }
    }

    protected override (string question, string answer)[] CreateTopics() => new (string, string)[]
    {
        ("¿Qué tal anoche?", "Salimos a tomar algo y acabamos desayunando churros con el portero de la discoteca. Se llama Luis."),
        ("¿Por qué hay un cono en la cocina?", "Es un disfraz de mi amiga Bea. Iba de obra pública. El chaleco reflectante lo tengo yo."),
        ("¿De quién es la chaqueta del sofá?", "¡Mía! Llevo dos días preguntando en el grupo si alguien se la llevó. No digas nada, porfa."),
        ("¿Tú cómo conoces a tanta gente?", "Haciendo cola en el baño. En diez minutos te enteras de tres dramas y haces dos amigas."),
        ("¿Vienes a por pan?", "Sí, pero vamos por la plaza. Quiero ver si el chico de la frutería me sigue saludando después del karaoke."),
        ("¿Qué canción eliges en el karaoke?", "Una a dúo, siempre. Así, cuando llega la nota alta, te paso el micro a ti."),
        ("¿Has empezado a estudiar?", "He subrayado medio tema y he organizado un grupo de repaso. De momento solo hemos votado dónde merendar."),
        ("¿Qué desayunas cuando te levantas tan tarde?", "Lo que haya. Hoy ha sido un trozo de pizza y una mandarina. Equilibrio."),
        ("¿De dónde has sacado esas zapatillas?", "Me las regaló mi hermana después de verme volver descalza de una boda. Desde entonces bailo hasta el cierre."),
        ("¿Qué plan tienes para el viernes?", "Cena en casa de Bea. Cada uno lleva algo de su pueblo. Yo llevo la tortilla de mi abuela, si me sale."),
        ("¿Por qué hay purpurina en el pasillo?", "Se me abrió el neceser. Ya he pasado la aspiradora dos veces, así que creo que ahora es parte del suelo."),
        ("¿Qué haces cuando tienes un mal día?", "Llamo a mi padre y salgo a dar una vuelta. ¿Te apetece que demos una? Hoy te escucho yo.")
    };
}
