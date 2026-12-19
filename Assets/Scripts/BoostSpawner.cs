using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Spawns BoostPickups at random road spots. Put it on an empty "BoostSpawner" object.
// Children of this object are used as spawn points when the list below is empty,
// so you can just drop empty GameObjects on the roads as children.
public class BoostSpawner : MonoBehaviour
{
    [Header("What to spawn")]
    [SerializeField] BoostPickup boostPrefab;

    [Header("Where (empty GameObjects placed on roads)")]
    [SerializeField] Transform[] spawnPoints;
    [SerializeField, Min(0f)] float spawnJitter = 1f;       // random offset around a spawn point
    [SerializeField, Min(0.05f)] float clearRadius = 0.6f;  // space that must be free of walls/mud/water
    [SerializeField, Min(1)] int attemptsPerSpawn = 10;

    [Header("How many / how often")]
    [SerializeField, Min(1)] int maxActivePickups = 3;
    [SerializeField, Min(0f)] float firstSpawnDelay = 1f;
    [SerializeField, Min(0f)] float respawnDelay = 8f;

    [Header("Optional")]
    [SerializeField] bool randomStartAngle = false;         // pickups spin anyway

    readonly List<BoostPickup> active = new List<BoostPickup>();
    readonly Dictionary<BoostPickup, int> pointOfPickup = new Dictionary<BoostPickup, int>();
    readonly HashSet<int> usedPoints = new HashSet<int>();
    readonly Collider2D[] overlapResults = new Collider2D[16];

    void Awake()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            spawnPoints = new Transform[transform.childCount];
            for (int i = 0; i < transform.childCount; i++)
            {
                spawnPoints[i] = transform.GetChild(i);
            }
        }
    }

    IEnumerator Start()
    {
        if (boostPrefab == null || spawnPoints.Length == 0)
        {
            Debug.LogError("BoostSpawner needs a Boost Prefab and at least one spawn point.", this);
            yield break;
        }

        yield return new WaitForSeconds(firstSpawnDelay);

        int startCount = Mathf.Min(maxActivePickups, spawnPoints.Length);
        for (int i = 0; i < startCount; i++)
        {
            TrySpawn();
        }
    }

    public void OnPickupCollected(BoostPickup pickup)
    {
        active.Remove(pickup);
        if (pointOfPickup.TryGetValue(pickup, out int point))
        {
            usedPoints.Remove(point);
            pointOfPickup.Remove(pickup);
        }
        StartCoroutine(RespawnAfterDelay());
    }

    IEnumerator RespawnAfterDelay()
    {
        yield return new WaitForSeconds(respawnDelay);
        TrySpawn();
    }

    bool TrySpawn()
    {
        if (active.Count >= maxActivePickups)
        {
            return false;
        }

        for (int attempt = 0; attempt < attemptsPerSpawn; attempt++)
        {
            int pointIndex = Random.Range(0, spawnPoints.Length);
            if (usedPoints.Contains(pointIndex) || spawnPoints[pointIndex] == null)
            {
                continue;
            }

            Vector2 position = (Vector2)spawnPoints[pointIndex].position + Random.insideUnitCircle * spawnJitter;
            if (!IsClear(position))
            {
                continue;
            }

            // Instantiate without a rotation argument, then set position and Euler angle.
            BoostPickup pickup = Instantiate(boostPrefab, transform);
            pickup.transform.position = new Vector3(position.x, position.y, boostPrefab.transform.position.z);
            pickup.transform.eulerAngles = new Vector3(0f, 0f, randomStartAngle ? Random.Range(0f, 360f) : 0f);
            pickup.Init(this);

            active.Add(pickup);
            usedPoints.Add(pointIndex);
            pointOfPickup[pickup] = pointIndex;
            return true;
        }

        return false; // every try landed somewhere bad; the next collect will try again
    }

    // A spot is valid if it doesn't touch a solid wall, mud, water, or a cargo/delivery site.
    bool IsClear(Vector2 position)
    {
        ContactFilter2D filter = ContactFilter2D.noFilter; // copy of the "no filtering" preset
        filter.useTriggers = true;                         // we want to see mud/water triggers too

        int count = Physics2D.OverlapCircle(position, clearRadius, filter, overlapResults);
        for (int i = 0; i < count; i++)
        {
            Collider2D hit = overlapResults[i];
            if (!hit.isTrigger)
            {
                return false; // wall, building, rock, or the truck itself
            }
            if (hit.GetComponent<MudZone>() != null || hit.GetComponent<WaterZone>() != null)
            {
                return false;
            }
            if (hit.CompareTag("Cargo") || hit.CompareTag("Delivery") || hit.GetComponent<BoostPickup>() != null)
            {
                return false;
            }
        }
        return true;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.2f, 0.9f, 1f);
        Transform[] points = spawnPoints;
        if (points == null || points.Length == 0)
        {
            points = new Transform[transform.childCount];
            for (int i = 0; i < transform.childCount; i++)
            {
                points[i] = transform.GetChild(i);
            }
        }
        foreach (Transform point in points)
        {
            if (point != null)
            {
                Gizmos.DrawWireSphere(point.position, spawnJitter + clearRadius);
            }
        }
    }
}
