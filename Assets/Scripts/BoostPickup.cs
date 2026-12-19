using UnityEngine;

// Put this on the Nitro prefab together with a CircleCollider2D set to "Is Trigger".
[RequireComponent(typeof(Collider2D))]
public class BoostPickup : MonoBehaviour
{
    [SerializeField] float spinSpeed = 90f;        // degrees per second, 0 = no spin
    [SerializeField] float bobHeight = 0.15f;      // 0 = no bobbing
    [SerializeField] float bobSpeed = 3f;
    [SerializeField] ParticleSystem collectEffectPrefab; // optional one-shot effect

    BoostSpawner spawner;
    Transform visual;      // first child if there is one, otherwise this object
    Vector3 visualStart;
    float angle;

    void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        visual = transform.childCount > 0 ? transform.GetChild(0) : transform;
        visualStart = visual.localPosition;
    }

    // Called by BoostSpawner right after it creates this pickup.
    public void Init(BoostSpawner owner)
    {
        spawner = owner;
    }

    void Update()
    {
        // Rotation through Euler angles only (no Quaternion code).
        angle = (angle + spinSpeed * Time.deltaTime) % 360f;
        transform.eulerAngles = new Vector3(0f, 0f, angle);

        // Bob only a child visual so the trigger itself stays put.
        if (visual != transform && bobHeight > 0f)
        {
            visual.localPosition = visualStart + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        VehicleBoost boost = other.GetComponentInParent<VehicleBoost>();
        if (boost == null || !boost.AddCharge())
        {
            return; // not the truck, or its charges are already full
        }

        if (collectEffectPrefab != null)
        {
            ParticleSystem effect = Instantiate(collectEffectPrefab);
            effect.transform.position = transform.position;
            Destroy(effect.gameObject, effect.main.duration + effect.main.startLifetime.constantMax);
        }

        if (spawner != null)
        {
            spawner.OnPickupCollected(this);
        }
        Destroy(gameObject);
    }
}
