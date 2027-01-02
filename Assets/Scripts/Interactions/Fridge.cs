using UnityEngine;

public class Fridge : MonoBehaviour, IInteractable
{
    [SerializeField] private TimeManager clock;

    [Header("Comida disponible")]
    public int maxFood = 5;
    public int currentFood;

    public float hungerRestored = 40f;

    void Awake()
    {
        Restock();
    }

    // Restock when a new day starts, even if nobody opens the fridge.
    private void OnEnable()
    {
        if (clock) clock.OnNewDay += RestockForNewDay;
    }

    private void OnDisable()
    {
        if (clock) clock.OnNewDay -= RestockForNewDay;
    }

    private void RestockForNewDay(int day) => Restock();

    public bool HasFood()
    {
        if (currentFood == 0)
        {
            return false; 
        }
        return true;
    }

    // The player and Álvaro share the same daily supply of food.
    public bool TakeFood()
    {
        if (!HasFood())
        {
            return false;
        }
        currentFood -= 1;
        return true; 
    }

    public void Restock()
    {
        currentFood = maxFood;
    }

    public string GetInteractionText()
    {
        if (!HasFood())
        {
            return "Nevera vacía"; 
        }
        else
        {
            return "Pulsa E para comer"; 
        }
    }

    public bool CanInteract()
    {
        return HasFood(); 
    }

    public void Interact(Needs characterNeeds)
    {
        if (characterNeeds == null)
            return;

        if (TakeFood())
        {
            characterNeeds.RestoreHunger(hungerRestored);

            Debug.Log("¡Has comido! Quedan " + currentFood + " raciones.");
        }

    }
}
