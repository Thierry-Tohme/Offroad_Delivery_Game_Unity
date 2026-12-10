using UnityEngine;

public class CargoCollision : MonoBehaviour
{
    [Header("References")]
    [SerializeField] CargoRoute cargoRoute;
    [SerializeField] SpriteRenderer cargoIcon;        // child object on the truck
    [SerializeField] Sprite[] cargoSprites;           // one sprite per cargo type
    [SerializeField] ParticleSystem deliveryParticles;  // visible pickup feedback
    public Transform particleTarget;

    [Header("Rules")]
    [SerializeField, Min(1)] int deliveryGoal = 15;   // 5 cargo sites x 3 deliveries

    bool hasCargo;
    int deliveriesCompleted;
    bool roundActive = true;

    public bool HasCargo => hasCargo;
    public int DeliveriesCompleted => deliveriesCompleted;
    public int DeliveryGoal => deliveryGoal;
    public bool GoalReached => deliveriesCompleted >= deliveryGoal;

    void Start()
    {
        if (cargoIcon != null)
        {
            cargoIcon.enabled = false;
        }

        deliveryParticles.GetComponent<ParticleSystem>();
        deliveryParticles.Stop();
    }

    // A future round controller calls this with false when the round ends.
    public void SetRoundActive(bool active)
    {
        roundActive = active;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Ignore everything once the round is over or the game is won.
        if (!roundActive || GoalReached)
        {
            return;
        }

        if (other.CompareTag("Cargo") && !hasCargo)
        {
            PickUpCargo();
        }
        else if (other.CompareTag("Delivery") && hasCargo)
        {
            TryDeliver(other.transform);
        }
        // Visiting a delivery site empty-handed does nothing.
    }

    void PickUpCargo()
    {
        hasCargo = true;
        cargoRoute.OnCargoPickedUp();
        ShowCargoIcon(cargoRoute.CurrentCargoType);

    }

    void TryDeliver(Transform site)
    {
        // The route confirms this is one of the active delivery sites.
        if (!cargoRoute.CompleteDelivery(site))
        {
            return;
        }

        hasCargo = false;
        deliveriesCompleted++;      // the only place deliveries are counted
        HideCargoIcon();

        if (deliveryParticles != null)
        {
            deliveryParticles.Play();
        }
    }

    void ShowCargoIcon(int cargoType)
    {
        if (cargoIcon == null || cargoType >= cargoSprites.Length)
        {
            return;
        }

        cargoIcon.sprite = cargoSprites[cargoType];
        cargoIcon.enabled = true;
    }

    void HideCargoIcon()
    {
        if (cargoIcon != null)
        {
            cargoIcon.enabled = false;
        }
    }
}