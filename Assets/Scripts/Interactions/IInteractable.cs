using UnityEngine;

// An object can still show a prompt when the action is unavailable, like an empty fridge.
public interface IInteractable
{
    string GetInteractionText();

    bool CanInteract();

    void Interact(Needs characterNeeds);
}