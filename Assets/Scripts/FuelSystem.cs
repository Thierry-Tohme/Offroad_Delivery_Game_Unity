using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Fuel meter that doubles as the round timer. Put it on the Player.
public class FuelSystem : MonoBehaviour
{
    [Header("Fuel")]
    [SerializeField, Min(1f)] float maxFuel = 100f;
    [SerializeField, Min(0f)] float currentFuel = 100f;
    [SerializeField, Min(0f)] float fuelDrainRate = 1.5f;      // fuel per second, always draining (the timer)
    [SerializeField, Min(1f)] float movingDrainMultiplier = 1f; // extra drain while driving (1 = none)
    [SerializeField] bool startFull = true;

    [Header("Refills")]
    [SerializeField, Min(0f)] float refillPerDelivery = 25f;    // 0 turns delivery refills off

    [Header("References (found on this object if left empty)")]
    [SerializeField] Driver driver;
    [SerializeField] CargoCollision cargoCollision;

    [Header("UI (use a Slider, a Filled Image, or both)")]
    [SerializeField] Slider fuelSlider;
    [SerializeField] Image fuelFillImage;           // Image Type must be "Filled"
    [SerializeField] bool useColorGradient = true;
    [SerializeField] Gradient fuelColor = DefaultFuelGradient(); // left = empty (red), right = full (green)
    [SerializeField] GameObject outOfFuelPanel;      // shown when the tank hits 0
    [SerializeField] bool stretchSliderFill = true;  // removes the default Slider padding so a full tank fills the whole bar

    [Header("Restart")]
    [SerializeField] bool allowRestart = true;
    [SerializeField] Key restartKey = Key.R;

    bool outOfFuel;
    int refuelingStations; // how many FuelStations the truck is parked in right now
    int lastDeliveryCount;

    public float CurrentFuel => currentFuel;
    public float MaxFuel => maxFuel;
    public float Fuel01 => currentFuel / maxFuel;
    public bool IsOutOfFuel => outOfFuel;
    public bool IsRefueling => refuelingStations > 0;

    void Awake()
    {
        if (driver == null)
        {
            driver = GetComponent<Driver>();
        }
        if (cargoCollision == null)
        {
            cargoCollision = GetComponent<CargoCollision>();
        }
    }

    void Start()
    {
        if (startFull)
        {
            currentFuel = maxFuel;
        }
        currentFuel = Mathf.Clamp(currentFuel, 0f, maxFuel);

        if (fuelSlider != null)
        {
            fuelSlider.minValue = 0f;
            fuelSlider.maxValue = maxFuel;
            fuelSlider.interactable = false; // the player should not drag the meter
            if (stretchSliderFill)
            {
                StretchSliderFill();
            }
        }
        if (outOfFuelPanel != null)
        {
            outOfFuelPanel.SetActive(false);
        }
        if (cargoCollision != null)
        {
            lastDeliveryCount = cargoCollision.DeliveriesCompleted;
        }

        UpdateUI();
    }

    void Update()
    {
        if (outOfFuel)
        {
            if (allowRestart && Keyboard.current != null && Keyboard.current[restartKey].wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
            return;
        }

        CheckForDeliveryRefill();

        // Stop the clock once every delivery is done.
        if (cargoCollision != null && cargoCollision.GoalReached)
        {
            UpdateUI();
            return;
        }

        // No drain while parked at a fuel station, so the tank can reach exactly 100%.
        if (IsRefueling)
        {
            UpdateUI();
            return;
        }

        float multiplier = 1f;
        if (driver != null)
        {
            multiplier *= driver.FuelDrainMultiplier;  // mud / water
            if (driver.IsMoving)
            {
                multiplier *= movingDrainMultiplier;
            }
        }

        currentFuel -= fuelDrainRate * multiplier * Time.deltaTime;

        if (currentFuel <= 0f)
        {
            currentFuel = 0f;
            RunOutOfFuel();
        }

        UpdateUI();
    }

    // Watches the delivery counter in CargoCollision, so that script does not need to change.
    void CheckForDeliveryRefill()
    {
        if (cargoCollision == null)
        {
            return;
        }

        int delivered = cargoCollision.DeliveriesCompleted;
        if (delivered > lastDeliveryCount)
        {
            AddFuel(refillPerDelivery * (delivered - lastDeliveryCount));
            lastDeliveryCount = delivered;
        }
    }

    // Called by FuelStation when the truck drives in (true) and out (false).
    public void SetRefueling(bool refueling)
    {
        refuelingStations = Mathf.Max(0, refuelingStations + (refueling ? 1 : -1));
    }

    // Unity's default Slider leaves room for the handle: the Fill Area is inset 5 px on the left
    // and 15 px on the right, so the bar never looks full. This lines the fill up with the background.
    void StretchSliderFill()
    {
        RectTransform fill = fuelSlider.fillRect;
        if (fill == null)
        {
            return;
        }
        fill.sizeDelta = new Vector2(0f, fill.sizeDelta.y);
        fill.anchoredPosition = new Vector2(0f, fill.anchoredPosition.y);

        RectTransform fillArea = fill.parent as RectTransform;
        if (fillArea != null && fillArea != fuelSlider.transform)
        {
            fillArea.offsetMin = new Vector2(0f, fillArea.offsetMin.y);
            fillArea.offsetMax = new Vector2(0f, fillArea.offsetMax.y);
        }
    }

    public void AddFuel(float amount)
    {
        if (outOfFuel || amount <= 0f)
        {
            return;
        }
        currentFuel = Mathf.Min(currentFuel + amount, maxFuel);
        UpdateUI();
    }

    void RunOutOfFuel()
    {
        outOfFuel = true;

        if (driver != null)
        {
            driver.SetCanDrive(false);
        }
        if (cargoCollision != null)
        {
            cargoCollision.SetRoundActive(false);
        }
        if (outOfFuelPanel != null)
        {
            outOfFuelPanel.SetActive(true);
        }

        Debug.Log("Out of fuel! Game over.");
    }

    void UpdateUI()
    {
        if (fuelSlider != null)
        {
            fuelSlider.value = currentFuel;
        }
        if (fuelFillImage != null)
        {
            fuelFillImage.fillAmount = Fuel01;
        }

        if (!useColorGradient || fuelColor == null)
        {
            return;
        }

        Color color = fuelColor.Evaluate(Fuel01);
        if (fuelFillImage != null)
        {
            fuelFillImage.color = color;
        }
        else if (fuelSlider != null && fuelSlider.fillRect != null)
        {
            Image sliderFill = fuelSlider.fillRect.GetComponent<Image>();
            if (sliderFill != null)
            {
                sliderFill.color = color;
            }
        }
    }

    static Gradient DefaultFuelGradient()
    {
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(new Color(0.9f, 0.15f, 0.1f), 0f),   // empty: red
                new GradientColorKey(new Color(1f, 0.8f, 0.1f), 0.35f),   // low: yellow
                new GradientColorKey(new Color(0.2f, 0.85f, 0.25f), 1f)   // full: green
            },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
        return gradient;
    }
}
