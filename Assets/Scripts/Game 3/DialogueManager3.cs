using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[System.Serializable]
public class Dialogue3
{
    [TextArea(5, 5)]
    public string dialogue;
    public Sprite image;
    public UnityEvent endEvent;
    public bool stopDialogue;
}

public class DialogueManager3 : MonoBehaviour
{
    public Dialogue3[] dialogues;
    public GameObject dialogueBox;
    public Image iconImage;
    public TextMeshProUGUI dialogueText;
    public GameObject continueText;
    public float typeDelay = 0.01f;
    private int dialogueIndex;
    private float oriTypeDelay;
    private bool typing;

    private void Start()
    {
        dialogueBox.SetActive(false);
        dialogueIndex = -1;
        oriTypeDelay = typeDelay;
        Invoke(nameof(StartNextDialogue), 2f);
    }

    private void Update()
    {
        if (dialogueBox.activeSelf)
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (typing)
                {
                    typeDelay = 0;
                }
                else
                {
                    dialogues[dialogueIndex].endEvent?.Invoke();

                    if (!dialogues[dialogueIndex].stopDialogue)
                    {
                        StartNextDialogue();
                    }
                    else
                    {
                        dialogueBox.SetActive(false);
                    }
                }
            }
        }
    }

    public void StartNextDialogue()
    {
        dialogueIndex++;

        if (dialogueIndex < dialogues.Length)
        {
            dialogueBox.SetActive(true);
            continueText.SetActive(false);
            StartCoroutine(Typing(dialogues[dialogueIndex]));
        }
        else
        {
            dialogueBox.SetActive(false);
        }
    }

    private IEnumerator Typing(Dialogue3 d)
    {
        typing = true;
        iconImage.sprite = d.image;
        dialogueText.text = "";
        char[] chars = d.dialogue.ToCharArray();

        for (int i = 0; i < chars.Length; i++)
        {
            dialogueText.text += chars[i];
            yield return new WaitForSeconds(typeDelay);
        }

        typing = false;
        typeDelay = oriTypeDelay;
        continueText.SetActive(true);
    }
}
