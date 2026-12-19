using UnityEngine;
using UnityEngine.UI;

// Blue nitro bar under the fuel meter.
// Full while a nitro charge is ready, drains while the boost runs, empty when no charges are left.
// Put it on the NitroSlider object (Tools > Delivery Game > Create Nitro UI does this for you).
public class NitroMeter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] VehicleBoost boost;          // found automatically if left empty
    [SerializeField] Slider nitroSlider;          // found on this object if left empty
    [SerializeField] Image nitroIcon;             // the bottle icon next to the bar

    [Header("Look")]
    [SerializeField] Color fillColor = new Color(0.15f, 0.55f, 1f, 1f);
    [SerializeField] Color iconReadyColor = Color.white;
    [SerializeField] Color iconEmptyColor = new Color(1f, 1f, 1f, 0.35f); // faded when you have no nitro

    void Awake()
    {
        if (nitroSlider == null)
        {
            nitroSlider = GetComponent<Slider>();
        }
        if (boost == null)
        {
            boost = FindFirstObjectByType<VehicleBoost>();
        }
    }

    void Start()
    {
        if (nitroSlider == null)
        {
            Debug.LogError("NitroMeter needs a Slider.", this);
            enabled = false;
            return;
        }

        nitroSlider.minValue = 0f;
        nitroSlider.maxValue = 1f;
        nitroSlider.interactable = false;

        if (nitroSlider.fillRect != null)
        {
            Image fill = nitroSlider.fillRect.GetComponent<Image>();
            if (fill != null)
            {
                fill.color = fillColor;
            }
        }
    }

    void Update()
    {
        if (boost == null)
        {
            return;
        }

        float value;
        if (boost.IsBoosting)
        {
            value = boost.BoostTimeLeft01;   // drains from full to empty over Boost Duration
        }
        else
        {
            value = boost.Charges > 0 ? 1f : 0f;
        }
        nitroSlider.value = value;

        if (nitroIcon != null)
        {
            bool hasNitro = boost.IsBoosting || boost.Charges > 0;
            nitroIcon.color = hasNitro ? iconReadyColor : iconEmptyColor;
        }
    }
}
