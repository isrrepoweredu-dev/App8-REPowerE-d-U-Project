using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class DialogueManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText; // Changed to TMP
    public Button nextButton;
    public TextMeshProUGUI nextButtonText; // Changed to TMP
    public GameObject bidirectional;
    public GameObject unidirectional;
    public GameObject solar;


    [Header("Materials")]
    public Material towerDefaultMat;
    public Material houseDefaultMat;
    public Material carDefaultMat;
    public Material chargerDefaultMat;
    public Material powerwallDefaultMat;
    public Material switcherDefaultMat;
    public Material highlightMaterial;

    [Header("Typewriter Effect")]
    public float typingSpeed = 0.05f; // Time between characters

    [Header("Dialogue Content")]
    [TextArea(3, 10)]
    public string[] dialogues; // Set this in the Inspector

    [Header("Images to display")]
    public Image[] imagesToDisplay; // Array to store the images
    public GameObject toggler; // The toggler GameObject

    private int currentDialogueIndex = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;
    private GameObject tower;
    private GameObject house;
    private GameObject car;
    private GameObject charger;
    private GameObject powerwall;
    private GameObject energyligs;
    private GameObject switcher;


    void Start()
    {
        // Initialize the dialogue system
        if (nextButton != null)
        {
            nextButton.onClick.AddListener(NextDialogue);
        }

        // Start with the first dialogue
        StartDialogue();
    }

    public void StartDialogue()
    {
        dialoguePanel.SetActive(true);
        currentDialogueIndex = 0;
        ShowDialogue(currentDialogueIndex);
    }
    private void FindSeasonObjectsInHierarchy(GameObject parent)
    {
        // Search through all children (even inactive ones)
        foreach (Transform child in parent.transform)
        {
            if (child.CompareTag("energyligs"))
            {
                energyligs = child.gameObject;
            }
            // Recursively search deeper children
            if (child.childCount > 0)
            {
                FindSeasonObjectsInHierarchy(child.gameObject);
            }
        }
    }
    private void HighlightHeatpump(string tag)
    {
        GameObject heatpump = GameObject.FindWithTag(tag);
        if (heatpump == null)
        {
            Debug.LogWarning("No object with tag 'heatpump' found in the scene.");
            return;
        }

        Renderer renderer = heatpump.GetComponent<Renderer>();
        if (renderer == null)
        {
            Debug.LogWarning("Heatpump object does not have a Renderer component.");
            return;
        }

        if (highlightMaterial != null)
        {
            renderer.material = highlightMaterial;
            Debug.Log("Heatpump highlighted with new material.");
        }
        else
        {
            Debug.LogWarning("Highlight material not assigned in inspector.");
        }
    }

    private void UnlightHeatpump(string tag, Material materialt)
    {
        GameObject heatpump = GameObject.FindWithTag(tag);
        if (heatpump == null)
        {
            Debug.LogWarning("No object with tag 'heatpump' found in the scene.");
            return;
        }

        Renderer renderer = heatpump.GetComponent<Renderer>();
        if (renderer == null)
        {
            Debug.LogWarning("Heatpump object does not have a Renderer component.");
            return;
        }

        if (highlightMaterial != null)
        {
            renderer.material = materialt;
            Debug.Log("Heatpump highlighted with new material.");
        }
        else
        {
            Debug.LogWarning("Highlight material not assigned in inspector.");
        }
    }

    private void ShowDialogue(int index)
    {
        if (dialogues == null || index < 0 || index >= dialogues.Length)
        {
            Debug.LogError("Invalid dialogue index");
            return;
        }

        // Disable next button while typing
        if (nextButton != null)
        {
            //nextButton.interactable = false;
        }

        if (index == 2)
        {
            HighlightHeatpump("tower"); // highlight before the typing begins
            HighlightHeatpump("house");
            HighlightHeatpump("car");
            HighlightHeatpump("powerwall");
            HighlightHeatpump("charger");
            HighlightHeatpump("switch");
            
            GameObject arObject = GameObject.FindGameObjectWithTag("spawned"); // Replace with your AR object tag

            FindSeasonObjectsInHierarchy(arObject);

            energyligs.SetActive(true);

        }

        if (index == 4)
        {
            UnlightHeatpump("car", carDefaultMat);
            UnlightHeatpump("house", houseDefaultMat);
            UnlightHeatpump("charger", chargerDefaultMat);
            UnlightHeatpump("tower", towerDefaultMat);
            UnlightHeatpump("powerwall", powerwallDefaultMat);
            UnlightHeatpump("switch", switcherDefaultMat);
            bidirectional.SetActive(true);
            unidirectional.SetActive(true);

            toggler.SetActive(true);  // Make the toggler object active
            if (imagesToDisplay.Length > 0)
            {
                imagesToDisplay[0].gameObject.SetActive(true);  // Show the first image
            }
        }


        if (index == 9)
        {
            toggler.SetActive(true);  // Make the toggler object active
            if (imagesToDisplay.Length > 0)
            {
                imagesToDisplay[1].gameObject.SetActive(true);  // Show the first image
            }
            solar.SetActive(true);
        }


        if (index == 12)
        {
            toggler.SetActive(true);  // Make the toggler object active
            if (imagesToDisplay.Length > 0)
            {
                imagesToDisplay[2].gameObject.SetActive(true);  // Show the first image
            }

            HighlightHeatpump("charger");
           
        }


        if (index == 15)
        {
            toggler.SetActive(true);  // Make the toggler object active
            if (imagesToDisplay.Length > 0)
            {
                imagesToDisplay[3].gameObject.SetActive(true);  // Show the first image
            }

            UnlightHeatpump("charger", chargerDefaultMat);
            HighlightHeatpump("powerwall");

        }

        // Start the typewriter effect
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        typingCoroutine = StartCoroutine(TypeText(dialogues[index]));
    }

    private IEnumerator TypeText(string text)
    {
        isTyping = true;
        dialogueText.text = "";

        // Parse rich text tags properly
        string visibleText = "";
        string richTextTag = "";
        bool insideTag = false;

        foreach (char letter in text.ToCharArray())
        {
            if (letter == '<')
            {
                insideTag = true;
                richTextTag += letter;
                continue;
            }
            else if (letter == '>')
            {
                insideTag = false;
                richTextTag += letter;
                visibleText += richTextTag;
                richTextTag = "";
                dialogueText.text = visibleText;
                yield return new WaitForSeconds(typingSpeed);
                continue;
            }

            if (insideTag)
            {
                richTextTag += letter;
            }
            else
            {
                visibleText += letter;
                dialogueText.text = visibleText;
                yield return new WaitForSeconds(typingSpeed);
            }
        }

        isTyping = false;

        // Enable next button after typing is complete
        if (nextButton != null)
        {
            nextButton.interactable = true;
        }

        // Call any functionality specific to this dialogue
        OnDialogueDisplayed(currentDialogueIndex);
    }

    public void NextDialogue()
    {
        // If still typing, complete the text immediately
        if (isTyping)
        {
            CompleteText();
            return;
        }

        currentDialogueIndex++;

        // Check if we've reached the end of dialogues
        if (currentDialogueIndex >= dialogues.Length)
        {
            EndDialogue();
            return;
        }

        // Show the next dialogue
        ShowDialogue(currentDialogueIndex);
    }

    private void CompleteText()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        dialogueText.text = dialogues[currentDialogueIndex];
        isTyping = false;

        // Enable next button
        if (nextButton != null)
        {
            nextButton.interactable = true;
        }

        // Call any functionality specific to this dialogue
        OnDialogueDisplayed(currentDialogueIndex);
    }

    private void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        OnDialogueEnd();
    }

    // Override this method to add functionality when a dialogue is displayed
    protected virtual void OnDialogueDisplayed(int dialogueIndex)
    {
        switch (dialogueIndex)
        {
            case 0:
                // Add functionality for dialogue 1 here
                Debug.Log("Dialogue 1 displayed");
                break;

            case 1:
                // Add functionality for dialogue 2 here
                Debug.Log("Dialogue 2 displayed");
                break;

            case 2:
                // Add functionality for dialogue 3 here
                Debug.Log("Dialogue 3 displayed");
                break;

            case 3:
                // Add functionality for dialogue 4 here
                Debug.Log("Dialogue 4 displayed");
                break;
            case 8:
                toggler.SetActive(false);
                break;
            case 11:
                toggler.SetActive(false);
                break;
            case 14:
                toggler.SetActive(false);
                break;
            case 18:
                UnlightHeatpump("powerwall", powerwallDefaultMat);
                toggler.SetActive(false);
                break;

        }
    }

    // Override this method to add functionality when the dialogue ends
    protected virtual void OnDialogueEnd()
    {
        Debug.Log("Dialogue ended");
        // Add any final functionality here
    }

    // Optional: Skip dialogue with keyboard
    void Update()
    {
        // Allow skipping with spacebar or enter
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            NextDialogue();
        }
    }

}
