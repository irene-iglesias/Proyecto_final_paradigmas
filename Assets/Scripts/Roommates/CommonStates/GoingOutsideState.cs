using UnityEngine;

public class GoingOutsideState : IState
{
    private readonly RoommateController roommate;
    private readonly Transform exit;
    private bool outside;

    public GoingOutsideState(RoommateController roommate, Transform exit)
    {
        this.roommate = roommate;
        this.exit = exit;
    }

    public static bool IsUniversityTime(int hour) => hour >= 9 && hour < 13;

    public void Enter()
    {
        roommate.MoveTo(exit.position);
    }

    public void Execute()
    {
        if (outside) return;
        if (!roommate.TripFailed && !roommate.HasArrived()) return;

        // Si falla la ruta, se mantiene el horario sin bloquear al compañero.
        if (roommate.TripFailed)
            Debug.LogWarning("Álvaro no ha encontrado un camino hasta la salida.", roommate);

        roommate.StopMoving();
        SetOutside(true);
    }

    public void Exit()
    {
        roommate.StopMoving();
        if (outside) SetOutside(false);
    }

    private void SetOutside(bool value)
    {
        outside = value;
        // Ocultamos el avatar sin desactivar el controlador que escucha al reloj.
        foreach (var part in roommate.GetComponentsInChildren<Renderer>(true))
            part.forceRenderingOff = outside;
    }
}
