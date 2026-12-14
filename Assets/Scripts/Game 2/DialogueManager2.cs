using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class Dialogue2
{
    public string name;
    [TextArea(5, 5)]
    public string dialogue;
    public Sprite image;
}

public class DialogueManager2 : MonoBehaviour
{
    private Dialogue2[] currDialogues;
    private int dialogueIndex;
    public GameObject dialogueBox;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;
    public Image headImage;
    public GameObject continueButton;
    public float typingDelay = 0.1f;
    [HideInInspector]
    public NPC2 currNPC;

    private void Start()
    {
        dialogueBox.SetActive(false);
        dialogueIndex = -1;
    }

    public void Interact()
    {
        currDialogues = currNPC.GetDialogues();
        currNPC.Interact();
        dialogueBox.SetActive(true);
        dialogueIndex = 0;
        StartNextDialogue();
    }

    public void StartNextDialogue()
    {
        StartCoroutine(TypingDialogue(currDialogues[dialogueIndex]));
    }

    IEnumerator TypingDialogue(Dialogue2 dialogue)
    {
        nameText.text = dialogue.name;
        headImage.sprite = dialogue.image;
        continueButton.SetActive(false);
        dialogueText.text = "";
        char[] chars = dialogue.dialogue.ToCharArray();

        for (int i = 0; i < chars.Length; i++)
        {
            dialogueText.text += chars[i];
            yield return new WaitForSeconds(typingDelay);
        }

        yield return new WaitForSeconds(1f);
        continueButton.SetActive(true);
    }

    public void Continue()
    {
        dialogueIndex++;

        if (dialogueIndex >= currDialogues.Length)
        {
            dialogueIndex = -1;
            FindObjectOfType<Player2>().SetMovement(true);
            currNPC.GetComponent<Wonder2>().SetMovement(true);
            currNPC.interacting = false;

            if (currNPC.reacted)
            {
                currNPC.React();
            }
            else
            {
                if (!currNPC.targetReacted)
                {
                    currNPC.targetNPC.React();
                    currNPC.targetReacted = true;
                }
            }

            currNPC = null;
            dialogueBox.SetActive(false);
        }
        else
        {
            StartNextDialogue();
        }
    }
}
