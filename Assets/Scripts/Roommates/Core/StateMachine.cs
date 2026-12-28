using UnityEngine;

// Manages state transitions and temporary state interruptions.
public class StateMachine
{
    public IState CurrentState { get; private set; }

    private IState paused;

    // Temporarily interrupt the current state without exiting it.
    public void PauseFor(IState temporary)
    {
        paused = CurrentState;
        CurrentState = temporary;
        temporary.Enter();
    }

    // Resume the previously paused state.
    public void Resume()
    {
        if (paused == null) return;

        // Exit the temporary state.
        CurrentState.Exit();

        CurrentState = paused;
        paused = null;
    }

    // Perform a complete transition to a new state.
    public void ChangeState(IState newState)
    {
        // Exit the current state.
        if (CurrentState != null)
        {
            CurrentState.Exit();
        }

        // Exit and clear any previously paused state.
        paused?.Exit();
        paused = null;

        // Assign and initialize the new state.
        CurrentState = newState;

        if (CurrentState != null)
        {
            CurrentState.Enter();
        }
    }

    // Execute the behaviour of the current state.
    public void Update()
    {
        if (CurrentState != null)
        {
            CurrentState.Execute();
        }
    }
}