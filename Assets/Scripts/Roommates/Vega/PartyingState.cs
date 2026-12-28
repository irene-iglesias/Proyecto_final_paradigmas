using UnityEngine;
using UnityEngine.InputSystem;
using static Unity.Collections.AllocatorManager;

public class PartyingState : IState
{
    private readonly VegaController vega;
    private readonly PlayingMusicState music; //We use the state of playing music to control party's music
    private readonly Needs player;
    private readonly TimeManager clock;
    private InteractionController interactions;
    private ConversationPanel panel;
    private bool walking;
    private bool joined;
    private bool asked;
    private bool answered;
    private double endHour; // Hour in which the party ends
    private double joinStart, joinEnd; 
    private float elapsed, animationTime;
    private string EndTime => FormatTime(endHour);

    private static string FormatTime(double hour)
    {
        int minutes = (int)(hour * 60);
        return $"{minutes / 60:00}:{minutes % 60:00}";
    }

    public PartyingState(VegaController vega, PlayingMusicState music, Needs player, TimeManager clock)
    {
        this.vega = vega;
        this.music = music;
        this.player = player;
        this.clock = clock;
    }

    public void Enter()
    {
        // Initialize the variables for a new party.
        joined = false;
        asked = false;
        endHour = TimeManager.ClosingTime;
        animationTime = 0;
        walking = true;

        // Move Vega towards the dance floor and start the music.
        vega.GoToDanceFloor();
        music.Enter();

        // Notify the player that the party has started.
        interactions = player.GetComponent<InteractionController>();
        interactions.ShowTemporaryMessage("¡Vega ha montado una fiesta! Acércate a ella para participar.");
    }

    public void OpenInvitation()
    {
        if (panel != null)
        {
            return; 
        }
        interactions.InConversation = true;
        if (interactions.interactionText)
        {
            interactions.interactionText.text = "";
        }
        panel = new ConversationPanel("Vega  ·  ¿Te quedas a la fiesta?");
        answered = joined && asked;  // Check whether the player has already performed both actions.
        if (answered)
        {
            panel.ShowMessage($"A las {EndTime} recogemos, prometido.");
            return;
        }
        // Check whether the player has already performed both actions.
        panel.ShowChoices(
            joined ? "Ya has participado" : $"Me quedo hasta el final ({EndTime})",
            joined ? "Ya has participado" : "Solo un rato (hasta 1 hora)",
            asked ? $"Ya has hablado con Vega. Termina a las {EndTime}" : "¿Puedes terminar la fiesta? Mañana tengo examen.",
            "Por hora: +25 Social y -15 Energía (máximo 2 h de efectos)   ·   Esc para salir");
    }

    public void Execute()
    {
        if (animationTime > 0)
        {
            // Update the participation progress if the player is partying
            UpdateParticipation();
            return;
        }

        // End the party when the closing time is reached.
        if (clock.hour >= endHour)
        {
            vega.EndParty();
            return;
        }
        if (walking)
        {
            if (vega.TripFailed)
            {
                Debug.LogWarning("Vega no puede llegar a la alfombra del salón.", vega);
                vega.EndParty();
                return;
            }
            if (!vega.HasArrived())
            {
                return; 
            }
            walking = false;
            vega.StartDancing();
        }

        if (panel == null)
        {
            return; 
        }
        var keys = Keyboard.current;
        if (!interactions || !interactions.isActiveAndEnabled || keys == null ||keys.escapeKey.wasPressedThisFrame || (answered && keys.enterKey.wasPressedThisFrame))
        {
            CloseInvitation();
            return;
        }
        if (answered)
        {
            return; 
        }

        // Read the option selected by the player.
        int choice = ConversationPanel.ReadChoice(keys);

        // Handle the player's request to end the party earlier.
        if (choice == 2 && !asked)
        {
            asked = true;
            answered = true;
            // Vega has a 50% chance of accepting the request
            if (Random.value < 0.5f && clock.hour + 1.5 < endHour)
            {
                endHour = clock.hour + 1.5;
                panel.ShowMessage($"Vale, dame una hora y media. A las {EndTime} les digo que se vayan.");
            }
            else
            {
                panel.ShowMessage("Venga, déjanos hasta las once. Te prometo que a esa hora recogemos.");
            }
        }
        // Allow the player to participate
        else if ((choice == 0 || choice == 1) && !joined)
        {
            Join(choice == 0);
        }
    }

    // Initializes the player's participation in the party
    private void Join(bool untilEnd)
    {
        joined = true;
        joinStart = clock.hour;
        //We select the end hour of the party depending on the player's selection
        if (untilEnd)
        {
            joinEnd = endHour;
        }
        else
        {
            joinEnd = System.Math.Min(endHour, joinStart + 1);
        }

        // Control the animation time
        elapsed = 0;
        animationTime = untilEnd ? 5f : 3f;
        clock.IsFastForwarding = true;
        panel.StartProgress($"De fiesta hasta las {FormatTime(joinEnd)}");
    }

    private void UpdateParticipation()
    {
        elapsed += Time.deltaTime;

        // Calculate the participation progress between 0 and 1
        float progress = Mathf.Clamp01(elapsed / animationTime);

        // Interpolate between the start and end times
        double target = joinStart + (joinEnd - joinStart) * progress;
        panel.UpdateProgress(progress, FormatTime(target));

        // Check whether the participation has finished
        if (progress >= 1f)
        {
            animationTime = 0;
            clock.IsFastForwarding = false;
            float hours = Mathf.Min(2f, (float)(joinEnd - joinStart));

            // Increase social needs and decrease energy
            player.RestoreSocial(25f * hours);
            player.RestoreEnergy(-15f * hours);
            CloseInvitation();
        }

        // Advance the game clock to the calculated time
        clock.AdvanceHours(target - clock.hour);

        // End of the party if the closing time is reached
        if (!clock.IsChangingDay && clock.hour >= endHour)
        {
            vega.EndParty();
        }
    }

    private void CloseInvitation()
    {
        if (panel == null)
        {
            return;
        }
        panel.Close();
        panel = null;
        if (interactions)
        {
            interactions.InConversation = false;
        }
    }

    public void Exit()
    {
        if (animationTime > 0)
        {
            clock.IsFastForwarding = false;
        }
        CloseInvitation();
        music.Exit();
        vega.StopDancing();
    }
}
