using UnityEngine;

public class StateMachine
{
    public IState CurrentState { get; private set; }

    private IState paused;

    // Una conversación conserva el asiento y el tiempo de estudio restantes.
    public void PauseFor(IState temporary)
    {
        paused = CurrentState;
        CurrentState = temporary;
        temporary.Enter();
    }

    public void Resume()
    {
        if (paused == null) return;
        CurrentState.Exit();
        CurrentState = paused;
        paused = null;
    }

    public void ChangeState(IState newState)
    {
        // We exit of our current state and we enter in the new one
        if (CurrentState != null)
        {
            CurrentState.Exit();
        }

        paused?.Exit();
        paused = null;
        CurrentState = newState;

        if (CurrentState != null)
        {
            CurrentState.Enter();
        }
    }

    public void Update()
    {
        if (CurrentState != null)
        {
            CurrentState.Execute();
        }
    }
}