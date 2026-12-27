using UnityEngine;
using UnityEngine.InputSystem;

public class PartyingState : IState
{
    private readonly VegaController vega;
    private readonly PlayingMusicState music;
    private readonly Needs player;
    private readonly TimeManager clock;
    private InteractionController interactions;
    private ConversationPanel panel;
    private bool joined;
    private bool asked;
    private bool answered;
    private bool ending;

    public PartyingState(VegaController vega, PlayingMusicState music, Needs player, TimeManager clock)
    {
        this.vega = vega;
        this.music = music;
        this.player = player;
        this.clock = clock;
    }

    public void Enter()
    {
        joined = false;
        asked = false;
        ending = false;
        music.Enter();
        interactions = player.GetComponent<InteractionController>();
        interactions.ShowTemporaryMessage("¡Vega ha montado una fiesta! Acércate a ella para participar.");
    }

    public void OpenInvitation()
    {
        if (panel != null) return;
        interactions.InConversation = true;
        if (interactions.interactionText) interactions.interactionText.text = "";
        panel = new ConversationPanel("Vega  ·  ¿Te quedas a la fiesta?");
        answered = joined && asked;
        if (answered)
        {
            panel.ShowMessage("¡Mañana recogemos! A las once se acaba la fiesta.");
            return;
        }
        panel.ShowChoices(
            joined ? "Ya has participado" : "¡Me apunto!   2 h   ·   +50 Social   ·   -30 Energía",
            joined ? "Ya has participado" : "Solo un rato   1 h   ·   +25 Social   ·   -15 Energía",
            asked ? "Vega ya te ha dicho que no" : "¿Puedes terminar la fiesta? Mañana tengo examen.",
            "La fiesta termina a las 23:00      ·      Esc para salir");
    }

    public void Execute()
    {
        if (panel == null) return;
        var keys = Keyboard.current;
        if (!interactions || !interactions.isActiveAndEnabled || keys == null ||
            keys.escapeKey.wasPressedThisFrame || (answered && keys.enterKey.wasPressedThisFrame))
        {
            CloseInvitation();
            if (ending) vega.EndParty();
            return;
        }
        if (answered) return;

        int choice = ConversationPanel.ReadChoice(keys);
        if (choice == 2 && !asked)
        {
            asked = true;
            answered = true;
            ending = Random.value < 0.5f;
            if (ending) music.Exit();
            panel.ShowMessage(ending ? "Vale, ya he quitado la música. ¡Suerte mañana!" :
                "¡Pero si acabamos de empezar! A las once recogemos, prometido.");
        }
        else if ((choice == 0 || choice == 1) && !joined)
        {
            Join(choice == 0 ? 2 : 1);
        }
    }

    private void Join(int hours)
    {
        joined = true;
        answered = true;
        // Si queda menos tiempo, solo cuenta lo que se disfruta antes del cierre.
        float duration = Mathf.Min(hours, (float)(TimeManager.ClosingTime - clock.hour));
        float social = player.social;
        float energy = player.energy;
        player.RestoreSocial(25f * duration);
        player.RestoreEnergy(-15f * duration);
        panel.ShowMessage($"¡Qué bien que te hayas quedado!\n+{player.social - social:0.#} Social     -{energy - player.energy:0.#} Energía");
        // El cambio de día puede cerrar este mismo panel.
        clock.AdvanceHours(hours);
    }

    private void CloseInvitation()
    {
        if (panel == null) return;
        panel.Close();
        panel = null;
        if (interactions) interactions.InConversation = false;
    }

    public void Exit()
    {
        CloseInvitation();
        if (!ending) music.Exit();
    }
}
