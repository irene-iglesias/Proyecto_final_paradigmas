using UnityEngine;

public class PlayingMusicState : IState
{
    private readonly AudioSource music; //Responsible for playing the music
    private readonly VegaController vega;

    public PlayingMusicState(VegaController vega, AudioSource music)
    {
        this.vega = vega;
        this.music = music;
    }

    public void Enter()
    {
        // Start playing music and notify Vega's controller
        music.Play();
        vega.NotifyMusic(true);
    }

    public void Execute()
    {
        // The music is playing until the player ask to stop it or the day ends
        // No additional actions are required
    }

    public void Exit()
    {
        // Stop playing music and notify Vega's controller
        music.Stop();
        vega.NotifyMusic(false);
    }
}
