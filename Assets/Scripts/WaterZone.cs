using UnityEngine;

// Put this on a water object that has a Collider2D with "Is Trigger" ticked.
// Driver.cs detects it; VehicleEffects.cs plays the water splash while moving.
[RequireComponent(typeof(Collider2D))]
public class WaterZone : MonoBehaviour
{
    [SerializeField, Range(0.05f, 1f)] float waterSlowdownMultiplier = 0.5f; // 0.5 = half speed in water
    [SerializeField, Min(1f)] float waterFuelMultiplier = 1.2f;

    public float SpeedMultiplier => waterSlowdownMultiplier;
    public float FuelMultiplier => waterFuelMultiplier;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnDrawGizmos()
    {
        Collider2D zone = GetComponent<Collider2D>();
        if (zone == null)
        {
            return;
        }
        Gizmos.color = new Color(0.2f, 0.5f, 1f, 0.8f);
        Gizmos.DrawWireCube(zone.bounds.center, zone.bounds.size);
    }
}
