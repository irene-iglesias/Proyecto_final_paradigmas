using UnityEngine;

//an object left on the floor by Álvaro that the player can pick up
public class MessItem : MonoBehaviour, IInteractable
{
    [SerializeField] private string itemName = "esto";

    public MessyRoom Room { get; set; }

    //the object can only be picked up while the room is dirty
    public bool CanInteract()
    {
        return Room && Room.IsDirty;
    }

    //text shown on the screen when the player looks at the object
    public string GetInteractionText()
    {
        if (CanInteract())
        {
            return $"Pulsa E para recoger {itemName} (quedan {Room.Remaining})";
        }
        return "";
    }

    //the player picks up the object when pressing E
    public void Interact(Needs characterNeeds)
    {
        if (CanInteract())
        {
            Room.PickUp(this);
        }
    }
}