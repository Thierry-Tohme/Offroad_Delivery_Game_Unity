using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Editor-only helper. Menu: Tools > Delivery Game > Create Delivery Progress UI
// Copies the fuel slider to the top-right corner (mirrored), turns its label into "Deliveries 0/15",
// and wires a DeliveryProgressUI. Undo (Ctrl+Z) removes it all.
public static class DeliveryProgressUIBuilder
{
    [MenuItem("Tools/Delivery Game/Create Delivery Progress UI")]
    static void Create()
    {
        if (Object.FindFirstObjectByType<DeliveryProgressUI>() != null)
        {
            EditorUtility.DisplayDialog("Delivery Progress UI", "A DeliveryProgressUI already exists in this scene.", "OK");
            return;
        }

        Slider fuelSlider = FindFuelSlider();
        if (fuelSlider == null)
        {
            EditorUtility.DisplayDialog("Delivery Progress UI", "Couldn't find the fuel Slider. Assign it on Player > FuelSystem first.", "OK");
            return;
        }
        CargoCollision cargo = Object.FindFirstObjectByType<CargoCollision>();

        RectTransform fuelRect = (RectTransform)fuelSlider.transform;

        // 1. Copy the fuel slider and mirror it to the top-right corner.
        GameObject progressObject = Object.Instantiate(fuelSlider.gameObject, fuelRect.parent);
        progressObject.name = "DeliveryProgress";
        Undo.RegisterCreatedObjectUndo(progressObject, "Create Delivery Progress UI");

        RectTransform rect = (RectTransform)progressObject.transform;
        rect.anchorMin = new Vector2(1f - fuelRect.anchorMin.x, fuelRect.anchorMin.y);
        rect.anchorMax = new Vector2(1f - fuelRect.anchorMax.x, fuelRect.anchorMax.y);
        rect.pivot = new Vector2(1f - fuelRect.pivot.x, fuelRect.pivot.y);
        rect.anchoredPosition = new Vector2(-fuelRect.anchoredPosition.x, fuelRect.anchoredPosition.y);

        Slider slider = progressObject.GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = cargo != null ? cargo.DeliveryGoal : 15f;
        slider.value = 0f;
        slider.interactable = false;

        // 2. Fill reaches the full width, orange colour.
        RectTransform fill = slider.fillRect;
        if (fill != null)
        {
            fill.sizeDelta = new Vector2(0f, fill.sizeDelta.y);
            fill.anchoredPosition = new Vector2(0f, fill.anchoredPosition.y);
            RectTransform fillArea = fill.parent as RectTransform;
            if (fillArea != null && fillArea != rect)
            {
                fillArea.offsetMin = new Vector2(0f, fillArea.offsetMin.y);
                fillArea.offsetMax = new Vector2(0f, fillArea.offsetMax.y);
            }
            Image fillImage = fill.GetComponent<Image>();
            if (fillImage != null)
            {
                fillImage.color = new Color(1f, 0.65f, 0.1f, 1f);
            }
        }

        // 3. Reuse the copied "fuel" label as the counter, or make one.
        TMP_Text counter = progressObject.GetComponentInChildren<TMP_Text>(true);
        if (counter == null)
        {
            GameObject textObject = new GameObject("DeliveryCounter", typeof(RectTransform));
            RectTransform textRect = (RectTransform)textObject.transform;
            textRect.SetParent(rect, false);
            counter = textObject.AddComponent<TextMeshProUGUI>();
            counter.fontSize = 32f;
        }
        counter.gameObject.name = "DeliveryCounter";
        // Sit just left of the bar, text ending 15 px before it.
        RectTransform counterRect = counter.rectTransform;
        counterRect.anchorMin = new Vector2(0f, 0.5f);
        counterRect.anchorMax = new Vector2(0f, 0.5f);
        counterRect.pivot = new Vector2(1f, 0.5f);
        counterRect.sizeDelta = new Vector2(Mathf.Max(counterRect.sizeDelta.x, 300f), Mathf.Max(counterRect.sizeDelta.y, 50f));
        counterRect.anchoredPosition = new Vector2(-15f, 0f);
        counter.textWrappingMode = TextWrappingModes.NoWrap;
        counter.alignment = TextAlignmentOptions.Right;
        counter.text = "Deliveries 0/" + (cargo != null ? cargo.DeliveryGoal : 15);

        // 4. Add the script and wire it.
        DeliveryProgressUI ui = progressObject.AddComponent<DeliveryProgressUI>();
        SerializedObject so = new SerializedObject(ui);
        so.FindProperty("cargo").objectReferenceValue = cargo;
        so.FindProperty("progressSlider").objectReferenceValue = slider;
        so.FindProperty("counterText").objectReferenceValue = counter;
        so.ApplyModifiedPropertiesWithoutUndo();

        Selection.activeGameObject = progressObject;
        EditorSceneManager.MarkSceneDirty(progressObject.scene);
        Debug.Log("Delivery progress UI created in the top-right corner. Save the scene (Ctrl+S) to keep it.");
    }

    static Slider FindFuelSlider()
    {
        FuelSystem fuel = Object.FindFirstObjectByType<FuelSystem>();
        if (fuel != null)
        {
            SerializedProperty property = new SerializedObject(fuel).FindProperty("fuelSlider");
            if (property != null && property.objectReferenceValue is Slider slider)
            {
                return slider;
            }
        }
        GameObject byName = GameObject.Find("FuelSlider");
        return byName != null ? byName.GetComponent<Slider>() : null;
    }
}
