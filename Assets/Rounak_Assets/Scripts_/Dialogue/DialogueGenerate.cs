using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DialogueGenerate : MonoBehaviour
{
    [Tooltip("List of dialogues for the character to speak")]
    public List<string> dialogues;

    [Tooltip("TextMeshProUGUI component to display the dialogue")]
    public TextMeshProUGUI dialogueText;

    [Tooltip("Panel to disable when dialogues are exhausted")]
    public GameObject dialoguePanel;

    private int currentDialogueIndex = 0;

    void Start()
    {
        if (dialogues.Count > 0)
        {
            DisplayDialogue();
        }
        else
        {
            Debug.LogWarning("No dialogues set in the inspector");
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            NextDialogue();
        }
    }

    void DisplayDialogue()
    {
        if (currentDialogueIndex < dialogues.Count)
        {
            dialogueText.text = dialogues[currentDialogueIndex];
        }
        else
        {
            dialoguePanel.SetActive(false);
        }
    }

    void NextDialogue()
    {
        currentDialogueIndex++;
        DisplayDialogue();
    }
}
