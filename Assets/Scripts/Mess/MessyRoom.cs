using UnityEngine;

//the player's bedroom
//alvaro makes a mess here and the player has to tidy it up
public class MessyRoom : MonoBehaviour
{
    [SerializeField] private Needs playerNeeds;
    [SerializeField] private Transform messSpot; //where alvaro stands to make the mess

    [Header("Higiene")]
    [SerializeField, Range(0, 100)] private float hygieneLost = 15f;
    [SerializeField, Range(0, 100)] private float hygieneRecovered = 20f;

    //the sudden loss never goes below this value to prevent losing so fast
    [SerializeField, Range(1, 100)] private float minimumAfterMess = 10f;

    private MessItem[] items;
    private int remaining;

    public bool IsDirty
    {
        get { return remaining > 0; }
    }

    public int Remaining
    {
        get { return remaining; }
    }

    public Vector3 MessSpot
    {
        get { return messSpot.position; }
    }

    private void Awake()
    {
        //the game starts with the room tidy.
        items = GetComponentsInChildren<MessItem>(true); //this finds all the objects with the MessItem script inside this one
        foreach (MessItem item in items)
        {
            item.Room = this;
            item.gameObject.SetActive(false);
        }
    }

    //alvaro calls this method when he reaches the bedroom
    public void MakeMess()
    {
        if (IsDirty || items.Length == 0)
        {
            return;
        }

        foreach (MessItem item in items)
        {
            item.gameObject.SetActive(true);
        }
        remaining = items.Length;

        playerNeeds.IsRoomDirty = true;
        double loss = System.Math.Min(hygieneLost, playerNeeds.hygiene - minimumAfterMess); //hygiene to remove: normally hygieneLost
        if (loss > 0)
        {
            playerNeeds.RestoreHygiene(-loss);
        }

        ShowMessage("Álvaro te ha dejado la habitación hecha un desastre");
    }

    //each object calls this method when the player picks it up
    public void PickUp(MessItem item)
    {
        if (!item.gameObject.activeSelf)
        {
            return;
        }

        item.gameObject.SetActive(false);
        remaining--;
        if (remaining > 0)
        {
            return;
        }

        //the last object has been picked up, so the room is clean again
        playerNeeds.IsRoomDirty = false;
        playerNeeds.RestoreHygiene(hygieneRecovered);
        ShowMessage($"¡Habitación recogida! +{hygieneRecovered:0} Higiene");
    }

    private void ShowMessage(string message)
    {
        if (playerNeeds.TryGetComponent<InteractionController>(out var interactions))  //look for the InteractionController in the player
        {
            interactions.ShowTemporaryMessage(message);
        }
    }
}
