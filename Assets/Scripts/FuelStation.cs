using UnityEngine;

// Put this on a fuel station that has a Collider2D with "Is Trigger" ticked.
// While the truck is inside, its tank refills.
[RequireComponent(typeof(Collider2D))]
public class FuelStation : MonoBehaviour
{
    [SerializeField, Min(0f)] float refillRate = 20f; // fuel per second

    FuelSystem fuelInside; // the truck currently parked here, if any

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        FuelSystem fuel = other.GetComponentInParent<FuelSystem>();
        if (fuel != null && fuelInside == null)
        {
            fuelInside = fuel;
            fuelInside.SetRefueling(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (fuelInside != null && other.GetComponentInParent<FuelSystem>() == fuelInside)
        {
            fuelInside.SetRefueling(false);
            fuelInside = null;
        }
    }

    void OnDisable()
    {
        if (fuelInside != null)
        {
            fuelInside.SetRefueling(false);
            fuelInside = null;
        }
    }

    // Refill in Update (not OnTriggerStay2D) so it keeps working while the truck sits still.
    void Update()
    {
        if (fuelInside != null)
        {
            fuelInside.AddFuel(refillRate * Time.deltaTime);
        }
    }
}
