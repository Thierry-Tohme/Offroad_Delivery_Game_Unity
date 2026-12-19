using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Driver : MonoBehaviour
{
    // Existing fields: names kept so the values saved in SampleScene stay hooked up.
    [SerializeField] float currentspeed = 10f;
    [SerializeField] float steerspeed = 200f;

    [Header("Optional helpers (found automatically on this object if left empty)")]
    [SerializeField] VehicleBoost boost;

    [Header("Movement feel")]
    [SerializeField, Range(0f, 1f)] float movingThreshold = 0.1f; // input needed to count as "moving"

    // Zones the truck is currently inside (zones can overlap).
    readonly List<MudZone> mudZones = new List<MudZone>();
    readonly List<WaterZone> waterZones = new List<WaterZone>();

    bool canDrive = true;
    float moveInput;
    float steerInput;

    // Read by FuelSystem and VehicleEffects.
    public bool IsMoving => canDrive && Mathf.Abs(moveInput) > movingThreshold;
    public float MoveInput => canDrive ? moveInput : 0f; // 1 = W, -1 = S, 0 = none (used by EngineAudio)
    public float SteerInput => canDrive ? steerInput : 0f; // 1 = A, -1 = D, 0 = none (used by EngineAudio)
    public bool InMud => mudZones.Count > 0;
    public bool InWater => waterZones.Count > 0;
    public float BaseSpeed => currentspeed;

    // The slowest zone wins when zones overlap.
    public float SurfaceSpeedMultiplier
    {
        get
        {
            float multiplier = 1f;
            foreach (MudZone zone in mudZones)
            {
                multiplier = Mathf.Min(multiplier, zone.SpeedMultiplier);
            }
            foreach (WaterZone zone in waterZones)
            {
                multiplier = Mathf.Min(multiplier, zone.SpeedMultiplier);
            }
            return multiplier;
        }
    }

    // The thirstiest zone wins when zones overlap.
    public float FuelDrainMultiplier
    {
        get
        {
            float multiplier = 1f;
            foreach (MudZone zone in mudZones)
            {
                multiplier = Mathf.Max(multiplier, zone.FuelMultiplier);
            }
            foreach (WaterZone zone in waterZones)
            {
                multiplier = Mathf.Max(multiplier, zone.FuelMultiplier);
            }
            return multiplier;
        }
    }

    void Awake()
    {
        if (boost == null)
        {
            boost = GetComponent<VehicleBoost>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        float move = 0f;
        float steer = 0f;

        if (canDrive && Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed)
            {
                move = 1f;
            }
            else if (Keyboard.current.sKey.isPressed)
            {
                move = -1f;
            }

            if (Keyboard.current.aKey.isPressed)
            {
                steer = 1f;
            }
            else if (Keyboard.current.dKey.isPressed)
            {
                steer = -1f;
            }
        }

        moveInput = move;
        steerInput = steer;

        float boostMultiplier = boost != null ? boost.CurrentMultiplier : 1f;
        float speed = currentspeed * SurfaceSpeedMultiplier * boostMultiplier;

        float Moveamount = move * speed * Time.deltaTime;
        float Steeramount = steer * steerspeed * Time.deltaTime;

        transform.Translate(0, Moveamount, 0);
        transform.Rotate(0, 0, Steeramount);
    }

    public void Setspeed(float newSpeed)
    {
        currentspeed = newSpeed;
    }

    // FuelSystem calls this with false when the tank is empty.
    public void SetCanDrive(bool value)
    {
        canDrive = value;
        if (!canDrive)
        {
            moveInput = 0f;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        MudZone mud = other.GetComponent<MudZone>();
        if (mud != null && !mudZones.Contains(mud))
        {
            mudZones.Add(mud);
        }

        WaterZone water = other.GetComponent<WaterZone>();
        if (water != null && !waterZones.Contains(water))
        {
            waterZones.Add(water);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        MudZone mud = other.GetComponent<MudZone>();
        if (mud != null)
        {
            mudZones.Remove(mud);
        }

        WaterZone water = other.GetComponent<WaterZone>();
        if (water != null)
        {
            waterZones.Remove(water);
        }
    }
}
