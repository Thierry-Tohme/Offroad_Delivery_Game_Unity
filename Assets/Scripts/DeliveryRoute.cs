using UnityEngine;

public class DeliveryRoute : MonoBehaviour
{
    [SerializeField] GameObject cargo;
    [SerializeField] Transform delivery;
    [SerializeField] Transform player;
    [SerializeField] Transform[] roadPoints;
    [SerializeField, Min(0)] float minPairDistance;
    [SerializeField, Min(0)] float minPlayerDistance;

    int previousPackagePoint = -1;
    int previousDeliveryPoint = -1;

    public void collectCargo() 
    {
        cargo.SetActive(false);

    }



}
