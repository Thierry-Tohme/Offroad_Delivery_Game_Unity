using System.Collections.Generic;
using UnityEngine;

public class CargoRoute : MonoBehaviour
{
    [Header("Sites (assign 5 of each in the Inspector)")]
    [SerializeField] Transform[] cargoSites;
    [SerializeField] Transform[] deliverySites;

    [Header("Rules")]
    [SerializeField, Min(1)] int cargoTypeCount = 3;

    // Each cargo site needs exactly this many deliveries before its job is done.
    const int DeliveriesPerCargoSite = 3;

    // The order in which cargo sites will appear (each site exactly once).
    List<int> cargoOrder = new List<int>();

    // deliveryPlan[job] = the 3 delivery-site indices for that cargo job.
    List<int[]> deliveryPlan = new List<int[]>();

    // Delivery sites still waiting for a delivery in the current job.
    List<int> pendingDeliveries = new List<int>();

    int jobIndex;                 // which cargo job we are on (0 to 4)
    bool deliverySitesShown;      // have this job's delivery sites appeared yet?
    int currentCargoType;

    public int CurrentCargoType => currentCargoType;
    public bool AllJobsComplete { get; private set; }

    void Start()
    {
        if (!HasValidSetup())
        {
            return;
        }

        BuildCargoOrder();
        BuildDeliveryPlan();
        StartJob();
    }

    bool HasValidSetup()
    {
        if (cargoSites == null || deliverySites == null ||
            cargoSites.Length == 0 || deliverySites.Length < DeliveriesPerCargoSite)
        {
            Debug.LogError("CargoRoute needs cargo sites and at least 3 delivery sites.", this);
            return false;
        }

        // Equal use of every delivery site only works if the totals divide evenly.
        if ((cargoSites.Length * DeliveriesPerCargoSite) % deliverySites.Length != 0)
        {
            Debug.LogError("Total deliveries must divide evenly across the delivery sites.", this);
            return false;
        }

        return true;
    }

    // Random order, but every cargo site is used exactly once.
    void BuildCargoOrder()
    {
        cargoOrder.Clear();
        for (int i = 0; i < cargoSites.Length; i++)
        {
            cargoOrder.Add(i);
        }
        Shuffle(cargoOrder);
    }

    // Puts every delivery site in a "bag" 3 times, shuffles it, and cuts it into
    // groups of 3. A shuffle is accepted only if no group repeats a site, so each
    // site is used exactly 3 times overall and never twice within one cargo job.
    void BuildDeliveryPlan()
    {
        int usesPerSite = cargoSites.Length * DeliveriesPerCargoSite / deliverySites.Length;

        List<int> bag = new List<int>();
        for (int site = 0; site < deliverySites.Length; site++)
        {
            for (int use = 0; use < usesPerSite; use++)
            {
                bag.Add(site);
            }
        }

        for (int attempt = 0; attempt < 500; attempt++)
        {
            Shuffle(bag);

            if (GroupsAreAllDistinct(bag))
            {
                deliveryPlan.Clear();
                for (int job = 0; job < cargoSites.Length; job++)
                {
                    int start = job * DeliveriesPerCargoSite;
                    deliveryPlan.Add(new int[] { bag[start], bag[start + 1], bag[start + 2] });
                }
                return;
            }
        }

        Debug.LogError("Could not build a valid delivery plan.", this);
    }

    bool GroupsAreAllDistinct(List<int> bag)
    {
        for (int start = 0; start < bag.Count; start += DeliveriesPerCargoSite)
        {
            // With only 3 per group, comparing each pair is enough.
            if (bag[start] == bag[start + 1] ||
                bag[start] == bag[start + 2] ||
                bag[start + 1] == bag[start + 2])
            {
                return false;
            }
        }
        return true;
    }

    // Fisher-Yates shuffle.
    void Shuffle(List<int> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }
    }

    // Begins the current job: only its cargo site is visible.
    void StartJob()
    {
        HideAllSites();

        currentCargoType = Random.Range(0, cargoTypeCount);
        deliverySitesShown = false;

        pendingDeliveries.Clear();
        pendingDeliveries.AddRange(deliveryPlan[jobIndex]);

        cargoSites[cargoOrder[jobIndex]].gameObject.SetActive(true);
    }

    // Called by the player script when cargo is picked up.
    public void OnCargoPickedUp()
    {
        // Hide the cargo site while the player is carrying.
        cargoSites[cargoOrder[jobIndex]].gameObject.SetActive(false);

        // The 3 delivery sites appear on the first pickup of this job.
        if (!deliverySitesShown)
        {
            foreach (int siteIndex in pendingDeliveries)
            {
                deliverySites[siteIndex].gameObject.SetActive(true);
            }
            deliverySitesShown = true;
        }
    }

    // Called by the player script on a delivery. Returns true if it was valid.
    public bool CompleteDelivery(Transform site)
    {
        int siteIndex = System.Array.IndexOf(deliverySites, site);

        if (siteIndex < 0 || !pendingDeliveries.Contains(siteIndex))
        {
            return false;
        }

        pendingDeliveries.Remove(siteIndex);   // removes by value, not by position
        site.gameObject.SetActive(false);

        if (pendingDeliveries.Count > 0)
        {
            // Same cargo site is needed again for the next load.
            cargoSites[cargoOrder[jobIndex]].gameObject.SetActive(true);
            return true;
        }

        // All 3 deliveries done: this cargo site's job is finished.
        jobIndex++;

        if (jobIndex >= cargoOrder.Count)
        {
            AllJobsComplete = true;
            HideAllSites();                    // no new pair after the final delivery
        }
        else
        {
            StartJob();
        }

        return true;
    }

    void HideAllSites()
    {
        foreach (Transform site in cargoSites)
        {
            site.gameObject.SetActive(false);
        }
        foreach (Transform site in deliverySites)
        {
            site.gameObject.SetActive(false);
        }
    }

    void OnDrawGizmosSelected()
    {
        DrawSiteGizmos(cargoSites, Color.yellow);
        DrawSiteGizmos(deliverySites, Color.cyan);
    }

    void DrawSiteGizmos(Transform[] sites, Color color)
    {
        if (sites == null)
        {
            return;
        }

        Gizmos.color = color;
        foreach (Transform site in sites)
        {
            if (site != null)
            {
                Gizmos.DrawWireSphere(site.position, 0.5f);
            }
        }
    }
}
