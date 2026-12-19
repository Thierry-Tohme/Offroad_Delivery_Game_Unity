using UnityEngine;

// Put this on a mud object that has a Collider2D with "Is Trigger" ticked.
// Driver.cs detects it and slows the truck; FuelSystem.cs burns fuel faster.
[RequireComponent(typeof(Collider2D))]
public class MudZone : MonoBehaviour
{
    [SerializeField, Range(0.05f, 1f)] float mudSpeedMultiplier = 0.5f; // 0.5 = half speed
    [SerializeField, Min(1f)] float mudFuelMultiplier = 2f;             // 2 = fuel drains twice as fast

    public float SpeedMultiplier => mudSpeedMultiplier;
    public float FuelMultiplier => mudFuelMultiplier;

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
        Gizmos.color = new Color(0.45f, 0.3f, 0.1f, 0.8f);
        Gizmos.DrawWireCube(zone.bounds.center, zone.bounds.size);
    }
}
