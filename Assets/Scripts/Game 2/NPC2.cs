using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NPC2 : MonoBehaviour
{
    [Header("Interaction")]
    public GameObject interactButton;
    private DialogueManager2 manager;
    private bool canInteract;
    [HideInInspector]
    public bool interacting;

    [Header("Dialogues")]
    public Dialogue2[] dialogues;
    public NPC2 targetNPC;
    public Dialogue2[] reactionDialogues;
    public Dialogue2[] afterDialogues;
    [HideInInspector]
    public bool distracted;
    [HideInInspector]
    public bool reacted;
    [HideInInspector]
    public bool targetReacted;
    public float distractionTime = 10f;
    private float distractionTimer;

    [Header("Discover")]
    public float discoverDistance = 5f;
    public Image questionImage;
    public GameObject questionMark;
    private Handle2 handle;

    private void Start()
    {
        canInteract = false;
        interacting = false;
        distracted = false;
        reacted = false;
        targetReacted = false;
        manager = FindObjectOfType<DialogueManager2>();
        handle = FindObjectOfType<Handle2>();
    }

    private void Update()
    {
        if (interactButton != null && manager.currNPC == this)
        {
            interactButton.SetActive(canInteract && !interacting);
        }

        if (!reacted && distracted)
        {
            if (distractionTimer > 0)
            {
                distractionTimer -= Time.deltaTime;
            }
            else
            {
                reacted = true;
                Wonder2 w = GetComponent<Wonder2>();
                w.stayTime *= 100;
                w.moveSpeed /= 2;
                w.StartReturning(false);
                GetComponent<Collider2D>().enabled = true;
            }
        }

        Transform player = FindObjectOfType<Player2>().transform;

        if (handle.turnTimer > 0 && Vector2.Distance(player.transform.position, transform.position) < discoverDistance)
        {
            questionImage.fillAmount += Time.deltaTime / Vector2.Distance(player.transform.position, transform.position) * 2;
        }
        else
        {
            questionImage.fillAmount -= Time.deltaTime / 10;
        }

        questionMark.SetActive(questionImage.fillAmount > 0);

        if (questionImage.fillAmount >= 1)
        {
            player.GetComponent<Player2>().GameOver(true);
            GetComponent<Wonder2>().SetMovement(false);
        }
    }

    public void Interact()
    {
        interacting = true;
        GetComponent<Wonder2>().SetMovement(false);
        interactButton.SetActive(false);
    }

    public Dialogue2[] GetDialogues()
    {
        if (!reacted)
        {
            return !distracted ? (!targetReacted ? dialogues : afterDialogues) : null;
        }
        else
        {
            return !distracted ? reactionDialogues : afterDialogues;
        }
    }

    public void React()
    {
        if (!reacted)
        {
            reacted = true;
        }
        else
        {
            reacted = false;
            distracted = true;
        }
        
        if (!reacted && distracted)
        {
            Wonder2 w = GetComponent<Wonder2>();
            w.stayTime /= 100;
            w.moveSpeed *= 2;
            w.StartReturning(true);
            distractionTimer = distractionTime;
            GetComponent<Collider2D>().enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            canInteract = true;
            manager.currNPC = this;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !interacting)
        {
            canInteract = false;
            manager.currNPC = null;
            interactButton.SetActive(false);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, discoverDistance);
    }
}
