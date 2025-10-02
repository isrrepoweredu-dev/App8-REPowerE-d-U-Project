using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class arrowstoggle : MonoBehaviour
{
    public Toggle winterToggle;
    public Image winterBackground;
    public Toggle summerToggle;
    public Image summerBackground;

    public Toggle solarToggle;
    public Image solarBackground;


    [Header("Colors")]
    public Color onColor = Color.green;
    public Color offColor = Color.red;

    // References to the seasonal objects
    private GameObject winterObject;
    private GameObject summerObject;
    private GameObject solarObject;

    void Start()
    {
        // Initialize toggles to off state
        if (winterToggle) winterToggle.SetIsOnWithoutNotify(false);
        if (summerToggle) summerToggle.SetIsOnWithoutNotify(false);
        if (solarToggle) summerToggle.SetIsOnWithoutNotify(false);

        UpdateToggleColor(winterBackground, false);
        UpdateToggleColor(summerBackground, false);
        UpdateToggleColor(solarBackground, false);


        // Add listeners
        if (winterToggle) winterToggle.onValueChanged.AddListener(OnWinterToggleChanged);
        if (summerToggle) summerToggle.onValueChanged.AddListener(OnSummerToggleChanged);
        if (solarToggle) solarToggle.onValueChanged.AddListener(OnSolarToggleChanged);

        // Try to find the objects at start (they might not exist yet)
        FindSeasonObjects();
    }

    // Call this method when your AR object is spawned
    //public void OnARObjectSpawned(GameObject spawnedObject)
    //{
    //    // Find the seasonal objects within the spawned prefab
    //    FindSeasonObjectsInHierarchy(spawnedObject);

    //    // Set initial state based on toggles
    //    UpdateSeasonVisibility();
    //}

    private void FindSeasonObjects()
    {
        // Try to find by tag (will only find active objects)
        winterObject = GameObject.FindGameObjectWithTag("direc");
        summerObject = GameObject.FindGameObjectWithTag("bi");
        solarObject = GameObject.FindGameObjectWithTag("solar");
    }

    private void FindSeasonObjectsInHierarchy(GameObject parent)
    {
        // Search through all children (even inactive ones)
        foreach (Transform child in parent.transform)
        {
            if (child.CompareTag("direc"))
            {
                winterObject = child.gameObject;
            }
            else if (child.CompareTag("bi"))
            {
                summerObject = child.gameObject;
            }
            else if (child.CompareTag("solar"))
            {
                solarObject = child.gameObject;
            }

            // Recursively search deeper children
            if (child.childCount > 0)
            {
                FindSeasonObjectsInHierarchy(child.gameObject);
            }
        }
    }

    public void OnWinterToggleChanged(bool isOn)
    {
        if (isOn && summerToggle.isOn)
        {
            summerToggle.isOn = false;
        }

        if (isOn && solarToggle.isOn)
        {
            solarToggle.isOn = false;
        }

        UpdateSeasonVisibility();
        UpdateToggleColors();
    }

    public void OnSummerToggleChanged(bool isOn)
    {
        if (isOn && winterToggle.isOn)
        {
            winterToggle.isOn = false;
        }

        if (isOn && solarToggle.isOn)
        {
            solarToggle.isOn = false;
        }

        UpdateSeasonVisibility();
        UpdateToggleColors();
    }

    public void OnSolarToggleChanged(bool isOn)
    {
        if (isOn && winterToggle.isOn)
        {
            winterToggle.isOn = false;
        }

        if (isOn && summerToggle.isOn)
        {
            summerToggle.isOn = false;
        }

        UpdateSeasonVisibility();
        UpdateToggleColors();
    }

    private void UpdateSeasonVisibility()
    {
        // Ensure we have references to the objects
        if (winterObject == null || summerObject == null ||solarObject == null)
        {
            FindSeasonObjects();

            // If still not found, try to find the AR object and search its hierarchy
            GameObject arObject = GameObject.FindGameObjectWithTag("spawned"); // Replace with your AR object tag
            if (arObject != null)
            {
                FindSeasonObjectsInHierarchy(arObject);
            }
        }

        // Update visibility
        if (winterObject != null) winterObject.SetActive(winterToggle.isOn);
        if (summerObject != null) summerObject.SetActive(summerToggle.isOn);
        if (solarObject != null) solarObject.SetActive(solarToggle.isOn);
    }

    private void UpdateToggleColors()
    {
        UpdateToggleColor(winterBackground, winterToggle.isOn);
        UpdateToggleColor(summerBackground, summerToggle.isOn);
        UpdateToggleColor(solarBackground, solarToggle.isOn);
    }

    void UpdateToggleColor(Image toggleBackground, bool enabled)
    {
        if (toggleBackground == null) return;
        toggleBackground.color = enabled ? onColor : offColor;
    }
}
