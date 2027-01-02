using UnityEngine;
using UnityEngine.InputSystem;
using static Unity.Collections.AllocatorManager;

public class PartyingState : IState
{
    private readonly VegaController vega;
    private readonly PlayingMusicState music;
    private readonly Needs player;
    private readonly TimeManager clock;
    private InteractionController interactions;
    private ConversationPanel panel;
    private bool walking;
    private bool joined;
    private bool asked;
    private bool answered;
    private double endHour;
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
        joined = false;
        asked = false;
        endHour = TimeManager.ClosingTime;
        animationTime = 0;
        walking = true;

        vega.GoToDanceFloor();
        music.Enter();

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
        // The player can join and ask Vega to finish early once each, in either order.
        answered = joined && asked;
        if (answered)
        {
            panel.ShowMessage($"A las {EndTime} recogemos, prometido.");
            return;
        }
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
            UpdateParticipation();
            return;
        }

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

        int choice = ConversationPanel.ReadChoice(keys);

        if (choice == 2 && !asked)
        {
            asked = true;
            answered = true;
            // Vega needs an hour and a half to wrap up, so accepting must still shorten the party.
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
        else if ((choice == 0 || choice == 1) && !joined)
        {
            Join(choice == 0);
        }
    }

    private void Join(bool untilEnd)
    {
        joined = true;
        joinStart = clock.hour;
        if (untilEnd)
        {
            joinEnd = endHour;
        }
        else
        {
            joinEnd = System.Math.Min(endHour, joinStart + 1);
        }

        elapsed = 0;
        animationTime = untilEnd ? 5f : 3f;
        // Pause normal time progression while the progress bar drives the clock.
        clock.IsFastForwarding = true;
        panel.StartProgress($"De fiesta hasta las {FormatTime(joinEnd)}");
    }

    private void UpdateParticipation()
    {
        elapsed += Time.deltaTime;

        float progress = Mathf.Clamp01(elapsed / animationTime);

        double target = joinStart + (joinEnd - joinStart) * progress;
        panel.UpdateProgress(progress, FormatTime(target));

        if (progress >= 1f)
        {
            animationTime = 0;
            clock.IsFastForwarding = false;
            // Only the first two hours affect social and energy levels.
            float hours = Mathf.Min(2f, (float)(joinEnd - joinStart));

            player.RestoreSocial(25f * hours);
            player.RestoreEnergy(-15f * hours);
            CloseInvitation();
        }

        // Advance only by the time since the previous frame.
        clock.AdvanceHours(target - clock.hour);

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

    // An interruption can end the party before the progress bar finishes.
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
