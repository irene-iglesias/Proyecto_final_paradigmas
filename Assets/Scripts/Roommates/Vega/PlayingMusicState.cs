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

    // The AudioSource loops on its own until Vega leaves this state.
    public void Execute()
    {
    }

    public void Exit()
    {
        music.Stop();
        vega.NotifyMusic(false);
    }
}
