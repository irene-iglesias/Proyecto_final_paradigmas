using UnityEngine;

public class VegaController : RoommateController
{
    public override string DisplayName => "Vega";

    [SerializeField] private AudioClip musicClip; //Music that Vega reproduce 
    [SerializeField] private Transform danceFloor; //Position of the dance floor
    private PartyDance dance;
    private AnimatorCullingMode previousCulling;
    private PlayingMusicState playingMusic;
    private PartyingState party;
    private bool partyPending;
    private int lastPartyRoll = -1;
    private int partiesStarted;
    private int musicHour;
    private bool musicPending;

    public bool IsPlayingMusic { get; private set; } // Indicate if Vega is reproducing music
    public event System.Action<bool> MusicChanged; // Event to notify other components when the music starts or ends 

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
        if (Application.isPlaying && !IsPlayingMusic)
        {
            musicPending = true;
        }
    }

    internal void NotifyMusic(bool playing)
    {
        IsPlayingMusic = playing;
        MusicChanged?.Invoke(playing);
    }

    protected override bool AllowsInteraction => IsPlayingMusic || base.AllowsInteraction;

    public override string GetInteractionText()
    {
        if (machine.CurrentState == party && CanInteract())
        {
            return "Pulsa E para hablar con Vega en la fiesta";
        }
        if (IsPlayingMusic && CanInteract())
        {
            return "Pulsa E para pedirle a Vega que baje la música";
        }
        return base.GetInteractionText();
    }

    public override void Interact(Needs characterNeeds)
    {
        if (!IsPlayingMusic)
        {
            base.Interact(characterNeeds);
            return;
        }

        if (!CanInteract() || characterNeeds != playerNeeds)
        {
            return;
        }
        if (machine.CurrentState == party)
        {
            party.OpenInvitation();
        }
        else
        {
            machine.Resume();
        }
    }

    internal void GoToDanceFloor()
    {
        MoveTo(danceFloor.position);
    }

    internal void StartDancing()
    {
        StopMoving();

        // The animation to allow the character to dance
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
        // Return to the normal animation
        if (dance.Active && animator)
        {
            animator.cullingMode = previousCulling;
        }
        dance.SetActive(false);
        StopMoving();
        StandUp();
    }

    protected override void LateUpdate()
    {
        base.LateUpdate();
        if (dance.Active)
        {
            dance.Animate(animator, transform);
        }
    }

    internal void EndParty()
    {
        if (machine.CurrentState == party)
        {
            ReturnToIdle();
        }
    }


    // Manually request time off to conduct tests.
    [ContextMenu("Probar fiesta")]
    private void RequestParty()
    {
        if (Application.isPlaying && clock.hour >= 11 && !clock.IsChangingDay && machine.CurrentState != party)
        {
            lastPartyRoll = clock.day;
            partyPending = true;
        }
    }

    // This method decides randomly if there is going to be a party
    private void PlanParty()
    {
        if (lastPartyRoll == clock.day)
        {
            return;
        }
        lastPartyRoll = clock.day;
        partyPending = partiesStarted < 3 && Random.value < 0.35f;
    }

    protected override void Update()
    {
        base.Update();
        //Vega is in idle or playing music 
        if (partyPending && CanInteract() && (machine.CurrentState == idle || machine.CurrentState == playingMusic))
        {
            partyPending = false;
            musicPending = false;
            partiesStarted++;
            machine.ChangeState(party); //We change the state to party
            return;
        }
        if (musicPending && machine.CurrentState == idle && CanInteract())
        {
            musicPending = false;
            if (musicClip)
            {
                machine.PauseFor(playingMusic);
            }
        }
    }

    protected override void OnHourChanged(int hour)
    {
        // Request music playback at the scheduled hour.
        if (hour == musicHour && machine.CurrentState != party)
        {
            RequestMusic();
        }

        // Determine whether Vega will organize a party that evening
        if (hour >= 19 && hour < TimeManager.ClosingTime)
        {
            musicPending = false;
            PlanParty();
        }

        // End all activities when the day finishes
        if (hour >= TimeManager.ClosingTime)
        {
            partyPending = false;
            musicPending = false;
            // Exit the current state and close any active conversation
            machine.ChangeState(null);
            musicHour = Random.Range(14, 19);
        }

        // Keep Vega sleeping until 11:00
        else if (hour < 11)
        {
            sleeping.StartInBed = true;
            ChangeTo(sleeping);
        }

        // Wake Vega up and return her to the Idle state
        else if (machine.CurrentState == null || machine.CurrentState == sleeping)
        {
            ReturnToIdle();
        }

        // Change seats every two hours if Vega has no pending activities
        else if (!partyPending && !musicPending && machine.CurrentState == idle && hour % 2 == 1)
        {
            // Si el otro sitio está libre, cambia de ambiente cada dos horas.
            idle.ChangeSeat();
        }
    }

    //questions that the player can ask vega, each one with its answer
    protected override (string question, string answer)[] CreateTopics()
    {
        return new (string, string)[]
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
            ("¿Qué haces cuando tienes un mal día?", "Llamo a mi padre y salgo a dar una vuelta. ¿Te apetece que demos una? Hoy te escucho yo."),
            ("¿Me ayudas a repasar para el examen?", "Claro. Tú me explicas el tema y yo pongo cara de tribunal. Si te lías, hacemos pausa para merendar."),
            ("¿Quién era el chico que salía del baño?", "Pensaba que era amigo tuyo. Bueno, ha dejado la toalla doblada, así que puede volver."),
            ("¿Cuántas plantas tenemos ya?", "Cinco. Seis, si contamos la patata que ha echado brotes en la despensa. Se llama Rosalinda."),
            ("¿Me prestas algo para salir?", "Coge lo que quieras del armario. Lo que está en la silla también vale, pero huélelo antes."),
            ("¿Cómo llevas madrugar?", "Una vez vi amanecer. Volvía a casa, pero creo que cuenta."),
            ("¿Qué le has dicho al vecino de abajo?", "Que sentía lo de la música. Le bajé bizcocho y ahora quiere saber cuándo es la próxima fiesta."),
            ("¿Cuál ha sido tu peor cita?", "Uno que trajo a su madre. Lo raro es que con ella todavía me escribo. Hace unas lentejas espectaculares."),
            ("¿Tienes un cargador?", "Tengo tres. Uno es mío, otro es de Bea y el tercero apareció después de una fiesta."),
            ("¿Alguna vez te apetece quedarte en casa?", "Los domingos. Manta, peli mala y el móvil en otro cuarto. Si te apuntas, tú eliges la peli."),
            ("¿Qué querías ser de pequeña?", "Conductora de autobús, por el micrófono. Ahora me conformo con el del karaoke."),
            ("¿Te llevas bien con Álvaro?", "Mucho. Él me guarda cena y yo le saco de casa. Uno de los dos sale ganando y aún no sé quién."),
            ("¿Me cuentas un secreto?", "La planta del salón es de plástico. Álvaro lleva meses regándola y ya no sé cómo decírselo.")
        };
    }
}
