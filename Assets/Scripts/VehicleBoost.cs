using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Stores nitro charges from BoostPickups and fires them with a key. Put it on the Player.
public class VehicleBoost : MonoBehaviour
{
    [Header("Boost")]
    [SerializeField, Min(1)] int maxCharges = 3;
    [SerializeField, Min(0)] int startingCharges = 0;
    [SerializeField, Min(0.1f)] float boostDuration = 3f;   // seconds
    [SerializeField, Min(1f)] float boostMultiplier = 1.8f; // 1.8 = 80% faster
    [SerializeField] Key boostKey = Key.Space;
    [SerializeField] Key altBoostKey = Key.LeftShift;        // set to "None" to disable

    [Header("References (found on this object if left empty)")]
    [SerializeField] FuelSystem fuelSystem;

    int charges;
    float boostTimeLeft;

    public int Charges => charges;
    public int MaxCharges => maxCharges;
    public bool IsBoosting => boostTimeLeft > 0f;
    public float CurrentMultiplier => IsBoosting ? boostMultiplier : 1f;
    public float BoostTimeLeft01 => boostTimeLeft / boostDuration;

    // VehicleEffects listens to these for the smoke burst.
    public event Action BoostStarted;
    public event Action BoostEnded;
    public event Action<int> ChargesChanged;

    void Awake()
    {
        if (fuelSystem == null)
        {
            fuelSystem = GetComponent<FuelSystem>();
        }
        charges = Mathf.Min(startingCharges, maxCharges);
    }

    void Update()
    {
        if (IsBoosting)
        {
            boostTimeLeft -= Time.deltaTime;
            if (boostTimeLeft <= 0f)
            {
                boostTimeLeft = 0f;
                BoostEnded?.Invoke();
            }
        }

        if (fuelSystem != null && fuelSystem.IsOutOfFuel)
        {
            return;
        }

        if (BoostKeyPressed())
        {
            TryActivateBoost();
        }
    }

    bool BoostKeyPressed()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return false;
        }

        bool pressed = boostKey != Key.None && keyboard[boostKey].wasPressedThisFrame;
        bool altPressed = altBoostKey != Key.None && keyboard[altBoostKey].wasPressedThisFrame;
        return pressed || altPressed;
    }

    // Returns false when the tank is full of charges, so the pickup stays on the map.
    public bool AddCharge()
    {
        if (charges >= maxCharges)
        {
            return false;
        }
        charges++;
        ChargesChanged?.Invoke(charges);
        return true;
    }

    public void TryActivateBoost()
    {
        if (charges <= 0 || IsBoosting)
        {
            return;
        }

        charges--;
        boostTimeLeft = boostDuration;
        ChargesChanged?.Invoke(charges);
        BoostStarted?.Invoke();
    }
}
