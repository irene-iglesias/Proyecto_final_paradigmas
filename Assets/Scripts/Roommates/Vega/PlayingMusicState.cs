using UnityEngine;

public class PlayingMusicState : IState
{
    private readonly AudioSource music;
    private readonly VegaController vega;

    public PlayingMusicState(VegaController vega, AudioSource music)
    {
        this.vega = vega;
        this.music = music;
    }

    public void Enter()
    {
        music.Play();
        vega.NotifyMusic(true);
    }

    public void Execute()
    {
        // The music is playing until the player ask to stop it or the day ends
    }

    public void Exit()
    {
        music.Stop();
        vega.NotifyMusic(false);
    }
}
