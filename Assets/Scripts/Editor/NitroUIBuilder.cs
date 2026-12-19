using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Editor-only helper. Menu: Tools > Delivery Game > Create Nitro UI
// Copies the fuel slider, puts the copy under it, turns it into a blue nitro bar,
// and puts the Nitro bottle icon where the "fuel" label sits. Undo (Ctrl+Z) removes it all.
public static class NitroUIBuilder
{
    const string NitroSpritePath = "Assets/From Claude/Assets/Nitro Bottle/39fb6222-97d3-4c38-9c7f-d22b5a60cb34.png";
    const float RowGap = 10f;

    [MenuItem("Tools/Delivery Game/Create Nitro UI")]
    static void CreateNitroUI()
    {
        if (Object.FindFirstObjectByType<NitroMeter>() != null)
        {
            EditorUtility.DisplayDialog("Nitro UI", "A NitroMeter already exists in this scene.", "OK");
            return;
        }

        Slider fuelSlider = FindFuelSlider();
        if (fuelSlider == null)
        {
            EditorUtility.DisplayDialog("Nitro UI", "Couldn't find the fuel Slider. Assign it on Player > FuelSystem first.", "OK");
            return;
        }

        RectTransform fuelRect = (RectTransform)fuelSlider.transform;

        // 1. Copy the fuel slider and move the copy one row down.
        GameObject nitroObject = Object.Instantiate(fuelSlider.gameObject, fuelRect.parent);
        nitroObject.name = "NitroSlider";
        Undo.RegisterCreatedObjectUndo(nitroObject, "Create Nitro UI");
        nitroObject.transform.SetSiblingIndex(fuelRect.GetSiblingIndex() + 1);

        RectTransform nitroRect = (RectTransform)nitroObject.transform;
        nitroRect.anchoredPosition = fuelRect.anchoredPosition - new Vector2(0f, fuelRect.rect.height + RowGap);

        Slider nitroSlider = nitroObject.GetComponent<Slider>();
        nitroSlider.minValue = 0f;
        nitroSlider.maxValue = 1f;
        nitroSlider.value = 0f;
        nitroSlider.interactable = false;

        // 2. Remove the copied "fuel" label (anything that isn't part of the bar) and remember where it was.
        Vector2? labelPosition = null;
        Vector2 labelAnchor = new Vector2(0.5f, 0.5f);
        RectTransform background = null;
        for (int i = nitroRect.childCount - 1; i >= 0; i--)
        {
            RectTransform child = (RectTransform)nitroRect.GetChild(i);
            if (child.name == "Background")
            {
                background = child;
                continue;
            }
            if (child.name == "Fill Area" || child.name == "Handle Slide Area")
            {
                continue;
            }
            labelPosition = child.anchoredPosition;
            labelAnchor = child.anchorMin;
            Object.DestroyImmediate(child.gameObject);
        }

        // 3. Make the fill reach the full width and colour it blue.
        RectTransform fill = nitroSlider.fillRect;
        if (fill != null)
        {
            fill.sizeDelta = new Vector2(0f, fill.sizeDelta.y);
            fill.anchoredPosition = new Vector2(0f, fill.anchoredPosition.y);
            RectTransform fillArea = fill.parent as RectTransform;
            if (fillArea != null && fillArea != nitroRect)
            {
                fillArea.offsetMin = new Vector2(0f, fillArea.offsetMin.y);
                fillArea.offsetMax = new Vector2(0f, fillArea.offsetMax.y);
            }
            Image fillImage = fill.GetComponent<Image>();
            if (fillImage != null)
            {
                fillImage.color = new Color(0.15f, 0.55f, 1f, 1f);
            }
        }
        if (background != null)
        {
            Image backgroundImage = background.GetComponent<Image>();
            if (backgroundImage != null)
            {
                backgroundImage.color = new Color(0.1f, 0.15f, 0.3f, 0.8f);
            }
        }

        // 4. Nitro bottle icon where the label was (or just left of the bar).
        GameObject iconObject = new GameObject("NitroIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform iconRect = (RectTransform)iconObject.transform;
        iconRect.SetParent(nitroRect, false);
        float iconSize = Mathf.Max(40f, fuelRect.rect.height);
        iconRect.anchorMin = labelAnchor;
        iconRect.anchorMax = labelAnchor;
        iconRect.sizeDelta = new Vector2(iconSize, iconSize);
        iconRect.anchoredPosition = labelPosition ?? new Vector2(-fuelRect.rect.width / 2f - iconSize / 2f - RowGap, 0f);

        Image icon = iconObject.GetComponent<Image>();
        icon.sprite = LoadNitroSprite();
        icon.preserveAspect = true;
        icon.raycastTarget = false;
        if (icon.sprite == null)
        {
            Debug.LogWarning("Nitro sprite not found at " + NitroSpritePath + ". Drag it into NitroIcon's Image > Source Image.");
        }

        // 5. Add the NitroMeter and wire it up.
        NitroMeter meter = nitroObject.AddComponent<NitroMeter>();
        SerializedObject so = new SerializedObject(meter);
        so.FindProperty("nitroSlider").objectReferenceValue = nitroSlider;
        so.FindProperty("nitroIcon").objectReferenceValue = icon;
        so.FindProperty("boost").objectReferenceValue = Object.FindFirstObjectByType<VehicleBoost>();
        so.ApplyModifiedPropertiesWithoutUndo();

        Selection.activeGameObject = nitroObject;
        EditorSceneManager.MarkSceneDirty(nitroObject.scene);
        Debug.Log("Nitro UI created under the fuel meter. Save the scene (Ctrl+S) to keep it.");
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

    static Sprite LoadNitroSprite()
    {
        foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(NitroSpritePath))
        {
            if (asset is Sprite sprite)
            {
                return sprite;
            }
        }
        return null;
    }
}
