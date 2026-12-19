using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Top-right HUD: "Deliveries 3/15" plus a bar that fills on every successful delivery.
// Reads CargoCollision, so the cargo/delivery scripts don't change.
// Tools > Delivery Game > Create Delivery Progress UI builds and wires this for you.
public class DeliveryProgressUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] CargoCollision cargo;      // found automatically if left empty
    [SerializeField] Slider progressSlider;     // found on this object if left empty
    [SerializeField] TMP_Text counterText;

    [Header("Text")]
    [SerializeField] string prefix = "Deliveries ";
    [SerializeField] string completeText = "All delivered!";

    [Header("Look")]
    [SerializeField] Color fillColor = new Color(1f, 0.65f, 0.1f, 1f);    // orange while in progress
    [SerializeField] Color completeColor = new Color(0.25f, 0.85f, 0.3f, 1f);
    [SerializeField, Min(0f)] float fillSpeed = 3f;   // how fast the bar slides to the new value (0 = instant)

    int shownCount = -1;
    Image fillImage;

    void Awake()
    {
        if (progressSlider == null)
        {
            progressSlider = GetComponent<Slider>();
        }
        if (cargo == null)
        {
            cargo = FindFirstObjectByType<CargoCollision>();
        }
    }

    void Start()
    {
        if (cargo == null || progressSlider == null)
        {
            Debug.LogError("DeliveryProgressUI needs a CargoCollision in the scene and a Slider.", this);
            enabled = false;
            return;
        }

        progressSlider.minValue = 0f;
        progressSlider.maxValue = cargo.DeliveryGoal;
        progressSlider.interactable = false;
        progressSlider.value = cargo.DeliveriesCompleted;

        if (progressSlider.fillRect != null)
        {
            fillImage = progressSlider.fillRect.GetComponent<Image>();
        }

        Refresh(true);
    }

    void Update()
    {
        Refresh(false);

        // Slide the bar smoothly toward the real count.
        float target = cargo.DeliveriesCompleted;
        progressSlider.value = fillSpeed <= 0f
            ? target
            : Mathf.MoveTowards(progressSlider.value, target, fillSpeed * Time.deltaTime);
    }

    void Refresh(bool force)
    {
        int delivered = cargo.DeliveriesCompleted;
        if (!force && delivered == shownCount)
        {
            return;
        }
        shownCount = delivered;

        int goal = cargo.DeliveryGoal;
        progressSlider.maxValue = goal;

        if (counterText != null)
        {
            counterText.text = cargo.GoalReached
                ? completeText + " " + goal + "/" + goal
                : prefix + Mathf.Min(delivered, goal) + "/" + goal;
        }
        if (fillImage != null)
        {
            fillImage.color = cargo.GoalReached ? completeColor : fillColor;
        }
    }
}
